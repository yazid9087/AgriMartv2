Imports System.Data
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports System.Windows.Forms.DataVisualization.Charting
Imports System.IO
Imports System.Threading
Imports System.Threading.Tasks
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.ReportSource
Imports MySql.Data.MySqlClient

Public Class formUtamaAdmin

#Region "Fields & State"

    ' Status filter state
    Private _currentStatusFilter As String = "Semua"
    Private _currentStockConditionFilter As String = "Semua"

    ' DataTable for Data Barang (loaded from database)
    Private _dtDataBarang As DataTable = Nothing

    ' DataView for filtering Data Barang grid
    Private _dvDataBarang As DataView = Nothing

    ' Dashboard chart state
    Private _topProdukPeriod As Integer = 30 ' Default 30 days
    Private _trenTransaksiYear As Integer = DateTime.Now.Year

    ' Cancellation tokens for async chart loading (stale-result prevention)
    Private _kondisiStokCts As CancellationTokenSource
    Private _topProdukCts As CancellationTokenSource
    Private _trenTransaksiCts As CancellationTokenSource

    ' Riwayat Penerimaan filter state
    Private _riwayatFilterNomor As String = ""
    Private _riwayatFilterDari As DateTime? = Nothing
    Private _riwayatFilterSampai As DateTime? = Nothing
    Private _selectedRiwayatNoPenerimaan As String = ""

#End Region

#Region "Form Lifecycle"

    Private Sub formUtamaAdmin_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        ' Ensure session is loaded
        If String.IsNullOrWhiteSpace(Database.SesiNamaPengguna) Then
            Database.MuatInfoPenggunaAktif()
        End If

        ' Initialize UI components
        InitializeDataBarangUI()
        InitializeBarangMasukUI()
        InitializeDashboardCharts()

        ' Luruskan posisi tombol & ikon sidebar
        LuruskanSidebar()

        ' Show default panel
        TampilkanPanel(pnlDashboard, btnDashboard, "Dashboard")

    End Sub

    Private Sub formUtamaAdmin_Shown(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Shown

        ' Chart controls need handle created (form shown) before rendering
        LoadAllDashboardCharts()

    End Sub

#End Region

#Region "Dashboard Initialization"

    Private Sub InitializeDashboardCharts()
        ConfigureChartKondisiStok()
        ConfigureChartTopProduk()
        ConfigureChartTrenTransaksi()
        ConfigureDashboardComboBoxes()
    End Sub

    Private Sub ConfigureChartKondisiStok()
        If chartKondisiStok Is Nothing Then Return

        chartKondisiStok.Series.Clear()
        chartKondisiStok.ChartAreas.Clear()
        chartKondisiStok.Titles.Clear()
        chartKondisiStok.Legends.Clear()

        Dim ca As New ChartArea("KondisiArea") With {.BackColor = Color.White}
        ca.AxisX.LabelStyle.Font = New Font("Segoe UI", 9)
        ca.AxisX.MajorGrid.Enabled = False
        ca.AxisX.LineColor = Color.FromArgb(207, 219, 211)
        ca.AxisX.Title = ""
        ca.AxisY.LabelStyle.Font = New Font("Segoe UI", 9)
        ca.AxisY.MajorGrid.LineColor = Color.FromArgb(237, 242, 238)
        ca.AxisY.LineColor = Color.FromArgb(207, 219, 211)
        ca.AxisY.Title = "Jumlah Jenis Barang"
        ca.AxisY.TitleFont = New Font("Segoe UI", 9, FontStyle.Bold)
        ca.AxisY.TitleForeColor = Color.FromArgb(23, 82, 44)
        ca.AxisY.Minimum = 0
        ca.AxisY.IsMarginVisible = True
        chartKondisiStok.ChartAreas.Add(ca)

        Dim series As New Series("KondisiStok") With {
            .ChartType = SeriesChartType.Column,
            .ChartArea = "KondisiArea",
            .IsValueShownAsLabel = True,
            .LabelFormat = "N0",
            .LabelForeColor = Color.FromArgb(23, 82, 44),
            .Font = New Font("Segoe UI", 10, FontStyle.Bold),
            .LabelAngle = 0
        }
        series.SmartLabelStyle.Enabled = False
        series("PointWidth") = "0.55"
        chartKondisiStok.Series.Add(series)

        Dim title As New Title("Kondisi Stok Barang", Docking.Top, New Font("Segoe UI", 11, FontStyle.Bold), Color.FromArgb(23, 82, 44)) With {
            .Name = "MainTitle",
            .Alignment = ContentAlignment.TopLeft
        }
        chartKondisiStok.Titles.Add(title)
    End Sub

    Private Sub ConfigureChartTopProduk()
        If chartTopProduk Is Nothing Then Return

        chartTopProduk.Series.Clear()
        chartTopProduk.ChartAreas.Clear()
        chartTopProduk.Titles.Clear()
        chartTopProduk.Legends.Clear()

        Dim ca As New ChartArea("TopProdukArea") With {.BackColor = Color.White}
        ca.AxisX.LabelStyle.Font = New Font("Segoe UI", 9)
        ca.AxisX.MajorGrid.Enabled = False
        ca.AxisX.LineColor = Color.FromArgb(207, 219, 211)
        ca.AxisX.Interval = 1
        ca.AxisX.IsReversed = True
        ca.AxisX.IsMarginVisible = True
        ca.AxisY.LabelStyle.Font = New Font("Segoe UI", 9)
        ca.AxisY.MajorGrid.LineColor = Color.FromArgb(237, 242, 238)
        ca.AxisY.LineColor = Color.FromArgb(207, 219, 211)
        ca.AxisY.Title = "Jumlah Nota"
        ca.AxisY.TitleFont = New Font("Segoe UI", 9, FontStyle.Bold)
        ca.AxisY.TitleForeColor = Color.FromArgb(23, 82, 44)
        ca.AxisY.Minimum = 0
        ca.AxisY.IsMarginVisible = True
        chartTopProduk.ChartAreas.Add(ca)

        Dim series As New Series("TopProduk") With {
            .ChartType = SeriesChartType.Bar,
            .ChartArea = "TopProdukArea",
            .IsValueShownAsLabel = True,
            .LabelFormat = "N0",
            .LabelForeColor = Color.FromArgb(23, 82, 44),
            .Font = New Font("Segoe UI", 10, FontStyle.Bold),
            .LabelAngle = 0
        }
        series.SmartLabelStyle.Enabled = False
        series("PointWidth") = "0.55"
        chartTopProduk.Series.Add(series)

        Dim title As New Title("5 Produk Paling Sering Dibeli (30 hari terakhir)", Docking.Top, New Font("Segoe UI", 11, FontStyle.Bold), Color.FromArgb(23, 82, 44)) With {
            .Name = "MainTitle",
            .Alignment = ContentAlignment.TopLeft
        }
        chartTopProduk.Titles.Add(title)
    End Sub

    Private Sub ConfigureChartTrenTransaksi()
        If chartTrenTransaksi Is Nothing Then Return

        chartTrenTransaksi.Series.Clear()
        chartTrenTransaksi.ChartAreas.Clear()
        chartTrenTransaksi.Titles.Clear()
        chartTrenTransaksi.Legends.Clear()

        Dim ca As New ChartArea("TrenArea") With {.BackColor = Color.White}
        ca.AxisX.LabelStyle.Font = New Font("Segoe UI", 9)
        ca.AxisX.MajorGrid.Enabled = False
        ca.AxisX.LineColor = Color.FromArgb(207, 219, 211)
        ca.AxisX.Interval = 1
        ca.AxisX.Minimum = 0.5
        ca.AxisX.Maximum = 12.5
        ca.AxisX.IsMarginVisible = False
        ca.AxisY.LabelStyle.Font = New Font("Segoe UI", 9)
        ca.AxisY.MajorGrid.LineColor = Color.FromArgb(237, 242, 238)
        ca.AxisY.LineColor = Color.FromArgb(207, 219, 211)
        ca.AxisY.Title = "Jumlah Transaksi"
        ca.AxisY.TitleFont = New Font("Segoe UI", 9, FontStyle.Bold)
        ca.AxisY.TitleForeColor = Color.FromArgb(23, 82, 44)
        ca.AxisY.Minimum = 0
        ca.AxisY.IsMarginVisible = True

        Dim bulanLabels = {"Jan", "Feb", "Mar", "Apr", "Mei", "Jun", "Jul", "Agt", "Sep", "Okt", "Nov", "Des"}
        ca.AxisX.CustomLabels.Clear()
        For m = 1 To 12
            ca.AxisX.CustomLabels.Add(m - 0.5, m + 0.5, bulanLabels(m - 1))
        Next

        chartTrenTransaksi.ChartAreas.Add(ca)

        Dim series As New Series("TrenTransaksi") With {
            .ChartType = SeriesChartType.Line,
            .ChartArea = "TrenArea",
            .BorderWidth = 3,
            .Color = Color.FromArgb(23, 82, 44),
            .MarkerStyle = MarkerStyle.Circle,
            .MarkerSize = 8,
            .MarkerColor = Color.FromArgb(23, 82, 44),
            .MarkerBorderColor = Color.White,
            .MarkerBorderWidth = 2,
            .IsValueShownAsLabel = True,
            .LabelFormat = "N0",
            .LabelForeColor = Color.FromArgb(23, 82, 44),
            .Font = New Font("Segoe UI", 9, FontStyle.Bold)
        }
        series.SmartLabelStyle.Enabled = False
        chartTrenTransaksi.Series.Add(series)

        Dim title As New Title($"Tren Transaksi {_trenTransaksiYear}", Docking.Top, New Font("Segoe UI", 11, FontStyle.Bold), Color.FromArgb(23, 82, 44)) With {
            .Name = "MainTitle",
            .Alignment = ContentAlignment.TopLeft
        }
        chartTrenTransaksi.Titles.Add(title)
    End Sub

    Private Sub ConfigureDashboardComboBoxes()
        ' cmbTopProdukPeriod - for chartTopProduk
        If cmbTopProdukPeriod IsNot Nothing Then
            RemoveHandler cmbTopProdukPeriod.SelectedIndexChanged, AddressOf cmbTopProdukPeriod_SelectedIndexChanged
            cmbTopProdukPeriod.Items.Clear()
            cmbTopProdukPeriod.Items.AddRange({"7 hari terakhir", "30 hari terakhir", "90 hari terakhir"})
            cmbTopProdukPeriod.SelectedIndex = 1 ' Default 30 hari
            cmbTopProdukPeriod.DropDownStyle = ComboBoxStyle.DropDownList
            AddHandler cmbTopProdukPeriod.SelectedIndexChanged, AddressOf cmbTopProdukPeriod_SelectedIndexChanged
        End If

        ' cmbTrenTransaksiYear - for chartTrenTransaksi (populated with current year; data years merged when loaded)
        If cmbTrenTransaksiYear IsNot Nothing Then
            RemoveHandler cmbTrenTransaksiYear.SelectedIndexChanged, AddressOf cmbTrenTransaksiYear_SelectedIndexChanged
            cmbTrenTransaksiYear.Items.Clear()
            Dim currentYear = DateTime.Now.Year
            cmbTrenTransaksiYear.Items.Add(currentYear.ToString())
            cmbTrenTransaksiYear.SelectedItem = currentYear.ToString()
            cmbTrenTransaksiYear.DropDownStyle = ComboBoxStyle.DropDownList
            AddHandler cmbTrenTransaksiYear.SelectedIndexChanged, AddressOf cmbTrenTransaksiYear_SelectedIndexChanged
        End If
    End Sub

    Private Async Function PopulateAvailableYearsAsync() As Task
        If cmbTrenTransaksiYear Is Nothing OrElse String.IsNullOrWhiteSpace(Database.ConnString) Then Return

        Dim years As New SortedSet(Of Integer)() From {DateTime.Now.Year}
        Try
            Await Task.Run(Sub()
                               Using conn As New MySqlConnection(Database.ConnString)
                                   conn.Open()
                                   Dim query = "SELECT DISTINCT YEAR(tanggal_transaksi) AS thn FROM TRANSAKSI WHERE tanggal_transaksi IS NOT NULL ORDER BY thn"
                                   Using cmd As New MySqlCommand(query, conn)
                                       Using rd = cmd.ExecuteReader()
                                           While rd.Read()
                                               If Not rd.IsDBNull(0) Then years.Add(Convert.ToInt32(rd(0)))
                                           End While
                                       End Using
                                   End Using
                               End Using
                           End Sub)
        Catch
            ' Keep current year fallback when permission denied or table empty
        End Try

        If Me.IsDisposed OrElse Not Me.IsHandleCreated Then Return

        RemoveHandler cmbTrenTransaksiYear.SelectedIndexChanged, AddressOf cmbTrenTransaksiYear_SelectedIndexChanged
        Dim selectedVal = _trenTransaksiYear.ToString()
        cmbTrenTransaksiYear.Items.Clear()
        For Each y In years
            cmbTrenTransaksiYear.Items.Add(y.ToString())
        Next
        If cmbTrenTransaksiYear.Items.Contains(selectedVal) Then
            cmbTrenTransaksiYear.SelectedItem = selectedVal
        Else
            cmbTrenTransaksiYear.SelectedItem = DateTime.Now.Year.ToString()
        End If
        AddHandler cmbTrenTransaksiYear.SelectedIndexChanged, AddressOf cmbTrenTransaksiYear_SelectedIndexChanged
    End Function

    Private Async Sub LoadAllDashboardCharts()
        Try
            If String.IsNullOrWhiteSpace(Database.ConnString) Then
                ShowChartError(chartKondisiStok, "Koneksi database belum siap. Silakan login ulang.")
                ShowChartError(chartTopProduk, "Koneksi database belum siap. Silakan login ulang.")
                ShowChartError(chartTrenTransaksi, "Koneksi database belum siap. Silakan login ulang.")
                Return
            End If

            Await PopulateAvailableYearsAsync()
            LoadKondisiStokChart()
            LoadTopProdukChart(_topProdukPeriod)
            LoadTrenTransaksiChart(_trenTransaksiYear)
        Catch ex As Exception
            ShowChartError(chartKondisiStok, "Gagal memuat dashboard: " & ex.Message)
            ShowChartError(chartTopProduk, "Gagal memuat dashboard: " & ex.Message)
            ShowChartError(chartTrenTransaksi, "Gagal memuat dashboard: " & ex.Message)
        End Try
    End Sub

    Private Sub cmbTopProdukPeriod_SelectedIndexChanged(sender As Object, e As EventArgs)
        If cmbTopProdukPeriod.SelectedIndex < 0 Then Return
        Dim selectedText = cmbTopProdukPeriod.SelectedItem.ToString()
        Dim days As Integer = 30
        If selectedText.Contains("7") Then
            days = 7
        ElseIf selectedText.Contains("90") Then
            days = 90
        End If
        If days <> _topProdukPeriod Then
            _topProdukPeriod = days
            LoadTopProdukChart(_topProdukPeriod)
        End If
    End Sub

    Private Sub cmbTrenTransaksiYear_SelectedIndexChanged(sender As Object, e As EventArgs)
        If cmbTrenTransaksiYear.SelectedIndex < 0 Then Return
        Dim year As Integer
        If Integer.TryParse(cmbTrenTransaksiYear.SelectedItem.ToString(), year) Then
            If year <> _trenTransaksiYear Then
                _trenTransaksiYear = year
                Dim mainTitle = chartTrenTransaksi?.Titles.FindByName("MainTitle")
                If mainTitle IsNot Nothing Then mainTitle.Text = $"Tren Transaksi {year}"
                LoadTrenTransaksiChart(_trenTransaksiYear)
            End If
        End If
    End Sub

#End Region

#Region "Data Barang UI Initialization"

    Private Sub InitializeDataBarangUI()
        ' Set default active status filter
        UpdateStatusFilterButtons("Semua")

        ' Set default stock condition filter
        UpdateStockConditionFilterButtons("Semua")

        ' Configure search box placeholder behavior
        txtCariDataBarang.ForeColor = Color.FromArgb(105, 124, 111)
        AddHandler txtCariDataBarang.TextChanged, AddressOf txtCariDataBarang_TextChanged

        ' Configure DataGridView
        ConfigureDataBarangGrid()

        ' Add double-click handler for editing
        AddHandler dgvDataBarang.CellDoubleClick, AddressOf dgvDataBarang_CellDoubleClick

        ' Load data from database and bind to grid
        LoadDataBarang()

        ' Populate category filters
        PopulateCategoryComboBoxes()

        ' Form panel is permanently visible - no hiding
        pnlFormEditBarang.Visible = True
        ' Ensure form panel is cleared initially
        ResetFormBarangToEditMode()
    End Sub

#End Region

#Region "Barang Masuk UI Initialization"

    Private Sub InitializeBarangMasukUI()
        ' Configure combo box
        AddHandler cmbBarangMasuk.SelectedIndexChanged, AddressOf cmbBarangMasuk_SelectedIndexChanged

        ' Configure search text box
        AddHandler txtCariBarangMasuk.TextChanged, AddressOf txtCariBarangMasuk_TextChanged

        ' Configure numeric up/down
        nudJumlahMasuk.Minimum = 1
        nudJumlahMasuk.Maximum = 1000000

        ' Configure price text box
        AddHandler txtHargaBeliMasuk.KeyPress, AddressOf txtHargaBeliMasuk_KeyPress
        AddHandler txtHargaBeliMasuk.Leave, AddressOf txtHargaBeliMasuk_Leave

        ' Configure buttons
        AddHandler btnTambahBarangMasuk.Click, AddressOf btnTambahBarangMasuk_Click
        AddHandler btnDaftarBarangBaruMasuk.Click, AddressOf btnDaftarBarangBaruMasuk_Click
        AddHandler btnSimpanMasuk.Click, AddressOf btnSimpanMasuk_Click
        AddHandler btnBatalMasuk.Click, AddressOf btnBatalMasuk_Click

        ' Configure detail grid
        ConfigureDetailBarangMasukGrid()
        AddHandler dgvDetailBarangMasuk.CellClick, AddressOf dgvDetailBarangMasuk_CellClick

        ' Configure history grid
        ConfigureRiwayatBarangMasukGrid()

        ' ========== NEW: Two-column Form Penerimaan ==========
        ' Configure category combo box
        LoadKategoriMasukComboBox()
        AddHandler cmbKategoriMasuk.SelectedIndexChanged, AddressOf cmbKategoriMasuk_SelectedIndexChanged

        ' Configure price text boxes
        AddHandler txtHargaBeliMasukForm.KeyPress, AddressOf txtHargaBeliMasukForm_KeyPress
        AddHandler txtHargaBeliMasukForm.Leave, AddressOf txtHargaBeliMasukForm_Leave
        AddHandler txtHargaJualMasukForm.KeyPress, AddressOf txtHargaJualMasukForm_KeyPress
        AddHandler txtHargaJualMasukForm.Leave, AddressOf txtHargaJualMasukForm_Leave

        ' Configure numeric up/down
        nudJumlahDiterimaForm.Minimum = 1
        nudJumlahDiterimaForm.Maximum = 1000000
        AddHandler nudJumlahDiterimaForm.ValueChanged, AddressOf nudJumlahDiterimaForm_ValueChanged

        ' Configure form buttons
        AddHandler btnSimpanPenerimaan.Click, AddressOf btnSimpanPenerimaan_Click
        AddHandler btnBatalPenerimaan.Click, AddressOf btnBatalPenerimaan_Click

        ' Configure NEW history grid
        ConfigureRiwayatPenerimaanGrid()

        ' Initialize receiving number and date
        txtNomorMasuk.Text = GenerateNomorPenerimaan()
        dtpTanggalMasuk.Value = Date.Today
        txtPetugasMasuk.Text = If(String.IsNullOrWhiteSpace(lblNamaPengguna.Text), Database.SesiNamaPengguna, lblNamaPengguna.Text)

        ' Load data from in-memory DataTable (design phase)
        LoadBarangMasukComboBox()
        LoadRiwayatBarangMasuk()

        ' Clear form
        ClearBarangMasukForm()
    End Sub

#End Region

    ' Populate category combo boxes from in-memory data
    Private Sub PopulateCategoryComboBoxes()
        If _dtDataBarang Is Nothing Then Return

        Dim categories = _dtDataBarang.AsEnumerable() _
            .Select(Function(r) r.Field(Of String)("kategori")) _
            .Distinct() _
            .OrderBy(Function(c) c) _
            .ToList()

        ' cmbFilterKategoriBarang (filter dropdown - includes "Semua kategori")
        cmbFilterKategoriBarang.BeginUpdate()
        cmbFilterKategoriBarang.Items.Clear()
        cmbFilterKategoriBarang.Items.Add("Semua kategori")
        For Each cat In categories
            cmbFilterKategoriBarang.Items.Add(cat)
        Next
        cmbFilterKategoriBarang.SelectedIndex = 0
        cmbFilterKategoriBarang.EndUpdate()

        ' cmbKategoriBarang (editor dropdown - no "Semua" option)
        cmbKategoriBarang.BeginUpdate()
        cmbKategoriBarang.Items.Clear()
        For Each cat In categories
            cmbKategoriBarang.Items.Add(cat)
        Next
        cmbKategoriBarang.EndUpdate()
    End Sub

    Private Sub ConfigureDetailBarangMasukGrid()
        With dgvDetailBarangMasuk
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 247)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(23, 82, 44)
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Padding = New Padding(12, 8, 12, 8)
            .ColumnHeadersHeight = 40
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing

            .DefaultCellStyle.BackColor = Color.White
            .DefaultCellStyle.ForeColor = Color.FromArgb(64, 82, 70)
            .DefaultCellStyle.Font = New Font("Segoe UI", 9.0F)
            .DefaultCellStyle.Padding = New Padding(12, 6, 12, 6)
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(215, 234, 220)
            .DefaultCellStyle.SelectionForeColor = Color.FromArgb(23, 82, 44)

            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 250)

            .RowTemplate.Height = 40
            .RowTemplate.MinimumHeight = 40

            .GridColor = Color.FromArgb(231, 241, 233)
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal

            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False
            .AllowUserToOrderColumns = False

            ' Column alignment and formatting
            colMasukKode.DefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            colMasukJumlah.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            colMasukJumlah.DefaultCellStyle.Format = "N0"
            colMasukHarga.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            colMasukHarga.DefaultCellStyle.Format = "N0"
            colMasukSubtotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
            colMasukSubtotal.DefaultCellStyle.Format = "N0"

            ' Action column
            colMasukHapus.Width = 90
            colMasukHapus.MinimumWidth = 90
            colMasukHapus.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
        End With
    End Sub

    Private Sub ConfigureRiwayatBarangMasukGrid()
        With dgvRiwayatBarangMasuk
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 247)
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(23, 82, 44)
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            .ColumnHeadersDefaultCellStyle.Padding = New Padding(12, 8, 12, 8)
            .ColumnHeadersHeight = 40
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing

            .DefaultCellStyle.BackColor = Color.White
            .DefaultCellStyle.ForeColor = Color.FromArgb(64, 82, 70)
            .DefaultCellStyle.Font = New Font("Segoe UI", 9.0F)
            .DefaultCellStyle.Padding = New Padding(12, 6, 12, 6)
            .DefaultCellStyle.SelectionBackColor = Color.FromArgb(215, 234, 220)
            .DefaultCellStyle.SelectionForeColor = Color.FromArgb(23, 82, 44)

            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 250)

            .RowTemplate.Height = 40
            .RowTemplate.MinimumHeight = 40

            .GridColor = Color.FromArgb(231, 241, 233)
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal

            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False
            .AllowUserToOrderColumns = False

            ' Total column formatting
            colRiwayatMasukTotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        End With
    End Sub

    Private Sub ConfigureDataBarangGrid()
        With dgvDataBarang
            ' Classic lightweight look - use system defaults, minimal custom styling
            .EnableHeadersVisualStyles = True
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Raised
            .ColumnHeadersHeight = 23
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize

            .BorderStyle = BorderStyle.Fixed3D
            .CellBorderStyle = DataGridViewCellBorderStyle.Single
            .GridColor = SystemColors.ControlDark

            .BackgroundColor = SystemColors.Window
            .DefaultCellStyle.BackColor = SystemColors.Window
            .DefaultCellStyle.ForeColor = SystemColors.WindowText
            .DefaultCellStyle.SelectionBackColor = SystemColors.Highlight
            .DefaultCellStyle.SelectionForeColor = SystemColors.HighlightText
            .DefaultCellStyle.Font = New Font("Microsoft Sans Serif", 8.25F)

            .AlternatingRowsDefaultCellStyle.BackColor = Color.Empty ' No alternating colors

            .RowTemplate.Height = 20
            .RowHeadersVisible = False
            .RowHeadersWidth = 4

            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False
            .AllowUserToOrderColumns = False

            .AutoGenerateColumns = False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .ScrollBars = ScrollBars.Both
        End With

        ' Bind designer columns to DataTable columns via DataPropertyName
        colBarangKode.DataPropertyName = "kode"
        colBarangKode.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        colBarangKode.FillWeight = 12
        colBarangKode.MinimumWidth = 85

        colBarangNama.DataPropertyName = "nama"
        colBarangNama.FillWeight = 22
        colBarangNama.MinimumWidth = 140

        colBarangKategori.DataPropertyName = "kategori"
        colBarangKategori.FillWeight = 13
        colBarangKategori.MinimumWidth = 85

        colBarangSatuan.DataPropertyName = "satuan"
        colBarangSatuan.FillWeight = 9
        colBarangSatuan.MinimumWidth = 65

        colBarangStok.DataPropertyName = "stok"
        colBarangStok.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        colBarangStok.DefaultCellStyle.Format = "N0"
        colBarangStok.DefaultCellStyle.NullValue = "—"
        colBarangStok.FillWeight = 10
        colBarangStok.MinimumWidth = 70

        colBarangKondisiStok.DataPropertyName = "kondisi_stok"
        colBarangKondisiStok.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colBarangKondisiStok.FillWeight = 13
        colBarangKondisiStok.MinimumWidth = 95

        colBarangHargaBeliTerakhir.DataPropertyName = "harga_beli_terakhir"
        colBarangHargaBeliTerakhir.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        colBarangHargaBeliTerakhir.DefaultCellStyle.Format = "N0"
        colBarangHargaBeliTerakhir.DefaultCellStyle.NullValue = "—"
        colBarangHargaBeliTerakhir.FillWeight = 13
        colBarangHargaBeliTerakhir.MinimumWidth = 100

        colBarangHargaJual.DataPropertyName = "harga_jual"
        colBarangHargaJual.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        colBarangHargaJual.DefaultCellStyle.Format = "N0"
        colBarangHargaJual.DefaultCellStyle.NullValue = "—"
        colBarangHargaJual.FillWeight = 13
        colBarangHargaJual.MinimumWidth = 100

        colBarangStatus.DataPropertyName = "status"
        colBarangStatus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colBarangStatus.FillWeight = 11
        colBarangStatus.MinimumWidth = 85

        ' Edit column (image column - no DataPropertyName)
        colBarangUbah.Width = 75
        colBarangUbah.MinimumWidth = 75
        colBarangUbah.AutoSizeMode = DataGridViewAutoSizeColumnMode.None

        ' Only essential handlers - no custom painting for performance
        AddHandler dgvDataBarang.CellClick, AddressOf dgvDataBarang_CellClick
    End Sub

    ' ========== DATA BARANG DATABASE METHODS ==========

    ' Load Data Barang from database
    Private Sub LoadDataBarang()
        Try
            Using conn As New MySqlConnection(Database.ConnString)
                conn.Open()

                Dim query As String = "
                    SELECT 
                        id_barang,
                        kode_barang AS kode,
                        nama_barang AS nama,
                        kategori,
                        satuan,
                        stok,
                        harga_beli AS harga_beli_terakhir,
                        harga_jual,
                        status_aktif
                    FROM BARANG
                    ORDER BY kode_barang"

                Using cmd As New MySqlCommand(query, conn)
                    Using da As New MySqlDataAdapter(cmd)
                        _dtDataBarang = New DataTable()
                        da.Fill(_dtDataBarang)
                    End Using
                End Using
            End Using

            ' Add computed columns
            If Not _dtDataBarang.Columns.Contains("kondisi_stok") Then
                _dtDataBarang.Columns.Add("kondisi_stok", GetType(String))
            End If
            If Not _dtDataBarang.Columns.Contains("status") Then
                _dtDataBarang.Columns.Add("status", GetType(String))
            End If

            ' Populate computed columns
            For Each row As DataRow In _dtDataBarang.Rows
                Dim statusAktif = Convert.ToBoolean(row("status_aktif"))
                Dim stok = Convert.ToInt32(row("stok"))

                row("status") = If(statusAktif, "Aktif", "Nonaktif")

                If statusAktif Then
                    If stok = 0 Then
                        row("kondisi_stok") = "Habis"
                    ElseIf stok <= 10 Then
                        row("kondisi_stok") = "Menipis"
                    Else
                        row("kondisi_stok") = "Tersedia"
                    End If
                Else
                    row("kondisi_stok") = "—"
                End If
            Next

            BindDataBarangGrid()

        Catch ex As Exception
            MessageBox.Show("Gagal memuat data barang: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            _dtDataBarang = New DataTable()
            BindDataBarangGrid()
        End Try
    End Sub

    ' Bind DataTable to DataGridView with filtering support
    Private Sub BindDataBarangGrid()
        If _dtDataBarang Is Nothing Then Return
        _dvDataBarang = New DataView(_dtDataBarang)
        dgvDataBarang.DataSource = _dvDataBarang
    End Sub

    ' Update kondisi_stok column based on stok and status values
    ' Used by Data Barang and Barang Masuk when stock/status changes
    Private Sub UpdateStockConditionColumn()
        If _dtDataBarang Is Nothing Then Return
        For Each row As DataRow In _dtDataBarang.Rows
            Dim stok = Convert.ToInt32(row("stok"))
            Dim status = row("status").ToString()
            If status = "Aktif" Then
                If stok = 0 Then
                    row("kondisi_stok") = "Habis"
                ElseIf stok <= 10 Then
                    row("kondisi_stok") = "Menipis"
                Else
                    row("kondisi_stok") = "Tersedia"
                End If
            Else
                row("kondisi_stok") = "—"
            End If
        Next
    End Sub

    ' Apply all filters to DataView
    Private Sub ApplyDataBarangFilters()
        If _dvDataBarang Is Nothing Then Return

        Dim filters As New List(Of String)()

        ' Search filter (kode or nama)
        Dim searchText = txtCariDataBarang.Text.Trim()
        If searchText.Length > 0 Then
            filters.Add($"(kode LIKE '%{searchText.Replace("'", "''")}%' OR nama LIKE '%{searchText.Replace("'", "''")}%')")
        End If

        ' Category filter
        If cmbFilterKategoriBarang.SelectedIndex > 0 Then
            Dim kategori = cmbFilterKategoriBarang.SelectedItem.ToString()
            filters.Add($"kategori = '{kategori.Replace("'", "''")}'")
        End If

        ' Status filter (Aktif/Nonaktif/Semua)
        If _currentStatusFilter <> "Semua" Then
            filters.Add($"status = '{_currentStatusFilter}'")
        End If

        ' Stock condition filter (Tersedia/Menipis/Habis/Semua)
        If _currentStockConditionFilter <> "Semua" Then
            filters.Add($"kondisi_stok = '{_currentStockConditionFilter}'")
        End If

        If filters.Count > 0 Then
            _dvDataBarang.RowFilter = String.Join(" AND ", filters)
        Else
            _dvDataBarang.RowFilter = ""
        End If
    End Sub

    Private Sub dgvDataBarang_CellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return

        Dim dgv = DirectCast(sender, DataGridView)
        Dim colName = dgv.Columns(e.ColumnIndex).Name

        ' Harga columns - format as Indonesian Rp currency
        If (colName = "colBarangHargaBeliTerakhir" OrElse colName = "colBarangHargaJual") AndAlso e.Value IsNot Nothing Then
            If Decimal.TryParse(e.Value.ToString(), Nothing) Then
                Dim val As Decimal = Convert.ToDecimal(e.Value)
                e.Value = val.ToString("C0", New Globalization.CultureInfo("id-ID"))
                e.FormattingApplied = True
            End If
        End If

        ' Stok column - format as positive number
        If colName = "colBarangStok" AndAlso e.Value IsNot Nothing Then
            If Integer.TryParse(e.Value.ToString(), Nothing) Then
                Dim stok As Integer = Convert.ToInt32(e.Value)
                If stok < 0 Then stok = 0
                e.Value = stok.ToString("N0")
            End If
        End If
    End Sub

    Private Sub dgvDataBarang_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return

        Dim dgv = DirectCast(sender, DataGridView)
        Dim colName = dgv.Columns(e.ColumnIndex).Name

        ' Edit button clicked
        If colName = "colBarangUbah" Then
            Dim kode = dgv.Rows(e.RowIndex).Cells("colBarangKode").Value
            If kode IsNot Nothing Then
                BukaFormUbahBarang(kode.ToString())
            End If
        End If
    End Sub

    Private Sub dgvDataBarang_CellDoubleClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return

        Dim dgv = DirectCast(sender, DataGridView)
        Dim kode = dgv.Rows(e.RowIndex).Cells("colBarangKode").Value
        If kode IsNot Nothing Then
            BukaFormUbahBarang(kode.ToString())
        End If
    End Sub

    ' Status Filter Buttons
    Private Sub btnFilterSemua_Click(sender As Object, e As EventArgs) Handles btnFilterSemua.Click
        UpdateStatusFilterButtons("Semua")
        _currentStatusFilter = "Semua"
        ApplyDataBarangFilters()
    End Sub

    Private Sub btnFilterAktif_Click(sender As Object, e As EventArgs) Handles btnFilterAktif.Click
        UpdateStatusFilterButtons("Aktif")
        _currentStatusFilter = "Aktif"
        ApplyDataBarangFilters()
    End Sub

    Private Sub btnFilterNonaktif_Click(sender As Object, e As EventArgs) Handles btnFilterNonaktif.Click
        UpdateStatusFilterButtons("Nonaktif")
        _currentStatusFilter = "Nonaktif"
        ApplyDataBarangFilters()
    End Sub

    Private Sub UpdateStatusFilterButtons(activeFilter As String)
        Dim activeColor = Color.FromArgb(23, 82, 44)
        Dim activeBack = Color.FromArgb(23, 82, 44)
        Dim activeHover = Color.FromArgb(43, 106, 64)
        Dim inactiveBack = Color.FromArgb(231, 241, 233)
        Dim inactiveFore = Color.FromArgb(23, 82, 44)
        Dim inactiveHover = Color.FromArgb(214, 232, 218)

        Dim buttons = {btnFilterSemua, btnFilterAktif, btnFilterNonaktif}
        Dim filters = {"Semua", "Aktif", "Nonaktif"}

        For i = 0 To 2
            Dim btn = buttons(i)
            Dim filter = filters(i)
            If filter = activeFilter Then
                btn.BackColor = activeBack
                btn.ForeColor = Color.White
                btn.FlatAppearance.MouseOverBackColor = activeHover
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(53, 120, 75)
                btn.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            Else
                btn.BackColor = inactiveBack
                btn.ForeColor = inactiveFore
                btn.FlatAppearance.MouseOverBackColor = inactiveHover
                btn.FlatAppearance.MouseDownBackColor = inactiveHover
                btn.Font = New Font("Segoe UI", 9.0F, FontStyle.Regular)
            End If
        Next
    End Sub

    ' Stock Condition Filter Buttons
    Private Sub btnFilterStokSemua_Click(sender As Object, e As EventArgs) Handles btnFilterStokSemua.Click
        UpdateStockConditionFilterButtons("Semua")
        _currentStockConditionFilter = "Semua"
        ApplyDataBarangFilters()
    End Sub

    Private Sub btnFilterTersedia_Click(sender As Object, e As EventArgs) Handles btnFilterTersedia.Click
        UpdateStockConditionFilterButtons("Tersedia")
        _currentStockConditionFilter = "Tersedia"
        ApplyDataBarangFilters()
    End Sub

    Private Sub btnFilterMenipis_Click(sender As Object, e As EventArgs) Handles btnFilterMenipis.Click
        UpdateStockConditionFilterButtons("Menipis")
        _currentStockConditionFilter = "Menipis"
        ApplyDataBarangFilters()
    End Sub

    Private Sub btnFilterHabis_Click(sender As Object, e As EventArgs) Handles btnFilterHabis.Click
        UpdateStockConditionFilterButtons("Habis")
        _currentStockConditionFilter = "Habis"
        ApplyDataBarangFilters()
    End Sub

    Private Sub UpdateStockConditionFilterButtons(activeFilter As String)
        Dim activeBack = Color.FromArgb(23, 82, 44)
        Dim activeHover = Color.FromArgb(43, 106, 64)
        Dim inactiveBack = Color.FromArgb(231, 241, 233)
        Dim inactiveFore = Color.FromArgb(23, 82, 44)
        Dim inactiveHover = Color.FromArgb(214, 232, 218)

        Dim buttons = {btnFilterStokSemua, btnFilterTersedia, btnFilterMenipis, btnFilterHabis}
        Dim filters = {"Semua", "Tersedia", "Menipis", "Habis"}

        For i = 0 To 3
            Dim btn = buttons(i)
            Dim filter = filters(i)
            If filter = activeFilter Then
                btn.BackColor = activeBack
                btn.ForeColor = Color.White
                btn.FlatAppearance.MouseOverBackColor = activeHover
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(53, 120, 75)
                btn.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
            Else
                btn.BackColor = inactiveBack
                btn.ForeColor = inactiveFore
                btn.FlatAppearance.MouseOverBackColor = inactiveHover
                btn.FlatAppearance.MouseDownBackColor = inactiveHover
                btn.Font = New Font("Segoe UI", 8.0F, FontStyle.Regular)
            End If
        Next
    End Sub

    ' Search Box
    Private Sub txtCariDataBarang_TextChanged(sender As Object, e As EventArgs)
        Dim txt = DirectCast(sender, TextBox)
        btnClearSearchBarang.Enabled = (txt.Text.Length > 0)
        ApplyDataBarangFilters()
    End Sub

    Private Sub btnClearSearchBarang_Click(sender As Object, e As EventArgs) Handles btnClearSearchBarang.Click
        txtCariDataBarang.Clear()
        btnClearSearchBarang.Enabled = False
        txtCariDataBarang.Focus()
    End Sub

    ' Category Filter
    Private Sub cmbFilterKategoriBarang_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterKategoriBarang.SelectedIndexChanged
        ApplyDataBarangFilters()
    End Sub

    ' Refresh Button
    Private Sub btnRefreshBarang_Click(sender As Object, e As EventArgs) Handles btnRefreshBarang.Click
        ' Reload data from database
        LoadDataBarang()
        PopulateCategoryComboBoxes()

        ' Reset all filters
        _currentStatusFilter = "Semua"
        UpdateStatusFilterButtons("Semua")
        _currentStockConditionFilter = "Semua"
        UpdateStockConditionFilterButtons("Semua")
        txtCariDataBarang.Clear()
        cmbFilterKategoriBarang.SelectedIndex = 0
        ApplyDataBarangFilters()
    End Sub

    Private Sub BukaFormUbahBarang(kodeBarang As String)
        ' Load data from DataTable
        If _dtDataBarang Is Nothing Then Return

        Dim rows = _dtDataBarang.Select($"kode = '{kodeBarang.Replace("'", "''")}'")
        If rows.Length = 0 Then Return

        Dim row = rows(0)
        txtKodeBarang.Text = row("kode").ToString()
        txtNamaBarang.Text = row("nama").ToString()
        cmbKategoriBarang.Text = row("kategori").ToString()
        txtSatuanBarang.Text = row("satuan").ToString()
        txtStokBarang.Text = Convert.ToInt32(row("stok")).ToString("N0")
        txtHargaBeliBarang.Text = Convert.ToDecimal(row("harga_beli_terakhir")).ToString("N0")
        txtHargaJualBarang.Text = Convert.ToDecimal(row("harga_jual")).ToString("N0")
        cmbStatusBarang.SelectedIndex = If(row("status").ToString() = "Aktif", 0, 1)

        ' Store the id_barang in Tag for save/update
        txtKodeBarang.Tag = Convert.ToInt32(row("id_barang"))

        ' Disable kode input for edit
        txtKodeBarang.ReadOnly = True
        txtKodeBarang.BackColor = Color.FromArgb(247, 250, 247)

        ' Update form title
        lblFormEditTitle.Text = "Edit Data Barang"

        ' Show Batal button in edit mode
        btnBatalBarang.Visible = True
        btnBatalBarang.Enabled = True
        btnSimpanBarang.Enabled = True

        txtNamaBarang.Focus()
    End Sub

    Private Sub btnBatalBarang_Click(sender As Object, e As EventArgs) Handles btnBatalBarang.Click
        ' Clear form but keep panel visible
        ResetFormBarangToEditMode()
    End Sub

    Private Sub ResetFormBarangToEditMode()
        ' Clear form fields
        txtKodeBarang.Clear()
        txtNamaBarang.Clear()
        cmbKategoriBarang.SelectedIndex = -1
        txtSatuanBarang.Clear()
        txtStokBarang.Clear()
        txtHargaBeliBarang.Clear()
        txtHargaJualBarang.Clear()
        cmbStatusBarang.SelectedIndex = -1

        ' Enable kode input for new entry
        txtKodeBarang.ReadOnly = False
        txtKodeBarang.BackColor = Color.White
        txtKodeBarang.Tag = Nothing

        ' Update form title
        lblFormEditTitle.Text = "Edit Data Barang"

        ' Hide Batal button when no row selected
        btnBatalBarang.Visible = False
        btnBatalBarang.Enabled = True
        btnSimpanBarang.Enabled = True

        ' Focus on first input field
        txtKodeBarang.Focus()
    End Sub

    ' CRUD Buttons (database implementation)
    Private Sub btnSimpanBarang_Click(sender As Object, e As EventArgs) Handles btnSimpanBarang.Click
        ' Validate
        If String.IsNullOrWhiteSpace(txtKodeBarang.Text) Then
            MessageBox.Show("Kode barang wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtKodeBarang.Focus()
            Return
        End If
        If String.IsNullOrWhiteSpace(txtNamaBarang.Text) Then
            MessageBox.Show("Nama barang wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNamaBarang.Focus()
            Return
        End If
        If cmbKategoriBarang.SelectedIndex < 0 Then
            MessageBox.Show("Kategori barang wajib dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbKategoriBarang.Focus()
            Return
        End If
        If String.IsNullOrWhiteSpace(txtSatuanBarang.Text) Then
            MessageBox.Show("Satuan barang wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSatuanBarang.Focus()
            Return
        End If

        ' Validate harga jual
        Dim hargaJual As Decimal = 0
        If Not Decimal.TryParse(txtHargaJualBarang.Text.Replace(".", "").Replace(",", ""), hargaJual) OrElse hargaJual < 0 Then
            MessageBox.Show("Harga jual harus berupa angka valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHargaJualBarang.Focus()
            Return
        End If

        ' Validate harga beli (read-only info, but parse if present)
        Dim hargaBeli As Decimal = 0
        If Not String.IsNullOrWhiteSpace(txtHargaBeliBarang.Text) Then
            If Not Decimal.TryParse(txtHargaBeliBarang.Text.Replace(".", "").Replace(",", ""), hargaBeli) OrElse hargaBeli < 0 Then
                MessageBox.Show("Harga beli harus berupa angka valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtHargaBeliBarang.Focus()
                Return
            End If
        End If

        ' Validate stok (read-only info, but parse if present)
        Dim stok As Integer = 0
        If Not String.IsNullOrWhiteSpace(txtStokBarang.Text) Then
            If Not Integer.TryParse(txtStokBarang.Text.Replace(".", "").Replace(",", ""), stok) OrElse stok < 0 Then
                MessageBox.Show("Stok harus berupa angka valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtStokBarang.Focus()
                Return
            End If
        End If

        ' Get barang ID from Tag (for edit mode)
        Dim barangId As Integer = 0
        Dim isEditMode As Boolean = txtKodeBarang.Tag IsNot Nothing AndAlso Integer.TryParse(txtKodeBarang.Tag.ToString(), barangId)

        Dim kodeBarang = txtKodeBarang.Text.Trim()
        Dim namaBarang = txtNamaBarang.Text.Trim()
        Dim kategori = cmbKategoriBarang.Text
        Dim satuan = txtSatuanBarang.Text.Trim()
        Dim statusAktif = If(cmbStatusBarang.SelectedIndex = 0, 1, 0)

        Try
            Using conn As New MySqlConnection(Database.ConnString)
                conn.Open()

                If isEditMode Then
                    ' UPDATE existing barang
                    Dim query As String = "
                        UPDATE BARANG SET
                            kode_barang = @kode,
                            nama_barang = @nama,
                            kategori = @kategori,
                            satuan = @satuan,
                            harga_beli = @harga_beli,
                            harga_jual = @harga_jual,
                            stok = @stok,
                            status_aktif = @status_aktif
                        WHERE id_barang = @id_barang"

                    Using cmd As New MySqlCommand(query, conn)
                        cmd.Parameters.AddWithValue("@kode", kodeBarang)
                        cmd.Parameters.AddWithValue("@nama", namaBarang)
                        cmd.Parameters.AddWithValue("@kategori", kategori)
                        cmd.Parameters.AddWithValue("@satuan", satuan)
                        cmd.Parameters.AddWithValue("@harga_beli", hargaBeli)
                        cmd.Parameters.AddWithValue("@harga_jual", hargaJual)
                        cmd.Parameters.AddWithValue("@stok", stok)
                        cmd.Parameters.AddWithValue("@status_aktif", statusAktif)
                        cmd.Parameters.AddWithValue("@id_barang", barangId)

                        Dim affected = cmd.ExecuteNonQuery()
                        If affected = 0 Then
                            MessageBox.Show("Barang tidak ditemukan atau tidak ada perubahan.", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            Return
                        End If
                    End Using

                    MessageBox.Show("Data barang berhasil diubah.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Else
                    ' INSERT new barang - check for duplicate kode first
                    Dim checkQuery As String = "SELECT COUNT(*) FROM BARANG WHERE kode_barang = @kode"
                    Using cmd As New MySqlCommand(checkQuery, conn)
                        cmd.Parameters.AddWithValue("@kode", kodeBarang)
                        Dim count = Convert.ToInt32(cmd.ExecuteScalar())
                        If count > 0 Then
                            MessageBox.Show("Kode barang sudah terdaftar. Gunakan kode lain.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                            txtKodeBarang.Focus()
                            Return
                        End If
                    End Using

                    Dim insertQuery As String = "
                        INSERT INTO BARANG (kode_barang, nama_barang, kategori, satuan, harga_beli, harga_jual, stok, status_aktif)
                        VALUES (@kode, @nama, @kategori, @satuan, @harga_beli, @harga_jual, @stok, @status_aktif)"

                    Using cmd As New MySqlCommand(insertQuery, conn)
                        cmd.Parameters.AddWithValue("@kode", kodeBarang)
                        cmd.Parameters.AddWithValue("@nama", namaBarang)
                        cmd.Parameters.AddWithValue("@kategori", kategori)
                        cmd.Parameters.AddWithValue("@satuan", satuan)
                        cmd.Parameters.AddWithValue("@harga_beli", hargaBeli)
                        cmd.Parameters.AddWithValue("@harga_jual", hargaJual)
                        cmd.Parameters.AddWithValue("@stok", stok)
                        cmd.Parameters.AddWithValue("@status_aktif", statusAktif)

                        Dim affected = cmd.ExecuteNonQuery()
                        If affected = 0 Then
                            MessageBox.Show("Gagal menambahkan barang baru.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            Return
                        End If
                    End Using

                    MessageBox.Show("Barang baru berhasil ditambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                End If
            End Using

            ' Reload data from database
            LoadDataBarang()
            PopulateCategoryComboBoxes()

            ' Also update Barang Masuk combo box data
            LoadBarangMasukComboBox()

            ' Refresh Dashboard
            RefreshDashboard()

            ResetFormBarangToEditMode()

        Catch ex As MySqlException
            If ex.Number = 1062 Then ' Duplicate entry
                MessageBox.Show("Kode barang sudah terdaftar. Gunakan kode lain.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtKodeBarang.Focus()
            Else
                MessageBox.Show("Gagal menyimpan data barang: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan data barang: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

#Region "Navigation & Panel Switching"

    Private Sub TampilkanPanel(
        panelTujuan As Panel,
        tombolAktif As Button,
        judul As String
    )

        ' Sembunyikan semua panel.
        pnlDashboard.Visible = False
        pnlDataBarang.Visible = False
        pnlBarangMasuk.Visible = False
        If pnlRiwayatPenerimaan IsNot Nothing Then pnlRiwayatPenerimaan.Visible = False

        ' Tampilkan panel yang dipilih.
        panelTujuan.Visible = True
        panelTujuan.BringToFront()

        ' Perbarui judul halaman.
        lblJudulHalaman.Text = judul

        ' Kembalikan warna semua menu.
        btnDashboard.BackColor = Color.FromArgb(23, 82, 44)
        btnDataBarang.BackColor = Color.FromArgb(23, 82, 44)
        btnBarangMasuk.BackColor = Color.FromArgb(23, 82, 44)
        If btnRiwayatPenerimaan IsNot Nothing Then btnRiwayatPenerimaan.BackColor = Color.FromArgb(23, 82, 44)

        ' Tandai menu aktif.
        tombolAktif.BackColor = Color.FromArgb(43, 106, 64)

    End Sub

#End Region

#Region "Dashboard Chart Loading"

    Private Sub SetChartStatusTitle(chart As Chart, message As String, isError As Boolean)
        If chart Is Nothing Then Return

        Dim existing = chart.Titles.FindByName("StatusTitle")
        If String.IsNullOrEmpty(message) Then
            If existing IsNot Nothing Then chart.Titles.Remove(existing)
            Return
        End If

        Dim color As Color = If(isError, Color.FromArgb(198, 72, 69), Color.FromArgb(100, 108, 117))
        If existing Is Nothing Then
            existing = New Title(message, Docking.Top, New Font("Segoe UI", 9.5F, FontStyle.Regular), color) With {
                .Name = "StatusTitle",
                .Alignment = ContentAlignment.MiddleCenter
            }
            If chart.ChartAreas.Count > 0 Then
                existing.DockedToChartArea = chart.ChartAreas(0).Name
                existing.IsDockedInsideChartArea = True
            End If
            chart.Titles.Add(existing)
        Else
            existing.Text = message
            existing.ForeColor = color
        End If
    End Sub

    Private Sub ShowChartError(chart As Chart, message As String, Optional isError As Boolean = True)
        If chart Is Nothing Then Return
        For Each s As Series In chart.Series
            s.Points.Clear()
        Next
        SetChartStatusTitle(chart, message, isError)
        chart.Invalidate()
    End Sub

    ' Chart 1: Kondisi Stok Barang (Top-Left - Vertical Column Chart)
    Private Async Sub LoadKondisiStokChart()
        If chartKondisiStok Is Nothing Then Return

        _kondisiStokCts?.Cancel()
        _kondisiStokCts = New CancellationTokenSource()
        Dim token = _kondisiStokCts.Token

        Dim habisCount = 0, menipisCount = 0, tersediaCount = 0, nonaktifCount = 0
        Dim errorMsg As String = ""

        Try
            Using conn As New MySqlConnection(Database.ConnString)
                Await conn.OpenAsync(token)

                Dim query As String = "
                    SELECT 
                        SUM(CASE WHEN status_aktif = 1 AND stok = 0 THEN 1 ELSE 0 END) AS habis,
                        SUM(CASE WHEN status_aktif = 1 AND stok > 0 AND stok <= 10 THEN 1 ELSE 0 END) AS menipis,
                        SUM(CASE WHEN status_aktif = 1 AND stok > 10 THEN 1 ELSE 0 END) AS tersedia,
                        SUM(CASE WHEN status_aktif = 0 THEN 1 ELSE 0 END) AS nonaktif
                    FROM BARANG"

                Using cmd As New MySqlCommand(query, conn)
                    Using rd = Await cmd.ExecuteReaderAsync(token)
                        If Await rd.ReadAsync(token) Then
                            habisCount = If(rd.IsDBNull(0), 0, Convert.ToInt32(rd("habis")))
                            menipisCount = If(rd.IsDBNull(1), 0, Convert.ToInt32(rd("menipis")))
                            tersediaCount = If(rd.IsDBNull(2), 0, Convert.ToInt32(rd("tersedia")))
                            nonaktifCount = If(rd.IsDBNull(3), 0, Convert.ToInt32(rd("nonaktif")))
                        End If
                    End Using
                End Using
            End Using
        Catch ex As OperationCanceledException
            Return
        Catch ex As Exception
            errorMsg = "Gagal memuat data: " & ex.Message
        End Try

        If token.IsCancellationRequested OrElse Me.IsDisposed Then Return

        If Not String.IsNullOrEmpty(errorMsg) Then
            ShowChartError(chartKondisiStok, errorMsg)
            Return
        End If

        UpdateKondisiStokChart(habisCount, menipisCount, tersediaCount, nonaktifCount)
    End Sub

    Private Sub UpdateKondisiStokChart(habisCount As Integer, menipisCount As Integer, tersediaCount As Integer, nonaktifCount As Integer)
        If chartKondisiStok Is Nothing Then Return

        Dim series = chartKondisiStok.Series("KondisiStok")
        If series Is Nothing Then Return

        SetChartStatusTitle(chartKondisiStok, Nothing, False)

        Dim labels = {"Habis", "Menipis", "Tersedia", "Nonaktif"}
        Dim values = {habisCount, menipisCount, tersediaCount, nonaktifCount}
        Dim colors = {
            Color.FromArgb(198, 72, 69),   ' Habis: #C64845
            Color.FromArgb(180, 120, 38),  ' Menipis: #B47826
            Color.FromArgb(34, 110, 56),   ' Tersedia: #226E38
            Color.FromArgb(100, 108, 117)  ' Nonaktif: #646C75
        }

        series.Points.Clear()
        Dim maxVal = 0
        For i = 0 To 3
            If values(i) > maxVal Then maxVal = values(i)
            Dim ptIndex = series.Points.AddXY(labels(i), values(i))
            Dim pt = series.Points(ptIndex)
            pt.Color = colors(i)
            pt.ToolTip = $"{labels(i)}: {values(i)} jenis barang"
            pt.Label = values(i).ToString("N0")
            If i = 0 OrElse i = 1 Then
                pt.BorderWidth = 2
                pt.BorderColor = Color.FromArgb(23, 82, 44)
                pt.Font = New Font("Segoe UI", 10, FontStyle.Bold)
            End If
        Next

        If chartKondisiStok.ChartAreas.Count > 0 Then
            chartKondisiStok.ChartAreas("KondisiArea").AxisY.Maximum = Math.Max(maxVal * 1.25, 1)
        End If

        Dim mainTitle = chartKondisiStok.Titles.FindByName("MainTitle")
        If mainTitle IsNot Nothing Then
            Dim perluDiperiksa = habisCount + menipisCount
            mainTitle.Text = $"Kondisi Stok Barang  •  Perlu diperiksa: {perluDiperiksa} jenis"
        End If

        chartKondisiStok.Invalidate()
    End Sub

    ' Chart 2: 5 Produk Paling Sering Dibeli (Top-Right - Horizontal Bar Chart)
    Private Async Sub LoadTopProdukChart(days As Integer)
        If chartTopProduk Is Nothing Then Return

        _topProdukCts?.Cancel()
        _topProdukCts = New CancellationTokenSource()
        Dim token = _topProdukCts.Token

        Dim dt As New DataTable()
        Dim hasPermission As Boolean = True
        Dim errorMsg As String = ""

        Try
            Using conn As New MySqlConnection(Database.ConnString)
                Await conn.OpenAsync(token)

                Dim startDate As DateTime = DateTime.Today.AddDays(1 - days)
                Dim endDate As DateTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1)

                Dim query As String = "
                    SELECT 
                        b.nama_barang,
                        COUNT(DISTINCT t.id_transaksi) AS jumlah_nota
                    FROM DETAIL_TRANSAKSI dt
                    INNER JOIN TRANSAKSI t ON dt.id_transaksi = t.id_transaksi
                    INNER JOIN BARANG b ON dt.id_barang = b.id_barang
                    WHERE t.tanggal_transaksi >= @startDate AND t.tanggal_transaksi <= @endDate
                    GROUP BY b.id_barang, b.nama_barang
                    ORDER BY jumlah_nota DESC, b.nama_barang ASC, b.id_barang ASC
                    LIMIT 5"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@startDate", startDate)
                    cmd.Parameters.AddWithValue("@endDate", endDate)
                    Using rd = Await cmd.ExecuteReaderAsync(token)
                        dt.Load(rd)
                    End Using
                End Using
            End Using
        Catch ex As MySqlException When ex.Number = 1142 OrElse ex.Number = 1044
            hasPermission = False
        Catch ex As OperationCanceledException
            Return
        Catch ex As Exception
            errorMsg = "Gagal memuat data: " & ex.Message
        End Try

        If token.IsCancellationRequested OrElse Me.IsDisposed Then Return

        UpdateTopProdukChart(dt, hasPermission, errorMsg, days)
    End Sub

    Private Sub UpdateTopProdukChart(dt As DataTable, hasPermission As Boolean, errorMsg As String, days As Integer)
        If chartTopProduk Is Nothing Then Return

        Dim series = chartTopProduk.Series("TopProduk")
        If series Is Nothing Then Return

        Dim periodText = "30 hari terakhir"
        If days = 7 Then periodText = "7 hari terakhir" Else If days = 90 Then periodText = "90 hari terakhir"
        Dim mainTitle = chartTopProduk.Titles.FindByName("MainTitle")
        If mainTitle IsNot Nothing Then
            mainTitle.Text = $"5 Produk Paling Sering Dibeli ({periodText})"
        End If

        If Not hasPermission Then
            ShowChartError(chartTopProduk, "Data penjualan belum dapat ditampilkan. Akses baca data transaksi diperlukan.")
            Return
        End If

        If Not String.IsNullOrEmpty(errorMsg) Then
            ShowChartError(chartTopProduk, errorMsg)
            Return
        End If

        If dt.Rows.Count = 0 Then
            ShowChartError(chartTopProduk, "Belum ada data penjualan pada periode ini.", isError:=False)
            Return
        End If

        SetChartStatusTitle(chartTopProduk, Nothing, False)
        series.Points.Clear()

        Dim maxNota = 0
        For Each row As DataRow In dt.Rows
            Dim notaCount = Convert.ToInt32(row("jumlah_nota"))
            If notaCount > maxNota Then maxNota = notaCount
        Next

        For Each row As DataRow In dt.Rows
            Dim namaBarang = row("nama_barang").ToString()
            Dim notaCount = Convert.ToInt32(row("jumlah_nota"))
            Dim ptIndex = series.Points.AddXY(namaBarang, notaCount)
            Dim pt = series.Points(ptIndex)
            pt.Color = Color.FromArgb(34, 110, 56) ' Brand green #226E38
            pt.ToolTip = $"{namaBarang}: {notaCount} nota"
            pt.Label = notaCount.ToString("N0")
        Next

        If chartTopProduk.ChartAreas.Count > 0 Then
            Dim ca = chartTopProduk.ChartAreas("TopProdukArea")
            ca.AxisX.Interval = 1
            ca.AxisY.Maximum = Math.Max(maxNota * 1.25, 1)
        End If

        chartTopProduk.Invalidate()
    End Sub

    ' Chart 3: Tren Transaksi (Bottom - Line Chart)
    Private Async Sub LoadTrenTransaksiChart(year As Integer)
        If chartTrenTransaksi Is Nothing Then Return

        _trenTransaksiCts?.Cancel()
        _trenTransaksiCts = New CancellationTokenSource()
        Dim token = _trenTransaksiCts.Token

        Dim dt As New DataTable()
        Dim hasPermission As Boolean = True
        Dim errorMsg As String = ""

        Try
            Using conn As New MySqlConnection(Database.ConnString)
                Await conn.OpenAsync(token)

                Dim query As String = "
                    SELECT 
                        MONTH(tanggal_transaksi) AS bulan,
                        COUNT(DISTINCT id_transaksi) AS jumlah_transaksi
                    FROM TRANSAKSI
                    WHERE YEAR(tanggal_transaksi) = @year
                    GROUP BY MONTH(tanggal_transaksi)
                    ORDER BY MONTH(tanggal_transaksi)"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@year", year)
                    Using rd = Await cmd.ExecuteReaderAsync(token)
                        dt.Load(rd)
                    End Using
                End Using
            End Using
        Catch ex As MySqlException When ex.Number = 1142 OrElse ex.Number = 1044
            hasPermission = False
        Catch ex As OperationCanceledException
            Return
        Catch ex As Exception
            errorMsg = "Gagal memuat data: " & ex.Message
        End Try

        If token.IsCancellationRequested OrElse Me.IsDisposed Then Return

        UpdateTrenTransaksiChart(dt, hasPermission, errorMsg, year)
    End Sub

    Private Sub UpdateTrenTransaksiChart(dt As DataTable, hasPermission As Boolean, errorMsg As String, year As Integer)
        If chartTrenTransaksi Is Nothing Then Return

        Dim series = chartTrenTransaksi.Series("TrenTransaksi")
        If series Is Nothing Then Return

        Dim mainTitle = chartTrenTransaksi.Titles.FindByName("MainTitle")
        If mainTitle IsNot Nothing Then
            mainTitle.Text = $"Tren Transaksi {year}"
        End If

        If Not hasPermission Then
            ShowChartError(chartTrenTransaksi, "Data penjualan belum dapat ditampilkan. Akses baca data transaksi diperlukan.")
            Return
        End If

        If Not String.IsNullOrEmpty(errorMsg) Then
            ShowChartError(chartTrenTransaksi, errorMsg)
            Return
        End If

        SetChartStatusTitle(chartTrenTransaksi, Nothing, False)
        series.Points.Clear()

        Dim currentMonth = DateTime.Now.Month
        Dim currentYear = DateTime.Now.Year
        Dim maxTransaksi = 0
        Dim hasAnyData = (dt.Rows.Count > 0)

        ' Build lookup for O(1) access instead of O(n) loop per month
        Dim transaksiByMonth As New Dictionary(Of Integer, Integer)
        For Each row As DataRow In dt.Rows
            Dim bulan = Convert.ToInt32(row("bulan"))
            Dim count = Convert.ToInt32(row("jumlah_transaksi"))
            transaksiByMonth(bulan) = count
            If count > maxTransaksi Then maxTransaksi = count
        Next

        For m As Integer = 1 To 12
            Dim transaksiCount = 0
            transaksiByMonth.TryGetValue(m, transaksiCount)

            Dim isFuture = (year = currentYear AndAlso m > currentMonth) OrElse (year > currentYear)
            Dim ptIndex = series.Points.AddXY(m, transaksiCount)
            Dim pt = series.Points(ptIndex)
            Dim monthName = New DateTime(year, m, 1).ToString("MMMM", New Globalization.CultureInfo("id-ID"))

            If isFuture Then
                pt.IsEmpty = True
                pt.IsValueShownAsLabel = False
                pt.ToolTip = $"{monthName} {year} (belum ada data)"
            Else
                pt.Color = Color.FromArgb(23, 82, 44)
                Dim statusText = If(year = currentYear AndAlso m = currentMonth, " (sementara)", "")
                pt.ToolTip = $"{monthName} {year}{statusText}: {transaksiCount} transaksi"
                pt.Label = transaksiCount.ToString("N0")

                If year = currentYear AndAlso m = currentMonth Then
                    pt.MarkerStyle = MarkerStyle.Circle
                    pt.MarkerSize = 10
                    pt.MarkerColor = Color.FromArgb(198, 72, 69)
                    pt.MarkerBorderColor = Color.White
                    pt.MarkerBorderWidth = 2
                End If
            End If
        Next

        If Not hasAnyData Then
            SetChartStatusTitle(chartTrenTransaksi, $"Belum ada transaksi tercatat pada tahun {year}.", False)
        End If

        If chartTrenTransaksi.ChartAreas.Count > 0 Then
            Dim ca = chartTrenTransaksi.ChartAreas("TrenArea")
            ca.AxisY.Maximum = Math.Max(maxTransaksi * 1.25, 1)
        End If

        chartTrenTransaksi.Invalidate()
    End Sub

#End Region

    ' Refresh Dashboard - called after Barang Masuk saved to update chart
    Private Sub RefreshDashboard()
        LoadAllDashboardCharts()
    End Sub

#Region "Navigation Click Handlers"

    Private Sub LuruskanSidebar()
        Dim menuButtons = {btnDashboard, btnDataBarang, btnBarangMasuk, btnRiwayatPenerimaan}
        Dim targetLeft As Integer = btnDashboard.Left
        Dim targetWidth As Integer = btnDashboard.Width
        Dim iconBoxWidth As Integer = 32 ' Kanvas seragam untuk semua ikon

        For Each btn In menuButtons
            If btn IsNot Nothing Then
                btn.Left = targetLeft
                btn.Width = targetWidth
                btn.TextAlign = ContentAlignment.MiddleLeft
                btn.ImageAlign = ContentAlignment.MiddleLeft
                btn.TextImageRelation = TextImageRelation.ImageBeforeText
                btn.Padding = New Padding(24, 0, 0, 0)
                btn.Text = "   " & btn.Text.Trim()

                ' Normalisasi lebar gambar ikon agar semua teks mulai di titik X yang sama
                If btn.Image IsNot Nothing AndAlso btn.Image.Width <> iconBoxWidth Then
                    Dim normalizedBmp As New Bitmap(iconBoxWidth, btn.Image.Height)
                    Using g As Graphics = Graphics.FromImage(normalizedBmp)
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic
                        Dim offsetX As Integer = (iconBoxWidth - btn.Image.Width) \ 2
                        g.DrawImage(btn.Image, offsetX, 0, btn.Image.Width, btn.Image.Height)
                    End Using
                    btn.Image = normalizedBmp
                End If
            End If
        Next

        ' Jika ikon/teks ternyata dibuat menggunakan PictureBox atau Label terpisah di dalam sidebar
        Dim sidebarContainer As Control = btnDashboard.Parent
        If sidebarContainer IsNot Nothing Then
            Dim sidebarPics As New List(Of PictureBox)
            For Each ctrl As Control In sidebarContainer.Controls
                Dim pb = TryCast(ctrl, PictureBox)
                If pb IsNot Nothing AndAlso pb.Top >= btnDashboard.Top AndAlso pb.Bottom <= btnRiwayatPenerimaan.Bottom + 20 Then
                    sidebarPics.Add(pb)
                End If
            Next

            If sidebarPics.Count > 1 Then
                Dim minPicX As Integer = sidebarPics.Min(Function(p) p.Left)
                For Each pb In sidebarPics
                    pb.Left = minPicX
                Next
            End If
        End If
    End Sub

    Private Sub btnDashboard_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDashboard.Click

        TampilkanPanel(pnlDashboard, btnDashboard, "Dashboard")
        LoadAllDashboardCharts()
    End Sub

    Private Sub btnDataBarang_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDataBarang.Click

        TampilkanPanel(pnlDataBarang, btnDataBarang, "Kelola Data Barang")
    End Sub

    Private Sub btnBarangMasuk_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnBarangMasuk.Click

        TampilkanPanel(pnlBarangMasuk, btnBarangMasuk, "Penerimaan Stok")
    End Sub

    Private Sub btnRiwayatPenerimaan_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnRiwayatPenerimaan.Click

        TampilkanPanel(pnlRiwayatPenerimaan, btnRiwayatPenerimaan, "Riwayat Penerimaan")
        LoadRiwayatPenerimaanGrid()
    End Sub

    ' ========== RIWAYAT PENERIMAAN EVENT HANDLERS ==========

    Private Sub btnTerapkanFilter_Click(sender As Object, e As EventArgs) Handles btnTerapkanFilter.Click
        _riwayatFilterNomor = txtCariNomor.Text.Trim()
        _riwayatFilterDari = dtpDariTanggal.Value.Date
        _riwayatFilterSampai = dtpSampaiTanggal.Value.Date

        If _riwayatFilterDari > _riwayatFilterSampai Then
            MessageBox.Show("Tanggal 'Dari' tidak boleh lebih besar dari tanggal 'Sampai'.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        LoadRiwayatPenerimaanGrid()
    End Sub

    Private Sub btnResetFilter_Click(sender As Object, e As EventArgs) Handles btnResetFilter.Click
        _riwayatFilterNomor = ""
        _riwayatFilterDari = Nothing
        _riwayatFilterSampai = Nothing
        txtCariNomor.Clear()
        dtpDariTanggal.Value = DateTime.Today
        dtpSampaiTanggal.Value = DateTime.Today
        LoadRiwayatPenerimaanGrid()
    End Sub

    Private Sub dgvRiwayatPenerimaan_SelectionChanged(sender As Object, e As EventArgs) Handles dgvRiwayatPenerimaan.SelectionChanged
        If dgvRiwayatPenerimaan.SelectedRows.Count > 0 Then
            Dim selectedRow = dgvRiwayatPenerimaan.SelectedRows(0)
            Dim noPenerimaan = selectedRow.Cells("colRiwayatNomor").Value?.ToString()
            If Not String.IsNullOrEmpty(noPenerimaan) AndAlso noPenerimaan <> _selectedRiwayatNoPenerimaan Then
                _selectedRiwayatNoPenerimaan = noPenerimaan
                LoadRiwayatDetail(noPenerimaan)
            End If
        Else
            ClearRiwayatDetail()
        End If
    End Sub

    Private Sub btnCetakRiwayat_Click(sender As Object, e As EventArgs) Handles btnCetakRiwayat.Click
        Try
            Dim rptPath As String = GenerateRiwayatPenerimaanRpt()
            If Not String.IsNullOrEmpty(rptPath) AndAlso IO.File.Exists(rptPath) Then
                Dim viewerForm As New Form() With {
                    .Text = "Laporan Riwayat Penerimaan",
                    .WindowState = FormWindowState.Maximized,
                    .StartPosition = FormStartPosition.CenterParent
                }
                Dim viewer As New CrystalDecisions.Windows.Forms.CrystalReportViewer() With {.Dock = DockStyle.Fill}
                Dim rpt As New ReportDocument()
                rpt.Load(rptPath)
                viewer.ReportSource = rpt
                viewer.Refresh()
                viewerForm.Controls.Add(viewer)
                viewerForm.ShowDialog(Me)
                rpt.Close()
                rpt.Dispose()
            Else
                MessageBox.Show("Gagal membuat file laporan.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal mencetak laporan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnCetakDashboard_Click(sender As Object, e As EventArgs) Handles btnCetakDashboard.Click
        Try
            Dim rptPath As String = GenerateDashboardReportRpt()
            If Not String.IsNullOrEmpty(rptPath) AndAlso IO.File.Exists(rptPath) Then
                Dim viewerForm As New Form() With {
                    .Text = "Laporan Dashboard Admin",
                    .WindowState = FormWindowState.Maximized,
                    .StartPosition = FormStartPosition.CenterParent
                }
                Dim viewer As New CrystalDecisions.Windows.Forms.CrystalReportViewer() With {.Dock = DockStyle.Fill}
                Dim rpt As New ReportDocument()
                rpt.Load(rptPath)
                viewer.ReportSource = rpt
                viewer.Refresh()
                viewerForm.Controls.Add(viewer)
                viewerForm.ShowDialog(Me)
                rpt.Close()
                rpt.Dispose()
            Else
                MessageBox.Show("Gagal membuat file laporan dashboard.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal mencetak laporan dashboard: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lnkKembaliDataStok_LinkClicked(
        sender As Object,
        e As LinkLabelLinkClickedEventArgs
    ) Handles lnkKembaliDataStok.LinkClicked

        TampilkanPanel(pnlDataBarang, btnDataBarang, "Kelola Data Barang")
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim result = MessageBox.Show("Keluar dari aplikasi?", "Konfirmasi Keluar", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Application.Exit()
    End Sub

#End Region

    ' ========== BARANG MASUK EVENT HANDLERS ==========

    Private Sub cmbBarangMasuk_SelectedIndexChanged(sender As Object, e As EventArgs)
        lblInfoBarangDiterima.ForeColor = Color.FromArgb(105, 124, 111)

        If cmbBarangMasuk.SelectedIndex >= 0 Then
            Dim stok = GetSelectedBarangStok()
            Dim satuan = GetSelectedBarangSatuan()
            Dim hargaBeliTerakhir = GetSelectedBarangHargaBeliTerakhir()

            If stok >= 0 Then
                Dim hargaFormatted As String = If(hargaBeliTerakhir > 0, hargaBeliTerakhir.ToString("C0", New Globalization.CultureInfo("id-ID")), "—")
                lblInfoBarangDiterima.Text = $"Satuan: {satuan}     |     Stok saat ini: {stok:N0}     |     Harga Beli Terakhir: {hargaFormatted}"
            Else
                lblInfoBarangDiterima.Text = "Satuan: —     |     Stok saat ini: —     |     Harga Beli Terakhir: —"
            End If
        Else
            lblInfoBarangDiterima.Text = "Satuan: —     |     Stok saat ini: —     |     Harga Beli Terakhir: —"
        End If
    End Sub

    Private Sub txtCariBarangMasuk_TextChanged(sender As Object, e As EventArgs)
        Dim searchText = txtCariBarangMasuk.Text.Trim()
        LoadBarangMasukComboBox(searchText)

        ' Check if search matches inactive products (when no active matches)
        If Not String.IsNullOrWhiteSpace(searchText) AndAlso _dtDataBarang IsNot Nothing Then
            Dim safeFilter = searchText.Replace("'", "''")
            Dim inactiveFilter = $"status = 'Nonaktif' AND (kode LIKE '%{safeFilter}%' OR nama LIKE '%{safeFilter}%')"
            Dim inactiveRows = _dtDataBarang.Select(inactiveFilter)

            Dim activeFilter = $"status = 'Aktif' AND (kode LIKE '%{safeFilter}%' OR nama LIKE '%{safeFilter}%')"
            Dim activeRows = _dtDataBarang.Select(activeFilter)

            If inactiveRows.Length > 0 AndAlso activeRows.Length = 0 Then
                Dim nama = inactiveRows(0)("nama").ToString()
                lblInfoBarangDiterima.Text = $"⚠ Barang ""{nama}"" status Nonaktif. Aktifkan di Data Barang untuk menerima stok."
                lblInfoBarangDiterima.ForeColor = Color.FromArgb(170, 66, 49)
            ElseIf activeRows.Length > 0 Then
                lblInfoBarangDiterima.ForeColor = Color.FromArgb(105, 124, 111)
            End If
        End If
    End Sub

    Private Sub btnDaftarBarangBaruMasuk_Click(sender As Object, e As EventArgs)
        ' Show in-panel registration form for new product (stays in Barang Masuk)
        TutupFormDaftarBarangMasuk() ' Reset form first
        TampilkanFormDaftarBarangMasuk(True)

        ' Populate category combo box
        PopulateKategoriBarangMasukComboBox()

        ' Set default status to Aktif
        If cmbStatusBarangMasuk IsNot Nothing Then cmbStatusBarangMasuk.SelectedIndex = 0

        ' Focus on kode field
        If txtKodeBarangMasuk IsNot Nothing Then txtKodeBarangMasuk.Focus()
    End Sub

    ' ========== IN-PANEL PRODUCT REGISTRATION (BARANG MASUK) ==========

    Private Sub TampilkanFormDaftarBarangMasuk(show As Boolean)
        If pnlFormDaftarBarangMasuk Is Nothing OrElse tlpBarangMasukContainer Is Nothing Then Return
        If show Then
            pnlFormDaftarBarangMasuk.Visible = True
            tlpBarangMasukContainer.ColumnStyles(1).SizeType = SizeType.Absolute
            tlpBarangMasukContainer.ColumnStyles(1).Width = 380
        Else
            pnlFormDaftarBarangMasuk.Visible = False
            tlpBarangMasukContainer.ColumnStyles(1).SizeType = SizeType.Absolute
            tlpBarangMasukContainer.ColumnStyles(1).Width = 0
        End If
    End Sub

    Private Sub TutupFormDaftarBarangMasuk()
        TampilkanFormDaftarBarangMasuk(False)
        ' Reset form fields
        If txtKodeBarangMasuk IsNot Nothing Then txtKodeBarangMasuk.Clear()
        If txtNamaBarangMasuk IsNot Nothing Then txtNamaBarangMasuk.Clear()
        If cmbKategoriBarangMasuk IsNot Nothing Then cmbKategoriBarangMasuk.SelectedIndex = -1
        If txtSatuanBarangMasuk IsNot Nothing Then txtSatuanBarangMasuk.Clear()
        If txtHargaBeliBarangMasuk IsNot Nothing Then txtHargaBeliBarangMasuk.Clear()
        If txtHargaJualBarangMasuk IsNot Nothing Then txtHargaJualBarangMasuk.Clear()
        If cmbStatusBarangMasuk IsNot Nothing Then cmbStatusBarangMasuk.SelectedIndex = 0
        If txtKodeBarangMasuk IsNot Nothing Then
            txtKodeBarangMasuk.ReadOnly = False
            txtKodeBarangMasuk.BackColor = Color.White
        End If
    End Sub

    Private Sub PopulateKategoriBarangMasukComboBox()
        If _dtDataBarang Is Nothing Then Return
        If cmbKategoriBarangMasuk Is Nothing Then Return

        Dim categories = _dtDataBarang.AsEnumerable() _
            .Select(Function(r) r.Field(Of String)("kategori")) _
            .Distinct() _
            .OrderBy(Function(c) c) _
            .ToList()

        cmbKategoriBarangMasuk.BeginUpdate()
        cmbKategoriBarangMasuk.Items.Clear()
        For Each cat In categories
            cmbKategoriBarangMasuk.Items.Add(cat)
        Next
        cmbKategoriBarangMasuk.EndUpdate()
    End Sub

    Private Sub btnBatalDaftarBarangMasuk_Click(sender As Object, e As EventArgs) Handles btnBatalDaftarBarangMasuk.Click
        TutupFormDaftarBarangMasuk()
    End Sub

    Private Sub btnSimpanDaftarBarangMasuk_Click(sender As Object, e As EventArgs) Handles btnSimpanDaftarBarangMasuk.Click
        ' Validate controls exist
        If txtKodeBarangMasuk Is Nothing OrElse txtNamaBarangMasuk Is Nothing OrElse cmbKategoriBarangMasuk Is Nothing OrElse txtSatuanBarangMasuk Is Nothing OrElse txtHargaBeliBarangMasuk Is Nothing OrElse txtHargaJualBarangMasuk Is Nothing OrElse cmbStatusBarangMasuk Is Nothing Then
            MessageBox.Show("Form pendaftaran belum siap. Tutup dan buka lagi panel Barang Masuk.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Validate required fields
        If String.IsNullOrWhiteSpace(txtKodeBarangMasuk.Text) Then
            MessageBox.Show("Kode barang wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtKodeBarangMasuk.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtNamaBarangMasuk.Text) Then
            MessageBox.Show("Nama barang wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNamaBarangMasuk.Focus()
            Return
        End If

        If cmbKategoriBarangMasuk.SelectedIndex < 0 Then
            MessageBox.Show("Kategori barang wajib dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbKategoriBarangMasuk.Focus()
            Return
        End If

        If String.IsNullOrWhiteSpace(txtSatuanBarangMasuk.Text) Then
            MessageBox.Show("Satuan barang wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSatuanBarangMasuk.Focus()
            Return
        End If

        ' Validate harga beli
        Dim hargaBeli As Decimal = 0
        If Not Decimal.TryParse(txtHargaBeliBarangMasuk.Text.Replace(".", "").Replace(",", ""), hargaBeli) OrElse hargaBeli < 0 Then
            MessageBox.Show("Harga beli per unit wajib diisi dan harus berupa angka valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHargaBeliBarangMasuk.Focus()
            Return
        End If

        ' Validate harga jual
        Dim hargaJual As Decimal = 0
        If Not Decimal.TryParse(txtHargaJualBarangMasuk.Text.Replace(".", "").Replace(",", ""), hargaJual) OrElse hargaJual < 0 Then
            MessageBox.Show("Harga jual harus berupa angka valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHargaJualBarangMasuk.Focus()
            Return
        End If

        ' Check for duplicate kode in _dtDataBarang
        Dim kodeBarang = txtKodeBarangMasuk.Text.Trim()
        If _dtDataBarang IsNot Nothing Then
            For Each row As DataRow In _dtDataBarang.Rows
                If row("kode").ToString().Equals(kodeBarang, StringComparison.OrdinalIgnoreCase) Then
                    MessageBox.Show("Kode barang sudah terdaftar. Gunakan kode lain.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                    txtKodeBarangMasuk.Focus()
                    Return
                End If
            Next
        End If

        ' Also check database for duplicate kode
        Try
            Using conn As New MySqlConnection(Database.ConnString)
                conn.Open()
                Dim checkQuery As String = "SELECT COUNT(*) FROM BARANG WHERE kode_barang = @kode"
                Using cmd As New MySqlCommand(checkQuery, conn)
                    cmd.Parameters.AddWithValue("@kode", kodeBarang)
                    Dim count = Convert.ToInt32(cmd.ExecuteScalar())
                    If count > 0 Then
                        MessageBox.Show("Kode barang sudah terdaftar. Gunakan kode lain.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                        txtKodeBarangMasuk.Focus()
                        Return
                    End If
                End Using

                ' Insert new barang into database (stok = 0 for new product registration)
                Dim statusAktif = If(cmbStatusBarangMasuk.SelectedIndex = 0, 1, 0)
                Dim insertQuery As String = "
                    INSERT INTO BARANG (kode_barang, nama_barang, kategori, satuan, harga_beli, harga_jual, stok, status_aktif)
                    VALUES (@kode, @nama, @kategori, @satuan, @harga_beli, @harga_jual, 0, @status_aktif)"

                Using cmd As New MySqlCommand(insertQuery, conn)
                    cmd.Parameters.AddWithValue("@kode", kodeBarang)
                    cmd.Parameters.AddWithValue("@nama", txtNamaBarangMasuk.Text.Trim())
                    cmd.Parameters.AddWithValue("@kategori", cmbKategoriBarangMasuk.Text)
                    cmd.Parameters.AddWithValue("@satuan", txtSatuanBarangMasuk.Text.Trim())
                    cmd.Parameters.AddWithValue("@harga_beli", hargaBeli)
                    cmd.Parameters.AddWithValue("@harga_jual", hargaJual)
                    cmd.Parameters.AddWithValue("@status_aktif", statusAktif)

                    Dim affected = cmd.ExecuteNonQuery()
                    If affected = 0 Then
                        MessageBox.Show("Gagal mendaftarkan barang baru.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                        Return
                    End If
                End Using
            End Using

            ' Reload data from database
            LoadDataBarang()
            PopulateCategoryComboBoxes()
            PopulateKategoriBarangMasukComboBox()

            ' Refresh the Barang Masuk combo box and auto-select the new product
            Dim currentSearch As String = ""
            If txtCariBarangMasuk IsNot Nothing Then currentSearch = txtCariBarangMasuk.Text.Trim()
            LoadBarangMasukComboBox(currentSearch)

            ' Auto-select the new product in cmbBarangMasuk (find by kode since we don't have the new ID)
            If cmbBarangMasuk IsNot Nothing Then
                For i As Integer = 0 To cmbBarangMasuk.Items.Count - 1
                    Dim item = TryCast(cmbBarangMasuk.Items(i), BarangComboItem)
                    If item IsNot Nothing AndAlso item.Kode.Equals(kodeBarang, StringComparison.OrdinalIgnoreCase) Then
                        cmbBarangMasuk.SelectedIndex = i
                        Exit For
                    End If
                Next
            End If

            ' Close registration form, focus on quantity for immediate entry
            TutupFormDaftarBarangMasuk()

            ' Trigger the SelectedIndexChanged to update info label
            If cmbBarangMasuk IsNot Nothing AndAlso cmbBarangMasuk.SelectedIndex >= 0 Then
                cmbBarangMasuk_SelectedIndexChanged(cmbBarangMasuk, EventArgs.Empty)
            End If

            ' Pre-fill harga beli in reception entry with registered purchase price
            If txtHargaBeliMasuk IsNot Nothing AndAlso hargaBeli > 0 Then
                txtHargaBeliMasuk.Text = hargaBeli.ToString("N0", New Globalization.CultureInfo("id-ID"))
            End If

            If nudJumlahMasuk IsNot Nothing Then nudJumlahMasuk.Focus()
            MessageBox.Show("Barang berhasil didaftarkan. Harga beli telah diisi otomatis. Masukkan jumlah lalu klik + Tambahkan.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As MySqlException
            If ex.Number = 1062 Then ' Duplicate entry
                MessageBox.Show("Kode barang sudah terdaftar. Gunakan kode lain.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                txtKodeBarangMasuk.Focus()
            Else
                MessageBox.Show("Gagal mendaftarkan barang: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal mendaftarkan barang: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub txtHargaBeliMasuk_KeyPress(sender As Object, e As KeyPressEventArgs)
        ' Only allow digits, backspace, and decimal separator
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtHargaBeliMasuk_Leave(sender As Object, e As EventArgs)
        ' Format as number with thousands separator
        If Decimal.TryParse(txtHargaBeliMasuk.Text, Nothing) Then
            txtHargaBeliMasuk.Text = FormatNumber(txtHargaBeliMasuk.Text, 0, TriState.False, TriState.False, TriState.False)
        End If
    End Sub

    Private Sub btnTambahBarangMasuk_Click(sender As Object, e As EventArgs)
        ' Validate selection
        If cmbBarangMasuk.SelectedIndex < 0 Then
            MessageBox.Show("Pilih barang terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbBarangMasuk.Focus()
            Return
        End If

        ' Validate quantity
        Dim jumlah As Integer = CInt(nudJumlahMasuk.Value)
        If jumlah <= 0 Then
            MessageBox.Show("Jumlah diterima minimal 1.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            nudJumlahMasuk.Focus()
            Return
        End If

        ' Validate price
        Dim hargaBeli As Decimal = 0
        If Not Decimal.TryParse(txtHargaBeliMasuk.Text.Replace(".", "").Replace(",", ""), hargaBeli) OrElse hargaBeli <= 0 Then
            MessageBox.Show("Harga beli per unit wajib diisi dan harus lebih dari 0.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHargaBeliMasuk.Focus()
            Return
        End If

        ' Get selected barang ID
        Dim barangId = GetSelectedBarangId()
        If barangId = 0 Then
            MessageBox.Show("Data barang tidak valid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        ' Check if item already in detail grid
        Dim kodeBarang = GetSelectedBarangKode()
        For Each row As DataGridViewRow In dgvDetailBarangMasuk.Rows
            Dim cellValue = row.Cells("colMasukKode").Value
            If cellValue IsNot Nothing AndAlso cellValue.ToString() = kodeBarang Then
                Dim result = MessageBox.Show("Barang ini sudah ada dalam daftar penerimaan. Tambahkan jumlah ke baris yang ada?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                If result = DialogResult.Yes Then
                    Dim existingJumlah = CInt(row.Cells("colMasukJumlah").Value)
                    Dim newJumlah = existingJumlah + jumlah
                    row.Cells("colMasukJumlah").Value = newJumlah
                    row.Cells("colMasukHarga").Value = hargaBeli
                    row.Cells("colMasukSubtotal").Value = newJumlah * hargaBeli
                    UpdateTotalBarangMasuk()

                    cmbBarangMasuk.SelectedIndex = -1
                    nudJumlahMasuk.Value = 1
                    txtHargaBeliMasuk.Clear()
                    lblInfoBarangDiterima.Text = "Satuan: —     |     Stok saat ini: —     |     Harga Beli Terakhir: —"
                End If
                Return
            End If
        Next

        ' Add new row
        Dim subtotal = jumlah * hargaBeli
        Dim rowIndex = dgvDetailBarangMasuk.Rows.Add()
        Dim newRow = dgvDetailBarangMasuk.Rows(rowIndex)
        newRow.Cells("colMasukKode").Value = kodeBarang
        newRow.Cells("colMasukKode").Tag = barangId ' Store barang ID for save
        newRow.Cells("colMasukNama").Value = GetSelectedBarangNama()
        newRow.Cells("colMasukJumlah").Value = jumlah
        newRow.Cells("colMasukHarga").Value = hargaBeli
        newRow.Cells("colMasukSubtotal").Value = subtotal

        UpdateTotalBarangMasuk()

        ' Reset input fields
        cmbBarangMasuk.SelectedIndex = -1
        nudJumlahMasuk.Value = 1
        txtHargaBeliMasuk.Clear()
        lblInfoBarangDiterima.Text = "Satuan: —     |     Stok saat ini: —     |     Harga Beli Terakhir: —"
    End Sub

    Private Sub dgvDetailBarangMasuk_CellClick(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 Then Return

        Dim dgv = DirectCast(sender, DataGridView)
        Dim colName = dgv.Columns(e.ColumnIndex).Name

        ' Hapus (Keluarkan) button clicked
        If colName = "colMasukHapus" Then
            Dim result = MessageBox.Show("Keluarkan barang ini dari daftar penerimaan?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result = DialogResult.Yes Then
                dgv.Rows.RemoveAt(e.RowIndex)
                UpdateTotalBarangMasuk()
            End If
        End If
    End Sub

    Private Sub btnBatalMasuk_Click(sender As Object, e As EventArgs)
        Dim result = MessageBox.Show("Batalkan penerimaan ini? Data yang belum disimpan akan hilang.", "Konfirmasi Batal", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            ClearBarangMasukForm()
            txtNomorMasuk.Text = GenerateNomorPenerimaan()
            dtpTanggalMasuk.Value = Date.Today
        End If
    End Sub

    Private Sub UpdateTotalBarangMasuk()
        Dim total As Decimal = 0
        For Each row As DataGridViewRow In dgvDetailBarangMasuk.Rows
            Dim subtotal As Decimal = 0
            Dim cellValue = row.Cells("colMasukSubtotal").Value
            If cellValue IsNot Nothing AndAlso Decimal.TryParse(cellValue.ToString(), subtotal) Then
                total += subtotal
            End If
        Next
        lblNominalBarangMasuk.Text = total.ToString("C0", New Globalization.CultureInfo("id-ID"))
    End Sub

    Private Sub ClearBarangMasukForm()
        txtCariBarangMasuk.Clear()
        cmbBarangMasuk.SelectedIndex = -1
        nudJumlahMasuk.Value = 1
        txtHargaBeliMasuk.Clear()
        lblInfoBarangDiterima.Text = "Satuan: —     |     Stok saat ini: —     |     Harga Beli Terakhir: —"
        dgvDetailBarangMasuk.Rows.Clear()
        lblNominalBarangMasuk.Text = "Rp —"
    End Sub

    Private Sub AddRiwayatBarangMasuk()
        Dim total As Decimal = 0
        Dim totalUnit As Integer = 0
        For Each row As DataGridViewRow In dgvDetailBarangMasuk.Rows
            Dim subtotal As Decimal = 0
            Dim cellValue = row.Cells("colMasukSubtotal").Value
            If cellValue IsNot Nothing AndAlso Decimal.TryParse(cellValue.ToString(), subtotal) Then
                total += subtotal
            End If
            Dim qty As Integer = 0
            Dim qtyValue = row.Cells("colMasukJumlah").Value
            If qtyValue IsNot Nothing AndAlso Integer.TryParse(qtyValue.ToString(), qty) Then
                totalUnit += qty
            End If
        Next

        Dim totalFormatted = total.ToString("C0", New Globalization.CultureInfo("id-ID"))
        Dim tanggalText = dtpTanggalMasuk.Value.ToString("dd/MM/yyyy")

        Dim rowIndex = dgvRiwayatBarangMasuk.Rows.Add()
        Dim newRow = dgvRiwayatBarangMasuk.Rows(rowIndex)
        newRow.Cells("colRiwayatMasukNomor").Value = txtNomorMasuk.Text
        newRow.Cells("colRiwayatMasukTanggal").Value = tanggalText
        newRow.Cells("colRiwayatMasukPetugas").Value = txtPetugasMasuk.Text
        newRow.Cells("colRiwayatMasukTotal").Value = totalFormatted
    End Sub

#Region "Barang Masuk Database Methods"

    ' Load active products into cmbBarangMasuk combo box from database-loaded DataTable
    ' Optional searchFilter parameter filters by kode or nama (case-insensitive)
    Private Sub LoadBarangMasukComboBox(Optional searchFilter As String = "")
        ' Ensure data is loaded from database
        If _dtDataBarang Is Nothing Then LoadDataBarang()

        cmbBarangMasuk.BeginUpdate()
        cmbBarangMasuk.DataSource = Nothing
        cmbBarangMasuk.Items.Clear()

        Dim filter = "status = 'Aktif'"
        If Not String.IsNullOrWhiteSpace(searchFilter) Then
            Dim safeFilter = searchFilter.Replace("'", "''")
            filter &= $" AND (kode LIKE '%{safeFilter}%' OR nama LIKE '%{safeFilter}%')"
        End If

        Dim activeRows = _dtDataBarang.Select(filter)
        If activeRows.Length > 0 Then
            Dim displayList As New List(Of BarangComboItem)()
            For Each row As DataRow In activeRows
                Dim item As New BarangComboItem() With {
                    .IdBarang = Convert.ToInt32(row("id_barang")),
                    .Kode = row("kode").ToString(),
                    .Nama = row("nama").ToString(),
                    .Satuan = row("satuan").ToString(),
                    .Stok = Convert.ToInt32(row("stok")),
                    .HargaBeliTerakhir = Convert.ToDecimal(row("harga_beli_terakhir"))
                }
                displayList.Add(item)
            Next

            cmbBarangMasuk.DataSource = displayList
            cmbBarangMasuk.DisplayMember = "DisplayText"
            cmbBarangMasuk.ValueMember = "IdBarang"
            cmbBarangMasuk.SelectedIndex = -1
        End If

        cmbBarangMasuk.EndUpdate()
    End Sub

    ' Load receiving history into dgvRiwayatBarangMasuk from database
    Private Sub LoadRiwayatBarangMasuk()
        Try
            Using conn As New MySqlConnection(Database.ConnString)
                conn.Open()

                Dim query As String = "
                    SELECT 
                        bm.no_penerimaan,
                        bm.tanggal_masuk,
                        p.nama_pengguna AS petugas,
                        SUM(dbm.jumlah * dbm.harga_beli) AS total_nilai
                    FROM BARANG_MASUK bm
                    JOIN PENGGUNA p ON p.id_pengguna = bm.id_pengguna
                    JOIN DETAIL_BARANG_MASUK dbm ON dbm.id_barang_masuk = bm.id_barang_masuk
                    GROUP BY bm.id_barang_masuk, bm.no_penerimaan, bm.tanggal_masuk, p.nama_pengguna
                    ORDER BY bm.tanggal_masuk DESC, bm.id_barang_masuk DESC"

                Using cmd As New MySqlCommand(query, conn)
                    Using da As New MySqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        da.Fill(dt)

                        dgvRiwayatBarangMasuk.Rows.Clear()
                        For Each row As DataRow In dt.Rows
                            Dim noPenerimaan = row("no_penerimaan").ToString()
                            Dim tanggal = Convert.ToDateTime(row("tanggal_masuk")).ToString("dd/MM/yyyy")
                            Dim petugas = row("petugas").ToString()
                            Dim totalNilai = Convert.ToDecimal(row("total_nilai"))
                            Dim totalFormatted = totalNilai.ToString("C0", New Globalization.CultureInfo("id-ID"))

                            dgvRiwayatBarangMasuk.Rows.Add(noPenerimaan, tanggal, petugas, totalFormatted)
                        Next
                    End Using
                End Using
            End Using
        Catch ex As Exception
            ' Silent fail - keep empty grid
            dgvRiwayatBarangMasuk.Rows.Clear()
        End Try
    End Sub

    ' Generate next sequential receiving number from database
    Private Function GenerateNomorPenerimaan() As String
        Dim prefix = "BM-" & Date.Today.ToString("yyyyMMdd") & "-"
        Dim nextSeq As Integer = 1

        Try
            Using conn As New MySqlConnection(Database.ConnString)
                conn.Open()
                Dim query As String = "
                    SELECT MAX(CAST(SUBSTRING_INDEX(no_penerimaan, '-', -1) AS UNSIGNED))
                    FROM BARANG_MASUK
                    WHERE no_penerimaan LIKE @prefix"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@prefix", prefix & "%")
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not IsDBNull(result) Then
                        nextSeq = Convert.ToInt32(result) + 1
                    End If
                End Using
            End Using
        Catch ex As Exception
            ' Fallback to timestamp-based suffix if DB unavailable
            nextSeq = CInt(DateTime.Now.Ticks Mod 1000)
        End Try

        Return prefix & nextSeq.ToString("000")
    End Function

    ' Get selected barang ID from combo box
    Private Function GetSelectedBarangId() As Integer
        If cmbBarangMasuk.SelectedValue IsNot Nothing AndAlso Integer.TryParse(cmbBarangMasuk.SelectedValue.ToString(), Nothing) Then
            Return Convert.ToInt32(cmbBarangMasuk.SelectedValue)
        End If
        Return 0
    End Function

    ' Get selected barang kode from combo box (via database-loaded DataTable)
    Private Function GetSelectedBarangKode() As String
        Dim id = GetSelectedBarangId()
        If id > 0 AndAlso _dtDataBarang IsNot Nothing Then
            For Each row As DataRow In _dtDataBarang.Rows
                If Convert.ToInt32(row("id_barang")) = id Then
                    Return row("kode").ToString()
                End If
            Next
        End If
        Return ""
    End Function

    ' Get selected barang nama from combo box (via database-loaded DataTable)
    Private Function GetSelectedBarangNama() As String
        Dim id = GetSelectedBarangId()
        If id > 0 AndAlso _dtDataBarang IsNot Nothing Then
            For Each row As DataRow In _dtDataBarang.Rows
                If Convert.ToInt32(row("id_barang")) = id Then
                    Return row("nama").ToString()
                End If
            Next
        End If
        Return ""
    End Function

    ' Get selected barang satuan from combo box (via database-loaded DataTable)
    Private Function GetSelectedBarangSatuan() As String
        Dim id = GetSelectedBarangId()
        If id > 0 AndAlso _dtDataBarang IsNot Nothing Then
            For Each row As DataRow In _dtDataBarang.Rows
                If Convert.ToInt32(row("id_barang")) = id Then
                    Return row("satuan").ToString()
                End If
            Next
        End If
        Return ""
    End Function

    ' Get selected barang stok from combo box (via database-loaded DataTable)
    Private Function GetSelectedBarangStok() As Integer
        Dim id = GetSelectedBarangId()
        If id > 0 AndAlso _dtDataBarang IsNot Nothing Then
            For Each row As DataRow In _dtDataBarang.Rows
                If Convert.ToInt32(row("id_barang")) = id Then
                    Return Convert.ToInt32(row("stok"))
                End If
            Next
        End If
        Return 0
    End Function

    ' Get selected barang harga beli terakhir from combo box (via database-loaded DataTable)
    Private Function GetSelectedBarangHargaBeliTerakhir() As Decimal
        Dim id = GetSelectedBarangId()
        If id > 0 AndAlso _dtDataBarang IsNot Nothing Then
            For Each row As DataRow In _dtDataBarang.Rows
                If Convert.ToInt32(row("id_barang")) = id Then
                    Return Convert.ToDecimal(row("harga_beli_terakhir"))
                End If
            Next
        End If
        Return 0D
    End Function

    ' Save penerimaan (design phase - in-memory only)
    Private Sub btnSimpanMasuk_Click(sender As Object, e As EventArgs)
        ' Guard against double-submit
        btnSimpanMasuk.Enabled = False
        Try
            ' Validate header
            If String.IsNullOrWhiteSpace(txtNomorMasuk.Text) Then
                MessageBox.Show("Nomor penerimaan tidak valid.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Validate detail
            If dgvDetailBarangMasuk.Rows.Count = 0 Then
                MessageBox.Show("Belum ada barang yang diterima. Tambahkan barang terlebih dahulu.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' Calculate total
            Dim totalNilai As Decimal = 0
            For Each row As DataGridViewRow In dgvDetailBarangMasuk.Rows
                Dim subtotal As Decimal = 0
                Dim cellValue = row.Cells("colMasukSubtotal").Value
                If cellValue IsNot Nothing AndAlso Decimal.TryParse(cellValue.ToString(), subtotal) Then
                    totalNilai += subtotal
                End If
            Next

            ' Confirm save
            Dim totalFormatted = totalNilai.ToString("C0", New Globalization.CultureInfo("id-ID"))
            Dim result = MessageBox.Show("Simpan penerimaan stok ini?" & vbCrLf &
                                         "Nomor: " & txtNomorMasuk.Text & vbCrLf &
                                         "Total: " & totalFormatted & vbCrLf &
                                         "Item: " & dgvDetailBarangMasuk.Rows.Count & " barang",
                                         "Konfirmasi Simpan", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If result <> DialogResult.Yes Then Return

            Using conn As New MySqlConnection(Database.ConnString)
                conn.Open()

                ' Start transaction
                Using tran = conn.BeginTransaction()
                    Try
                        ' Insert header into BARANG_MASUK
                        Dim idPengguna As Integer = 0
                        If Database.SesiIdPengguna > 0 Then
                            idPengguna = Database.SesiIdPengguna
                        Else
                            ' Fallback: get from username
                            Dim userQuery As String = "SELECT id_pengguna FROM PENGGUNA WHERE nama_pengguna = @nama"
                            Using cmd As New MySqlCommand(userQuery, conn, tran)
                                cmd.Parameters.AddWithValue("@nama", Database.SesiNamaPengguna)
                                Dim obj = cmd.ExecuteScalar()
                                If obj IsNot Nothing Then idPengguna = Convert.ToInt32(obj)
                            End Using
                        End If

                        Dim noPenerimaan = txtNomorMasuk.Text.Trim()
                        Dim tanggalMasuk = dtpTanggalMasuk.Value

                        Dim headerQuery As String = "
                            INSERT INTO BARANG_MASUK (no_penerimaan, tanggal_masuk, id_pengguna)
                            VALUES (@no_penerimaan, @tanggal_masuk, @id_pengguna)"
                        Dim idBarangMasuk As Integer

                        Using cmd As New MySqlCommand(headerQuery, conn, tran)
                            cmd.Parameters.AddWithValue("@no_penerimaan", noPenerimaan)
                            cmd.Parameters.AddWithValue("@tanggal_masuk", tanggalMasuk)
                            cmd.Parameters.AddWithValue("@id_pengguna", idPengguna)
                            cmd.ExecuteNonQuery()
                            idBarangMasuk = Convert.ToInt32(cmd.LastInsertedId)
                        End Using

                        ' Insert details and update BARANG stock
                        For Each row As DataGridViewRow In dgvDetailBarangMasuk.Rows
                            Dim barangId = Convert.ToInt32(row.Cells("colMasukKode").Tag)
                            Dim jumlah = Convert.ToInt32(row.Cells("colMasukJumlah").Value)
                            Dim hargaBeli = Convert.ToDecimal(row.Cells("colMasukHarga").Value)

                            ' Insert detail
                            Dim detailQuery As String = "
                                INSERT INTO DETAIL_BARANG_MASUK (id_barang_masuk, id_barang, jumlah, harga_beli)
                                VALUES (@id_barang_masuk, @id_barang, @jumlah, @harga_beli)"
                            Using cmd As New MySqlCommand(detailQuery, conn, tran)
                                cmd.Parameters.AddWithValue("@id_barang_masuk", idBarangMasuk)
                                cmd.Parameters.AddWithValue("@id_barang", barangId)
                                cmd.Parameters.AddWithValue("@jumlah", jumlah)
                                cmd.Parameters.AddWithValue("@harga_beli", hargaBeli)
                                cmd.ExecuteNonQuery()
                            End Using

                            ' Update BARANG stock and harga_beli
                            Dim updateBarangQuery As String = "
                                UPDATE BARANG 
                                SET stok = stok + @jumlah, harga_beli = @harga_beli
                                WHERE id_barang = @id_barang"
                            Using cmd As New MySqlCommand(updateBarangQuery, conn, tran)
                                cmd.Parameters.AddWithValue("@jumlah", jumlah)
                                cmd.Parameters.AddWithValue("@harga_beli", hargaBeli)
                                cmd.Parameters.AddWithValue("@id_barang", barangId)
                                cmd.ExecuteNonQuery()
                            End Using
                        Next

                        ' Commit transaction
                        tran.Commit()
                    Catch ex As Exception
                        tran.Rollback()
                        Throw
                    End Try
                End Using
            End Using

            ' Reload data from database
            LoadDataBarang()
            PopulateCategoryComboBoxes()

            ' Add to history grid (refresh from database)
            LoadRiwayatBarangMasuk()

            ' Success
            MessageBox.Show("Penerimaan stok berhasil disimpan." & vbCrLf &
                            "Stok barang telah diperbarui di database." & vbCrLf &
                            "Riwayat penerimaan telah diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Refresh Data Barang grid (stok, harga beli, kondisi)
            ApplyDataBarangFilters()

            ' Refresh Dashboard KPIs
            RefreshDashboard()

            ' Reset form for new entry
            ClearBarangMasukForm()
            txtNomorMasuk.Text = GenerateNomorPenerimaan()
            dtpTanggalMasuk.Value = Date.Today

            ' Reload combo box with updated stock
            LoadBarangMasukComboBox()

        Catch ex As MySqlException
            MessageBox.Show("Gagal menyimpan penerimaan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan penerimaan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            btnSimpanMasuk.Enabled = True
        End Try
    End Sub

    ' ========== NEW: TWO-COLUMN FORM PENERIMAAN METHODS ==========

    ' Load categories into cmbKategoriMasuk from in-memory DataTable
    Private Sub LoadKategoriMasukComboBox()
        If _dtDataBarang Is Nothing Then LoadDataBarang()

        cmbKategoriMasuk.BeginUpdate()
        cmbKategoriMasuk.Items.Clear()
        cmbKategoriMasuk.Items.Add("") ' Empty option for "Pilih Kategori"

        Dim categories = _dtDataBarang.AsEnumerable() _
            .Select(Function(r) r.Field(Of String)("kategori")) _
            .Where(Function(c) Not String.IsNullOrWhiteSpace(c)) _
            .Distinct() _
            .OrderBy(Function(c) c) _
            .ToList()

        For Each cat In categories
            cmbKategoriMasuk.Items.Add(cat)
        Next

        cmbKategoriMasuk.SelectedIndex = 0 ' Select empty option by default
        cmbKategoriMasuk.EndUpdate()
    End Sub

    ' Generate Kode Barang based on selected category
    ' Format: KAT-XXX where KAT is first 3 letters of category, XXX is sequential number
    Private Function GenerateKodeBarang(kategori As String) As String
        If String.IsNullOrWhiteSpace(kategori) Then Return ""

        ' Get prefix from first 3 letters of category (uppercase)
        Dim prefix = kategori.Substring(0, Math.Min(3, kategori.Length)).ToUpper()

        ' Find max sequence number for this prefix in existing products
        Dim maxSeq As Integer = 0
        If _dtDataBarang IsNot Nothing Then
            For Each row As DataRow In _dtDataBarang.Rows
                Dim existingKode = row("kode").ToString()
                If existingKode.StartsWith(prefix & "-") Then
                    Dim seqPart = existingKode.Substring(prefix.Length + 1)
                    Dim seq As Integer
                    If Integer.TryParse(seqPart, seq) AndAlso seq > maxSeq Then
                        maxSeq = seq
                    End If
                End If
            Next
        End If

        Return $"{prefix}-{(maxSeq + 1):000}"
    End Function

    ' Category selection changed - update Kode Barang, Nama Barang, Satuan, Harga Beli, Harga Jual
    Private Sub cmbKategoriMasuk_SelectedIndexChanged(sender As Object, e As EventArgs)
        ' Reset form fields
        txtKodeBarangMasukForm.Clear()
        txtNamaBarangMasukForm.Clear()
        txtSatuanMasukForm.Clear()
        txtHargaBeliMasukForm.Clear()
        txtHargaJualMasukForm.Clear()
        nudJumlahDiterimaForm.Value = 1
        lblTotalHargaBeliValue.Text = "Rp —"

        If cmbKategoriMasuk.SelectedIndex <= 0 Then
            ' Empty option selected
            Return
        End If

        Dim selectedKategori = cmbKategoriMasuk.SelectedItem.ToString()

        ' Generate Kode Barang
        Dim kodeBarang = GenerateKodeBarang(selectedKategori)
        txtKodeBarangMasukForm.Text = kodeBarang

        ' Find first active product with this category to get satuan, harga beli terakhir, harga jual
        If _dtDataBarang IsNot Nothing Then
            Dim filter = $"kategori = '{selectedKategori.Replace("'", "''")}' AND status = 'Aktif'"
            Dim rows = _dtDataBarang.Select(filter, "id_barang ASC")
            If rows.Length > 0 Then
                Dim firstRow = rows(0)
                txtSatuanMasukForm.Text = firstRow("satuan").ToString()
                Dim hargaBeli = Convert.ToDecimal(firstRow("harga_beli_terakhir"))
                Dim hargaJual = Convert.ToDecimal(firstRow("harga_jual"))
                If hargaBeli > 0 Then txtHargaBeliMasukForm.Text = hargaBeli.ToString("N0")
                If hargaJual > 0 Then txtHargaJualMasukForm.Text = hargaJual.ToString("N0")
            End If
        End If

        ' Focus on Nama Barang
        txtNamaBarangMasukForm.Focus()
    End Sub

    ' Price text box key press - allow only numbers, backspace, and decimal separator
    Private Sub txtHargaBeliMasukForm_KeyPress(sender As Object, e As KeyPressEventArgs)
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtHargaBeliMasukForm_Leave(sender As Object, e As EventArgs)
        FormatCurrencyTextBox(txtHargaBeliMasukForm)
        UpdateTotalHargaBeli()
    End Sub

    Private Sub txtHargaJualMasukForm_KeyPress(sender As Object, e As KeyPressEventArgs)
        If Not Char.IsDigit(e.KeyChar) AndAlso e.KeyChar <> ControlChars.Back Then
            e.Handled = True
        End If
    End Sub

    Private Sub txtHargaJualMasukForm_Leave(sender As Object, e As EventArgs)
        FormatCurrencyTextBox(txtHargaJualMasukForm)
    End Sub

    ' Quantity changed - update total
    Private Sub nudJumlahDiterimaForm_ValueChanged(sender As Object, e As EventArgs)
        UpdateTotalHargaBeli()
    End Sub

    ' Calculate and display total harga beli
    Private Sub UpdateTotalHargaBeli()
        Dim hargaBeli As Decimal = 0
        Dim jumlah As Integer = CInt(nudJumlahDiterimaForm.Value)

        If Decimal.TryParse(txtHargaBeliMasukForm.Text.Replace(".", ""), hargaBeli) Then
            Dim total = hargaBeli * jumlah
            lblTotalHargaBeliValue.Text = total.ToString("C0", New Globalization.CultureInfo("id-ID"))
        Else
            lblTotalHargaBeliValue.Text = "Rp —"
        End If
    End Sub

    ' Format text box as currency (N0)
    Private Sub FormatCurrencyTextBox(tb As TextBox)
        Dim value As Decimal = 0
        If Decimal.TryParse(tb.Text.Replace(".", ""), value) Then
            tb.Text = value.ToString("N0")
        End If
    End Sub

    ' Clear the new two-column form
    Private Sub ClearFormPenerimaan()
        cmbKategoriMasuk.SelectedIndex = 0
        txtKodeBarangMasukForm.Clear()
        txtNamaBarangMasukForm.Clear()
        txtSatuanMasukForm.Clear()
        txtHargaBeliMasukForm.Clear()
        txtHargaJualMasukForm.Clear()
        nudJumlahDiterimaForm.Value = 1
        lblTotalHargaBeliValue.Text = "Rp —"
        txtNamaBarangMasukForm.Focus()
    End Sub

    ' Validate the new form
    Private Function ValidateFormPenerimaan() As Boolean
        If cmbKategoriMasuk.SelectedIndex <= 0 Then
            MessageBox.Show("Kategori wajib dipilih.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            cmbKategoriMasuk.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtNamaBarangMasukForm.Text) Then
            MessageBox.Show("Nama barang wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtNamaBarangMasukForm.Focus()
            Return False
        End If

        If String.IsNullOrWhiteSpace(txtSatuanMasukForm.Text) Then
            MessageBox.Show("Satuan barang wajib diisi.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtSatuanMasukForm.Focus()
            Return False
        End If

        Dim hargaBeli As Decimal = 0
        If Not Decimal.TryParse(txtHargaBeliMasukForm.Text.Replace(".", ""), hargaBeli) OrElse hargaBeli <= 0 Then
            MessageBox.Show("Harga beli harus berupa angka valid dan lebih dari 0.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHargaBeliMasukForm.Focus()
            Return False
        End If

        Dim hargaJual As Decimal = 0
        If Not Decimal.TryParse(txtHargaJualMasukForm.Text.Replace(".", ""), hargaJual) OrElse hargaJual <= 0 Then
            MessageBox.Show("Harga jual harus berupa angka valid dan lebih dari 0.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtHargaJualMasukForm.Focus()
            Return False
        End If

        If hargaJual <= hargaBeli Then
            Dim result = MessageBox.Show("Harga jual lebih kecil atau sama dengan harga beli. Lanjutkan?", "Peringatan", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If result = DialogResult.No Then
                txtHargaJualMasukForm.Focus()
                Return False
            End If
        End If

        If nudJumlahDiterimaForm.Value < 1 Then
            MessageBox.Show("Jumlah diterima minimal 1.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            nudJumlahDiterimaForm.Focus()
            Return False
        End If

        ' Check if Kode Barang already exists
        If _dtDataBarang IsNot Nothing Then
            Dim kodeBarang = txtKodeBarangMasukForm.Text.Trim()
            Dim existingRows = _dtDataBarang.Select($"kode = '{kodeBarang.Replace("'", "''")}'")
            If existingRows.Length > 0 Then
                MessageBox.Show($"Kode barang ""{kodeBarang}"" sudah terdaftar. Silakan pilih kategori lain atau edit barang yang ada.", "Validasi", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                cmbKategoriMasuk.Focus()
                Return False
            End If
        End If

        Return True
    End Function

    ' Save penerimaan using the new two-column form
    Private Sub btnSimpanPenerimaan_Click(sender As Object, e As EventArgs)
        If Not ValidateFormPenerimaan() Then Return

        ' Confirm save
        Dim totalHargaBeli = CDec(lblTotalHargaBeliValue.Text.Replace("Rp ", "").Replace(".", ""))
        Dim totalFormatted = totalHargaBeli.ToString("C0", New Globalization.CultureInfo("id-ID"))

        Dim result = MessageBox.Show("Simpan penerimaan barang baru ini?" & vbCrLf &
                                     "Kode: " & txtKodeBarangMasukForm.Text & vbCrLf &
                                     "Nama: " & txtNamaBarangMasukForm.Text & vbCrLf &
                                     "Kategori: " & cmbKategoriMasuk.SelectedItem.ToString() & vbCrLf &
                                     "Satuan: " & txtSatuanMasukForm.Text & vbCrLf &
                                     "Harga Beli: " & txtHargaBeliMasukForm.Text & vbCrLf &
                                     "Harga Jual: " & txtHargaJualMasukForm.Text & vbCrLf &
                                     "Jumlah: " & nudJumlahDiterimaForm.Value.ToString("N0") & " " & txtSatuanMasukForm.Text & vbCrLf &
                                     "Total: " & totalFormatted,
                                     "Konfirmasi Simpan", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result <> DialogResult.Yes Then Return

        Try
            Using conn As New MySqlConnection(Database.ConnString)
                conn.Open()

                Using tran = conn.BeginTransaction()
                    Try
                        Dim idPengguna As Integer = 0
                        If Database.SesiIdPengguna > 0 Then
                            idPengguna = Database.SesiIdPengguna
                        Else
                            Dim userQuery As String = "SELECT id_pengguna FROM PENGGUNA WHERE nama_pengguna = @nama"
                            Using cmd As New MySqlCommand(userQuery, conn, tran)
                                cmd.Parameters.AddWithValue("@nama", Database.SesiNamaPengguna)
                                Dim obj = cmd.ExecuteScalar()
                                If obj IsNot Nothing Then idPengguna = Convert.ToInt32(obj)
                            End Using
                        End If

                        ' Insert new BARANG
                        Dim insertBarangQuery As String = "
                            INSERT INTO BARANG (kode_barang, nama_barang, kategori, satuan, harga_beli, harga_jual, stok, status_aktif)
                            VALUES (@kode, @nama, @kategori, @satuan, @harga_beli, @harga_jual, @stok, @status)"
                        Dim idBarang As Integer

                        Using cmd As New MySqlCommand(insertBarangQuery, conn, tran)
                            cmd.Parameters.AddWithValue("@kode", txtKodeBarangMasukForm.Text.Trim())
                            cmd.Parameters.AddWithValue("@nama", txtNamaBarangMasukForm.Text.Trim())
                            cmd.Parameters.AddWithValue("@kategori", cmbKategoriMasuk.SelectedItem.ToString())
                            cmd.Parameters.AddWithValue("@satuan", txtSatuanMasukForm.Text.Trim())
                            cmd.Parameters.AddWithValue("@harga_beli", CDec(txtHargaBeliMasukForm.Text.Replace(".", "")))
                            cmd.Parameters.AddWithValue("@harga_jual", CDec(txtHargaJualMasukForm.Text.Replace(".", "")))
                            cmd.Parameters.AddWithValue("@stok", CInt(nudJumlahDiterimaForm.Value))
                            cmd.Parameters.AddWithValue("@status", "Aktif")
                            cmd.ExecuteNonQuery()
                            idBarang = Convert.ToInt32(cmd.LastInsertedId)
                        End Using

                        ' Create BARANG_MASUK header
                        Dim noPenerimaan = GenerateNomorPenerimaan()
                        Dim tanggalMasuk = Date.Today

                        Dim headerQuery As String = "
                            INSERT INTO BARANG_MASUK (no_penerimaan, tanggal_masuk, id_pengguna)
                            VALUES (@no_penerimaan, @tanggal_masuk, @id_pengguna)"
                        Dim idBarangMasuk As Integer

                        Using cmd As New MySqlCommand(headerQuery, conn, tran)
                            cmd.Parameters.AddWithValue("@no_penerimaan", noPenerimaan)
                            cmd.Parameters.AddWithValue("@tanggal_masuk", tanggalMasuk)
                            cmd.Parameters.AddWithValue("@id_pengguna", idPengguna)
                            cmd.ExecuteNonQuery()
                            idBarangMasuk = Convert.ToInt32(cmd.LastInsertedId)
                        End Using

                        ' Insert DETAIL_BARANG_MASUK
                        Dim detailQuery As String = "
                            INSERT INTO DETAIL_BARANG_MASUK (id_barang_masuk, id_barang, jumlah, harga_beli)
                            VALUES (@id_barang_masuk, @id_barang, @jumlah, @harga_beli)"
                        Using cmd As New MySqlCommand(detailQuery, conn, tran)
                            cmd.Parameters.AddWithValue("@id_barang_masuk", idBarangMasuk)
                            cmd.Parameters.AddWithValue("@id_barang", idBarang)
                            cmd.Parameters.AddWithValue("@jumlah", CInt(nudJumlahDiterimaForm.Value))
                            cmd.Parameters.AddWithValue("@harga_beli", CDec(txtHargaBeliMasukForm.Text.Replace(".", "")))
                            cmd.ExecuteNonQuery()
                        End Using

                        ' Commit transaction
                        tran.Commit()
                    Catch ex As Exception
                        tran.Rollback()
                        Throw
                    End Try
                End Using
            End Using

            ' Reload data from database
            LoadDataBarang()
            PopulateCategoryComboBoxes()
            LoadKategoriMasukComboBox()

            ' Refresh history grids
            LoadRiwayatBarangMasuk()
            LoadRiwayatPenerimaanGrid()

            ' Success
            MessageBox.Show("Penerimaan barang baru berhasil disimpan." & vbCrLf &
                            "Barang baru telah didaftarkan dan stok diperbarui." & vbCrLf &
                            "Riwayat penerimaan telah diperbarui.", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Refresh Data Barang grid
            ApplyDataBarangFilters()

            ' Refresh Dashboard KPIs
            RefreshDashboard()

            ' Reset form for new entry
            ClearFormPenerimaan()
            txtNomorMasuk.Text = GenerateNomorPenerimaan()
            dtpTanggalMasuk.Value = Date.Today

            ' Reload combo box with updated stock
            LoadBarangMasukComboBox()

        Catch ex As MySqlException
            MessageBox.Show("Gagal menyimpan penerimaan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            MessageBox.Show("Gagal menyimpan penerimaan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnBatalPenerimaan_Click(sender As Object, e As EventArgs)
        Dim result = MessageBox.Show("Batalkan penerimaan ini? Data yang belum disimpan akan hilang.", "Konfirmasi Batal", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            ClearFormPenerimaan()
            txtNomorMasuk.Text = GenerateNomorPenerimaan()
            dtpTanggalMasuk.Value = Date.Today
        End If
    End Sub

    ' ========== NEW: RIWAYAT PENERIMAAN GRID ==========

    Private Sub ConfigureRiwayatPenerimaanGrid()
        ' Standard desktop table styling for both grids
        Dim headerBack As Color = Color.FromArgb(230, 230, 230)
        Dim headerFore As Color = Color.FromArgb(51, 51, 51)
        Dim rowFore As Color = Color.FromArgb(51, 51, 51)
        Dim gridLine As Color = Color.FromArgb(220, 220, 220)
        Dim selBack As Color = SystemColors.Highlight
        Dim selFore As Color = SystemColors.HighlightText
        Dim fontStd As Font = New Font("Segoe UI", 9.0F)
        Dim fontBold As Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
        Dim padStd As Padding = New Padding(8, 4, 8, 4)
        Dim padHeader As Padding = New Padding(8, 6, 8, 6)

        ConfigureGrid(dgvRiwayatPenerimaan, headerBack, headerFore, rowFore, gridLine, selBack, selFore, fontStd, fontBold, padStd, padHeader)
        ConfigureGrid(dgvRiwayatDetail, headerBack, headerFore, rowFore, gridLine, selBack, selFore, fontStd, fontBold, padStd, padHeader)

        ' dgvRiwayatPenerimaan column alignment
        colRiwayatNomor.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        colRiwayatTanggal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        colRiwayatPetugas.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        colRiwayatJenisBarang.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        colRiwayatTotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight

        ' dgvRiwayatDetail column alignment
        colDetailKode.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        colDetailNama.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        colDetailJumlah.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        colDetailSatuan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft
        colDetailHargaBeli.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        colDetailSubtotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
    End Sub

    Private Sub ConfigureGrid(grid As DataGridView, headerBack As Color, headerFore As Color, rowFore As Color,
                              gridLine As Color, selBack As Color, selFore As Color,
                              fontStd As Font, fontBold As Font, padStd As Padding, padHeader As Padding)
        With grid
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.BackColor = headerBack
            .ColumnHeadersDefaultCellStyle.ForeColor = headerFore
            .ColumnHeadersDefaultCellStyle.Font = fontBold
            .ColumnHeadersDefaultCellStyle.Padding = padHeader
            .ColumnHeadersDefaultCellStyle.SelectionBackColor = headerBack
            .ColumnHeadersDefaultCellStyle.SelectionForeColor = headerFore
            .ColumnHeadersHeight = 36
            .ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            .ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single

            .DefaultCellStyle.BackColor = Color.White
            .DefaultCellStyle.ForeColor = rowFore
            .DefaultCellStyle.Font = fontStd
            .DefaultCellStyle.Padding = padStd
            .DefaultCellStyle.SelectionBackColor = selBack
            .DefaultCellStyle.SelectionForeColor = selFore

            .AlternatingRowsDefaultCellStyle.BackColor = Color.White

            .RowTemplate.Height = 30
            .RowTemplate.MinimumHeight = 30

            .GridColor = gridLine
            .CellBorderStyle = DataGridViewCellBorderStyle.Single
            .BorderStyle = BorderStyle.FixedSingle

            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False
            .AllowUserToOrderColumns = False
            .ReadOnly = True
            .RowHeadersVisible = False
        End With
    End Sub

    Private Sub LoadRiwayatPenerimaanGrid()
        Try
            Using conn As New MySqlConnection(Database.ConnString)
                conn.Open()

                Dim query As String = "
                    SELECT 
                        bm.no_penerimaan,
                        bm.tanggal_masuk,
                        p.nama_pengguna AS petugas,
                        COUNT(DISTINCT dbm.id_barang) AS jenis_barang,
                        SUM(dbm.jumlah * dbm.harga_beli) AS total_nilai
                    FROM BARANG_MASUK bm
                    JOIN PENGGUNA p ON p.id_pengguna = bm.id_pengguna
                    JOIN DETAIL_BARANG_MASUK dbm ON dbm.id_barang_masuk = bm.id_barang_masuk"

                Dim conditions As New List(Of String)
                Dim parameters As New List(Of MySqlParameter)

                If Not String.IsNullOrWhiteSpace(_riwayatFilterNomor) Then
                    conditions.Add("bm.no_penerimaan LIKE @nomor")
                    parameters.Add(New MySqlParameter("@nomor", "%" & _riwayatFilterNomor & "%"))
                End If

                If _riwayatFilterDari.HasValue Then
                    conditions.Add("DATE(bm.tanggal_masuk) >= @dari")
                    parameters.Add(New MySqlParameter("@dari", _riwayatFilterDari.Value.Date))
                End If

                If _riwayatFilterSampai.HasValue Then
                    conditions.Add("DATE(bm.tanggal_masuk) <= @sampai")
                    parameters.Add(New MySqlParameter("@sampai", _riwayatFilterSampai.Value.Date))
                End If

                If conditions.Count > 0 Then
                    query &= " WHERE " & String.Join(" AND ", conditions)
                End If

                query &= "
                    GROUP BY bm.no_penerimaan, bm.tanggal_masuk, p.nama_pengguna
                    ORDER BY bm.tanggal_masuk DESC, bm.no_penerimaan DESC"

                Using cmd As New MySqlCommand(query, conn)
                    For Each param In parameters
                        cmd.Parameters.Add(param)
                    Next

                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                        dgvRiwayatPenerimaan.Rows.Clear()
                        For Each row As DataRow In dt.Rows
                            Dim rowIndex = dgvRiwayatPenerimaan.Rows.Add()
                            Dim newRow = dgvRiwayatPenerimaan.Rows(rowIndex)
                            newRow.Cells("colRiwayatNomor").Value = row("no_penerimaan").ToString()
                            newRow.Cells("colRiwayatTanggal").Value = Convert.ToDateTime(row("tanggal_masuk")).ToString("dd/MM/yyyy HH:mm")
                            newRow.Cells("colRiwayatPetugas").Value = row("petugas").ToString()
                            newRow.Cells("colRiwayatJenisBarang").Value = Convert.ToInt32(row("jenis_barang")).ToString() & " jenis"
                            Dim total = Convert.ToDecimal(row("total_nilai"))
                            newRow.Cells("colRiwayatTotal").Value = total.ToString("C0", New Globalization.CultureInfo("id-ID"))
                        Next
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat riwayat penerimaan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

        ' Clear detail view when grid reloads
        ClearRiwayatDetail()
    End Sub

    Private Sub ClearRiwayatDetail()
        _selectedRiwayatNoPenerimaan = ""
        lblDetailNomorValue.Text = "— Pilih data —"
        lblDetailTanggalValue.Text = "— Pilih data —"
        dgvRiwayatDetail.Rows.Clear()
    End Sub

    Private Sub LoadRiwayatDetail(noPenerimaan As String)
        Try
            Using conn As New MySqlConnection(Database.ConnString)
                conn.Open()

                Dim query As String = "
                    SELECT 
                        b.kode_barang,
                        b.nama_barang,
                        dbm.jumlah,
                        b.satuan,
                        dbm.harga_beli,
                        (dbm.jumlah * dbm.harga_beli) AS subtotal
                    FROM DETAIL_BARANG_MASUK dbm
                    JOIN BARANG b ON b.id_barang = dbm.id_barang
                    JOIN BARANG_MASUK bm ON bm.id_barang_masuk = dbm.id_barang_masuk
                    WHERE bm.no_penerimaan = @noPenerimaan
                    ORDER BY b.kode_barang"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@noPenerimaan", noPenerimaan)

                    Using adapter As New MySqlDataAdapter(cmd)
                        Dim dt As New DataTable()
                        adapter.Fill(dt)

                        dgvRiwayatDetail.Rows.Clear()
                        For Each row As DataRow In dt.Rows
                            Dim rowIndex = dgvRiwayatDetail.Rows.Add()
                            Dim newRow = dgvRiwayatDetail.Rows(rowIndex)
                            newRow.Cells("colDetailKode").Value = row("kode_barang").ToString()
                            newRow.Cells("colDetailNama").Value = row("nama_barang").ToString()
                            newRow.Cells("colDetailJumlah").Value = Convert.ToInt32(row("jumlah")).ToString("N0")
                            newRow.Cells("colDetailSatuan").Value = row("satuan").ToString()
                            Dim hargaBeli = Convert.ToDecimal(row("harga_beli"))
                            newRow.Cells("colDetailHargaBeli").Value = hargaBeli.ToString("C0", New Globalization.CultureInfo("id-ID"))
                            Dim subtotal = Convert.ToDecimal(row("subtotal"))
                            newRow.Cells("colDetailSubtotal").Value = subtotal.ToString("C0", New Globalization.CultureInfo("id-ID"))
                        Next
                    End Using
                End Using

                ' Also fetch header info for detail panel
                Dim headerQuery As String = "
                    SELECT no_penerimaan, tanggal_masuk
                    FROM BARANG_MASUK
                    WHERE no_penerimaan = @noPenerimaan"
                Using cmd As New MySqlCommand(headerQuery, conn)
                    cmd.Parameters.AddWithValue("@noPenerimaan", noPenerimaan)
                    Using rd = cmd.ExecuteReader()
                        If rd.Read() Then
                            lblDetailNomorValue.Text = rd("no_penerimaan").ToString()
                            lblDetailTanggalValue.Text = Convert.ToDateTime(rd("tanggal_masuk")).ToString("dd/MM/yyyy HH:mm")
                        End If
                    End Using
                End Using

            End Using
        Catch ex As Exception
            MessageBox.Show("Gagal memuat rincian penerimaan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub dgvDataBarang_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvDataBarang.CellContentClick

    End Sub

    Private Sub pnlFilterStatusBarang_Paint(sender As Object, e As PaintEventArgs) Handles pnlFilterStatusBarang.Paint

    End Sub

#End Region

#Region "Crystal Report Generation"

    ' ============================================================
    ' CRYSTAL REPORT GENERATION - Dashboard Report (3 Charts)
    ' DataSet: 
    '   - KondisiStokChart (Kondisi, JumlahJenis, Urutan, WarnaHex)
    '   - TopProdukChart (NamaBarang, JumlahNota, Urutan)
    '   - TrenTransaksiChart (Bulan, JumlahTransaksi, Urutan, IsCurrentMonth, IsFutureMonth)
    '   - Summary (ReportTitle, ReportDate, ReportTime, TopProdukPeriod, TrenTransaksiYear)
    ' ============================================================
    Public Function GenerateDashboardReportRpt() As String
        Dim ds As New DataSet("DashboardDataSet")

        Try
            Using conn As New MySqlConnection(Database.ConnString)
                conn.Open()

                ' CHART 1: Kondisi Stok Barang
                Dim habisCount = 0, menipisCount = 0, tersediaCount = 0, nonaktifCount = 0
                Dim query1 As String = "
                    SELECT 
                        SUM(CASE WHEN status_aktif = 1 AND stok = 0 THEN 1 ELSE 0 END) AS habis,
                        SUM(CASE WHEN status_aktif = 1 AND stok > 0 AND stok <= 10 THEN 1 ELSE 0 END) AS menipis,
                        SUM(CASE WHEN status_aktif = 1 AND stok > 10 THEN 1 ELSE 0 END) AS tersedia,
                        SUM(CASE WHEN status_aktif = 0 THEN 1 ELSE 0 END) AS nonaktif
                    FROM BARANG"
                Using cmd As New MySqlCommand(query1, conn)
                    Using rd = cmd.ExecuteReader()
                        If rd.Read() Then
                            habisCount = If(rd.IsDBNull(0), 0, Convert.ToInt32(rd("habis")))
                            menipisCount = If(rd.IsDBNull(1), 0, Convert.ToInt32(rd("menipis")))
                            tersediaCount = If(rd.IsDBNull(2), 0, Convert.ToInt32(rd("tersedia")))
                            nonaktifCount = If(rd.IsDBNull(3), 0, Convert.ToInt32(rd("nonaktif")))
                        End If
                    End Using
                End Using

                Dim dtChart1 As New DataTable("KondisiStokChart")
                dtChart1.Columns.Add("Kondisi", GetType(String))
                dtChart1.Columns.Add("JumlahJenis", GetType(Integer))
                dtChart1.Columns.Add("Urutan", GetType(Integer))
                dtChart1.Columns.Add("WarnaHex", GetType(String))
                Dim labels1() As String = {"Habis", "Menipis", "Tersedia", "Nonaktif"}
                Dim values1() As Integer = {habisCount, menipisCount, tersediaCount, nonaktifCount}
                Dim colors1() As String = {"#C64845", "#B47826", "#226E38", "#646C75"}
                For i = 0 To 3
                    dtChart1.Rows.Add(labels1(i), values1(i), i + 1, colors1(i))
                Next
                ds.Tables.Add(dtChart1)

                ' CHART 2: 5 Produk Paling Sering Dibeli
                Dim dtChart2 As New DataTable("TopProdukChart")
                dtChart2.Columns.Add("NamaBarang", GetType(String))
                dtChart2.Columns.Add("JumlahNota", GetType(Integer))
                dtChart2.Columns.Add("Urutan", GetType(Integer))

                Dim startDate As DateTime = DateTime.Now.AddDays(-_topProdukPeriod).Date
                Dim endDate As DateTime = DateTime.Now.Date.AddDays(1).AddSeconds(-1)
                Dim query2 As String = "
                    SELECT 
                        b.nama_barang,
                        COUNT(DISTINCT t.id_transaksi) AS jumlah_nota
                    FROM DETAIL_TRANSAKSI dt
                    INNER JOIN TRANSAKSI t ON dt.id_transaksi = t.id_transaksi
                    INNER JOIN BARANG b ON dt.id_barang = b.id_barang
                    WHERE t.tanggal_transaksi >= @startDate AND t.tanggal_transaksi <= @endDate
                    GROUP BY b.id_barang, b.nama_barang
                    ORDER BY jumlah_nota DESC, b.nama_barang ASC, b.id_barang ASC
                    LIMIT 5"
                Dim hasPermissionChart2 As Boolean = True
                Try
                    Using cmd As New MySqlCommand(query2, conn)
                        cmd.Parameters.AddWithValue("@startDate", startDate)
                        cmd.Parameters.AddWithValue("@endDate", endDate)
                        Using rd = cmd.ExecuteReader()
                            Dim urutan As Integer = 1
                            While rd.Read()
                                dtChart2.Rows.Add(rd("nama_barang").ToString(), Convert.ToInt32(rd("jumlah_nota")), urutan)
                                urutan += 1
                            End While
                        End Using
                    End Using
                Catch ex As MySqlException When ex.Number = 1142 OrElse ex.Number = 1044
                    hasPermissionChart2 = False
                End Try
                ds.Tables.Add(dtChart2)

                ' CHART 3: Tren Transaksi
                Dim dtChart3 As New DataTable("TrenTransaksiChart")
                dtChart3.Columns.Add("Bulan", GetType(String))
                dtChart3.Columns.Add("JumlahTransaksi", GetType(Integer))
                dtChart3.Columns.Add("Urutan", GetType(Integer))
                dtChart3.Columns.Add("IsCurrentMonth", GetType(Boolean))
                dtChart3.Columns.Add("IsFutureMonth", GetType(Boolean))

                Dim query3 As String = "
                    SELECT 
                        MONTH(tanggal_transaksi) AS bulan,
                        COUNT(DISTINCT id_transaksi) AS jumlah_transaksi
                    FROM TRANSAKSI
                    WHERE YEAR(tanggal_transaksi) = @year
                    GROUP BY MONTH(tanggal_transaksi)
                    ORDER BY MONTH(tanggal_transaksi)"
                Dim hasPermissionChart3 As Boolean = True
                Try
                    Using cmd As New MySqlCommand(query3, conn)
                        cmd.Parameters.AddWithValue("@year", _trenTransaksiYear)
                        Using rd = cmd.ExecuteReader()
                            Dim transaksiByMonth As New Dictionary(Of Integer, Integer)
                            While rd.Read()
                                transaksiByMonth(Convert.ToInt32(rd("bulan"))) = Convert.ToInt32(rd("jumlah_transaksi"))
                            End While

                            Dim currentMonth = DateTime.Now.Month
                            Dim currentYear = DateTime.Now.Year
                            For m = 1 To 12
                                Dim count = 0
                                transaksiByMonth.TryGetValue(m, count)
                                Dim isCurrent = (_trenTransaksiYear = currentYear AndAlso m = currentMonth)
                                Dim isFuture = (_trenTransaksiYear = currentYear AndAlso m > currentMonth) OrElse (_trenTransaksiYear > currentYear)
                                Dim monthName = New DateTime(_trenTransaksiYear, m, 1).ToString("MMM")
                                dtChart3.Rows.Add(monthName, count, m, isCurrent, isFuture)
                            Next
                        End Using
                    End Using
                Catch ex As MySqlException When ex.Number = 1142 OrElse ex.Number = 1044
                    hasPermissionChart3 = False
                End Try
                ds.Tables.Add(dtChart3)

                ' SUMMARY TABLE
                Dim dtSummary As New DataTable("Summary")
                dtSummary.Columns.Add("ReportTitle", GetType(String))
                dtSummary.Columns.Add("ReportDate", GetType(String))
                dtSummary.Columns.Add("ReportTime", GetType(String))
                dtSummary.Columns.Add("TotalItems", GetType(Integer))
                dtSummary.Columns.Add("TopProdukPeriod", GetType(String))
                dtSummary.Columns.Add("TrenTransaksiYear", GetType(Integer))
                Dim periodText = "30 hari terakhir"
                If _topProdukPeriod = 7 Then periodText = "7 hari terakhir" Else If _topProdukPeriod = 90 Then periodText = "90 hari terakhir"
                dtSummary.Rows.Add("DASHBOARD ADMIN",
                                   Date.Today.ToString("dd MMMM yyyy", New Globalization.CultureInfo("id-ID")),
                                   DateTime.Now.ToString("HH:mm"),
                                   habisCount + menipisCount + tersediaCount + nonaktifCount,
                                   periodText,
                                   _trenTransaksiYear)
                ds.Tables.Add(dtSummary)

                ' LOAD TEMPLATE AND SET DATA SOURCE (with subreport binding)
                Dim rpt As New ReportDocument()
                Dim rptPath = Path.Combine(Path.GetTempPath(), "DashboardReport.rpt")
                Dim templatePath = Path.Combine(Application.StartupPath, "CrystalReportDashboard.rpt")
                If Not File.Exists(templatePath) Then
                    templatePath = Path.Combine(Application.StartupPath, "CrystalReport2.rpt")
                End If

                If Not File.Exists(templatePath) Then
                    rpt.Dispose()
                    Throw New FileNotFoundException("Template laporan tidak ditemukan: CrystalReportDashboard.rpt atau CrystalReport2.rpt")
                End If

                rpt.Load(templatePath)

                ' Set main report data source (Summary table)
                rpt.SetDataSource(ds.Tables("Summary"))

                ' Bind subreports to their respective DataTables
                BindSubreport(rpt, "KondisiStokSubreport", ds.Tables("KondisiStokChart"))
                BindSubreport(rpt, "TopProdukSubreport", ds.Tables("TopProdukChart"))
                BindSubreport(rpt, "TrenTransaksiSubreport", ds.Tables("TrenTransaksiChart"))

                ' Set parameter values for main report
                Try
                    rpt.SetParameterValue("ReportTitle", "DASHBOARD ADMIN")
                    rpt.SetParameterValue("ReportDate", Date.Today.ToString("dd MMMM yyyy", New Globalization.CultureInfo("id-ID")))
                    rpt.SetParameterValue("PrintTime", DateTime.Now.ToString("HH:mm"))
                    rpt.SetParameterValue("TotalItems", habisCount + menipisCount + tersediaCount + nonaktifCount)
                    rpt.SetParameterValue("TopProdukPeriod", periodText)
                    rpt.SetParameterValue("TrenTransaksiYear", _trenTransaksiYear)
                Catch
                    ' Parameters may not exist in template - ignore
                End Try

                ' Save the populated report
                rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.CrystalReport, rptPath)
                rpt.Close()
                rpt.Dispose()

                Return rptPath

            End Using
        Catch ex As Exception
            Try
                ds.Dispose()
            Catch
            End Try
            Throw New Exception("Gagal membuat laporan dashboard: " & ex.Message)
        End Try
    End Function

    ' Bind a DataTable to a subreport by name
    Private Sub BindSubreport(rpt As ReportDocument, subreportName As String, dt As DataTable)
        Try
            Dim subreportObj = rpt.Subreports(subreportName)
            If subreportObj IsNot Nothing Then
                subreportObj.SetDataSource(dt)
            End If
        Catch
            ' Subreport not found or binding failed - template may not have it yet
        End Try
    End Sub

    ' ============================================================
    ' CRYSTAL REPORT GENERATION - Riwayat Penerimaan Report
    ' Loads template .rpt, binds DataSet, exports populated report
    ' ============================================================
    Public Function GenerateRiwayatPenerimaanRpt() As String
        Dim ds As New DataSet("RiwayatPenerimaanDataSet")

        Try
            Using conn As New MySqlConnection(Database.ConnString)
                conn.Open()

                ' DETAIL TABLE - All rows matching current filter
                Dim dtDetail As New DataTable("Detail")
                dtDetail.Columns.Add("NoPenerimaan", GetType(String))
                dtDetail.Columns.Add("Tanggal", GetType(String))
                dtDetail.Columns.Add("Petugas", GetType(String))
                dtDetail.Columns.Add("KodeBarang", GetType(String))
                dtDetail.Columns.Add("NamaBarang", GetType(String))
                dtDetail.Columns.Add("Jumlah", GetType(Integer))
                dtDetail.Columns.Add("Satuan", GetType(String))
                dtDetail.Columns.Add("HargaBeli", GetType(Decimal))
                dtDetail.Columns.Add("Subtotal", GetType(Decimal))

                ' PERBAIKAN: Menambahkan alias AS agar nama kolom SQL cocok 100% dengan dtDetail
                Dim query As String = "
                    SELECT 
                        bm.no_penerimaan AS NoPenerimaan,
                        DATE_FORMAT(bm.tanggal_masuk, '%d/%m/%Y %H:%i') AS Tanggal,
                        p.nama_pengguna AS Petugas,
                        b.kode_barang AS KodeBarang,
                        b.nama_barang AS NamaBarang,
                        dbm.jumlah AS Jumlah,
                        b.satuan AS Satuan,
                        dbm.harga_beli AS HargaBeli,
                        (dbm.jumlah * dbm.harga_beli) AS Subtotal
                    FROM DETAIL_BARANG_MASUK dbm
                    JOIN BARANG b ON b.id_barang = dbm.id_barang
                    JOIN BARANG_MASUK bm ON bm.id_barang_masuk = dbm.id_barang_masuk
                    JOIN PENGGUNA p ON p.id_pengguna = bm.id_pengguna"

                Dim conditions As New List(Of String)
                Dim parameters As New List(Of MySqlParameter)

                If Not String.IsNullOrWhiteSpace(_riwayatFilterNomor) Then
                    conditions.Add("bm.no_penerimaan LIKE @nomor")
                    parameters.Add(New MySqlParameter("@nomor", "%" & _riwayatFilterNomor & "%"))
                End If

                If _riwayatFilterDari.HasValue Then
                    conditions.Add("DATE(bm.tanggal_masuk) >= @dari")
                    parameters.Add(New MySqlParameter("@dari", _riwayatFilterDari.Value.Date))
                End If

                If _riwayatFilterSampai.HasValue Then
                    conditions.Add("DATE(bm.tanggal_masuk) <= @sampai")
                    parameters.Add(New MySqlParameter("@sampai", _riwayatFilterSampai.Value.Date))
                End If

                If conditions.Count > 0 Then
                    query &= " WHERE " & String.Join(" AND ", conditions)
                End If

                query &= " ORDER BY bm.tanggal_masuk DESC, bm.no_penerimaan DESC, b.kode_barang"

                Using cmd As New MySqlCommand(query, conn)
                    For Each param In parameters
                        cmd.Parameters.Add(param)
                    Next

                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dtDetail)
                    End Using
                End Using

                If dtDetail.Rows.Count = 0 Then
                    MessageBox.Show("Tidak ada data untuk dicetak dengan filter saat ini.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return ""
                End If

                ds.Tables.Add(dtDetail)

                ' SUMMARY TABLE
                Dim dtSummary As New DataTable("Summary")
                dtSummary.Columns.Add("ReportTitle", GetType(String))
                dtSummary.Columns.Add("ReportDate", GetType(String))
                dtSummary.Columns.Add("ReportTime", GetType(String))
                dtSummary.Columns.Add("TotalRecords", GetType(Integer))
                dtSummary.Columns.Add("FilterNomor", GetType(String))
                dtSummary.Columns.Add("FilterDari", GetType(String))
                dtSummary.Columns.Add("FilterSampai", GetType(String))

                Dim filterNomorText = If(String.IsNullOrWhiteSpace(_riwayatFilterNomor), "Semua", _riwayatFilterNomor)
                Dim filterDariText = If(_riwayatFilterDari.HasValue, _riwayatFilterDari.Value.ToString("dd/MM/yyyy"), "Semua")
                Dim filterSampaiText = If(_riwayatFilterSampai.HasValue, _riwayatFilterSampai.Value.ToString("dd/MM/yyyy"), "Semua")

                dtSummary.Rows.Add("RIWAYAT PENERIMAAN STOK",
                                   Date.Today.ToString("dd MMMM yyyy", New Globalization.CultureInfo("id-ID")),
                                   DateTime.Now.ToString("HH:mm"),
                                   dtDetail.Rows.Count,
                                   filterNomorText,
                                   filterDariText,
                                   filterSampaiText)
                ds.Tables.Add(dtSummary)

                ' LOAD TEMPLATE AND SET DATA SOURCE
                Dim rpt As New ReportDocument()
                Dim rptPath = Path.Combine(Path.GetTempPath(), "RiwayatPenerimaanReport.rpt")
                Dim templatePath = Path.Combine(Application.StartupPath, "CrystalReportRiwayat.rpt")

                ' Fallback to existing templates if custom one doesn't exist
                If Not File.Exists(templatePath) Then
                    templatePath = Path.Combine(Application.StartupPath, "CrystalReportDashboard.rpt")
                End If
                If Not File.Exists(templatePath) Then
                    templatePath = Path.Combine(Application.StartupPath, "CrystalReport2.rpt")
                End If

                If Not File.Exists(templatePath) Then
                    rpt.Dispose()
                    Throw New FileNotFoundException("Template laporan tidak ditemukan: CrystalReportRiwayat.rpt, CrystalReportDashboard.rpt, atau CrystalReport2.rpt")
                End If

                rpt.Load(templatePath)

                ' Set main report data source (Detail table)
                rpt.SetDataSource(ds.Tables("Detail"))

                ' If template has Summary subreport, bind it
                BindSubreport(rpt, "SummarySubreport", ds.Tables("Summary"))

                ' Set parameter values for main report
                Try
                    rpt.SetParameterValue("ReportTitle", "RIWAYAT PENERIMAAN STOK")
                    rpt.SetParameterValue("ReportDate", Date.Today.ToString("dd MMMM yyyy", New Globalization.CultureInfo("id-ID")))
                    rpt.SetParameterValue("PrintTime", DateTime.Now.ToString("HH:mm"))
                    rpt.SetParameterValue("TotalRecords", dtDetail.Rows.Count)
                    rpt.SetParameterValue("FilterNomor", filterNomorText)
                    rpt.SetParameterValue("FilterDari", filterDariText)
                    rpt.SetParameterValue("FilterSampai", filterSampaiText)
                Catch
                    ' Parameters may not exist in template - ignore
                End Try

                ' Save the populated report
                rpt.ExportToDisk(CrystalDecisions.Shared.ExportFormatType.CrystalReport, rptPath)
                rpt.Close()
                rpt.Dispose()

                Return rptPath

            End Using
        Catch ex As Exception
            Try
                ds.Dispose()
            Catch
            End Try
            Throw New Exception("Gagal membuat laporan riwayat penerimaan: " & ex.Message)
        End Try
    End Function

    Private Sub chartKondisiStok_Click(sender As Object, e As EventArgs)

    End Sub

#End Region

End Class

#Region "Helper Classes & Extensions"

' Extension method for rounded rectangle drawing
Module DrawingExtensions
    <System.Runtime.CompilerServices.Extension>
    Public Sub FillRoundedRectangle(g As Graphics, brush As Brush, rect As Rectangle, radius As Integer)
        Dim diameter = radius * 2
        Dim path = New Drawing2D.GraphicsPath()
        path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90)
        path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90)
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90)
        path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90)
        path.CloseFigure()
        g.FillPath(brush, path)
    End Sub
End Module

' Helper class for combo box items
Public Class BarangComboItem
    Public Property IdBarang As Integer
    Public Property Kode As String
    Public Property Nama As String
    Public Property Satuan As String
    Public Property Stok As Integer
    Public Property HargaBeliTerakhir As Decimal

    Public ReadOnly Property DisplayText As String
        Get
            Dim hargaFormatted = HargaBeliTerakhir.ToString("C0", New Globalization.CultureInfo("id-ID"))
            Return $"{Kode} - {Nama} | Stok: {Stok:N0} {Satuan} | Harga Beli: {hargaFormatted}"
        End Get
    End Property
End Class

#End Region