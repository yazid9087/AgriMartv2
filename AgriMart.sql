-- =====================================================
-- DATABASE TOKO PERTANIAN
-- DBMS: MySQL 8.0.16 ke atas
-- Isi: 6 tabel, 2 view laporan, data awal pengguna dan barang.
-- Seluruh proses CRUD dikerjakan oleh aplikasi VB.NET.
-- =====================================================

DROP DATABASE IF EXISTS AgriMart;

CREATE DATABASE IF NOT EXISTS AgriMart
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE AgriMart;

-- =====================================================
-- 1. TABEL PENGGUNA
-- Akun Admin, Kasir, dan Owner
-- =====================================================

CREATE TABLE IF NOT EXISTS PENGGUNA (
    id_pengguna INT AUTO_INCREMENT PRIMARY KEY,
    nama_pengguna VARCHAR(50) NOT NULL UNIQUE,
    kata_sandi VARCHAR(25) NOT NULL,
    peran ENUM('Admin', 'Kasir', 'Owner') NOT NULL,
    status_aktif BOOLEAN NOT NULL DEFAULT TRUE
) ENGINE=InnoDB;

-- =====================================================
-- 2. TABEL BARANG
-- Data barang beserta harga dan stok terkini
-- =====================================================

CREATE TABLE IF NOT EXISTS BARANG (
    id_barang INT AUTO_INCREMENT PRIMARY KEY,
    kode_barang VARCHAR(20) NOT NULL UNIQUE,
    nama_barang VARCHAR(100) NOT NULL,
    kategori VARCHAR(50) NOT NULL,
    satuan VARCHAR(20) NOT NULL,
    harga_beli DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    harga_jual DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    stok INT NOT NULL DEFAULT 0,
    status_aktif BOOLEAN NOT NULL DEFAULT TRUE,

    CONSTRAINT chk_barang_harga_beli CHECK (harga_beli >= 0),
    CONSTRAINT chk_barang_harga_jual CHECK (harga_jual >= 0),
    CONSTRAINT chk_barang_stok CHECK (stok >= 0)
) ENGINE=InnoDB;

-- =====================================================
-- 3. TABEL BARANG_MASUK
-- Header penerimaan barang
-- =====================================================

CREATE TABLE IF NOT EXISTS BARANG_MASUK (
    id_barang_masuk INT AUTO_INCREMENT PRIMARY KEY,
    no_penerimaan VARCHAR(30) NOT NULL UNIQUE,
    tanggal_masuk DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    id_pengguna INT NOT NULL,

    CONSTRAINT fk_barang_masuk_pengguna
        FOREIGN KEY (id_pengguna) REFERENCES PENGGUNA(id_pengguna)
) ENGINE=InnoDB;

-- =====================================================
-- 4. TABEL DETAIL_BARANG_MASUK
-- Rincian barang yang diterima beserta harga beli saat itu
-- =====================================================

CREATE TABLE IF NOT EXISTS DETAIL_BARANG_MASUK (
    id_detail_masuk INT AUTO_INCREMENT PRIMARY KEY,
    id_barang_masuk INT NOT NULL,
    id_barang INT NOT NULL,
    jumlah INT NOT NULL,
    harga_beli DECIMAL(12,2) NOT NULL,

    CONSTRAINT fk_detail_masuk_header
        FOREIGN KEY (id_barang_masuk) REFERENCES BARANG_MASUK(id_barang_masuk),

    CONSTRAINT fk_detail_masuk_barang
        FOREIGN KEY (id_barang) REFERENCES BARANG(id_barang),

    CONSTRAINT chk_detail_masuk_jumlah CHECK (jumlah > 0),
    CONSTRAINT chk_detail_masuk_harga_beli CHECK (harga_beli >= 0)
) ENGINE=InnoDB;

-- =====================================================
-- 5. TABEL TRANSAKSI
-- Header nota penjualan
-- total_transaksi dan jumlah_bayar dihitung dan diisi oleh VB.NET
-- =====================================================

CREATE TABLE IF NOT EXISTS TRANSAKSI (
    id_transaksi INT AUTO_INCREMENT PRIMARY KEY,
    no_nota VARCHAR(30) NOT NULL UNIQUE,
    tanggal_transaksi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    id_pengguna INT NOT NULL,
    metode_pembayaran ENUM('Tunai', 'QRIS') NOT NULL,
    total_transaksi DECIMAL(14,2) NOT NULL DEFAULT 0.00,
    jumlah_bayar DECIMAL(14,2) NOT NULL,

    CONSTRAINT fk_transaksi_pengguna
        FOREIGN KEY (id_pengguna) REFERENCES PENGGUNA(id_pengguna),

    CONSTRAINT chk_transaksi_total CHECK (total_transaksi >= 0),
    CONSTRAINT chk_transaksi_bayar CHECK (jumlah_bayar >= total_transaksi)
) ENGINE=InnoDB;

-- =====================================================
-- 6. TABEL DETAIL_TRANSAKSI
-- Rincian barang per nota, harga dicatat saat transaksi
-- =====================================================

CREATE TABLE IF NOT EXISTS DETAIL_TRANSAKSI (
    id_detail INT AUTO_INCREMENT PRIMARY KEY,
    id_transaksi INT NOT NULL,
    id_barang INT NOT NULL,
    jumlah INT NOT NULL,
    harga_beli DECIMAL(12,2) NOT NULL,
    harga_jual DECIMAL(12,2) NOT NULL,

    CONSTRAINT fk_detail_transaksi_header
        FOREIGN KEY (id_transaksi) REFERENCES TRANSAKSI(id_transaksi),

    CONSTRAINT fk_detail_transaksi_barang
        FOREIGN KEY (id_barang) REFERENCES BARANG(id_barang),

    CONSTRAINT uq_detail_transaksi_barang UNIQUE (id_transaksi, id_barang),
    CONSTRAINT chk_detail_transaksi_jumlah CHECK (jumlah > 0),
    CONSTRAINT chk_detail_transaksi_harga_beli CHECK (harga_beli >= 0),
    CONSTRAINT chk_detail_transaksi_harga_jual CHECK (harga_jual >= 0)
) ENGINE=InnoDB;

-- =====================================================
-- 7. VIEW LAPORAN (untuk Owner)
-- =====================================================

-- Riwayat penjualan per nota
CREATE OR REPLACE VIEW v_laporan_penjualan AS
SELECT t.id_transaksi, t.no_nota, t.tanggal_transaksi,
       p.nama_pengguna AS kasir, t.metode_pembayaran,
       t.total_transaksi, t.jumlah_bayar,
       (t.jumlah_bayar - t.total_transaksi) AS kembalian
FROM TRANSAKSI t
JOIN PENGGUNA p ON p.id_pengguna = t.id_pengguna;

-- Laba kotor per nota (biaya operasional tidak dicatat)
CREATE OR REPLACE VIEW v_laporan_omzet AS
SELECT t.id_transaksi, t.no_nota, t.tanggal_transaksi,
       p.nama_pengguna AS kasir,
       SUM(d.jumlah * d.harga_jual) AS omzet,
       SUM(d.jumlah * d.harga_beli) AS total_modal,
       SUM(d.jumlah * (d.harga_jual - d.harga_beli)) AS laba_kotor
FROM TRANSAKSI t
JOIN PENGGUNA p ON p.id_pengguna = t.id_pengguna
JOIN DETAIL_TRANSAKSI d ON d.id_transaksi = t.id_transaksi
GROUP BY t.id_transaksi, t.no_nota, t.tanggal_transaksi, p.nama_pengguna;

-- =====================================================
-- 8. DATA AWAL
-- Akun awal untuk data simulasi (kata sandi contoh berupa teks biasa):
--   admin  / admin123
--   kasir  / kasir123
--   owner  / owner123
-- PERINGATAN: kata sandi contoh plaintext tidak aman untuk penggunaan nyata.
-- Untuk login berbasis akun MySQL, kolom kata_sandi tidak digunakan.
-- Stok awal diisi langsung saat barang dibuat.
-- =====================================================

INSERT INTO PENGGUNA (nama_pengguna, kata_sandi, peran) VALUES
    ('admin',  'admin123', 'Admin'),
    ('kasir', 'kasir123', 'Kasir'),
    ('owner',  'owner123', 'Owner');

INSERT INTO BARANG
    (kode_barang, nama_barang, kategori, satuan, harga_beli, harga_jual, stok) VALUES
    ('PPK-001', 'Pupuk Urea 50 kg',          'Pupuk',        'Karung',  260000, 285000, 40),
    ('PPK-002', 'Pupuk NPK Phonska 50 kg',   'Pupuk',        'Karung',  310000, 340000, 30),
    ('PST-001', 'Insektisida Regent 50 SC',  'Pestisida',    'Botol',    78000,  95000, 50),
    ('HRB-001', 'Herbisida Roundup 1 L',     'Herbisida',    'Botol',    90000, 110000, 50),
    ('BNH-001', 'Benih Jagung Hibrida 1 kg', 'Benih',        'Kantong',  60000,  75000, 60),
    ('ALT-001', 'Sprayer Punggung 16 L',     'Perlengkapan', 'Unit',    270000, 320000, 10);

-- =====================================================
-- 9. VERIFIKASI
-- =====================================================

SHOW TABLES;

SELECT id_pengguna, nama_pengguna, peran, status_aktif FROM PENGGUNA;
SELECT kode_barang, nama_barang, kategori, harga_beli, harga_jual, stok FROM BARANG;
SELECT * FROM v_laporan_penjualan;
SELECT * FROM v_laporan_omzet;

-- =====================================================
-- 10. AKUN MYSQL DAN HAK AKSES LANGSUNG (TANPA ROLE)
-- Login aplikasi memakai USER MYSQL, bukan PENGGUNA.kata_sandi.
-- Jalankan sebagai administrator MySQL.
-- =====================================================

-- GANTI placeholder dengan password kuat sebelum menjalankan.
-- CREATE USER IF NOT EXISTS tidak mengubah password akun lama.
CREATE USER IF NOT EXISTS 'admin'@'localhost'
IDENTIFIED BY 'Admin123';
CREATE USER IF NOT EXISTS 'kasir'@'localhost'
IDENTIFIED BY 'Kasir123';
CREATE USER IF NOT EXISTS 'owner'@'localhost'
IDENTIFIED BY 'Owner123';

-- ADMIN: kelola barang, termasuk mengubah stok secara langsung,
-- dan melakukan pencatatan barang masuk.
GRANT SELECT, INSERT, UPDATE
ON AgriMart.BARANG TO 'admin'@'localhost';
GRANT SELECT, INSERT
ON AgriMart.BARANG_MASUK TO 'admin'@'localhost';
GRANT SELECT, INSERT
ON AgriMart.DETAIL_BARANG_MASUK TO 'admin'@'localhost';

-- KASIR: baca barang, catat penjualan, ubah kolom stok.
-- Pengurangan stok dilakukan otomatis oleh logika VB.NET.
-- KETERBATASAN: UPDATE(stok) juga bisa MENAMBAH stok melalui SQL langsung.
GRANT SELECT
ON AgriMart.BARANG TO 'kasir'@'localhost';
GRANT UPDATE (stok)
ON AgriMart.BARANG TO 'kasir'@'localhost';
GRANT SELECT, INSERT
ON AgriMart.TRANSAKSI TO 'kasir'@'localhost';
GRANT SELECT, INSERT
ON AgriMart.DETAIL_TRANSAKSI TO 'kasir'@'localhost';

-- OWNER: hanya membaca laporan dan informasi persediaan.
GRANT SELECT
ON AgriMart.v_laporan_penjualan TO 'owner'@'localhost';
GRANT SELECT
ON AgriMart.v_laporan_omzet TO 'owner'@'localhost';
GRANT SELECT (id_barang, kode_barang, nama_barang, kategori, satuan, stok, status_aktif)
ON AgriMart.BARANG TO 'owner'@'localhost';

-- Aplikasi hanya membaca identitas/peran/status dari PENGGUNA.
-- Kolom kata_sandi tidak diberi hak baca.
GRANT SELECT (id_pengguna, nama_pengguna, peran, status_aktif)
ON AgriMart.PENGGUNA
TO 'admin'@'localhost', 'kasir'@'localhost', 'owner'@'localhost';

-- Verifikasi hak akses akun.
SHOW GRANTS FOR 'admin'@'localhost';
SHOW GRANTS FOR 'kasir'@'localhost';
SHOW GRANTS FOR 'owner'@'localhost';

-- CATATAN IMPLEMENTASI:
-- 1. Koneksi VB.NET menggunakan username/password akun MySQL masing-masing.
-- 2. Periksa PENGGUNA.status_aktif dan peran setelah berhasil koneksi.
-- 3. Header, detail, dan perubahan stok dalam satu MySqlTransaction.
-- 4. Pengurangan stok VB.NET: UPDATE BARANG SET stok=stok-@jumlah
--    WHERE id_barang=@id_barang AND status_aktif=1 AND stok>=@jumlah;
--    pastikan @jumlah>0 dan affected rows=1.
-- 5. User MySQL yang sudah ada mungkin memiliki GRANT/ROLE lama.
--    Audit SHOW GRANTS dan cabut izin/role lama sebelum dipakai.
-- 6. Akun MySQL pada localhost perlu cocok dengan host koneksi aplikasi.
