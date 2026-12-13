# AgriMart v2 — Aplikasi Desktop Toko Pertanian

Aplikasi Windows Forms (VB.NET, .NET Framework 4.8) untuk manajemen toko pertanian dengan tiga peran: **Admin**, **Kasir**, dan **Owner**. Menggunakan MySQL sebagai database dan SAP Crystal Reports untuk cetak laporan.

---

## 📋 Daftar Isi

1. [Persyaratan Sistem](#1-persyaratan-sistem)
2. [Instalasi Prasyarat](#2-instalasi-prasyarat)
3. [Persiapan Database MySQL](#3-persiapan-database-mysql)
4. [Konfigurasi Proyek Visual Studio](#4-konfigurasi-proyek-visual-studio)
5. [Build & Jalankan](#5-build--jalankan)
6. [Akun Default & Login](#6-akun-default--login)
7. [Panduan Penggunaan per Peran](#7-panduan-penggunaan-per-peran)
8. [Struktur Database](#8-struktur-database)
9. [Troubleshooting](#9-troubleshooting)

---

## 1. Persyaratan Sistem

| Komponen | Versi Minimum | Catatan |
|----------|---------------|---------|
| **OS** | Windows 10/11 (64-bit) | Direkomendasikan Windows 11 |
| **.NET Framework** | 4.8 | Sudah terpasang di Windows 10/11 |
| **Visual Studio** | 2022 Community/Professional/Enterprise | Workload: **.NET desktop development** |
| **MySQL Server** | 8.0.16+ | Port default 3306 |
| **MySQL Connector/NET** | 8.0+ | Terkelola via NuGet (`MySql.Data`) |
| **SAP Crystal Reports** | SP33 (13.0.4000) for VS2022 | Untuk cetak laporan Owner |
| **RAM** | 4 GB | 8 GB disarankan |
| **Disk** | 2 GB bebas | Termasuk MySQL data & Crystal Reports runtime |

> ⚠️ **Catatan Crystal Reports**: Installer terpisah dari Visual Studio. Unduh dari [SAP Crystal Reports for Visual Studio](https://www.sap.com/cmp/td/sap-crystal-reports-visual-studio-trial.html) (gratis untuk development).

---

## 2. Instalasi Prasyarat

### 2.1 Visual Studio 2022
1. Unduh [Visual Studio 2022 Community](https://visualstudio.microsoft.com/vs/community/)
2. Saat instalasi, pilih workload: **`.NET desktop development`**
3. Pastikan komponen `.NET Framework 4.8 targeting pack` tercentang (biasanya otomatis)

### 2.2 MySQL Server 8.0+
**Opsi A: MySQL Installer (Windows)**
1. Unduh [MySQL Installer for Windows](https://dev.mysql.com/downloads/installer/)
2. Pilih **Full** atau **Custom** → pilih **MySQL Server 8.0.x** + **MySQL Workbench**
3. Konfigurasi:
   - Type: **Standalone MySQL Server / Classic MySQL Replication**
   - Authentication: **Use Strong Password Encryption** (caching_sha2_password)
   - Root password: catat dengan baik
   - Windows Service: **Start MySQL at System Startup**
   - Port: **3306** (default)
   - Firewall: **Open Windows Firewall port for network access**

**Opsi B: Docker (untuk development cepat)**
```bash
docker run -d --name agrimart-mysql \
  -e MYSQL_ROOT_PASSWORD=RootPass123 \
  -e MYSQL_DATABASE=AgriMart \
  -p 3306:3306 \
  mysql:8.0 --character-set-server=utf8mb4 --collation-server=utf8mb4_unicode_ci
```

### 2.3 SAP Crystal Reports for Visual Studio 2022
1. Unduh installer SP33 (13.0.4000) dari situs SAP
2. Jalankan `CRforVS_13_0_40.exe` → **Install**
3. Restart Visual Studio setelah instalasi selesai
4. Verifikasi: buka project → **Add New Item** → cari "Crystal Report" harus muncul

### 2.4 Git (opsional)
```bash
winget install Git.Git
# atau unduh dari https://git-scm.com/
```

---

## 3. Persiapan Database MySQL

### 3.1 Jalankan Script Schema Utama
Buka **MySQL Workbench** atau command line, koneksi sebagai `root`:

```bash
mysql -u root -p < AgriMart.sql
```

Atau di Workbench:
1. File → **Open SQL Script** → pilih `AgriMart.sql`
2. Klik ⚡ **Execute (All or Selection)**

Script ini akan:
- Membuat database `AgriMart` (utf8mb4)
- Membuat 6 tabel + 2 view laporan
- Menyisipkan 3 akun default (admin/kasir/owner)
- Menyisipkan 6 barang contoh
- **Membuat 3 user MySQL** (`admin`, `kasir`, `owner`) dengan password default
- Memberikan **GRANT** sesuai hak akses per peran

### 3.2 (Opsional) Data Tambahan untuk Testing
```bash
# 1000 barang dummy
mysql -u root -p AgriMart < AgriMart_DML_1000_Barang.sql

# Data dashboard simulasi
mysql -u root -p AgriMart < AgriMart_DML_Dashboard_2026.sql
```

### 3.3 Ganti Password Default (WAJIB untuk Production)
```sql
-- Jalankan sebagai root di MySQL Workbench
ALTER USER 'admin'@'localhost' IDENTIFIED BY 'PasswordBaruAdmin123!';
ALTER USER 'kasir'@'localhost' IDENTIFIED BY 'PasswordBaruKasir123!';
ALTER USER 'owner'@'localhost' IDENTIFIED BY 'PasswordBaruOwner123!';
FLUSH PRIVILEGES;
```
> Catat password baru ini — diperlukan saat login aplikasi.

### 3.4 Verifikasi Hak Akses
```sql
SHOW GRANTS FOR 'admin'@'localhost';
SHOW GRANTS FOR 'kasir'@'localhost';
SHOW GRANTS FOR 'owner'@'localhost';
```
Pastikan output sesuai bagian **GRANT** di `AgriMart.sql` (baris 212–243).

---

## 4. Konfigurasi Proyek Visual Studio

### 4.1 Clone / Buka Solution
```bash
cd C:\Code\Visual Studio
git clone <repo-url> AgriMartv2
# atau copy folder project langsung
```
Buka `AgriMartv2.slnx` dengan Visual Studio 2022.

### 4.2 Restore NuGet Packages
1. Klik kanan Solution → **Restore NuGet Packages**
2. Atau: Tools → NuGet Package Manager → **Package Manager Console**
   ```powershell
   Update-Package -reinstall
   ```

Paket kunci yang dipakai:
| Paket | Versi | Fungsi |
|-------|-------|--------|
| `MySql.Data` | 26.10.0 | Driver MySQL ADO.NET |
| `CrystalDecisions.*` | 13.0.4000 | Runtime Crystal Reports (referensi manual via GAC) |
| `BouncyCastle.Cryptography` | 2.6.2 | Kriptografi (dependency MySQL SSL) |
| `System.*` packages | various | .NET Standard compat untuk .NET 4.8 |

### 4.3 Verifikasi Referensi Crystal Reports
Jika build error `CrystalDecisions.* not found`:
1. Klik kanan **References** → **Add Reference** → **Assemblies** → **Extensions**
2. Cari dan centang semua `CrystalDecisions.*` (versi 13.0.4000.0)
3. Atau: pastikan `C:\Program Files (x86)\SAP BusinessObjects\Crystal Reports for .NET Framework 4.0\Common\SAP BusinessObjects Enterprise XI 4.0\win64_x64\dotnet\` ada di PATH/MSBuild

### 4.4 Target Framework
Project sudah diset ke **.NET Framework 4.8** (lihat `AgriMartv2.vbproj` → `<TargetFrameworkVersion>v4.8</TargetFrameworkVersion>`). Jika perlu ubah:
- Project Properties → **Application** → **Target framework** → `.NET Framework 4.8`

### 4.5 Platform Target
- **Any CPU** (default) — Crystal Reports 13.0 butuh referensi `AMD64` untuk runtime 64-bit
- Warning `MSB3270` (processor architecture mismatch) **normal** dan tidak mempengaruhi runtime

---

## 5. Build & Jalankan

### 5.1 Build Solution
```text
Build → Build Solution (Ctrl+Shift+B)
```
Harus berhasil dengan **0 Error** (2 warning Crystal Reports architecture normal).

### 5.2 Jalankan (Debug)
```text
Debug → Start Debugging (F5)
```
Atau langsung jalankan `.exe` hasil build:
```text
C:\Code\Visual Studio\AgriMartv2\AgriMartv2\bin\Debug\AgriMartv2.exe
```

### 5.3 Mode Release (untuk distribusi)
```text
Build → Configuration Manager → Active solution configuration: Release
Build → Build Solution
```
Output: `bin\Release\AgriMartv2.exe` + dependencies (DLL Crystal, MySql.Data, dll).

---

## 6. Akun Default & Login

Aplikasi menggunakan **autentikasi MySQL native** (bukan password di tabel `PENGGUNA`). Kolom `kata_sandi` di tabel hanya untuk referensi/dokumentasi.

| Peran | Username MySQL | Password Default | Catatan |
|-------|----------------|------------------|---------|
| **Admin** | `admin` | `Admin123` | Kelola barang, barang masuk, riwayat penerimaan |
| **Kasir** | `kasir` | `Kasir123` | Penjualan, riwayat penjualan sendiri |
| **Owner** | `owner` | `Owner123` | Dashboard, laporan penjualan & persediaan |

> ⚠️ **Ganti password sebelum production** (lihat [3.3](#33-ganti-password-default-wajib-untuk-production)).

### Alur Login
1. Buka aplikasi → form **Login**
2. Isi **Username** & **Password** (akun MySQL)
3. Klik **Masuk**
4. Sistem:
   - Validasi koneksi MySQL
   - Cek tabel `PENGGUNA` (status_aktif + peran)
   - Set session → buka form sesuai peran

---

## 7. Panduan Penggunaan per Peran

### 7.1 Admin (`formUtamaAdmin`)
| Menu | Fungsi |
|------|--------|
| **Dashboard** | 4 kartu: Barang Aktif, Menipis (stok 1–10), Habis (stok 0), Nonaktif. Tab *Perlu Restok* & *Riwayat Penerimaan Terbaru* |
| **Data Barang** | CRUD barang (kode, nama, kategori, satuan, harga jual, status). Stok & harga beli **read-only** (terupdate via Barang Masuk). Filter pencarian, kategori, status, kondisi |
| **Barang Masuk** | Penerimaan stok: pilih barang → isi jumlah & harga beli → simpan → stok otomatis bertambah. Riwayat penerimaan terpisah (tab) |
| **Riwayat Penerimaan** | Daftar dokumen penerimaan (filter nomor/tanggal). Detail: barang, jumlah, harga beli, subtotal. Tombol **Cetak** (Crystal Reports) |

**Shortcut keyboard:**
- `Ctrl+D` → Data Barang
- `Ctrl+M` → Barang Masuk
- `Ctrl+R` → Riwayat Penerimaan

### 7.2 Kasir (`FrmUtamaKasir`)
| Menu | Fungsi |
|------|--------|
| **Penjualan** | Pencarian barang (kode/nama), keranjang, qty, harga jual, subtotal, total. Validasi stok real-time. Pembayaran: **Tunai** / **QRIS**. Simpan → stok otomatis berkurang dalam transaksi |
| **Riwayat Penjualan** | Hanya transaksi **kasir yang login**. Detail pakai harga historis saat transaksi. Filter tanggal |

### 7.3 Owner (`FrmUtamaOwner`)
| Menu | Fungsi |
|------|--------|
| **Dashboard** | Ringkasan: Total Penjualan, Jumlah Transaksi, Omzet, Laba Kotor, Stok Menipis, Stok Habis — dengan periode terlihat |
| **Laporan Penjualan** | Filter: dari/sampai tanggal, kasir, status. Tabel detail + rekap (omzet, modal, laba kotor). Data dari `v_laporan_penjualan` & `v_laporan_omzet` |
| **Laporan Persediaan** | Daftar barang + stok terkini, kondisi, status. **Read-only** (tidak bisa edit) |

---

## 8. Struktur Database

### 8.1 Tabel Utama
| Tabel | Kunci | Deskripsi |
|-------|-------|-----------|
| `PENGGUNA` | `id_pengguna` | Akun login (Admin/Kasir/Owner) + status aktif |
| `BARANG` | `id_barang` | Master barang: kode, nama, kategori, satuan, harga beli/jual, stok, status |
| `BARANG_MASUK` | `id_barang_masuk` | Header penerimaan: no_penerimaan, tanggal, petugas |
| `DETAIL_BARANG_MASUK` | `id_detail_masuk` | Rincian penerimaan: barang, jumlah, harga beli saat terima |
| `TRANSAKSI` | `id_transaksi` | Header penjualan: no_nota, tanggal, kasir, metode, total, bayar |
| `DETAIL_TRANSAKSI` | `id_detail` | Rincian penjualan: barang, jumlah, harga beli & jual **saat transaksi** |

### 8.2 View Laporan (Owner)
| View | Deskripsi |
|------|-----------|
| `v_laporan_penjualan` | Per nota: no_nota, tanggal, kasir, metode, total, bayar, kembalian |
| `v_laporan_omzet` | Per nota: omzet, total_modal (harga_beli × qty), laba_kotor |

### 8.3 Relasi & Integritas
- `BARANG_MASUK.id_pengguna` → `PENGGUNA.id_pengguna` (FK)
- `DETAIL_BARANG_MASUK.id_barang_masuk` → `BARANG_MASUK.id_barang_masuk` (FK)
- `DETAIL_BARANG_MASUK.id_barang` → `BARANG.id_barang` (FK)
- `TRANSAKSI.id_pengguna` → `PENGGUNA.id_pengguna` (FK)
- `DETAIL_TRANSAKSI.id_transaksi` → `TRANSAKSI.id_transaksi` (FK)
- `DETAIL_TRANSAKSI.id_barang` → `BARANG.id_barang` (FK)
- **Unique**: `PENGGUNA.nama_pengguna`, `BARANG.kode_barang`, `BARANG_MASUK.no_penerimaan`, `TRANSAKSI.no_nota`, `DETAIL_TRANSAKSI(id_transaksi, id_barang)`

### 8.4 Logika Stok (VB.NET, dalam `MySqlTransaction`)
```vb
' Barang Masuk (tambah stok)
UPDATE BARANG SET stok = stok + @jumlah WHERE id_barang = @id_barang;

' Penjualan (kurangi stok - atomic)
UPDATE BARANG SET stok = stok - @jumlah 
WHERE id_barang = @id_barang AND status_aktif = 1 AND stok >= @jumlah;
-- Cek AffectedRows = 1, gagal jika stok tidak cukup
```

---

## 9. Troubleshooting

### 9.1 Build Errors

| Error | Penyebab | Solusi |
|-------|----------|--------|
| `CrystalDecisions.* not found` | Crystal Reports tidak terinstall / referensi hilang | Install SP33 → Add Reference → Extensions → centang semua CrystalDecisions |
| `MSB3270: processor architecture mismatch` | Crystal Reports referensi AMD64, project Any CPU | **Normal, abaikan** — runtime 64-bit bekerja dengan benar |
| `System.Resources.Extensions` missing | NuGet restore gagal | `Update-Package -reinstall` di Package Manager Console |
| `DataGridViewCellStyleXX not declared` | Designer code hilang (biasanya setelah merge) | Tambah `Dim DataGridViewCellStyleXX As New DataGridViewCellStyle()` di `InitializeComponent()` |

### 9.2 Runtime Errors

| Error | Penyebab | Solusi |
|-------|----------|--------|
| `Unable to connect to any of the specified MySQL hosts` | MySQL service berhenti / port salah / firewall | `net start mysql80` (nama service bisa `MySQL80` atau `MySQL`), cek port 3306, firewall allow |
| `Authentication failed` / `Access denied` | Password salah / user tidak ada / host mismatch | Cek username/password di login, pastikan user `@'localhost'` ada, atau ganti ke `@'%'` |
| `User mysql valid, tapi tidak terdaftar di tabel PENGGUNA` | User MySQL ada tapi tidak di `INSERT` ke tabel `PENGGUNA` | Jalankan `INSERT INTO PENGGUNA ...` sesuai `AgriMart.sql` baris 170-173 |
| `Akun pengguna ini sedang dinonaktifkan!` | `status_aktif = 0` di tabel `PENGGUNA` | `UPDATE PENGGUNA SET status_aktif=1 WHERE nama_pengguna='...';` |
| Crystal Report: `Load report failed` | File `.rpt` tidak copy ke output / path salah | Pastikan `.rpt` di project → **Copy to Output Directory: Copy if newer** |
| `NullReferenceException` pada kontrol Designer | Kontrol `Friend WithEvents` tapi belum `New` di `InitializeComponent()` | Tambah `Me.NamaKontrol = New TipeKontrol()` sebelum `Controls.Add` |

### 9.3 Database Issues

| Masalah | Solusi |
|---------|--------|
| Stok minus / tidak sinkron | Cek logika transaksi: pastikan `UPDATE stok` dalam `MySqlTransaction` yang sama dengan `INSERT DETAIL_TRANSAKSI`. Jika error di tengah, `ROLLBACK` |
| Laporan Owner kosong | Pastikan user `owner` punya `GRANT SELECT` pada `v_laporan_penjualan` & `v_laporan_omzet` |
| Encoding karakter aneh (???) | Database & koneksi harus `utf8mb4` — sudah di `AgriMart.sql` baris 11-12 |

### 9.4 Debug Tips
1. **Log MySQL**: `general_log=ON` di `my.ini` → lihat query yang dikirim VB.NET
2. **Breakpoint** di `Database.LoginDatabase` → cek `ConnString` terbentuk benar
3. **Output Window** (Debug → Windows → Output) → filter "Database" untuk trace koneksi
4. **Immediate Window** saat debug: `? Database.ConnString` lihat connection string aktif

---

## 📁 Struktur Folder Project

```text
AgriMartv2/
├── AgriMartv2.slnx                 # Solution file
├── AgriMartv2/
│   ├── AgriMartv2.vbproj           # Project file
│   ├── App.config                  # .NET 4.8 config + bindingRedirect
│   ├── packages.config             # NuGet packages
│   ├── Database.vb                 # Modul koneksi & session
│   ├── FormLogin.vb / .Designer.vb # Form login
│   ├── formUtamaAdmin.vb / .Designer.vb   # Form Admin (utama)
│   ├── FrmUtamaKasir.vb / .Designer.vb    # Form Kasir
│   ├── FrmUtamaOwner.vb / .Designer.vb    # Form Owner
│   ├── FrmLaporanOwner.vb / .Designer.vb  # Laporan Owner
│   ├── FrmPembayaran.vb / .Designer.vb    # Dialog pembayaran
│   ├── FrmRiwayatPenjualan.vb / .Designer.vb
│   ├── FrmPratinjauLaporan.vb / .Designer.vb
│   ├── DashboardDataSet.xsd / .vb # Typed DataSet untuk Crystal Reports
│   ├── CrystalReport1.rpt         # Laporan Penerimaan (Admin)
│   ├── CrystalReport2.rpt         # Laporan Penjualan (Owner)
│   ├── Resources/                 # Ikon 24x24 (ic_dashboard, ic_data_barang, ic_barang_masuk, ic_panduan, ic_keluar, ic_edit_barang, ic_search, ic_logo, ic_total_stok, ic_stok_menipis, ic_perhatian_stok, ic_barang_aktif)
│   └── My Project/                # Resources.resx, Settings, AssemblyInfo
├── AgriMart.sql                   # Schema utama (WAJIB dijalankan pertama)
├── AgriMart_DML_1000_Barang.sql   # Data dummy 1000 barang
├── AgriMart_DML_Dashboard_2026.sql # Data simulasi dashboard
└── README.md                      # File ini
```

---

## 🔐 Keamanan & Best Practices

1. **Jangan gunakan password default** di production — ganti via `ALTER USER` (lihat [3.3](#33-ganti-password-default-wajib-untuk-production))
2. **Batasi host MySQL**: gunakan `'user'@'192.168.x.%'` atau IP spesifik, bukan `'%'`
3. **Enable SSL MySQL** untuk koneksi jaringan: `SslMode=Required` di connection string
4. **Backup rutin**: `mysqldump -u root -p AgriMart > backup_$(date +%F).sql`
5. **Audit GRANT berkala**: `SHOW GRANTS FOR 'admin'@'localhost';` — cabut izin tidak perlu
6. **Jangan simpan password di kode** — sudah pakai MySQL native auth, tapi `ConnString` ada di memori proses

---

## 📝 Lisensi & Kontribusi

Internal project — AgriMart v2. Untuk pertanyaan teknis, hubungi tim development.

---

## 📌 Checklist Deploy Cepat

- [ ] MySQL 8.0+ running di port 3306
- [ ] `AgriMart.sql` dijalankan (schema + user + grants)
- [ ] Password default diganti (`admin`/`kasir`/`owner`)
- [ ] Visual Studio 2022 + `.NET desktop development` workload
- [ ] SAP Crystal Reports SP33 terinstall
- [ ] NuGet packages restored (`MySql.Data`, dll)
- [ ] Build **Release** berhasil (0 error)
- [ ] `bin\Release\AgriMartv2.exe` + folder dependencies diuji di PC target
- [ ] Koneksi MySQL dari PC target ke server DB OK (ping, telnet 3306, firewall)
- [ ] Login test: admin / kasir / owner berhasil masuk ke form masing-masing
