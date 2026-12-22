DROP DATABASE IF EXISTS agrimart;

CREATE DATABASE agrimart;

use agrimart;

CREATE TABLE PENGGUNA (
    id_pengguna INT AUTO_INCREMENT PRIMARY KEY,
    nama_pengguna VARCHAR(50) NOT NULL UNIQUE,
    kata_sandi VARCHAR(25) NOT NULL,
    peran ENUM('Admin', 'Kasir', 'Owner') NOT NULL,
    status_aktif BOOLEAN NOT NULL DEFAULT TRUE
) ENGINE=InnoDB;

CREATE TABLE BARANG (
    id_barang INT AUTO_INCREMENT PRIMARY KEY,
    kode_barang VARCHAR(20) NOT NULL UNIQUE,
    nama_barang VARCHAR(100) NOT NULL,
    kategori VARCHAR(50) NOT NULL,
    satuan VARCHAR(20) NOT NULL,
    harga_beli DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    harga_jual DECIMAL(12,2) NOT NULL DEFAULT 0.00,
    stok INT NOT NULL DEFAULT 0,
    status_aktif BOOLEAN NOT NULL DEFAULT TRUE,

    CHECK (harga_beli >= 0),
    CHECK (harga_jual >= 0),
    CHECK (stok >= 0)
) ENGINE=InnoDB;

CREATE TABLE BARANG_MASUK (
    id_barang_masuk INT AUTO_INCREMENT PRIMARY KEY,
    no_penerimaan VARCHAR(30) NOT NULL UNIQUE,
    tanggal_masuk DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    id_pengguna INT NOT NULL,

    FOREIGN KEY (id_pengguna) REFERENCES PENGGUNA(id_pengguna)
) ENGINE=InnoDB;

CREATE TABLE DETAIL_BARANG_MASUK (
    id_detail_masuk INT AUTO_INCREMENT PRIMARY KEY,
    id_barang_masuk INT NOT NULL,
    id_barang INT NOT NULL,
    jumlah INT NOT NULL,
    harga_beli DECIMAL(12,2) NOT NULL,

    FOREIGN KEY (id_barang_masuk) REFERENCES BARANG_MASUK(id_barang_masuk),
    FOREIGN KEY (id_barang) REFERENCES BARANG(id_barang),
    CHECK (jumlah > 0),
    CHECK (harga_beli >= 0)
) ENGINE=InnoDB;

CREATE TABLE TRANSAKSI (
    id_transaksi INT AUTO_INCREMENT PRIMARY KEY,
    no_nota VARCHAR(30) NOT NULL UNIQUE,
    tanggal_transaksi DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    id_pengguna INT NOT NULL,
    metode_pembayaran ENUM('Tunai', 'QRIS') NOT NULL,
    total_transaksi DECIMAL(14,2) NOT NULL DEFAULT 0.00,
    jumlah_bayar DECIMAL(14,2) NOT NULL,

    FOREIGN KEY (id_pengguna) REFERENCES PENGGUNA(id_pengguna),
    CHECK (total_transaksi >= 0),
    CHECK (jumlah_bayar >= total_transaksi)
) ENGINE=InnoDB;

CREATE TABLE DETAIL_TRANSAKSI (
    id_detail INT AUTO_INCREMENT PRIMARY KEY,
    id_transaksi INT NOT NULL,
    id_barang INT NOT NULL,
    jumlah INT NOT NULL,
    harga_beli DECIMAL(12,2) NOT NULL,
    harga_jual DECIMAL(12,2) NOT NULL,

    FOREIGN KEY (id_transaksi) REFERENCES TRANSAKSI(id_transaksi),
    FOREIGN KEY (id_barang) REFERENCES BARANG(id_barang),
    UNIQUE (id_transaksi, id_barang),
    CHECK (jumlah > 0),
    CHECK (harga_beli >= 0),
    CHECK (harga_jual >= 0)
) ENGINE=InnoDB;

-- Setiap baris laporan mewakili satu nota.
CREATE VIEW v_laporan_penjualan AS
SELECT t.id_transaksi, t.no_nota, t.tanggal_transaksi,
       p.nama_pengguna AS kasir, t.metode_pembayaran,
       t.total_transaksi, t.jumlah_bayar,
       t.jumlah_bayar - t.total_transaksi AS kembalian
FROM TRANSAKSI t
JOIN PENGGUNA p ON t.id_pengguna = p.id_pengguna;

-- Laba memakai harga yang tercatat saat penjualan.
CREATE VIEW v_laporan_omzet AS
SELECT t.id_transaksi, t.no_nota, t.tanggal_transaksi,
       p.nama_pengguna AS kasir,
       SUM(d.jumlah * d.harga_jual) AS omzet,
       SUM(d.jumlah * d.harga_beli) AS total_modal,
       SUM(d.jumlah * (d.harga_jual - d.harga_beli)) AS laba_kotor
FROM TRANSAKSI t
JOIN PENGGUNA p ON t.id_pengguna = p.id_pengguna
JOIN DETAIL_TRANSAKSI d ON t.id_transaksi = d.id_transaksi
GROUP BY t.id_transaksi, t.no_nota, t.tanggal_transaksi, p.nama_pengguna;

-- Omzet dan jumlah transaksi per hari
CREATE OR REPLACE VIEW v_omzet_harian AS
SELECT DATE(tanggal_transaksi) AS tanggal,
       COUNT(*)               AS jumlah_transaksi,
       SUM(total_transaksi)   AS omzet
FROM v_laporan_penjualan
GROUP BY DATE(tanggal_transaksi);

-- Penjualan per barang (dipakai report Barang Terlaris)
CREATE OR REPLACE VIEW v_penjualan_barang AS
SELECT t.tanggal_transaksi,
       b.kode_barang,
       b.nama_barang,
       d.jumlah,
       d.harga_jual,
       (d.jumlah * d.harga_jual) AS subtotal
FROM DETAIL_TRANSAKSI d
JOIN TRANSAKSI t ON t.id_transaksi = d.id_transaksi
JOIN BARANG    b ON b.id_barang    = d.id_barang;


CREATE USER IF NOT EXISTS 'admin'@'localhost' IDENTIFIED BY 'Admin123';
CREATE USER IF NOT EXISTS 'kasir'@'localhost' IDENTIFIED BY 'Kasir123';
CREATE USER IF NOT EXISTS 'owner'@'localhost' IDENTIFIED BY 'Owner123';

-- Kelola barang (CRUD penuh)
GRANT SELECT, INSERT, UPDATE, DELETE
ON AgriMart.BARANG TO 'admin'@'localhost';

-- Penerimaan barang (header + detail)
GRANT SELECT, INSERT
ON AgriMart.BARANG_MASUK TO 'admin'@'localhost';
GRANT SELECT, INSERT
ON AgriMart.DETAIL_BARANG_MASUK TO 'admin'@'localhost';

-- Akses transaksi untuk Crystal Report Dashboard (Top 5 Produk, Tren Transaksi)
GRANT SELECT
ON AgriMart.TRANSAKSI TO 'admin'@'localhost';
GRANT SELECT
ON AgriMart.DETAIL_TRANSAKSI TO 'admin'@'localhost';

-- Identitas pengguna (login & sesi)
GRANT SELECT (id_pengguna, nama_pengguna, peran, status_aktif)
ON AgriMart.PENGGUNA
TO 'admin'@'localhost';

-- Baca barang aktif + ubah stok saat penjualan
GRANT SELECT
ON AgriMart.BARANG TO 'kasir'@'localhost';
GRANT UPDATE (stok)
ON AgriMart.BARANG TO 'kasir'@'localhost';

-- Catat penjualan (header + detail)
GRANT SELECT, INSERT
ON AgriMart.TRANSAKSI TO 'kasir'@'localhost';
GRANT SELECT, INSERT
ON AgriMart.DETAIL_TRANSAKSI TO 'kasir'@'localhost';

-- Identitas pengguna (login & sesi)
GRANT SELECT (id_pengguna, nama_pengguna, peran, status_aktif)
ON AgriMart.PENGGUNA
TO 'kasir'@'localhost';

GRANT SELECT
ON AgriMart.v_laporan_penjualan TO 'owner'@'localhost';

-- Laporan omzet/laba per nota
GRANT SELECT
ON AgriMart.v_laporan_omzet TO 'owner'@'localhost';

-- Persediaan (read-only kolom terbatas)
GRANT SELECT (id_barang, kode_barang, nama_barang, kategori, satuan, stok, status_aktif)
ON AgriMart.BARANG TO 'owner'@'localhost';

-- Identitas pengguna (login & sesi)
GRANT SELECT (id_pengguna, nama_pengguna, peran, status_aktif)
ON AgriMart.PENGGUNA
TO 'owner'@'localhost';

FLUSH PRIVILEGES;

-- Verifikasi hak akses
SHOW GRANTS FOR 'admin'@'localhost';
SHOW GRANTS FOR 'kasir'@'localhost';
SHOW GRANTS FOR 'owner'@'localhost';
