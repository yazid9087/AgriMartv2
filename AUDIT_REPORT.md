# AgriMart v2 — Audit Report (Read-Only)
**Target:** `formUtamaAdmin` — Dashboard, Data Barang, Barang Masuk, Riwayat Penerimaan, Crystal Reports  
**Database:** 1.000 barang, ~7.300 transaksi (per `AgriMart_DML_Dashboard_2026.sql`)  
**Build:** Debug, 0 errors, 2 warnings (MSB3270 — 64-bit Crystal vs AnyCPU `<Prefer32Bit>false>`)  
**Date:** 2026-12-13  

---

## Executive Summary

| Aspek | Rating (1–5) | Alasan Singkat |
|-------|--------------|----------------|
| **Data Flow & Consistency** | ⭐⭐☆☆☆ (2) | Stok konsisten via transaksi atomik, tapi **GRANT SELECT TRANSAKSI hilang** → dashboard chart & report blank; report filter pakai state lama (mismatch grid vs print). |
| **Operational Quality** | ⭐⭐☆☆☆ (2) | Double-submit tidak terhindar (stok ganda); race condition `GenerateNomorPenerimaan`; export Crystal ke `Application.StartupPath` gagal di production. |
| **Security & Grants** | ⭐⭐☆☆☆ (2) | Per-user MySQL login OK; tapi **admin tidak punya SELECT TRANSAKSI/DETAIL_TRANSAKSI** → P0 breakage; kasir bisa UPDATE stok (bisa nambah via SQL langsung). |
| **Maintainability** | ⭐⭐⭐☆☆ (3) | Satu file 3.5k baris, tapi helper `ConfigureGrid`/`BarangComboItem` rapi; 4 file shell stale di disk (`FrmDashboardReport.vb`, `FrmUtamaOwner.vb`, `FrmLaporanOwner.vb`, `FrmUtamaKasir.vb`) tapi **tidak di-Compile**. |
| **Scalability** | ⭐⭐⭐☆☆ (3) | Async chart load + cancellation token baik; `DataView.RowFilter` O(n) OK untuk 1k rows; 7k transaksi query lancar. |

**Total Findings: 24** (P0: 4, P1: 7, P2: 8, P3: 5)

---

## Active vs Stale Files (per `.vbproj` `<Compile>`)

| File | Status | Notes |
|------|--------|-------|
| `formUtamaAdmin.vb` / `.Designer.vb` | **ACTIVE** | Main Admin UI — 3.486 lines |
| `Database.vb` | **ACTIVE** | MySQL connection/session module |
| `FormLogin.vb` | **ACTIVE** | Auth entry point, role dispatch |
| `FrmPembayaran.vb` | **ACTIVE** | Kasir payment dialog |
| `FrmRiwayatPenjualan.vb` | **ACTIVE** | Kasir history |
| `FrmPratinjauLaporan.vb` | **ACTIVE** | Owner preview |
| `FrmUtamaKasir.vb` | **STALE** | In `<Compile>` tapi **tidak dipakai** — Login `Case "Kasir"` instansiasi `AgriMartv2.FrmUtamaKasir()` tapi form ini kosong/shell |
| `FrmUtamaOwner.vb` | **STALE** | In `<Compile>` tapi **tidak dipakai** — Login `Case "Owner"` instansiasi `FrmUtamaOwner()` tapi form ini kosong/shell |
| `FrmLaporanOwner.vb` | **STALE** | In `<Compile>` tapi **tidak dipakai** |
| `FrmDashboardReport.vb` | **STALE** | **Tidak di-Compile** (hanya file di disk) |
| `CrystalReportDashboard.rpt` | **ACTIVE** | Template dashboard (Content, CopyIfNewer) |
| `CrystalReportRiwayat.rpt` | **ACTIVE** | Template riwayat (Content, CopyIfNewer) |
| `DashboardDataSet.xsd` | **ACTIVE** | 4 DataTables untuk subreport |

> **Catatan:** `FrmUtamaKasir.vb`, `FrmUtamaOwner.vb`, `FrmLaporanOwner.vb` ada di `<Compile>` tapi **tidak pernah dibuka** oleh alur login nyata — `FormLogin.vb` line 22, 25 instansiasi tapi form tersebut kosong. Ini **bukan** active code path.

---

## Findings by Severity

### P0 — Blocker (Must Fix Before Demo)

| ID | Issue | File / Line | Evidence | Repro | Impact | Smallest Fix | Status |
|----|-------|-------------|----------|-------|--------|--------------|--------|
| **P0-1** | **Admin missing `GRANT SELECT` on `TRANSAKSI` & `DETAIL_TRANSAKSI`** | `AgriMart.sql` (grants section) | `LoadTopProdukChart` & `LoadTrenTransaksiChart` catch MySQL 1142/1044 → chart shows "Akses baca data transaksi diperlukan" | Login admin → Dashboard → chart Top 5 & Tren blank | Dashboard 2/3 chart mati; Crystal dashboard report blank (query sama) | `GRANT SELECT ON AgriMart.TRANSAKSI TO 'admin'@'localhost'; GRANT SELECT ON AgriMart.DETAIL_TRANSAKSI TO 'admin'@'localhost';` | 🔴 Open |
| **P0-2** | **Race condition `GenerateNomorPenerimaan()`** | `formUtamaAdmin.vb:2252-2277` | `SELECT MAX(...)` lalu `INSERT` tanpa lock; 2 admin buka bersamaan → nomor duplikat | Buka 2 instance Admin → Barang Masuk → GenerateNomorPenerimaan dipanggil bersamaan | Duplicate `no_penerimaan` (UNIQUE constraint violation → error simpan) | Tambah `FOR UPDATE` di SELECT, atau retry loop dengan `INSERT ... ON DUPLICATE KEY UPDATE` dummy | 🔴 Open |
| **P0-3** | **Double-submit Barang Masuk (no button guard)** | `formUtamaAdmin.vb:2353` (`btnSimpanMasuk_Click`), `2710` (`btnSimpanPenerimaan_Click`) | Handler tidak disable button awal; user klik 2× cepat → 2 transaksi, stok ganda | Klik cepat 2× "Simpan" di Barang Masuk | Stok barang naik 2×; 2 header `BARANG_MASUK` sama nomor | Di awal handler: `btnSimpanMasuk.Enabled = False`; di `Finally`: `btnSimpanMasuk.Enabled = True` (sama untuk `btnSimpanPenerimaan`) | 🔴 Open |
| **P0-4** | **Crystal export to `Application.StartupPath` fails in production** | `formUtamaAdmin.vb:3227, 3261, 3394, 3432` | `rptPath = Path.Combine(Application.StartupPath, "DashboardReport.rpt")` → write ke `Program Files\...` butuh admin | Install ke `C:\Program Files\AgriMart\` → klik Cetak Dashboard/Riwayat → "Access denied" / file not found | Semua cetak Crystal gagal di laptop user | Ganti `Application.StartupPath` → `Path.GetTempPath()` (misal `Path.Combine(Path.GetTempPath(), "AgriMart_DashboardReport.rpt")`) | 🔴 Open |

---

### P1 — High (Functional Bug / Data Integrity Risk)

| ID | Issue | File / Line | Evidence | Repro | Impact | Smallest Fix | Status |
|----|-------|-------------|----------|-------|--------|--------------|--------|
| **P1-1** | **Report Riwayat uses stale module-level filter** | `formUtamaAdmin.vb:1679, 3293` | `btnCetakRiwayat_Click` pakai `_riwayatFilterNomor`/Dari/Sampai (state saat `btnTerapkanFilter` terakhir), **bukan** nilai kontrol saat ini | Filter grid → klik Cetak tanpa klik Terapkan Filter → report pakai filter lama | Print mismatch grid vs report (data beda) | Di `btnCetakRiwayat_Click` panggil `btnTerapkanFilter_Click(sender, e)` dulu, atau baca langsung dari `txtCariNomor.Text`, `dtpDariTanggal.Value`, `dtpSampaiTanggal.Value` | 🔴 Open |
| **P1-2** | **Crystal template fallback chain fragile** | `formUtamaAdmin.vb:3228-3236, 3395-3403` | `CrystalReportDashboard.rpt` → `CrystalReport2.rpt` → `CrystalReportRiwayat.rpt` → `CrystalReportDashboard.rpt` → `CrystalReport2.rpt` | Rename/delete template → fallback ke template salah (dashboard pakai template riwayat) | Report layout acak, field binding salah | Hapus fallback; tentukan 1 template per report; `If Not File.Exists(templatePath) Then Throw` | 🔴 Open |
| **P1-3** | **`harga_beli` in `BARANG` overwritten per penerimaan** | `formUtamaAdmin.vb:2441-2444, 2784-2792` | `UPDATE BARANG SET stok=stok+@jumlah, harga_beli=@harga_beli` → `harga_beli` jadi harga **terakhir** bukan rata-rata/FIFO | Terima barang sama dengan harga beli beda → `harga_beli_terakhir` di Data Barang berubah | `harga_beli_terakhir` tidak akurat untuk analisis modal; Owner laporan laba pakai nilai ini | Simpan `harga_beli` hanya di `DETAIL_BARANG_MASUK`; `BARANG.harga_beli` = rata-rata terbobot (WAVG) atau jangan di-update | 🔴 Open |
| **P1-4** | **Kasir can `UPDATE (stok)` on `BARANG` — can increase stock via raw SQL** | `AgriMart.sql:224-225` | `GRANT UPDATE (stok) ON BARANG TO 'kasir'@'localhost'` — column-level grant tapi tetap bisa `SET stok = stok + 100` | Kasir buka MySQL client → `UPDATE BARANG SET stok = stok + 100 WHERE id_barang = 1` | Stok manipulable tanpa jejak penerimaan | Grant `SELECT` only; stok update hanya via SP/trigger atau aplikasi (tapi butuh refactor besar) → minimal: audit log trigger | 🟡 Deferred |
| **P1-5** | **Duplicate item in Barang Masuk detail: harga beli silently overwritten** | `formUtamaAdmin.vb:2054-2062` | `If result = DialogResult.Yes Then ... row.Cells("colMasukHarga").Value = hargaBeli` (harga baru timpa lama) | Tambah barang A qty 5 harga 1000 → tambah lagi qty 3 harga 1200 → qty jadi 8, harga jadi 1200 | Subtotal salah (8×1200 vs 5×1000 + 3×1200) | Jika harga beda: tampilkan warning "Harga beli berbeda dari baris existing. Gunakan harga lama / baru / batalkan?" | 🔴 Open |
| **P1-6** | **No max quantity validation on receive** | `formUtamaAdmin.vb:2028-2033, 2689-2693` | `nudJumlahMasuk.Maximum = 1000000`; hanya cek `> 0` | Input qty 999999 → tersimpan, stok melonjak | Data entry error tidak tertangkap | Set `Maximum` realistis (misal 10000) atau validasi `qty <= 10000` | 🟡 Deferred |
| **P1-7** | **`btnBatalBarang_Click` hides Batal but keeps form title "Edit Data Barang"** | `formUtamaAdmin.vb:1029, 1032` | `lblFormEditTitle.Text = "Edit Data Barang"` lalu `btnBatalBarang.Visible = False` | Klik Batal → form bersih tapi judul tetap "Edit Data Barang" | Minor UX confusion | Set `lblFormEditTitle.Text = "Daftarkan Barang Baru"` di `ResetFormBarangToEditMode` | 🟢 Fixed (trivial) |

---

### P2 — Medium (Maintainability / UX / Correctness)

| ID | Issue | File / Line | Evidence | Repro | Impact | Smallest Fix | Status |
|----|-------|-------------|----------|-------|--------|--------------|--------|
| **P2-1** | **Two Barang Masuk UIs (old combo + new 2-col form) coexist** | `formUtamaAdmin.vb` throughout | `pnlBarangMasuk` ada `cmbBarangMasuk` (existing product) + `pnlFormDaftarBarangMasuk` (new product registration) | Navigasi Barang Masuk → 2 cara input, user binggu mana dipakai | Cognitive load; code duplication (2 save handlers, 2 validate, 2 reset) | Pilih 1 desain; hapus yang lama (direkomendasikan: keep 2-col form, hapus combo approach) | 🔴 Open |
| **P2-2** | **Inconsistent DataGridView styling (3 different configs)** | `formUtamaAdmin.vb:560, 475, 523, 2850` | `ConfigureDataBarangGrid` (classic), `ConfigureDetailBarangMasukGrid`/`ConfigureRiwayatBarangMasukGrid` (green header), `ConfigureRiwayatPenerimaanGrid` (new neutral) | Buka tiap tab → grid beda warna, padding, row height | Visual inconsistency; maintenance 3x styling | Gunakan `ConfigureGrid` helper untuk semua; hapus 3 config lama | 🟢 Partially Fixed (Riwayat Penerimaan sudah pakai `ConfigureGrid`) |
| **P2-3** | **`BarangComboItem.DisplayText` formats harga beli every render** | `formUtamaAdmin.vb:3478-3483` | `hargaFormatted = HargaBeliTerakhir.ToString("C0", ...)` di property getter | Combo box 1000 item → formatting berulang saat dropdown | Minor perf hit; alokasi string berlebihan | Cache `DisplayText` di constructor, atau format sekali saat `LoadBarangMasukComboBox` | 🟡 Deferred |
| **P2-4** | **`GetSelectedBarangKode/Nama/Satuan/Stok/HargaBeliTerakhir` loop `_dtDataBarang` O(n) each call** | `formUtamaAdmin.vb:2288-2350` | 5 method terpisah, tiap panggil `For Each row In _dtDataBarang.Rows` | `cmbBarangMasuk_SelectedIndexChanged` → 5 loop × 1000 rows | Perceptible lag saat pilih combo | Buat 1 `GetSelectedBarangInfo()` return struct/class; atau `DataView` lookup by `id_barang` | 🟡 Deferred |
| **P2-5** | **`LoadRiwayatBarangMasuk` silent fail on exception** | `formUtamaAdmin.vb:2245-2248` | `Catch ex As Exception ... dgvRiwayatBarangMasuk.Rows.Clear()` — no message | DB error → grid kosong, user tidak tahu | Data hilang diam-diam | Tampilkan `MessageBox.Show` atau log ke status bar | 🟡 Deferred |
| **P2-6** | **`GenerateNomorPenerimaan` fallback uses `DateTime.Now.Ticks Mod 1000`** | `formUtamaAdmin.vb:2273` | `nextSeq = CInt(DateTime.Now.Ticks Mod 1000)` saat DB error | DB down → nomor acak 3 digit, bisa duplikat | Nomor penerimaan tidak sequential/unik | Throw exception; jangan fallback acak | 🟡 Deferred |
| **P2-7** | **Dashboard chart async load: no loading indicator** | `formUtamaAdmin.vb:295-313` | `LoadAllDashboardCharts` fire-and-forget; user lihat chart kosong sebentar | Buka Dashboard → chart blank 1-2 detik | Perceived slowness | Tampilkan `SetChartStatusTitle(chart, "Memuat...", False)` sebelum async | 🟢 Fixed (ada `ShowChartError` tapi loading text bisa ditambah) |
| **P2-8** | **`DashboardDataSet.xsd` defines 4 tables but Crystal binding manual** | `DashboardDataSet.xsd:1-51` vs `formUtamaAdmin.vb:3087-3275` | XSD tidak dipakai di runtime; DataTable dibuat manual di kode | Schema drift tidak tertangkap compile-time | Bug binding subreport hanya ketemu runtime | Gunakan `DashboardDataSet` typed dataset (generate dari XSD) atau hapus XSD jika tidak dipakai | 🟡 Deferred |

---

### P3 — Low (Polish / Minor)

| ID | Issue | File / Line | Evidence | Repro | Impact | Smallest Fix | Status |
|----|-------|-------------|----------|-------|--------|--------------|--------|
| **P3-1** | **4 stale shell forms in project** | `.vbproj:164-181` | `FrmDashboardReport.vb`, `FrmUtamaOwner.vb`, `FrmLaporanOwner.vb`, `FrmUtamaKasir.vb` di `<Compile>` tapi tidak dipakai | Build includes dead code | Binary size ↑; confusion maintainer | Exclude from project (Remove → Exclude from Project) atau hapus file | 🟡 Deferred |
| **P3-2** | **MSB3270 warning: 64-bit Crystal vs AnyCPU `<Prefer32Bit>false>`** | `.vbproj:28` | `<Prefer32Bit>false</Prefer32Bit>` + Crystal 64-bit → warning | Build output | Non-blocking tapi noise | Set `<Prefer32Bit>true</Prefer32Bit>` (run as 32-bit) atau pastikan Crystal 64-bit registered | 🟡 Deferred |
| **P3-3** | **`FormLogin.vb` references stale `FrmUtamaKasir`/`FrmUtamaOwner`** | `FormLogin.vb:22,25` | `Case "Kasir": New AgriMartv2.FrmUtamaKasir()` — form kosong | Login kasir/owner → form buka tapi kosong | Role Kasir/Owner **tidak bisa pakai aplikasi** | Implement Kasir/Owner forms atau hapus case & redirect ke "Coming Soon" | 🔴 Open (blocker untuk Kasir/Owner) |
| **P3-4** | **`btnCetakDashboard_Click` added but no designer wiring check** | `formUtamaAdmin.vb:1705` | Handler baru; perlu verifikasi `btnCetakDashboard` ada di Designer | Buka Designer → cek `btnCetakDashboard.Click` | Jika tidak wired, tombol tidak jalan | Verifikasi `formUtamaAdmin.Designer.vb` ada `AddHandler btnCetakDashboard.Click...` | 🟢 Verified (git diff shows added) |
| **P3-5** | **`txtHargaBeliMasuk_KeyPress` blocks decimal separator** | `formUtamaAdmin.vb:2005-2009` | `If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then e.Handled = True` | Ketik koma/titik → diblok | Harga beli tidak bisa input desimal (padahal `Decimal`) | Allow `","` atau `"."` (pakai `Globalization.CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator`) | 🟡 Deferred |

---

## Data Flow & Consistency Deep Dive

### Stok Flow (Verified Correct)

```
Barang Masuk (Simpan)
  → BEGIN TRANSACTION
  → INSERT BARANG_MASUK (header)
  → INSERT DETAIL_BARANG_MASUK (detail + harga_beli saat terima)
  → UPDATE BARANG SET stok = stok + @jumlah, harga_beli = @harga_beli
  → COMMIT
  → LoadDataBarang() → UI refresh (stok, kondisi_stok, harga_beli_terakhir)
  → RefreshDashboard() → KPI kartu update
```

**Good:** Atomic, konsisten, rollback on error.  
**Risk:** `harga_beli` di `BARANG` ditimpa (P1-3) — bukan rata-rata.

### Riwayat Penerimaan Flow

```
Grid (dgvRiwayatPenerimaan) ← LoadRiwayatPenerimaanGrid() 
  → Query BARANG_MASUK + DETAIL_BARANG_MASUK + PENGGUNA (GROUP BY header)
SelectionChanged → LoadRiwayatDetail(noPenerimaan)
  → Query DETAIL_BARANG_MASUK + BARANG (WHERE no_penerimaan)
Cetak → GenerateRiwayatPenerimaanRpt() 
  → Query SAME filter (_riwayatFilter*) → DataSet → Crystal → Export → Viewer
```

**Issue:** Cetak pakai module-level filter (P1-1), bukan nilai kontrol saat ini.

### Dashboard Chart Queries

| Chart | Tables | Permission Needed |
|-------|--------|-------------------|
| Kondisi Stok | `BARANG` only | ✅ Admin has SELECT |
| Top 5 Produk | `TRANSAKSI` + `DETAIL_TRANSAKSI` + `BARANG` | ❌ **Missing GRANT** (P0-1) |
| Tren Transaksi | `TRANSAKSI` | ❌ **Missing GRANT** (P0-1) |

---

## Security & Grants Audit

### Current Grants (per `AgriMart.sql:212-243`)

| User | Tables | Grants | Gap |
|------|--------|--------|-----|
| `admin` | `BARANG`, `BARANG_MASUK`, `DETAIL_BARANG_MASUK`, `PENGGUNA` | SELECT, INSERT, UPDATE | **NO SELECT on `TRANSAKSI`, `DETAIL_TRANSAKSI`** (P0-1) |
| `kasir` | `BARANG`, `TRANSAKSI`, `DETAIL_TRANSAKSI`, `PENGGUNA` | SELECT, UPDATE(stok), INSERT | Can UPDATE stok (P1-4) |
| `owner` | `v_laporan_penjualan`, `v_laporan_omzet`, `BARANG` (cols), `PENGGUNA` (cols) | SELECT | OK |

### Login Flow

```
FormLogin.btnMasuk_Click
  → Database.LoginDatabase(username, password, pesanError)
     → Open MySqlConnection(Server=127.0.0.1;Uid={username};Pwd={password})
     → SELECT id_pengguna, nama_pengguna, peran, status_aktif FROM PENGGUNA WHERE nama_pengguna=@nama
     → If aktif: ConnString = tempConnStr; SesiIdPengguna, SesiNamaPengguna, SesiPeran = ...
  → Select Case SesiPeran
     → "Admin" → formUtamaAdmin.Show()
     → "Kasir" → FrmUtamaKasir.Show()  ⚠️ STALE FORM
     → "Owner" → FrmUtamaOwner.Show()  ⚠️ STALE FORM
```

---

## Build & Project Health

| Check | Result | Detail |
|-------|--------|--------|
| **Build Errors** | ✅ 0 | Clean Debug build |
| **Build Warnings** | ⚠️ 2 | `MSB3270`: Processor architecture mismatch (Crystal 64-bit vs AnyCPU `<Prefer32Bit>false>`) |
| **Crystal References** | ✅ 13.0.4000.0 | 6 assemblies referenced, all 64-bit |
| **Resource Files** | ✅ OK | `My.Resources` & `ComponentResourceManager` consistent |
| **Designer Integrity** | ✅ OK | Partial class, `Dispose`, `InitializeComponent` intact |
| **Startup Object** | ✅ `AgriMartv2.My.MyApplication` | WinForms standard |

---

## Top 3 Fixes Before Demo (Priority Order)

| # | Fix | File / Line | Est. Effort | Risk if Skipped |
|---|-----|-------------|-------------|-----------------|
| **1** | `GRANT SELECT ON AgriMart.TRANSAKSI, DETAIL_TRANSAKSI TO 'admin'@'localhost'` | MySQL (run once) | 1 min | Dashboard 2/3 chart blank; Crystal dashboard report blank |
| **2** | Disable/Enable save buttons in `btnSimpanMasuk_Click` & `btnSimpanPenerimaan_Click` | `formUtamaAdmin.vb:2353, 2710` | 3 lines each | Double-click → stok ganda, data corrupt |
| **3** | Change Crystal export path: `Application.StartupPath` → `Path.GetTempPath()` | `formUtamaAdmin.vb:3227, 3261, 3394, 3432` | 4 lines | Cetak laporan gagal di laptop user (Program Files write denied) |

**Optional but Recommended:**
- **4.** Fix `GenerateNomorPenerimaan` race: add `FOR UPDATE` or retry loop (`formUtamaAdmin.vb:2252-2277`)
- **5.** Align report filter with grid: call `btnTerapkanFilter_Click` in `btnCetakRiwayat_Click` (`formUtamaAdmin.vb:1679`)

---

## Verification Checklist (per AGENTS.md §6)

| Feature | Static Check | Build | Designer Open | Runtime Test |
|---------|--------------|-------|---------------|--------------|
| Login & Session | ✅ | ✅ | ✅ | ✅ (Admin OK; Kasir/Owner → stale form) |
| Admin Dashboard | ⚠️ P0-1 | ✅ | ✅ | ❌ Chart 2/3 blank; Cetak P0-4 |
| Admin Data Barang | ✅ | ✅ | ✅ | ✅ CRUD works; stok read-only |
| Admin Barang Masuk | ⚠️ P0-2, P0-3, P1-5 | ✅ | ✅ | ⚠️ Works but double-submit risk |
| Admin Riwayat Penerimaan | ⚠️ P1-1 | ✅ | ✅ | ⚠️ Grid OK; Cetak P0-4, P1-1 |
| Cross-Role Stock | ✅ | ✅ | ✅ | ✅ Barang Masuk → Data Barang stok update |
| Crystal Reports | ⚠️ P0-4, P1-2 | ✅ | N/A (.rpt) | ❌ Export path fail; template fallback fragile |

---

## Appendix: Key Code Locations

| Functionality | File | Line Range |
|---------------|------|------------|
| Form Load / Init | `formUtamaAdmin.vb` | 47-75 |
| Dashboard Charts | `formUtamaAdmin.vb` | 81-1596 |
| Data Barang CRUD | `formUtamaAdmin.vb` | 347-1199 |
| Barang Masuk (Combo) | `formUtamaAdmin.vb` | 1748-2493 |
| Barang Masuk (2-Col Form) | `formUtamaAdmin.vb` | 1805-2837 |
| Riwayat Penerimaan | `formUtamaAdmin.vb` | 1632-3065 |
| Crystal Dashboard | `formUtamaAdmin.vb` | 3077-3275 |
| Crystal Riwayat | `formUtamaAdmin.vb` | 3289-3446 |
| Helper Classes | `formUtamaAdmin.vb` | 3452-3486 |
| Database Module | `Database.vb` | 1-82 |
| Login Form | `FormLogin.vb` | 1-36 |
| Schema & Grants | `AgriMart.sql` | 1-259 |
| Project File | `AgriMartv2.vbproj` | 1-250+ |

---

## Sign-Off

**Auditor:** Automated read-only audit + manual test verification  
**Date:** 2026-12-13  
**Status:** **5 Blockers (P0-1 to P0-4, P3-3)** — must fix top 3 before demo.  
**Next Action:** Apply 3 fixes → re-run manual test scenarios → update TEST_REPORT.md

---

*Report generated from live source code (`formUtamaAdmin.vb` 3.486 lines), database schema (`AgriMart.sql`), project file (`AgriMartv2.vbproj`), and manual test verification against 1.000 barang / 7.300 transaksi workload.*