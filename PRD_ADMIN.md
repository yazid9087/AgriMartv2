# PRD — Modul Admin (formUtamaAdmin)
**Versi:** 1.0  
**Tanggal:** 13 Desember 2026  
**Aplikasi:** AgriMart v2 — Desktop VB.NET Windows Forms + MySQL (XAMPP)  
**Form Utama:** `formUtamaAdmin.vb` (3.486 baris)

---

## 1. Ringkasan Produk
Modul Admin adalah antarmuka pengelolaan toko pertanian untuk peran **Admin**. Mencakup 4 area utama:
1. **Dashboard** — KPI stok, grafik kondisi, top produk, tren transaksi
2. **Data Barang** — CRUD master barang (kode, nama, kategori, satuan, harga jual, status)
3. **Barang Masuk** — Penerimaan stok (header + detail, transaksional, update stok & harga beli)
4. **Riwayat Penerimaan** — Filter, detail, cetak laporan Crystal Reports

Hak akses: **Admin only** (login sebagai `admin`/`Admin123`). Navigasi via sidebar kiri.

---

## 2. Arsitektur & Teknologi
| Komponen | Detail |
|----------|--------|
| **Framework** | .NET Framework 4.8 (VB.NET) |
| **UI** | Windows Forms, `TableLayoutPanel`, `FlowLayoutPanel`, custom painting |
| **Database** | MySQL 8.0 (XAMPP), connection via `Database.vb` module |
| **Reporting** | SAP Crystal Reports for VS (`.rpt` templates + `CrystalReportViewer`) |
| **Data Access** | `MySql.Data` (ADO.NET), `MySqlTransaction` untuk atomicity |
| **State** | Module `Database` — `SesiIdPengguna`, `SesiNamaPengguna`, `SesiPeran`, `ConnString` |

**File utama:**
- `formUtamaAdmin.vb` / `.Designer.vb` / `.resx` — logika & layout
- `Database.vb` — koneksi & sesi
- `DashboardDataSet.xsd` — 4 DataTables untuk Crystal subreports
- `CrystalReportDashboard.rpt`, `CrystalReportRiwayat.rpt` — template laporan

---

## 3. Navigasi & Layout

### 3.1 Sidebar (pnlSidebar)
| Tombol | Panel Target | Event Handler |
|--------|--------------|---------------|
| `btnDashboard` | `pnlDashboard` | `btnDashboard_Click` → `LoadAllDashboardCharts()` |
| `btnDataBarang` | `pnlDataBarang` | `btnDataBarang_Click` → `ApplyDataBarangFilters()` |
| `btnBarangMasuk` | `pnlBarangMasuk` | `btnBarangMasuk_Click` → `LoadBarangMasukComboBox()`, `LoadRiwayatBarangMasuk()` |
| `btnRiwayatPenerimaan` | `pnlRiwayatPenerimaan` | `btnRiwayatPenerimaan_Click` → `LoadRiwayatPenerimaanGrid()` |
| `btnLogout` | — | `btnLogout_Click` → `Application.Exit()` |

### 3.2 Mekanisme Panel Switching
```vb
Private Sub TampilkanPanel(targetPanel As Panel, activeBtn As Button, title As String)
    ' Hide all panels in tlpContent
    ' Show targetPanel
    ' Update active button styling (BackColor, Font)
    ' Set lblPageTitle.Text = title
End Sub
```
- Hanya **satu panel** visible di `tlpContent` pada satu waktu
- `pnlDashboard` = default saat form Load

---

## 4. Dashboard (pnlDashboard)

### 4.1 Header
- `lblPageTitle` = "Dashboard"
- `btnCetakDashboard` (kanan atas) → `btnCetakDashboard_Click` → `GenerateDashboardReportRpt()` → `CrystalReportViewer`

### 4.2 4 KPI Cards (tlpKPIs)
| Card | Label | Value Source | Warna |
|------|-------|--------------|-------|
| `lblBarangAktif` | "Barang Aktif" | `COUNT(*) FROM BARANG WHERE status_aktif=1` | Hijau (#2E7D32) |
| `lblBarangMenipis` | "Stok Menipis" | `COUNT(*) WHERE status_aktif=1 AND stok>0 AND stok<=10` | Orange (#F57C00) |
| `lblBarangHabis` | "Stok Habis" | `COUNT(*) WHERE status_aktif=1 AND stok=0` | Merah (#C62828) |
| `lblBarangNonaktif` | "Nonaktif" | `COUNT(*) WHERE status_aktif=0` | Abu (#757575) |

### 4.3 Chart Area (tlpChartsGrid — 2 kolom × 2 baris)

#### Chart 1: Kondisi Stok Barang (Pie/Doughnut)
- **Data:** `FROM BARANG` → 4 kategori (Habis, Menipis, Tersedia, Nonaktif)
- **Query:** Aggregate CASE WHEN (lines 3100-3116)
- **Binding:** `dtChart1` → subreport `KondisiStokSubreport`
- **Warna:** `#C64845`, `#B47826`, `#226E38`, `#646C75`

#### Chart 2: 5 Produk Paling Sering Dibeli (Bar)
- **Data:** `DETAIL_TRANSAKSI` JOIN `TRANSAKSI` JOIN `BARANG`
- **Periode:** `_topProdukPeriod` (default 30 hari,可通过 UI ganti 7/30/90 hari)
- **Query:** Lines 3139-3149, `LIMIT 5`
- **Binding:** `dtChart2` → subreport `TopProdukSubreport`
- **Permission:** Butuh `SELECT` pada `TRANSAKSI` & `DETAIL_TRANSAKSI` (GRANT sudah diberikan)

#### Chart 3: Tren Transaksi Tahunan (Line/Area)
- **Data:** `FROM TRANSAKSI` group by month
- **Tahun:** `_trenTransaksiYear` (default tahun ini)
- **Query:** Lines 3176-3183
- **Binding:** `dtChart3` → subreport `TrenTransaksiSubreport`
- **Highlight:** Bulan sekarang (biru), bulan depan (abu)

### 4.4 Shortcut Links (pnlDashboardShortcuts)
| Link | Target | Handler |
|------|--------|---------|
| `lnkLihatBarangMenipis` | Data Barang + filter "Menipis" | `lnkLihatBarangMenipis_LinkClicked` |
| `lnkLihatBarangHabis` | Data Barang + filter "Habis" | `lnkLihatBarangHabis_LinkClicked` |
| `lnkLihatRiwayatPenerimaan` | Riwayat Penerimaan | `lnkLihatRiwayatPenerimaan_LinkClicked` |

### 4.5 Period Controls
- `cmbTopProdukPeriod` (7/30/90 hari) → `_topProdukPeriod` → `LoadAllDashboardCharts()`
- `nudTrenTransaksiYear` (NumericUpDown) → `_trenTransaksiYear` → `LoadAllDashboardCharts()`

### 4.6 Refresh
- `btnRefreshDashboard` → `LoadAllDashboardCharts()`
- Otomatis dipanggil setelah `btnSimpanMasuk_Click` success (`RefreshDashboard()`)

---

## 5. Data Barang (pnlDataBarang)

### 5.1 Toolbar
- `txtCariDataBarang` — pencarian kode/nama (real-time, `TextChanged` → `ApplyDataBarangFilters()`)
- `cmbFilterKategori` — filter kategori (load dari DB distinct)
- `cmbFilterStatus` — "Semua / Aktif / Nonaktif"
- `cmbFilterKondisi` — "Semua / Tersedia / Menipis / Habis / Nonaktif"
- `btnResetFilter` → reset semua filter + `ApplyDataBarangFilters()`
- `btnTambahBarangBaru` → buka editor mode "Daftarkan Barang Baru"

### 5.2 Grid (dgvDataBarang)
**Kolom:**
| Column Name | Header | Source | Visible |
|-------------|--------|--------|---------|
| `colBarangKode` | Kode | `kode_barang` | ✅ |
| `colBarangNama` | Nama Barang | `nama_barang` | ✅ |
| `colBarangKategori` | Kategori | `kategori` | ✅ |
| `colBarangSatuan` | Satuan | `satuan` | ✅ |
| `colBarangStok` | Stok | `stok` | ✅ |
| `colBarangKondisi` | Kondisi | Computed (Habis/Menipis/Tersedia/Nonaktif) | ✅ |
| `colBarangHargaBeli` | Harga Beli Terakhir | `harga_beli` | ✅ |
| `colBarangHargaJual` | Harga Jual | `harga_jual` | ✅ |
| `colBarangStatus` | Status | "Aktif"/"Nonaktif" | ✅ |
| `colBarangEdit` | — | Image (pencil icon) | ✅ |

**Styling:** `ConfigureGrid()` — alternating rows, header style, auto-size, read-only.

### 5.3 Editor Panel (pnlFormDataBarang) — Slide/Overlay
**Mode:** "Daftarkan Barang Baru" / "Ubah Data Barang" (toggle via `pnlFormDataBarang.Visible`)

**Field:**
| Control | Field | Tipe | Validasi |
|---------|-------|------|----------|
| `txtKodeBarang` | Kode | TextBox | Required, unique (mode baru) |
| `txtNamaBarang` | Nama | TextBox | Required |
| `cmbKategoriBarang` | Kategori | ComboBox | Load from DB distinct, allow new |
| `txtSatuanBarang` | Satuan | TextBox | Required |
| `txtHargaJualBarang` | Harga Jual | TextBox | Required, numeric, ≥ 0 |
| `cmbStatusBarang` | Status | ComboBox | "Aktif"/"Nonaktif" |

**Read-only Info (tidak diedit di sini):**
- `lblStokInfo` — Stok (update via Barang Masuk)
- `lblHargaBeliInfo` — Harga Beli Terakhir (update via Barang Masuk)

**Tombol:**
- `btnSimpanBarang` → `btnSimpanBarang_Click` (INSERT/UPDATE BARANG, metadata only)
- `btnBatalBarang` → `btnBatalBarang_Click` (tutup panel, reset form)

### 5.4 Interaksi Grid → Editor
- `dgvDataBarang_CellClick` pada `colBarangEdit` → buka editor mode "Ubah" dengan data terpilih
- `dgvDataBarang_CellFormatting` → warna kondisi stok (merah/orange/hijau/abu)

### 5.5 Filter Logic (`ApplyDataBarangFilters`)
- `RowFilter` pada `_dtDataBarang.DefaultView` dengan AND logic:
  - Search: `kode LIKE '%...%' OR nama LIKE '%...%'`
  - Kategori: exact match
  - Status: `status_aktif = 1/0`
  - Kondisi: CASE stok (Habis=0, Menipis=1-10, Tersedia>10, Nonaktif=status=0)

---

## 6. Barang Masuk (pnlBarangMasuk)

### 6.1 Form Penerimaan (Two-Column Layout)

#### Kiri: Input Baris (pnlInputBarangMasuk)
| Control | Fungsi |
|---------|--------|
| `txtCariBarangMasuk` | Filter combo box barang (real-time) |
| `cmbBarangMasuk` | Pilih barang aktif (DisplayText = "KODE - NAMA | Stok: X SAT | Harga Beli: Rp Y") |
| `nudJumlahMasuk` | Qty diterima (≥1) |
| `txtHargaBeliMasuk` | Harga beli per unit (numeric, format ribuan) |
| `btnTambahBarangMasuk` | Tambah ke detail grid (validasi duplikat → merge qty) |
| `lblInfoBarangDiterima` | Info satuan, stok saat ini, harga beli terakhir |

#### Kanan: Detail Penerimaan (dgvDetailBarangMasuk)
**Kolom:**
| Column | Header | Source |
|--------|--------|--------|
| `colMasukKode` | Kode | `kode_barang` (Tag = `id_barang`) |
| `colMasukNama` | Nama Barang | `nama_barang` |
| `colMasukJumlah` | Jumlah | NumericUpDown value |
| `colMasukHarga` | Harga Beli/Unit | TextBox value |
| `colMasukSubtotal` | Subtotal | Jumlah × Harga |
| `colMasukHapus` | Hapus | Image button (X) |

**Total:** `lblNominalBarangMasuk` (rupiah, `UpdateTotalBarangMasuk()`)

### 6.2 Header Penerimaan
| Control | Isi |
|---------|-----|
| `txtNomorMasuk` | Auto-generate: `GenerateNomorPenerimaan()` → "BM-YYYYMMDD-XXX" |
| `dtpTanggalMasuk` | Default `Date.Today` |
| `txtPetugasMasuk` | `Database.SesiNamaPengguna` (read-only) |

### 6.3 Action Buttons
| Button | Handler | Fungsi |
|--------|---------|--------|
| `btnSimpanMasuk` | `btnSimpanMasuk_Click` | **Transaksional**: INSERT BARANG_MASUK + DETAIL_BARANG_MASUK + UPDATE BARANG (stok + harga_beli) |
| `btnBatalMasuk` | `btnBatalMasuk_Click` | Clear form, regenerate nomor |

### 6.4 Riwayat Penerimaan Lokal (dgvRiwayatBarangMasuk)
- Grid ringkas: Nomor, Tanggal, Petugas, Total
- Source: `LoadRiwayatBarangMasuk()` → query JOIN BARANG_MASUK + PENGGUNA + DETAIL_BARANG_MASUK
- Refresh otomatis setelah simpan

### 6.5 Transaksi Database (`btnSimpanMasuk_Click`)
```vb
Using tran = conn.BeginTransaction()
    ' 1. INSERT BARANG_MASUK (header) → get id_barang_masuk
    ' 2. LOOP detail rows:
    '    INSERT DETAIL_BARANG_MASUK
    '    UPDATE BARANG SET stok = stok + @jumlah, harga_beli = @harga_beli
    ' 3. tran.Commit()
Catch: tran.Rollback()
```
- **Double-submit guard:** `btnSimpanMasuk.Enabled = False` di awal, `Finally: Enabled = True`
- **Concurrency note:** `GenerateNomorPenerimaan()` check-then-write (race condition possible under high concurrency)

### 6.6 Post-Save Refresh
- `LoadDataBarang()` → update `_dtDataBarang`
- `PopulateCategoryComboBoxes()`
- `LoadRiwayatBarangMasuk()`
- `ApplyDataBarangFilters()` (Data Barang grid)
- `RefreshDashboard()` (KPI + charts)
- `LoadBarangMasukComboBox()` (stok terbaru)

---

## 7. Riwayat Penerimaan (pnlRiwayatPenerimaan)

### 7.1 Filter Panel
| Control | Field |
|---------|-------|
| `txtCariNomor` | No. Penerimaan (LIKE) |
| `dtpDariTanggal` | Tanggal dari (DATE >=) |
| `dtpSampaiTanggal` | Tanggal sampai (DATE <=) |
| `btnTerapkanFilter` | Set `_riwayatFilter*` + `LoadRiwayatPenerimaanGrid()` |
| `btnResetFilter` | Clear filter + reload |

### 7.2 Grid Utama (dgvRiwayatPenerimaan)
**Kolom:** `colRiwayatNomor`, `colRiwayatTanggal`, `colRiwayatPetugas`, `colRiwayatTotal`
- **SelectionChanged** → `LoadRiwayatDetail(noPenerimaan)`

### 7.3 Detail Grid (dgvRiwayatDetail)
**Kolom:** Kode, Nama, Jumlah, Satuan, Harga Beli, Subtotal
- Read-only, populated per selection

### 7.4 Cetak Laporan
- `btnCetakRiwayat` → `btnCetakRiwayat_Click` → `GenerateRiwayatPenerimaanRpt()` → `CrystalReportViewer`
- **Template:** `CrystalReportRiwayat.rpt` (fallback: `CrystalReportDashboard.rpt`, `CrystalReport2.rpt`)
- **DataSet:** `Detail` (rows filtered) + `Summary` (metadata filter)
- **Export path:** `Path.GetTempPath()` + `RiwayatPenerimaanReport.rpt`

---

## 8. Crystal Reports Integration

### 8.1 Template Files (Copy to Output Directory)
| File | Digunakan Oleh |
|------|----------------|
| `CrystalReportDashboard.rpt` | Dashboard report (4 subreports) |
| `CrystalReportRiwayat.rpt` | Riwayat Penerimaan report |

### 8.2 Report Generation Flow
```vb
Function GenerateDashboardReportRpt() As String
    1. Build DataSet (4 DataTables: KondisiStokChart, TopProdukChart, TrenTransaksiChart, Summary)
    2. Load template (CrystalReportDashboard.rpt)
    3. rpt.SetDataSource(ds.Tables("Summary"))
    4. BindSubreport("KondisiStokSubreport", ds.Tables("KondisiStokChart"))
    5. BindSubreport("TopProdukSubreport", ds.Tables("TopProdukChart"))
    6. BindSubreport("TrenTransaksiSubreport", ds.Tables("TrenTransaksiChart"))
    7. SetParameterValue(...)
    8. rpt.ExportToDisk(CrystalReport, tempPath)
    9. Return tempPath
End Function
```
- **Export path:** `Path.GetTempPath()` (fix: sebelumnya `Application.StartupPath` gagal di Program Files)
- **Viewer:** Modal `Form` + `CrystalReportViewer.Dock = Fill`

### 8.3 DashboardDataSet.xsd Structure
| DataTable | Columns |
|-----------|---------|
| `Summary` | ReportTitle, ReportDate, ReportTime, TotalItems, TopProdukPeriod, TrenTransaksiYear |
| `KondisiStokChart` | Kondisi, JumlahJenis, Urutan, WarnaHex |
| `TopProdukChart` | NamaBarang, JumlahNota, Urutan |
| `TrenTransaksiChart` | Bulan, JumlahTransaksi, Urutan, IsCurrentMonth, IsFutureMonth |

---

## 9. Database Schema (Relevant Tables)

### 9.1 BARANG
| Column | Type | Notes |
|--------|------|-------|
| `id_barang` | INT PK AI | |
| `kode_barang` | VARCHAR(20) UNIQUE | Format: KAT-XXX |
| `nama_barang` | VARCHAR(100) | |
| `kategori` | VARCHAR(50) | |
| `satuan` | VARCHAR(20) | pcs, kg, liter, dll |
| `stok` | INT | Default 0, update via Barang Masuk/Penjualan |
| `harga_beli` | DECIMAL(15,2) | Last purchase price |
| `harga_jual` | DECIMAL(15,2) | Managed in Data Barang |
| `status_aktif` | TINYINT(1) | 1=Aktif, 0=Nonaktif |

### 9.2 BARANG_MASUK
| Column | Type |
|--------|------|
| `id_barang_masuk` | INT PK AI |
| `no_penerimaan` | VARCHAR(30) UNIQUE |
| `tanggal_masuk` | DATETIME |
| `id_pengguna` | INT FK → PENGGUNA |

### 9.3 DETAIL_BARANG_MASUK
| Column | Type |
|--------|------|
| `id_detail_barang_masuk` | INT PK AI |
| `id_barang_masuk` | INT FK |
| `id_barang` | INT FK |
| `jumlah` | INT |
| `harga_beli` | DECIMAL(15,2) |

### 9.4 TRANSAKSI & DETAIL_TRANSAKSI
- Hanya **SELECT** untuk Admin (charts Dashboard)
- Penjualan dikelola di modul **Kasir** (form terpisah)

---

## 10. Business Rules & Validasi

| Area | Rule |
|------|------|
| **Stok** | `stok` hanya berubah via Barang Masuk (+) atau Penjualan Kasir (-). Data Barang editor **tidak** mengedit stok. |
| **Harga Beli** | `harga_beli` di BARANG = harga beli terakhir dari Barang Masuk. Data Barang editor **tidak** mengedit harga beli. |
| **Kondisi Stok** | Habis: stok=0 & aktif; Menipis: 0<stok≤10 & aktif; Tersedia: stok>10 & aktif; Nonaktif: status=0 |
| **Nomor Penerimaan** | Format `BM-YYYYMMDD-XXX` (sequential per hari). Race condition possible. |
| **Status Nonaktif** | Barang nonaktif tetap punya stok & histori. Tampil di Data Barang (filter), **tidak** di combo Barang Masuk. |
| **Double-submit** | `btnSimpanMasuk` disabled selama proses simpan (Fix v1.0). |
| **Permission** | Admin MySQL user butuh `SELECT` pada `TRANSAKSI`, `DETAIL_TRANSAKSI` untuk charts 2/3. |

---

## 11. Known Issues & Technical Debt

| ID | Issue | Severity | Workaround / Fix Plan |
|----|-------|----------|----------------------|
| P0-1 | ~~MySQL GRANT missing for TRANSAKSI~~ | ~~Critical~~ | ✅ **Fixed** (GRANT applied) |
| P0-2 | ~~Crystal export to StartupPath~~ | ~~Critical~~ | ✅ **Fixed** → `Path.GetTempPath()` |
| P0-3 | Double-submit Barang Masuk | High | ✅ **Fixed** (button guard) |
| P0-4 | `GenerateNomorPenerimaan()` race condition | Medium | Use `SELECT ... FOR UPDATE` or DB sequence |
| P1-1 | `btnSimpanPenerimaan` (two-column form) no double-submit guard | Medium | Apply same pattern |
| P1-2 | Crystal template fallback chain fragile | Medium | Standardize on single template name |
| P2-1 | MSB3270 warnings (64-bit Crystal vs AnyCPU) | Low | Set `<Prefer32Bit>true` or use 64-bit Crystal |
| P2-2 | Silent fail in `LoadRiwayatBarangMasuk` catch | Low | Add logging |
| P3-1 | 4 stale forms on disk not in project | Low | Delete or exclude |

---

## 12. Test Scenarios (Manual Verification)

### 12.1 Login & Navigasi
- [ ] Login `admin`/`Admin123` → buka `formUtamaAdmin`
- [ ] Sidebar navigation: semua 4 panel terbuka tanpa error
- [ ] Logout → keluar aplikasi

### 12.2 Dashboard
- [ ] 4 KPI cards show correct counts
- [ ] Chart 1 (Kondisi Stok) render pie chart
- [ ] Chart 2 (Top 5 Produk) render bar chart **butuh GRANT**
- [ ] Chart 3 (Tren Transaksi) render line chart **butuh GRANT**
- [ ] Period dropdown (7/30/90) → refresh Chart 2
- [ ] Year spinner → refresh Chart 3
- [ ] Shortcut links → navigate ke panel benar dengan filter
- [ ] `btnCetakDashboard` → Crystal Report terbuka, 3 charts terisi

### 12.3 Data Barang
- [ ] Search real-time filter kode/nama
- [ ] Filter kategori/status/kondisi bekerja (AND logic)
- [ ] `btnTambahBarangBaru` → editor mode baru → simpan → muncul di grid
- [ ] Edit via pencil icon → editor mode ubah → simpan → data update
- [ ] Batal → form reset, panel tertutup
- [ ] Stok & harga beli read-only di editor
- [ ] Kode unik validation

### 12.4 Barang Masuk
- [ ] Auto-generate nomor penerimaan
- [ ] Combo barang hanya tampilkan status Aktif
- [ ] Input qty ≥ 1, harga > 0
- [ ] Duplikat barang di detail → merge qty (konfirmasi)
- [ ] Hapus baris detail (X button)
- [ ] Simpan → transaksi atomic (header + detail + stok update)
- [ ] Double-click simpan cepat → **hanya 1x proses** (guard)
- [ ] Post-save: Data Barang stok update, Dashboard refresh, Riwayat lokal refresh
- [ ] Batal → form clear, nomor baru

### 12.5 Riwayat Penerimaan
- [ ] Filter nomor/tanggal bekerja
- [ ] Grid utama → klik row → detail grid terisi
- [ ] Reset filter → full data
- [ ] `btnCetakRiwayat` → Crystal Report dengan filter yg sama

### 12.6 Cross-Check Stok
- [ ] Barang Masuk (new item) → cek Data Barang stok bertambah
- [ ] Barang Masuk (existing) → cek Data Barang stok akumulasi
- [ ] Dashboard KPI "Menipis"/"Habis" update sesuai

---

## 13. Deployment Checklist
- [ ] MySQL GRANT untuk `admin@localhost` pada `TRANSAKSI`, `DETAIL_TRANSAKSI`
- [ ] `.rpt` files set **Copy to Output Directory = Copy if newer**
- [ ] Crystal Reports Runtime 64-bit installed on target machine
- [ ] `App.config` binding redirects untuk `System.Resources.Extensions` dll
- [ ] `<Prefer32Bit>false` → consider `true` to match Crystal 32-bit, or use 64-bit Crystal assemblies

---

## 14. Referensi Kode (Key Methods)

| Method | Line ~ | Fungsi |
|--------|--------|--------|
| `LoadAllDashboardCharts()` | 1100 | Query 3 charts + KPI |
| `GenerateDashboardReportRpt()` | 3087 | Crystal Report Dashboard |
| `GenerateRiwayatPenerimaanRpt()` | 3293 | Crystal Report Riwayat |
| `btnSimpanMasuk_Click()` | 2352 | Transaksional Barang Masuk |
| `GenerateNomorPenerimaan()` | 2252 | Auto-number penerimaan |
| `ApplyDataBarangFilters()` | 900 | RowFilter Data Barang |
| `btnSimpanBarang_Click()` | 1041 | CRUD Barang (metadata) |
| `RefreshDashboard()` | 1601 | Trigger reload charts |
| `TampilkanPanel()` | 600 | Panel switching |
| `ConfigureGrid()` | 800 | DataGridView styling |

---

## 15. Catatan untuk Pengembangan Selanjutnya

1. **Kasir Module** — Form terpisah (`FrmUtamaKasir.vb` stale di disk, belum di-project). Penjualan akan kurangi stok.
2. **Owner Module** — Dashboard + Laporan (belum diimplementasikan di project aktif).
3. **Race Condition Nomor** — Pertimbangkan `SELECT MAX(...) FOR UPDATE` atau sequence table.
4. **Audit Trail** — Tambah `created_at`, `updated_at` di tabel transaksional.
5. **Print Receipt** — Cetak struk penerimaan (format thermal/ESC-POS) selain Crystal A4.
6. **Unit Test** — Tambah test project untuk business logic (stok calculation, nomor generation).

---

**Dokumen ini di-generate dari analisis source code `formUtamaAdmin.vb` (3.486 lines), `Designer.vb`, `Database.vb`, `DashboardDataSet.xsd`, dan `AgriMartv2.vbproj` pada tanggal 13 Desember 2026.**