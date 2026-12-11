# Crystal Reports Designer Guide — AgriMart Dashboard Admin

## Overview
Template file: **`CrystalReport1.rpt`** (or `CrystalReport2.rpt` as fallback)
Output: Single page **A4 Landscape**, margins **1 cm**

---

## Required DataSet Structure (DashboardDataSet.xsd)

| Table | Fields |
|-------|--------|
| **Summary** (Main Report) | ReportTitle, ReportDate, ReportTime, TotalItems, TopProdukPeriod, TrenTransaksiYear |
| **KondisiStokChart** (Subreport 1) | Kondisi, JumlahJenis, Urutan, WarnaHex |
| **TopProdukChart** (Subreport 2) | NamaBarang, JumlahNota, Urutan |
| **TrenTransaksiChart** (Subreport 3) | Bulan, JumlahTransaksi, Urutan, IsCurrentMonth, IsFutureMonth |

---

## Complete Report Structure

### PAGE SETUP
- Paper: **A4 Landscape** (29.7 x 21 cm)
- Margins: **1 cm** all sides (Top, Bottom, Left, Right)
- Orientation: Landscape

### SECTIONS (Section Expert)

| Section | Visible | Height (approx) | Content |
|---------|---------|-----------------|---------|
| **Report Header** | ✅ Yes | 3.5 cm | Title, date/time, separator line |
| **Page Header** | ❌ **Suppress** | — | (hidden) |
| **Details a** | ✅ Yes | 8.5 cm | Left: KondisiStokSubreport · Right: TopProdukSubreport |
| **Details b** | ✅ Yes | 7 cm | Full width: TrenTransaksiSubreport |
| **Report Footer** | ❌ **Suppress** | — | (hidden) |
| **Page Footer** | ✅ Yes | 1.5 cm | "AgriMart" left, Page N of M right |

> **How to suppress**: Right-click section → **Section Expert** → Check **Suppress (No Drill-Down)** for Page Header & Report Footer

---

## REPORT HEADER — Exact Layout

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                                                                             │
│    AGRIMART — LAPORAN DASHBOARD ADMINISTRATOR                              │
│    Segoe UI, 16 pt, Bold, Center, Color #17522C (Dark Green)              │
│                                                                             │
│    Dicetak pada: 11 Desember 2026  14:30                                    │
│    Segoe UI, 10 pt, Center, Color #405246                                  │
│    (Formula Field: {@ReportDateTime} = "{?ReportDate}  {?PrintTime}")      │
│                                                                             │
│    ──────────────────────────────────────────────────────────────────────   │
│    Thin horizontal line, Color #17522C, Width 100%, 0.5 pt                 │
│                                                                             │
└─────────────────────────────────────────────────────────────────────────────┘
```

**Objects to create in Report Header:**
1. **Text Object** (Title): `"AGRIMART — LAPORAN DASHBOARD ADMINISTRATOR"`
   - Font: Segoe UI, 16 pt, Bold, Center
   - Color: `#17522C` (RGB: 23, 82, 44)
   - Position: Top, full width

2. **Formula Field** {@ReportDateTime}:
   - Formula: `"{?ReportDate}  {?PrintTime}"`
   - Font: Segoe UI, 10 pt, Center
   - Color: `#405246` (RGB: 64, 82, 70)
   - Position: Below title, small gap

3. **Line Object** (Horizontal):
   - Full width, 0.5 pt, Color `#17522C`
   - Position: Below date/time

**Parameters needed** (Field Explorer → Parameters → New):
| Name | Type | Default |
|------|------|---------|
| ReportTitle | String | "DASHBOARD ADMIN" |
| ReportDate | String | "" |
| PrintTime | String | "" |
| TotalItems | Number | 0 |
| TopProdukPeriod | String | "30 hari terakhir" |
| TrenTransaksiYear | Number | 2026 |

---

## DETAILS a — Two Subreports Side by Side

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                                                                             │
│  ┌─────────────────────────────────┐  ┌─────────────────────────────────┐  │
│  │ KONDISI STOK BARANG             │  │ 5 PRODUK PALING SERING DIBELI   │  │
│  │ (Vertical Bar Chart)            │  │ (Horizontal Bar Chart)          │  │
│  │                                 │  │                                 │  │
│  │   Habis      ████████  3        │  │   Pupuk Urea 50 kg      ███████ 12│  │
│  │   Menipis    ██████████  7      │  │   Pupuk NPK 50 kg       ██████  10│  │
│  │   Tersedia   ██████████████  15 │  │   Insektisida Regent    █████   8 │  │
│  │   Nonaktif   ████████  2        │  │   Herbisida Roundup     ████    6 │  │
│  │                                 │  │   Benih Jagung Hibrida  ███       4 │  │
│  │   Colors:                       │  │                                 │  │
│  │   Habis:     #C64845 (Red)      │  │   Color: #226E38 (Green)        │  │
│  │   Menipis:   #B47826 (Orange)   │  │   Data labels on bars           │  │
│  │   Tersedia:  #226E38 (Green)    │  │   Max 5 items                   │  │
│  │   Nonaktif:  #646C75 (Gray)     │  │                                 │  │
│  │                                 │  │   Title includes period:        │  │
│  │   Data labels on top of bars    │  │   "5 Produk Paling Sering       │  │
│  │   Category order by Urutan      │  │    Dibeli (30 hari terakhir)"   │  │
│  └─────────────────────────────────┘  └─────────────────────────────────┘  │
│                                                                             │
└─────────────────────────────────────────────────────────────────────────────┘
```

### Subreport 1: **KondisiStokSubreport**
- **Name**: `KondisiStokSubreport` (exact match for backend binding)
- **Data Source**: `KondisiStokChart` table
- **Chart Type**: **Vertical Bar Chart** (Column)
- **Category Axis (X)**: `Kondisi` — Sort by `Urutan` ascending
- **Value Axis (Y)**: `JumlahJenis`
- **Colors** (conditional or formula):
  - Habis → `#C64845`
  - Menipis → `#B47826`
  - Tersedia → `#226E38`
  - Nonaktif → `#646C75`
- **Data Labels**: Show value on top of each bar (Font: Segoe UI 10pt Bold, Color `#17522C`)
- **Title**: "Kondisi Stok Barang" (Segoe UI 11pt Bold, `#17522C`)
- **Size**: Left 50% of Details a, height ~8 cm

### Subreport 2: **TopProdukSubreport**
- **Name**: `TopProdukSubreport` (exact match)
- **Data Source**: `TopProdukChart` table
- **Chart Type**: **Horizontal Bar Chart** (Bar)
- **Category Axis (Y)**: `NamaBarang` — Sort by `Urutan` ascending
- **Value Axis (X)**: `JumlahNota`
- **Color**: Single `#226E38` (AgriMart Green)
- **Data Labels**: Show value at end of each bar
- **Max Items**: 5 (data already limited by query)
- **Title**: Formula: `"5 Produk Paling Sering Dibeli (" + {?TopProdukPeriod} + ")"`
- **Size**: Right 50% of Details a, height ~8 cm

---

## DETAILS b — Full Width Line Chart

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                                                                             │
│  TREN TRANSAKSI 2026                                                        │
│  Segoe UI 11pt Bold, #17522C                                                │
│                                                                             │
│  15 ┤                                   ●                                   │
│     │                               ●                                       │
│  10 ┤                       ●                                               │
│     │                 ●                                                     │
│   5 ┤         ●                                                             │
│     │   ●                                                                   │
│   0 ┼───●───●───●───●───●───●───●───●───●───●───●───●───                   │
│      Jan Feb Mar Apr Mei Jun Jul Agt Sep Okt Nov Des                       │
│                                                                             │
│  Line: #17522C, Width 3pt, Markers: Circle 8pt                            │
│  Current Month (Des): Red marker #C64845, Size 10pt                       │
│  Future Months: Hidden (IsFutureMonth = True suppressed)                   │
│                                                                             │
└─────────────────────────────────────────────────────────────────────────────┘
```

### Subreport 3: **TrenTransaksiSubreport**
- **Name**: `TrenTransaksiSubreport` (exact match)
- **Data Source**: `TrenTransaksiChart` table
- **Chart Type**: **Line Chart**
- **Category Axis (X)**: `Bulan` — Sort by `Urutan` (1–12)
- **Value Axis (Y)**: `JumlahTransaksi`
- **Line**: Color `#17522C`, Width 3 pt
- **Markers**: Circle, 8 pt, Color `#17522C`, Border White 2 pt
- **Current Month Highlight**: `IsCurrentMonth = True` → Marker Red `#C64845`, Size 10 pt
- **Future Months**: **Suppress** where `IsFutureMonth = True`
  - In Select Expert: `IsFutureMonth = False` (or conditional suppression in Chart Expert)
- **Data Labels**: Show value on each point (Font: Segoe UI 9pt Bold)
- **Title**: Formula: `"Tren Transaksi " + ToText({?TrenTransaksiYear}, 0, "")`
- **Size**: Full width of Details b, height ~7 cm
- **X-Axis Labels**: "Jan", "Feb", "Mar", "Apr", "Mei", "Jun", "Jul", "Agt", "Sep", "Okt", "Nov", "Des"

---

## PAGE FOOTER

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                                                                             │
│  AgriMart                                                                  │
│  Segoe UI, 8 pt, Left, Color #646C75                                       │
│                                                                             │
│  ──────────────────────────────────────────────────────────────────────    │
│  Thin line, Color #D7EADD                                                  │
│                                                                             │
│  Halaman 1 dari 1                                                          │
│  Segoe UI, 8 pt, Right, Color #646C75                                      │
│  (Special Field: Page N of M)                                              │
│                                                                             │
└─────────────────────────────────────────────────────────────────────────────┘
```

**Objects:**
1. **Text Object**: `"AgriMart"` — Left, Segoe UI 8pt, Color `#646C75`
2. **Line**: Thin, Color `#D7EADD` (Light green-gray)
3. **Special Field**: `Page N of M` — Right, Segoe UI 8pt, Color `#646C75`

---

## SUBREPORT LINKING (Critical)

**Main Report Parameters** → **Subreport Parameters** (right-click subreport → **Change Subreport Links**)

| Main Parameter | Subreport Parameter | Subreport |
|----------------|---------------------|-----------|
| `?TopProdukPeriod` | `?TopProdukPeriod` | TopProdukSubreport |
| `?TrenTransaksiYear` | `?TrenTransaksiYear` | TrenTransaksiSubreport |

Each subreport must have its own Parameters with same names.

---

## FONTS & COLORS REFERENCE

| Element | Font | Size | Style | Color (Hex) | RGB |
|---------|------|------|-------|-------------|-----|
| Main Title | Segoe UI | 16 pt | Bold | `#17522C` | 23, 82, 44 |
| Subreport Titles | Segoe UI | 11 pt | Bold | `#17522C` | 23, 82, 44 |
| Date/Time | Segoe UI | 10 pt | Regular | `#405246` | 64, 82, 70 |
| Axis Labels | Segoe UI | 9 pt | Regular | `#405246` | 64, 82, 70 |
| Data Lables | Segoe UI | 10 pt | Bold | `#17522C` | 23, 82, 44 |
| Page Footer | Segoe UI | 8 pt | Regular | `#646C75` | 100, 108, 117 |
| Line (Header) | — | 0.5 pt | — | `#17522C` | 23, 82, 44 |
| Line (Footer) | — | 0.5 pt | — | `#D7EADD` | 215, 234, 221 |

**Chart Colors:**
| Category | Hex | RGB |
|----------|-----|-----|
| Habis | `#C64845` | 198, 72, 69 |
| Menipis | `#B47826` | 180, 120, 38 |
| Tersedia | `#226E38` | 34, 110, 56 |
| Nonaktif | `#646C75` | 100, 108, 117 |
| Line/Primary | `#17522C` | 23, 82, 44 |
| Current Month | `#C64845` | 198, 72, 69 |

---

## STEP-BY-STEP IN DESIGNER

1. **Open** `CrystalReport1.rpt` in Visual Studio (double-click)
2. **File** → **Page Setup** → A4, Landscape, Margins 1 cm all sides
3. **Report** → **Section Expert** → Check **Suppress** for Page Header & Report Footer
4. **Field Explorer** → **Parameters** → Create 6 parameters (table above)
5. **Insert** → **Subreport** → **Create with Report Wizard** ×3:
   - Name: `KondisiStokSubreport` → Data: `KondisiStokChart` → Chart: Vertical Bar
   - Name: `TopProdukSubreport` → Data: `TopProdukChart` → Chart: Horizontal Bar
   - Name: `TrenTransaksiSubreport` → Data: `TrenTransaksiChart` → Chart: Line
6. **Arrange in Details**:
   - Right-click Details → **Insert Section Below** (creates Details a & b)
   - Details a: Place KondisiStokSubreport left 50%, TopProdukSubreport right 50%
   - Details b: Place TrenTransaksiSubreport full width
7. **Report Header**: Add Text Object (Title), Formula Field {@ReportDateTime}, Line
8. **Page Footer**: Add "AgriMart" Text, Line, Special Field "Page N of M"
9. **Chart Expert** for each subreport: Configure per specs above
10. **Subreport Links**: Right-click each subreport → Change Subreport Links → Link parameters
11. **File** → **Save**
12. **Build project** → Test from app

---

## BACKEND INTEGRATION (Already Done)

**`formUtamaAdmin.vb` → `GenerateDashboardReportRpt()`**:
```vb
' Main report data
rpt.SetDataSource(ds.Tables("Summary"))

' Subreport binding by exact name
BindSubreport(rpt, "KondisiStokSubreport", ds.Tables("KondisiStokChart"))
BindSubreport(rpt, "TopProdukSubreport", ds.Tables("TopProdukChart"))
BindSubreport(rpt, "TrenTransaksiSubreport", ds.Tables("TrenTransaksiChart"))

' Parameters
rpt.SetParameterValue("ReportTitle", "DASHBOARD ADMIN")
rpt.SetParameterValue("ReportDate", Date.Today.ToString("dd MMMM yyyy", New CultureInfo("id-ID")))
rpt.SetParameterValue("PrintTime", DateTime.Now.ToString("HH:mm"))
rpt.SetParameterValue("TotalItems", totalCount)
rpt.SetParameterValue("TopProdukPeriod", periodText)  ' "7/30/90 hari terakhir"
rpt.SetParameterValue("TrenTransaksiYear", _trenTransaksiYear)
```

**`FrmDashboardReport.vb`**: Loads `DashboardReport.rpt` → Viewer with Print/PDF/Excel/Close buttons.

---

## TESTING CHECKLIST

| Test | Pass Criteria |
|------|---------------|
| Build | 0 errors |
| Login admin → Dashboard → "Cetak Diagram" | Report opens in viewer |
| Report Header | Title, date/time, line visible |
| Details a Left | Vertical bars: 4 categories, correct colors, data labels |
| Details a Right | Horizontal bars: max 5 products, green, data labels |
| Details b | Line chart Jan–Dec, future months hidden, current month red |
| Page Footer | "AgriMart" left, page number right |
| Print | Sends to printer |
| Export PDF | Valid PDF, single page A4 Landscape |
| Export Excel | Valid .xlsx |
| No cutoff | All charts fully visible, no clipping |

---

## TROUBLESHOOTING

| Issue | Fix |
|-------|-----|
| Subreport "No data" | Verify subreport name **exact match**: `KondisiStokSubreport`, `TopProdukSubreport`, `TrenTransaksiSubreport` |
| Charts overlap | Resize subreport objects in Details; use Format Object → Size |
| Future months show as zero | Select Expert on TrenTransaksiChart: `IsFutureMonth = False` |
| Parameters not passed | Create params in main AND subreports, link via Change Subreport Links |
| Template not found at runtime | `CrystalReport1.rpt` → Properties → **Copy to Output Directory = Copy if newer** |
| Colors wrong | Use conditional formatting formula: `If {KondisiStokChart.Kondisi} = "Habis" Then "#C64845" Else If...` |

---

## FILES IN PROJECT

| File | Status |
|------|--------|
| `CrystalReport1.rpt` | **Design manually** using this guide |
| `CrystalReport2.rpt` | Fallback template |
| `DashboardDataSet.xsd` | ✅ Defined (4 tables) |
| `formUtamaAdmin.vb` | ✅ Backend complete (GenerateDashboardReportRpt + BindSubreport) |
| `FrmDashboardReport.vb` | ✅ Viewer complete |
| `CRYSTAL_REPORT_DESIGNER_GUIDE.md` | This guide |

---

**Once `CrystalReport1.rpt` is designed per this spec, the feature is complete.**