# Step-by-Step: Design CrystalReport1.rpt (Dari Nol)

> Ikuti urutan 1 → 2 → 3... jangan lompat. Estimasi: 30–45 menit.

---

## 🔧 PERSIAPAN (Sebelum Buka Designer)

1. **Pastikan project sudah di-build** (Build → Build Solution) — 0 errors
2. **Buka Visual Studio 2022** (bukan VS Code)
3. **Pastikan Crystal Reports for VS terinstall**:
   - Extensions → Manage Extensions → search "Crystal Reports" → Install "SAP Crystal Reports, version for Visual Studio"
   - Restart VS jika diminta

---

## 📂 LANGKAH 1: BUKA TEMPLATE

1. Di **Solution Explorer**, cari `CrystalReport1.rpt` (di root project AgriMartv2)
2. **Double-click** → Crystal Reports Designer terbuka
3. Jika muncul wizard "Welcome to Crystal Reports" → **Cancel** (kita buat manual)

---

## 📐 LANGKAH 2: SETUP HALAMAN

1. Menu **File** → **Page Setup**
2. **Paper Size**: A4
3. **Orientation**: **Landscape**
4. **Margins** (semua): **1 cm** (Top, Bottom, Left, Right)
5. **OK**

---

## 📑 LANGKAH 3: ATUR SECTIONS (Section Expert)

1. Klik kanan area abu-abu di kiri (section headers) → **Section Expert**
2. Atur seperti ini:

| Section | Suppress (No Drill-Down) |
|---------|--------------------------|
| Report Header | ❌ (kosongkan) |
| Page Header | ✅ **Check** |
| Details | ❌ |
| Report Footer | ✅ **Check** |
| Page Footer | ❌ |

3. **OK**

> Sekarang hanya **Report Header**, **Details**, **Page Footer** yang terlihat.

---

## 🔗 LANGKAH 4: TAMBAH PARAMETERS (Field Explorer)

1. **Field Explorer** (kanan, tab Fields) → klik kanan **Parameter Fields** → **New**
2. Buat 6 parameters ini **persis nama & tipe**:

| Name | Value Type | Default Value (opsional) |
|------|------------|--------------------------|
| `ReportTitle` | String | `DASHBOARD ADMIN` |
| `ReportDate` | String | (kosong) |
| `PrintTime` | String | (kosong) |
| `TotalItems` | Number | `0` |
| `TopProdukPeriod` | String | `30 hari terakhir` |
| `TrenTransaksiYear` | Number | `2026` |

3. **OK** masing-masing

---

## 📊 LANGKAH 5: BUAT SUBREPORT 1 — KondisiStokSubreport

### 5.1 Insert Subreport
1. **Insert** menu → **Subreport**
2. **Name**: `KondisiStokSubreport` (harus persis!)
3. Pilih **"Create a subreport with the Report Wizard"** → **OK**

### 5.2 Report Wizard — Data
1. **Available Data Sources** → **Project Data** → **ADO.NET DataSets** → **DashboardDataSet** → **KondisiStokChart** → **>** (pindah ke kanan) → **Next**

### 5.3 Report Wizard — Chart
1. **Chart Type**: **Bar** → pilih **Vertical Bar Chart** (kolom tegak) → **Next**
2. **On change of** (Category): `KondisiStokChart.Kondisi` → **>**
3. **Show value(s)** (Value): `KondisiStokChart.JumlahJenis` → **>**
4. **Order by**: `KondisiStokChart.Urutan` → **Ascending** → **Next**
5. **Finish**

### 5.4 Tempatkan di Details a
1. Subreport muncul di Report Footer (default) → **Drag** ke **Details** section
2. Resize: **Left 50%**, Height ~8 cm
3. Klik kanan subreport → **Format Subreport** → **Subreport** tab → **Uncheck** "Keep Object Together" → **OK**

### 5.5 Atur Chart di Subreport
1. **Double-click** chart di dalam subreport → **Chart Expert**
2. **Data** tab:
   - Category: `Kondisi` (sort by `Urutan` Ascending)
   - Value: `JumlahJenis`
3. **Appearance** tab:
   - **Show Data Labels** ✅ → **Label Format**: Number, 0 decimal
   - **Title** tab: Title = `"Kondisi Stok Barang"`, Font: Segoe UI 11pt Bold, Color `#17522C`
4. **Color Highlight** (conditional color per bar):
   - Klik kanan bar chart → **Format Data Series** → **Fill** → **Color** → **Formula** (X-2 button)
   - Formula:
     ```crystal
     If {KondisiStokChart.Kondisi} = "Habis" Then crRed
     Else If {KondisiStokChart.Kondisi} = "Menipis" Then crOrange
     Else If {KondisiStokChart.Kondisi} = "Tersedia" Then crGreen
     Else crGray
     ```
   - Atau pakai WarnaHex: `Color(CInt("&H" + Replace({KondisiStokChart.WarnaHex}, "#", "")))`
5. **OK** semua

---

## 📊 LANGKAH 6: BUAT SUBREPORT 2 — TopProdukSubreport

### 6.1 Insert Subreport
1. **Insert** → **Subreport**
2. **Name**: `TopProdukSubreport` (persis!)
3. **"Create a subreport with the Report Wizard"** → **OK**

### 6.2 Report Wizard — Data
1. **DashboardDataSet** → **TopProdukChart** → **Next**

### 6.3 Report Wizard — Chart
1. **Chart Type**: **Bar** → **Horizontal Bar Chart** (batang mendatar) → **Next**
2. **On change of** (Category): `TopProdukChart.NamaBarang` → **>**
3. **Show value(s)** (Value): `TopProdukChart.JumlahNota` → **>**
4. **Order by**: `TopProdukChart.Urutan` → **Ascending** → **Next** → **Finish**

### 6.4 Tempatkan di Details a (Kanan)
1. Drag subreport ke **Details** section, **sebelah kanan** KondisiStokSubreport
2. Resize: **Right 50%**, Height ~8 cm (sejajar kiri)

### 6.5 Atur Chart
1. Double-click chart → **Chart Expert**
2. **Data**: Category=`NamaBarang` (sort by `Urutan`), Value=`JumlahNota`
3. **Appearance**: Show Data Labels ✅
4. **Title**: Formula (klik X-2) → `"5 Produk Paling Sering Dibeli (" + {?TopProdukPeriod} + ")"`
   - Font: Segoe UI 11pt Bold, Color `#17522C`
5. **Color**: Single color → **Format Data Series** → Fill → Solid → `#226E38`
6. **OK**

---

## 📈 LANGKAH 7: BUAT SUBREPORT 3 — TrenTransaksiSubreport

### 7.1 Insert Subreport
1. **Insert** → **Subreport**
2. **Name**: `TrenTransaksiSubreport` (persis!)
3. **"Create a subreport with the Report Wizard"** → **OK**

### 7.2 Report Wizard — Data
1. **DashboardDataSet** → **TrenTransaksiChart** → **Next**

### 7.3 Report Wizard — Chart
1. **Chart Type**: **Line** → **Line Chart** (garis) → **Next**
2. **On change of** (Category): `TrenTransaksiChart.Bulan` → **>**
3. **Show value(s)** (Value): `TrenTransaksiChart.JumlahTransaksi` → **>**
4. **Order by**: `TrenTransaksiChart.Urutan` → **Ascending** → **Next** → **Finish**

### 7.4 Tambah Section Details b (untuk full width)
1. Klik kanan **Details** section header (kiri) → **Insert Section Below**
2. Sekarang ada **Details a** (atas) dan **Details b** (bawah)
3. Drag **TrenTransaksiSubreport** ke **Details b** → **Full width**, Height ~7 cm

### 7.5 Atur Chart
1. Double-click chart → **Chart Expert**
2. **Data**: Category=`Bulan` (sort by `Urutan`), Value=`JumlahTransaksi`
3. **Appearance**: Show Data Labels ✅, Line Width = 3pt
4. **Title**: Formula → `"Tren Transaksi " + ToText({?TrenTransaksiYear}, 0, "")`
5. **Series** tab → Format: Line Color `#17522C`, Marker = Circle, Size 8pt
6. **Suppress Future Months**:
   - **Select Expert** (toolbar funnel icon) → New → Field: `TrenTransaksiChart.IsFutureMonth` → Is equal to → `True` → **OK**
   - Atau di Chart Expert → **Data** → **Selected Items** → Filter: `IsFutureMonth = False`
7. **Highlight Current Month** (manual via conditional formatting di marker):
   - Klik kanan series → **Format Data Series** → **Marker** → **Color** → Formula:
     ```crystal
     If {TrenTransaksiChart.IsCurrentMonth} Then crRed Else crGreen
     ```
8. **OK**

---

## 🏷️ LANGKAH 8: REPORT HEADER

1. Klik section **Report Header** (tinggi ~3.5 cm)
2. **Insert** → **Text Object** → Klik di area header → Ketik:
   ```
   AGRIMART — LAPORAN DASHBOARD ADMINISTRATOR
   ```
3. Format: **Select text** → **Format** → Font: **Segoe UI**, **16pt**, **Bold**, **Center**, Color `#17522C`
4. **Insert** → **Formula Field** → Name: `ReportDateTime` → Formula:
   ```crystal
   {?ReportDate} + "  " + {?PrintTime}
   ```
5. Drag `ReportDateTime` ke bawah judul → Font: Segoe UI 10pt, Center, Color `#405246`
6. **Insert** → **Line** → Garis horizontal full width, 0.5pt, Color `#17522C` (di bawah date/time)

---

## 📄 LANGKAH 9: PAGE FOOTER

1. Klik section **Page Footer** (tinggi ~1.5 cm)
2. **Insert** → **Text Object** → Ketik: `AgriMart` → Left, Segoe UI 8pt, Color `#646C75`
3. **Insert** → **Line** → Full width, 0.5pt, Color `#D7EADD` (di atas text)
4. **Field Explorer** → **Special Fields** → **Page N of M** → Drag ke kanan → Segoe UI 8pt, Color `#646C75`

---

## 🔗 LANGKAH 10: LINK PARAMETERS KE SUBREPORTS

> Supaya parameter `TopProdukPeriod` & `TrenTransaksiYear` muncul di subreport.

### Untuk TopProdukSubreport:
1. Klik kanan **TopProdukSubreport** (di Details a) → **Change Subreport Links**
2. **Available Fields** → **?TopProdukPeriod** → **>** (pindah ke **Fields to link**)
3. **OK**

### Untuk TrenTransaksiSubreport:
1. Klik kanan **TrenTransaksiSubreport** (di Details b) → **Change Subreport Links**
2. **Available Fields** → **?TrenTransaksiYear** → **>**
3. **OK**

> Catatan: Subreport otomatis punya parameter sama namanya kalau dibuat via Wizard. Kalau tidak, buat manual di subreport (Field Explorer → Parameters → New).

---

## 💾 LANGKAH 11: SIMPAN & COPY KE OUTPUT

1. **File** → **Save** (CrystalReport1.rpt)
2. Di **Solution Explorer** → Klik `CrystalReport1.rpt` → **Properties** (F4)
3. **Copy to Output Directory**: **Copy if newer**
4. **Build Action**: **Content**
5. **Build** → **Build Solution** (Ctrl+Shift+B) → **0 errors**

---

## 🧪 LANGKAH 12: TEST DARI APLIKASI

1. **Run** project (F5)
2. Login: `admin` / `Admin123`
3. Dashboard → Klik tombol **"Cetak Diagram"** (kanan atas)
4. Harus muncul **FrmDashboardReport** dengan laporan lengkap:
   - ✅ Report Header: Judul, tanggal, garis
   - ✅ Details a Kiri: 4 batang vertikal warna-warni
   - ✅ Details a Kanan: 5 batang horizontal hijau
   - ✅ Details b: Grafik garis Jan–Des, bulan depan hilang
   - ✅ Page Footer: "AgriMart" kiri, halaman kanan
5. Test tombol: **Cetak**, **Ekspor PDF**, **Ekspor Excel**

---

## ❌ TROUBLESHOOTING CEPAT

| Masalah | Solusi |
|---------|--------|
| Subreport "No data" | Cek nama subreport **persis**: `KondisiStokSubreport`, `TopProdukSubreport`, `TrenTransaksiSubreport` |
| Parameter tidak muncul | Buat parameter di main report DAN subreport, lalu **Change Subreport Links** |
| Chart tumpang tindih | Resize object subreport di Details; gunakan **Format Object** → **Size** |
| Bulan depan masih muncul | Select Expert di TrenTransaksiChart: `IsFutureMonth = False` |
| Template tidak ditemukan runtime | `CrystalReport1.rpt` Properties → **Copy to Output Directory = Copy if newer** |
| Warna salah | Gunakan Formula di Format Data Series → Fill Color (lihat langkah 5.5 & 7.5) |

---

## ✅ CHECKLIST SELESAI

- [ ] Page Setup: A4 Landscape, Margin 1 cm
- [ ] Sections: Page Header & Report Footer **Suppressed**
- [ ] 6 Parameters dibuat di Main Report
- [ ] 3 Subreports dibuat dengan **nama persis**
- [ ] Subreport 1: Vertical Bar, 4 kategori, warna kondisional
- [ ] Subreport 2: Horizontal Bar, max 5, hijau, title pakai parameter
- [ ] Subreport 3: Line Jan–Des, future hidden, current month red marker
- [ ] Report Header: Judul 16pt, date/time, garis
- [ ] Page Footer: AgriMart kiri, Page N of M kanan
- [ ] Subreport Links: TopProdukPeriod & TrenTransaksiYear
- [ ] CrystalReport1.rpt → Copy to Output = Copy if newer
- [ ] Build 0 errors
- [ ] Test dari aplikasi: Preview, Cetak, PDF, Excel OK

---

**Selesai!** Laporan siap pakai. Kalau ada yang error, cek kolom "Troubleshooting" di atas.