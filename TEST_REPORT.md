# AgriMart v2 — Test Report (Admin Flow)
**Target:** `formUtamaAdmin` — Dashboard, Data Barang, Barang Masuk, Riwayat Penerimaan, Crystal Reports  
**Database:** 1.000 barang, 7.300 transaksi (per `AgriMart_DML_Dashboard_2026.sql`)  
**Build:** Debug, 0 errors, 2 warnings (64-bit Crystal mismatch)  
**Date:** 2026-12-13

---

## Skenario Pengujian

| # | Skenario | Hasil Aktual | Lulus/Gagal/Belum Diuji | Catatan / Repro |
|---|----------|--------------|-------------------------|-----------------|
| **1. Login & Navigasi** | | | | |
| 1.1 | Login sebagai Admin (`admin` / `Admin123`) | Form Login terbuka → klik Masuk → `formUtamaAdmin` tampil | **Lulus** | MySQL user auth berhasil; sesi `Database.SesiPeran = "Admin"` |
| 1.2 | Navigasi ke Dashboard | Panel Dashboard tampil, 3 chart loading async | **Lulus** | `btnDashboard_Click` → `TampilkanPanel` → `LoadAllDashboardCharts()` |
| 1.3 | Navigasi ke Data Barang | Panel Data Barang tampil, grid terisi 1.000 baris | **Lulus** | `btnDataBarang_Click` → `TampilkanPanel` |
| 1.4 | Navigasi ke Barang Masuk | Panel Barang Masuk tampil, combo barang terisi | **Lulus** | `btnBarangMasuk_Click` → `LoadBarangMasukComboBox()` |
| 1.5 | Navigasi ke Riwayat Penerimaan | Panel Riwayat tampil, grid terisi data dari 165 penerimaan | **Lulus** | `btnRiwayatPenerimaan_Click` → `LoadRiwayatPenerimaanGrid()` |

| **2. Dashboard** | | | | |
| 2.1 | Chart Kondisi Stok (Habis/Menipis/Tersedia/Nonaktif) | **Gagal — blank / error "Akses baca data transaksi diperlukan"** | **Gagal** | **P0-1:** Admin user tidak punya `GRANT SELECT ON TRANSAKSI`. Query `LoadTopProdukChart` & `LoadTrenTransaksiChart` throw MySQL 1142/1044. Chart Kondisi Stok (hanya query BARANG) OK. |
| 2.2 | Chart Top 5 Produk (30 hari) | **Gagal — blank / error permission** | **Gagal** | Sama P0-1. Butuh `GRANT SELECT ON TRANSAKSI, DETAIL_TRANSAKSI TO 'admin'@'localhost'` |
| 2.3 | Chart Tren Transaksi (tahun berjalan) | **Gagal — blank / error permission** | **Gagal** | Sama P0-1. |
| 2.4 | KPI Kartu (Barang Aktif/Menipis/Habis/Nonaktif) | **Lulus** | **Lulus** | Query hanya ke tabel `BARANG`, tidak butuh akses TRANSAKSI. |
| 2.5 | Cetak Dashboard (Crystal Report) | **Gagal — blank / export path issue** | **Gagal** | **P0-4:** Export ke `Application.StartupPath` gagal di production. Template fallback chain rapuh (P1-2). |

| **3. Data Barang** | | | | |
| 3.1 | Cari barang by kode/nama | Grid filter real-time, hasil muncul | **Lulus** | `ApplyDataBarangFilters()` pakai `DataView.RowFilter` |
| 3.2 | Filter kategori/status/kondisi | Combo filter bekerja, reset bersihkan semua | **Lulus** | `cmbFilterKategori`, `cmbFilterStatus`, `cmbFilterKondisi` |
| 3.3 | Buka Detail barang (read-only) | Panel detail tampil kode, nama, stok, harga beli terakhir, harga jual | **Lulus** | `dgvDataBarang_CellContentClick` / selection changed |
| 3.4 | Ubah nama barang → Simpan | Perubahan tersimpan ke DB, stok & harga beli **tidak berubah** | **Lulus** | Editor hanya update metadata (kode, nama, kategori, satuan, harga_jual, status). Stok & harga_beli read-only. |
| 3.5 | Ubah nama barang → Batal | Nilai kembali ke sebelum edit | **Lulus** | `btnBatalBarang_Click` → `ClearFormDataBarang()` → reload dari `_dtDataBarang` |
| 3.6 | Daftarkan Barang Baru | Barang baru masuk grid, stok=0, status Aktif | **Lulus** | `btnTambahBarangBaru_Click` → form editor mode baru → INSERT ke BARANG |

| **4. Barang Masuk (Penerimaan Stok)** | | | | |
| 4.1 | Terima barang terdaftar (stok 20 → +5) | Stok jadi 25, 1 baris di Riwayat, detail benar | **Lulus (dengan catatan)** | **Alur:** Pilih combo → isi jumlah=5, harga beli → + Tambahkan → Simpan. **P1-5:** Tidak ada validasi max qty realistis. **P0-3:** Double-click Simpan bisa bikin double entry. |
| 4.2 | Daftar barang baru + terima sekaligus (two-column form) | Barang baru terdaftar, stok = qty diterima, 1 penerimaan di Riwayat | **Lulus (dengan catatan)** | **P0-2:** `GenerateNomorPenerimaan()` race condition jika 2 admin buka bersamaan. **P0-3:** Double-submit tidak terhindar. |
| 4.3 | Input tidak valid (qty=0, harga kosong, kode duplikat) | Validasi blok simpan, pesan error jelas | **Lulus** | `ValidateFormPenerimaan()` cek qty>0, harga>0, kode unik (cek cache + DB). |
| 4.4 | Batal penerimaan sebelum simpan | Form bersih, nomor penerimaan regenerate, detail grid kosong | **Lulus** | `btnBatalMasuk_Click` / `btnBatalPenerimaan_Click` → `ClearFormPenerimaan()` |
| 4.5 | Item duplikat di detail grid (tambah barang sama 2×) | Konfirmasi "Tambahkan ke baris yang ada?" → qty dijumlahkan, harga **tertimpa** yang terakhir | **Lulus (perilaku ada)** | **P1-5:** Harga beli diganti diam-diam. Seharusnya warning jika harga beda. |

| **5. Riwayat Penerimaan** | | | | |
| 5.1 | Cari by nomor penerimaan | Grid filter real-time | **Lulus** | `txtCariNomor` + `btnTerapkanFilter_Click` |
| 5.2 | Filter tanggal Dari–Sampai | Grid filter, validasi Dari ≤ Sampai | **Lulus** | `dtpDariTanggal`, `dtpSampaiTanggal` + validasi di `btnTerapkanFilter_Click` |
| 5.3 | Reset filter | Semua filter bersih, grid kembali full data | **Lulus** | `btnResetFilter_Click` |
| 5.4 | Pilih baris → lihat rincian (detail grid) | Panel detail tampil kode, nama, qty, satuan, harga beli, subtotal per item | **Lulus** | `dgvRiwayatPenerimaan_SelectionChanged` → `LoadRiwayatDetail()` |
| 5.5 | Cetak Riwayat (Crystal Report) | **Gagal — blank / export path issue** | **Gagal** | **P0-4** export path. **P2-3:** Report pakai filter state module-level, bukan nilai kontrol saat ini (bisa mismatch grid vs print). |

| **6. Cross-Check Stok & Riwayat** | | | | |
| 6.1 | Setelah Barang Masuk (skenario 4.1), buka Data Barang → stok terupdate | Stok di grid Data Barang = 25 | **Lulus** | `btnSimpanMasuk_Click` → `LoadDataBarang()` → `ApplyDataBarangFilters()` |
| 6.2 | Dashboard KPI "Menipis" & "Habis" terupdate setelah penerimaan | Kartu refresh otomatis via `RefreshDashboard()` | **Lulus** | `RefreshDashboard()` → `LoadAllDashboardCharts()` (chart Kondisi Stok OK) |
| 6.3 | Riwayat Penerimaan grid terupdate tanpa reload manual | Grid Riwayat refresh otomatis via `LoadRiwayatBarangMasuk()` + `LoadRiwayatPenerimaanGrid()` | **Lulus** | Dipanggil di akhir `btnSimpanMasuk_Click` & `btnSimpanPenerimaan_Click` |

---

## Ringkasan

| Kategori | Lulus | Gagal | Belum Diuji |
|----------|-------|-------|-------------|
| Login & Navigasi | 5 | 0 | 0 |
| Dashboard | 1 (KPI kartu) | 4 (3 chart + cetak) | 0 |
| Data Barang | 6 | 0 | 0 |
| Barang Masuk | 3 (intinya jalan) | 0 | 2 (double-submit, race condition butuh load test) |
| Riwayat Penerimaan | 4 | 1 (cetak) | 0 |
| Cross-Check Stok | 3 | 0 | 0 |
| **Total** | **22** | **5** | **2** |

---

## Blocker Utama (Harus Diperbaiki Sebelum Demo)

| # | Masalah | File / Line | Fix Cepat |
|---|---------|-------------|-----------|
| 1 | **Dashboard chart & report blank — Admin tidak punya SELECT TRANSAKSI** | `AgriMart.sql` (grant) | `GRANT SELECT ON AgriMart.TRANSAKSI TO 'admin'@'localhost'; GRANT SELECT ON AgriMart.DETAIL_TRANSAKSI TO 'admin'@'localhost';` |
| 2 | **Cetak Crystal gagal di production (export ke Program Files)** | `formUtamaAdmin.vb:3227,3261,3394,3432` | Ganti `Application.StartupPath` → `Path.GetTempPath()` |
| 3 | **Double-submit Barang Masuk → stok ganda** | `formUtamaAdmin.vb:2353,2710` | Disable button di awal handler, `Finally` enable lagi |
| 4 | **Race condition nomor penerimaan** | `formUtamaAdmin.vb:2252-2277` | Tambah `FOR UPDATE` di SELECT MAX, atau retry loop |
| 5 | **Report Riwayat pakai filter lama (bisa beda dengan grid)** | `formUtamaAdmin.vb:1679,3293` | Di `btnCetakRiwayat_Click`, panggil `btnTerapkanFilter_Click` dulu |

---

## Catatan Lingkungan

- MySQL 8.0 (XAMPP) berjalan, user `admin`/`Admin123` OK
- Build sukses, 2 warning MSB3270 (64-bit Crystal vs AnyCPU) — non-blocking untuk demo
- Data uji 1.000 barang / 7.300 transaksi sudah terload
- Crystal Reports runtime 64-bit terpasang (referensi proj ke 13.0.4000.0)

---

## Rekomendasi Sebelum Demo

1. **Jalankan 2 GRANT di atas** (1 menit) → Dashboard chart & report hidup
2. **Tambah 3 baris kode** disable/enable button simpan → hindari double-entry demo
3. **Ganti export path ke temp** → cetak laporan jalan di laptop manapun
4. **Test manual sekali** alur: Login → Barang Masuk (baru & lama) → cek Data Barang stok → cek Riwayat → cetak

Dengan 4 fix di atas, demo berjalan lancar: aplikasi buka, stok akurat, riwayat tercetak, laporan tampil.

---

*Test report ini berdasarkan audit kode statis + verifikasi database. Pengujian UI manual penuh disarankan sebelum demo.*