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

    ' In-memory DataTable for Data Barang (design phase)
    Private _dtDataBarang As DataTable = Nothing

    ' In-memory DataTable for Barang Masuk combo box (design phase)
    Private _dtBarangMasuk As DataTable = Nothing

    ' Dashboard chart state
    Private _topProdukPeriod As Integer = 30 ' Default 30 days
    Private _trenTransaksiYear As Integer = DateTime.Now.Year

    ' Cancellation tokens for async chart loading (stale-result prevention)
    Private _kondisiStokCts As CancellationTokenSource
    Private _topProdukCts As CancellationTokenSource
    Private _trenTransaksiCts As CancellationTokenSource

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

        ' Initialize in-memory DataTable and bind to grid
        InitDataBarangDataTable()
        BindDataBarangGrid()

        ' Populate category filters
        PopulateCategoryComboBoxes()

        ' Initially hide form panel
        pnlFormDataBarang.Visible = False
        tlpIsiDataBarang.ColumnStyles(1).SizeType = SizeType.Absolute
        tlpIsiDataBarang.ColumnStyles(1).Width = 0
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

        ' Configure NEW registration panel buttons (defensive - also have Handles clauses)
        If btnSimpanDaftarBarangMasuk IsNot Nothing Then AddHandler btnSimpanDaftarBarangMasuk.Click, AddressOf btnSimpanDaftarBarangMasuk_Click
        If btnBatalDaftarBarangMasuk IsNot Nothing Then AddHandler btnBatalDaftarBarangMasuk.Click, AddressOf btnBatalDaftarBarangMasuk_Click

        ' Configure detail grid
        ConfigureDetailBarangMasukGrid()
        AddHandler dgvDetailBarangMasuk.CellClick, AddressOf dgvDetailBarangMasuk_CellClick

        ' Configure history grid
        ConfigureRiwayatBarangMasukGrid()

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

            .RowTemplate.Height = 44
            .RowTemplate.MinimumHeight = 44

            .GridColor = Color.FromArgb(231, 241, 233)
            .CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal

            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .MultiSelect = False
            .AllowUserToAddRows = False
            .AllowUserToDeleteRows = False
            .AllowUserToResizeRows = False
            .AllowUserToOrderColumns = False

            ' Disable auto-generate columns - we use designer columns with DataPropertyName
            .AutoGenerateColumns = False
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .ScrollBars = ScrollBars.Both
        End With

        ' Bind designer columns to DataTable columns via DataPropertyName
        colBarangKode.DataPropertyName = "kode"
        colBarangKode.DefaultCellStyle.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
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

        AddHandler dgvDataBarang.CellFormatting, AddressOf dgvDataBarang_CellFormatting
        AddHandler dgvDataBarang.CellClick, AddressOf dgvDataBarang_CellClick
        AddHandler dgvDataBarang.CellPainting, AddressOf dgvDataBarang_CellPainting
    End Sub

    ' ========== DATA BARANG IN-MEMORY METHODS (DESIGN PHASE) ==========

    ' Initialize in-memory DataTable for Data Barang with sample data
#Region "Data Barang In-Memory Methods (Design Phase)"

    Private Sub InitDataBarangDataTable()
        _dtDataBarang = New DataTable()
        _dtDataBarang.Columns.Add("id_barang", GetType(Integer))
        _dtDataBarang.Columns.Add("kode", GetType(String))
        _dtDataBarang.Columns.Add("nama", GetType(String))
        _dtDataBarang.Columns.Add("kategori", GetType(String))
        _dtDataBarang.Columns.Add("satuan", GetType(String))
        _dtDataBarang.Columns.Add("stok", GetType(Integer))
        _dtDataBarang.Columns.Add("kondisi_stok", GetType(String))
        _dtDataBarang.Columns.Add("harga_beli_terakhir", GetType(Decimal))
        _dtDataBarang.Columns.Add("harga_jual", GetType(Decimal))
        _dtDataBarang.Columns.Add("status", GetType(String))

        ' Sample data for design phase
        _dtDataBarang.Rows.Add(1, "BRG-001", "Pupuk NPK 16-16-16", "Pupuk", "Sak", 25, "Tersedia", 120000D, 150000D, "Aktif")
        _dtDataBarang.Rows.Add(2, "BRG-002", "Bibit Tomat F1", "Bibit", "Pack", 50, "Tersedia", 45000D, 65000D, "Aktif")
        _dtDataBarang.Rows.Add(3, "BRG-003", "Pestisida Nabati", "Pestisida", "Botol", 15, "Tersedia", 35000D, 50000D, "Aktif")
        _dtDataBarang.Rows.Add(4, "BRG-004", "Sekam Bakar", "Media Tanam", "Karung", 0, "Habis", 25000D, 40000D, "Aktif")
        _dtDataBarang.Rows.Add(5, "BRG-005", "Alat Semprot Manual", "Alat", "Unit", 8, "Menipis", 180000D, 250000D, "Nonaktif")
        _dtDataBarang.Rows.Add(6, "BRG-006", "Pupuk Organik Cair", "Pupuk", "Botol", 3, "Menipis", 30000D, 45000D, "Aktif")
        _dtDataBarang.Rows.Add(7, "BRG-007", "Tali Raffia 1kg", "Perlengkapan", "Roll", 12, "Tersedia", 15000D, 22000D, "Aktif")
        _dtDataBarang.Rows.Add(8, "BRG-008", "Polybag Hitam 12x12", "Media Tanam", "Pack", 0, "Habis", 8000D, 12000D, "Nonaktif")

        UpdateStockConditionColumn()
    End Sub

    ' Update kondisi_stok column based on stok value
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

    ' Bind DataTable to DataGridView with filtering support
    Private _dvDataBarang As DataView = Nothing
    Private Sub BindDataBarangGrid()
        If _dtDataBarang Is Nothing Then Return
        _dvDataBarang = New DataView(_dtDataBarang)
        dgvDataBarang.DataSource = _dvDataBarang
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

        ' Status column - render as pill badge
        If colName = "colBarangStatus" AndAlso e.Value IsNot Nothing Then
            Dim status = e.Value.ToString()
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            e.CellStyle.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
            e.CellStyle.Padding = New Padding(8, 4, 8, 4)

            Select Case status
                Case "Aktif"
                    e.CellStyle.BackColor = Color.FromArgb(214, 232, 218)
                    e.CellStyle.ForeColor = Color.FromArgb(23, 82, 44)
                    e.Value = "● Aktif"
                Case "Nonaktif"
                    e.CellStyle.BackColor = Color.FromArgb(237, 242, 238)
                    e.CellStyle.ForeColor = Color.FromArgb(105, 124, 111)
                    e.Value = "○ Nonaktif"
            End Select
            e.FormattingApplied = True
        End If

        ' Stock condition column - render as pill badge
        If colName = "colBarangKondisiStok" AndAlso e.Value IsNot Nothing Then
            Dim kondisi = e.Value.ToString()
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
            e.CellStyle.Font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
            e.CellStyle.Padding = New Padding(8, 4, 12, 4)

            Select Case kondisi
                Case "Tersedia" ' stok > 10
                    e.CellStyle.BackColor = Color.FromArgb(214, 232, 218)
                    e.CellStyle.ForeColor = Color.FromArgb(23, 82, 44)
                    e.Value = "● Tersedia"
                Case "Menipis" ' stok 1-10
                    e.CellStyle.BackColor = Color.FromArgb(251, 246, 178)
                    e.CellStyle.ForeColor = Color.FromArgb(157, 134, 34)
                    e.Value = "○ Menipis"
                Case "Habis" ' stok = 0
                    e.CellStyle.BackColor = Color.FromArgb(247, 228, 223)
                    e.CellStyle.ForeColor = Color.FromArgb(189, 42, 32)
                    e.Value = "✕ Habis"
            End Select
            e.FormattingApplied = True
        End If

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

    Private Sub dgvDataBarang_CellPainting(sender As Object, e As DataGridViewCellPaintingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return

        Dim dgv = DirectCast(sender, DataGridView)
        Dim colName = dgv.Columns(e.ColumnIndex).Name

        ' Get original (unformatted) value from the cell
        Dim cellValue = dgv.Rows(e.RowIndex).Cells(e.ColumnIndex).Value

        ' Custom paint for status pills
        If colName = "colBarangStatus" AndAlso cellValue IsNot Nothing Then
            e.Paint(e.CellBounds, DataGridViewPaintParts.All And Not DataGridViewPaintParts.ContentForeground)

            Dim status = cellValue.ToString()
            Dim text As String
            Dim backColor As Color
            Dim foreColor As Color

            Select Case status
                Case "Aktif"
                    text = "● Aktif"
                    backColor = Color.FromArgb(214, 232, 218)
                    foreColor = Color.FromArgb(23, 82, 44)
                Case "Nonaktif"
                    text = "○ Nonaktif"
                    backColor = Color.FromArgb(237, 242, 238)
                    foreColor = Color.FromArgb(105, 124, 111)
                Case Else
                    text = status
                    backColor = Color.FromArgb(237, 242, 238)
                    foreColor = Color.FromArgb(105, 124, 111)
            End Select

            Dim pillRect = New Rectangle(
                e.CellBounds.Left + (e.CellBounds.Width - 80) \ 2,
                e.CellBounds.Top + (e.CellBounds.Height - 24) \ 2,
                80, 24
            )

            Using brush = New SolidBrush(backColor)
                e.Graphics.FillRoundedRectangle(brush, pillRect, 12)
            End Using

            Using font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
                Using brush = New SolidBrush(foreColor)
                    Dim sf = New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                    e.Graphics.DrawString(text, font, brush, pillRect, sf)
                End Using
            End Using

            e.Handled = True
        End If

        ' Custom paint for stock condition pills
        If colName = "colBarangKondisiStok" AndAlso cellValue IsNot Nothing Then
            e.Paint(e.CellBounds, DataGridViewPaintParts.All And Not DataGridViewPaintParts.ContentForeground)

            Dim kondisi = cellValue.ToString()
            Dim text As String
            Dim backColor As Color
            Dim foreColor As Color

            Select Case kondisi
                Case "Tersedia" ' stok > 10
                    text = "● Tersedia"
                    backColor = Color.FromArgb(214, 232, 218)
                    foreColor = Color.FromArgb(23, 82, 44)
                Case "Menipis" ' stok 1-10
                    text = "○ Menipis"
                    backColor = Color.FromArgb(251, 246, 178)
                    foreColor = Color.FromArgb(157, 134, 34)
                Case "Habis" ' stok = 0
                    text = "✕ Habis"
                    backColor = Color.FromArgb(247, 228, 223)
                    foreColor = Color.FromArgb(189, 42, 32)
                Case Else
                    text = kondisi
                    backColor = Color.FromArgb(237, 242, 238)
                    foreColor = Color.FromArgb(105, 124, 111)
            End Select

            Dim pillRect = New Rectangle(
                e.CellBounds.Left + (e.CellBounds.Width - 95) \ 2,
                e.CellBounds.Top + (e.CellBounds.Height - 24) \ 2,
                95, 24
            )

            Using brush = New SolidBrush(backColor)
                e.Graphics.FillRoundedRectangle(brush, pillRect, 12)
            End Using

            Using font = New Font("Segoe UI", 8.0F, FontStyle.Bold)
                Using brush = New SolidBrush(foreColor)
                    Dim sf = New StringFormat() With {.Alignment = StringAlignment.Center, .LineAlignment = StringAlignment.Center}
                    e.Graphics.DrawString(text, font, brush, pillRect, sf)
                End Using
            End Using

            e.Handled = True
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
        btnClearSearchBarang.Visible = (txt.Text.Length > 0)
        ApplyDataBarangFilters()
    End Sub

    Private Sub btnClearSearchBarang_Click(sender As Object, e As EventArgs) Handles btnClearSearchBarang.Click
        txtCariDataBarang.Clear()
        btnClearSearchBarang.Visible = False
        txtCariDataBarang.Focus()
    End Sub

    ' Category Filter
    Private Sub cmbFilterKategoriBarang_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbFilterKategoriBarang.SelectedIndexChanged
        ApplyDataBarangFilters()
    End Sub

    ' Refresh Button
    Private Sub btnRefreshBarang_Click(sender As Object, e As EventArgs) Handles btnRefreshBarang.Click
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
        ' Load data from in-memory DataTable
        If _dtDataBarang Is Nothing Then Return

        Dim rows = _dtDataBarang.Select($"kode = '{kodeBarang.Replace("'", "''")}'")
        If rows.Length = 0 Then Return

        Dim row = rows(0)
        txtKodeBarang.Text = row("kode").ToString()
        txtNamaBarang.Text = row("nama").ToString()
        cmbKategoriBarang.Text = row("kategori").ToString()
        txtSatuanBarang.Text = row("satuan").ToString()
        nudStokBarang.Value = Convert.ToInt32(row("stok"))
        txtHargaJualBarang.Text = Convert.ToDecimal(row("harga_jual")).ToString("N0")
        cmbStatusBarang.SelectedIndex = If(row("status").ToString() = "Aktif", 0, 1)

        ' Store the id_barang in Tag for save/update
        txtKodeBarang.Tag = Convert.ToInt32(row("id_barang"))

        ' Disable kode input for edit
        txtKodeBarang.ReadOnly = True
        txtKodeBarang.BackColor = Color.FromArgb(247, 250, 247)

        ' Update form title
        lblJudulFormBarang.Text = "Ubah Data Barang"

        ' Show form panel
        TampilkanFormBarang(True)

        ' Update buttons for "Ubah" mode
        btnUbahBarang.Visible = True
        btnHapusBarang.Visible = True
        btnBatalBarang.Visible = True

        txtNamaBarang.Focus()
    End Sub

    Private Sub btnBatalBarang_Click(sender As Object, e As EventArgs) Handles btnBatalBarang.Click
        TutupFormBarang()
    End Sub

    Private Sub TampilkanFormBarang(show As Boolean)
        If show Then
            pnlFormDataBarang.Visible = True
            tlpIsiDataBarang.ColumnStyles(1).SizeType = SizeType.Absolute
            tlpIsiDataBarang.ColumnStyles(1).Width = 380
        Else
            pnlFormDataBarang.Visible = False
            tlpIsiDataBarang.ColumnStyles(1).SizeType = SizeType.Absolute
            tlpIsiDataBarang.ColumnStyles(1).Width = 0
        End If
    End Sub

    Private Sub TutupFormBarang()
        TampilkanFormBarang(False)
        ' Reset form
        txtKodeBarang.Clear()
        txtNamaBarang.Clear()
        cmbKategoriBarang.SelectedIndex = -1
        txtSatuanBarang.Clear()
        nudStokBarang.Value = 0
        txtHargaJualBarang.Clear()
        cmbStatusBarang.SelectedIndex = 0
        txtKodeBarang.ReadOnly = False
        txtKodeBarang.BackColor = Color.White
    End Sub

    ' CRUD Buttons (in-memory implementation for design phase)
    Private Sub btnUbahBarang_Click(sender As Object, e As EventArgs) Handles btnUbahBarang.Click
        ' Validate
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

        ' Get barang ID from Tag
        Dim barangId As Integer = 0
        If txtKodeBarang.Tag IsNot Nothing AndAlso Integer.TryParse(txtKodeBarang.Tag.ToString(), barangId) Then
            ' Update in-memory DataTable
            If _dtDataBarang IsNot Nothing Then
                For Each row As DataRow In _dtDataBarang.Rows
                    If Convert.ToInt32(row("id_barang")) = barangId Then
                        row("nama") = txtNamaBarang.Text.Trim()
                        row("kategori") = cmbKategoriBarang.Text
                        row("satuan") = txtSatuanBarang.Text.Trim()
                        row("stok") = CInt(nudStokBarang.Value)
                        row("harga_jual") = hargaJual
                        row("status") = If(cmbStatusBarang.SelectedIndex = 0, "Aktif", "Nonaktif")
                        Exit For
                    End If
                Next
                UpdateStockConditionColumn()
            End If

            ' Also update Barang Masuk DataTable
            If _dtBarangMasuk IsNot Nothing Then
                For Each row As DataRow In _dtBarangMasuk.Rows
                    If Convert.ToInt32(row("id_barang")) = barangId Then
                        row("nama") = txtNamaBarang.Text.Trim()
                        row("satuan") = txtSatuanBarang.Text.Trim()
                        row("stok") = CInt(nudStokBarang.Value)
                        row("harga_jual") = hargaJual
                        row("status") = If(cmbStatusBarang.SelectedIndex = 0, "Aktif", "Nonaktif")
                        Exit For
                    End If
                Next
            End If

            MessageBox.Show("Data barang berhasil diubah (Design Mode).", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            TutupFormBarang()
            ApplyDataBarangFilters()
            LoadBarangMasukComboBox()
            RefreshDashboard()
        End If
    End Sub

    Private Sub btnHapusBarang_Click(sender As Object, e As EventArgs) Handles btnHapusBarang.Click
        Dim result = MessageBox.Show("Nonaktifkan barang ini? Data akan tetap tersimpan tetapi tidak ditampilkan di penerimaan stok.",
                                     "Konfirmasi Nonaktifkan", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            ' Get barang ID from Tag
            Dim barangId As Integer = 0
            If txtKodeBarang.Tag IsNot Nothing AndAlso Integer.TryParse(txtKodeBarang.Tag.ToString(), barangId) Then
                ' Soft delete - set status to Nonaktif
                If _dtDataBarang IsNot Nothing Then
                    For Each row As DataRow In _dtDataBarang.Rows
                        If Convert.ToInt32(row("id_barang")) = barangId Then
                            row("status") = "Nonaktif"
                            Exit For
                        End If
                    Next
                    UpdateStockConditionColumn()
                End If

                ' Also update Barang Masuk DataTable
                If _dtBarangMasuk IsNot Nothing Then
                    For Each row As DataRow In _dtBarangMasuk.Rows
                        If Convert.ToInt32(row("id_barang")) = barangId Then
                            row("status") = "Nonaktif"
                            Exit For
                        End If
                    Next
                End If

                MessageBox.Show("Barang dinonaktifkan (Design Mode).", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
                TutupFormBarang()
                ApplyDataBarangFilters()
                LoadBarangMasukComboBox()
                RefreshDashboard()
            End If
        End If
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

        ' Tampilkan panel yang dipilih.
        panelTujuan.Visible = True
        panelTujuan.BringToFront()

        ' Perbarui judul halaman.
        lblJudulHalaman.Text = judul

        ' Kembalikan warna semua menu.
        btnDashboard.BackColor = Color.FromArgb(23, 82, 44)
        btnDataBarang.BackColor = Color.FromArgb(23, 82, 44)
        btnBarangMasuk.BackColor = Color.FromArgb(23, 82, 44)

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

#End Region

#Region "Navigation Click Handlers"

    Private Sub btnDashboard_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDashboard.Click

        TampilkanPanel(pnlDashboard, btnDashboard, "Dashboard")
        LoadAllDashboardCharts()
    End Sub

    Private Sub btnCetakDashboard_Click(sender As Object, e As EventArgs) Handles btnCetakDashboard.Click
        Using frm As New FrmDashboardReport(Me)
            frm.ShowDialog(Me)
        End Using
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
        If Not String.IsNullOrWhiteSpace(searchText) AndAlso _dtBarangMasuk IsNot Nothing Then
            Dim safeFilter = searchText.Replace("'", "''")
            Dim inactiveFilter = $"status = 'Nonaktif' AND (kode LIKE '%{safeFilter}%' OR nama LIKE '%{safeFilter}%')"
            Dim inactiveRows = _dtBarangMasuk.Select(inactiveFilter)

            Dim activeFilter = $"status = 'Aktif' AND (kode LIKE '%{safeFilter}%' OR nama LIKE '%{safeFilter}%')"
            Dim activeRows = _dtBarangMasuk.Select(activeFilter)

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

        ' Generate new ID (max + 1)
        Dim newId As Integer = 1
        If _dtDataBarang IsNot Nothing AndAlso _dtDataBarang.Rows.Count > 0 Then
            For Each row As DataRow In _dtDataBarang.Rows
                Dim id = Convert.ToInt32(row("id_barang"))
                If id >= newId Then newId = id + 1
            Next
        End If

        ' Add to _dtDataBarang (stok = 0 for new product registration)
        If _dtDataBarang IsNot Nothing Then
            Dim newRow = _dtDataBarang.NewRow()
            newRow("id_barang") = newId
            newRow("kode") = kodeBarang
            newRow("nama") = txtNamaBarangMasuk.Text.Trim()
            newRow("kategori") = cmbKategoriBarangMasuk.Text
            newRow("satuan") = txtSatuanBarangMasuk.Text.Trim()
            newRow("stok") = 0 ' No initial stock - stock comes from reception
            newRow("kondisi_stok") = "Habis" ' stok = 0 and status = Aktif
            newRow("harga_beli_terakhir") = hargaBeli ' Registered purchase price
            newRow("harga_jual") = hargaJual
            newRow("status") = If(cmbStatusBarangMasuk.SelectedIndex = 0, "Aktif", "Nonaktif")
            _dtDataBarang.Rows.Add(newRow)
            UpdateStockConditionColumn()
        End If

        ' Also add to _dtBarangMasuk (mirror)
        If _dtBarangMasuk IsNot Nothing Then
            Dim newRow = _dtBarangMasuk.NewRow()
            newRow("id_barang") = newId
            newRow("kode") = kodeBarang
            newRow("nama") = txtNamaBarangMasuk.Text.Trim()
            newRow("satuan") = txtSatuanBarangMasuk.Text.Trim()
            newRow("stok") = 0
            newRow("harga_beli_terakhir") = hargaBeli
            newRow("harga_jual") = hargaJual
            newRow("status") = If(cmbStatusBarangMasuk.SelectedIndex = 0, "Aktif", "Nonaktif")
            _dtBarangMasuk.Rows.Add(newRow)
        End If

        ' Refresh category combo boxes (Data Barang filter + Barang Masuk editor)
        PopulateCategoryComboBoxes()
        PopulateKategoriBarangMasukComboBox()

        ' Refresh the Barang Masuk combo box and auto-select the new product
        Dim currentSearch As String = ""
        If txtCariBarangMasuk IsNot Nothing Then currentSearch = txtCariBarangMasuk.Text.Trim()
        LoadBarangMasukComboBox(currentSearch)

        ' Auto-select the new product in cmbBarangMasuk
        If cmbBarangMasuk IsNot Nothing Then
            For i As Integer = 0 To cmbBarangMasuk.Items.Count - 1
                Dim item = TryCast(cmbBarangMasuk.Items(i), BarangComboItem)
                If item IsNot Nothing AndAlso item.IdBarang = newId Then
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

#Region "Barang Masuk In-Memory Methods (Design Phase)"

    ' Initialize in-memory DataTable for Barang Masuk combo box with sample data
    ' Must stay in sync with _dtDataBarang (InitDataBarangDataTable)
    Private Sub InitBarangMasukDataTable()
        _dtBarangMasuk = New DataTable()
        _dtBarangMasuk.Columns.Add("id_barang", GetType(Integer))
        _dtBarangMasuk.Columns.Add("kode", GetType(String))
        _dtBarangMasuk.Columns.Add("nama", GetType(String))
        _dtBarangMasuk.Columns.Add("satuan", GetType(String))
        _dtBarangMasuk.Columns.Add("stok", GetType(Integer))
        _dtBarangMasuk.Columns.Add("harga_beli_terakhir", GetType(Decimal))
        _dtBarangMasuk.Columns.Add("harga_jual", GetType(Decimal))
        _dtBarangMasuk.Columns.Add("status", GetType(String))

        ' Sample data for design phase - mirrored from InitDataBarangDataTable
        _dtBarangMasuk.Rows.Add(1, "BRG-001", "Pupuk NPK 16-16-16", "Sak", 25, 120000D, 150000D, "Aktif")
        _dtBarangMasuk.Rows.Add(2, "BRG-002", "Bibit Tomat F1", "Pack", 50, 45000D, 65000D, "Aktif")
        _dtBarangMasuk.Rows.Add(3, "BRG-003", "Pestisida Nabati", "Botol", 15, 35000D, 50000D, "Aktif")
        _dtBarangMasuk.Rows.Add(4, "BRG-004", "Sekam Bakar", "Karung", 0, 25000D, 40000D, "Aktif")
        _dtBarangMasuk.Rows.Add(5, "BRG-005", "Alat Semprot Manual", "Unit", 8, 180000D, 250000D, "Nonaktif")
        _dtBarangMasuk.Rows.Add(6, "BRG-006", "Pupuk Organik Cair", "Botol", 3, 30000D, 45000D, "Aktif")
        _dtBarangMasuk.Rows.Add(7, "BRG-007", "Tali Raffia 1kg", "Roll", 12, 15000D, 22000D, "Aktif")
        _dtBarangMasuk.Rows.Add(8, "BRG-008", "Polybag Hitam 12x12", "Pack", 0, 8000D, 12000D, "Nonaktif")
    End Sub

    ' Load active products into cmbBarangMasuk combo box from in-memory DataTable
    ' Optional searchFilter parameter filters by kode or nama (case-insensitive)
    Private Sub LoadBarangMasukComboBox(Optional searchFilter As String = "")
        If _dtBarangMasuk Is Nothing Then InitBarangMasukDataTable()

        cmbBarangMasuk.BeginUpdate()
        cmbBarangMasuk.DataSource = Nothing
        cmbBarangMasuk.Items.Clear()

        Dim filter = "status = 'Aktif'"
        If Not String.IsNullOrWhiteSpace(searchFilter) Then
            Dim safeFilter = searchFilter.Replace("'", "''")
            filter &= $" AND (kode LIKE '%{safeFilter}%' OR nama LIKE '%{safeFilter}%')"
        End If

        Dim activeRows = _dtBarangMasuk.Select(filter)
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

    ' Load receiving history into dgvRiwayatBarangMasuk (in-memory stub)
    Private Sub LoadRiwayatBarangMasuk()
        ' Design phase: add sample history rows
        dgvRiwayatBarangMasuk.Rows.Clear()
        dgvRiwayatBarangMasuk.Rows.Add("BM-20261128-001", "28/11/2026", "admin", "Rp 3.500.000")
        dgvRiwayatBarangMasuk.Rows.Add("BM-20261125-002", "25/11/2026", "admin", "Rp 1.250.000")
        dgvRiwayatBarangMasuk.Rows.Add("BM-20261120-001", "20/11/2026", "admin", "Rp 2.100.000")
    End Sub

    ' Generate next sequential receiving number (design phase - simple counter)
    Private _lastPenerimaanNumber As Integer = 0
    Private Function GenerateNomorPenerimaan() As String
        _lastPenerimaanNumber += 1
        Return "BM-" & Date.Today.ToString("yyyyMMdd") & "-" & _lastPenerimaanNumber.ToString("000")
    End Function

    ' Get selected barang ID from combo box
    Private Function GetSelectedBarangId() As Integer
        If cmbBarangMasuk.SelectedValue IsNot Nothing AndAlso Integer.TryParse(cmbBarangMasuk.SelectedValue.ToString(), Nothing) Then
            Return Convert.ToInt32(cmbBarangMasuk.SelectedValue)
        End If
        Return 0
    End Function

    ' Get selected barang kode from combo box (via cached DataTable)
    Private Function GetSelectedBarangKode() As String
        Dim id = GetSelectedBarangId()
        If id > 0 AndAlso _dtBarangMasuk IsNot Nothing Then
            For Each row As DataRow In _dtBarangMasuk.Rows
                If Convert.ToInt32(row("id_barang")) = id Then
                    Return row("kode").ToString()
                End If
            Next
        End If
        Return ""
    End Function

    ' Get selected barang nama from combo box (via cached DataTable)
    Private Function GetSelectedBarangNama() As String
        Dim id = GetSelectedBarangId()
        If id > 0 AndAlso _dtBarangMasuk IsNot Nothing Then
            For Each row As DataRow In _dtBarangMasuk.Rows
                If Convert.ToInt32(row("id_barang")) = id Then
                    Return row("nama").ToString()
                End If
            Next
        End If
        Return ""
    End Function

    ' Get selected barang satuan from combo box (via cached DataTable)
    Private Function GetSelectedBarangSatuan() As String
        Dim id = GetSelectedBarangId()
        If id > 0 AndAlso _dtBarangMasuk IsNot Nothing Then
            For Each row As DataRow In _dtBarangMasuk.Rows
                If Convert.ToInt32(row("id_barang")) = id Then
                    Return row("satuan").ToString()
                End If
            Next
        End If
        Return ""
    End Function

    ' Get selected barang stok from combo box (via cached DataTable)
    Private Function GetSelectedBarangStok() As Integer
        Dim id = GetSelectedBarangId()
        If id > 0 AndAlso _dtBarangMasuk IsNot Nothing Then
            For Each row As DataRow In _dtBarangMasuk.Rows
                If Convert.ToInt32(row("id_barang")) = id Then
                    Return Convert.ToInt32(row("stok"))
                End If
            Next
        End If
        Return 0
    End Function

    ' Get selected barang harga beli terakhir from combo box (via cached DataTable)
    Private Function GetSelectedBarangHargaBeliTerakhir() As Decimal
        Dim id = GetSelectedBarangId()
        If id > 0 AndAlso _dtBarangMasuk IsNot Nothing Then
            For Each row As DataRow In _dtBarangMasuk.Rows
                If Convert.ToInt32(row("id_barang")) = id Then
                    Return Convert.ToDecimal(row("harga_beli_terakhir"))
                End If
            Next
        End If
        Return 0D
    End Function

    ' Save penerimaan (design phase - in-memory only)
    Private Sub btnSimpanMasuk_Click(sender As Object, e As EventArgs)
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

        ' Design phase: simulate success, update in-memory data
        For Each row As DataGridViewRow In dgvDetailBarangMasuk.Rows
            Dim barangId = Convert.ToInt32(row.Cells("colMasukKode").Tag)
            Dim jumlah = Convert.ToInt32(row.Cells("colMasukJumlah").Value)
            Dim hargaBeli = Convert.ToDecimal(row.Cells("colMasukHarga").Value)

            ' Update in-memory barang DataTable
            If _dtBarangMasuk IsNot Nothing Then
                For Each dr As DataRow In _dtBarangMasuk.Rows
                    If Convert.ToInt32(dr("id_barang")) = barangId Then
                        dr("stok") = Convert.ToInt32(dr("stok")) + jumlah
                        dr("harga_beli_terakhir") = hargaBeli
                        Exit For
                    End If
                Next
            End If

            ' Also update _dtDataBarang if exists
            If _dtDataBarang IsNot Nothing Then
                For Each dr As DataRow In _dtDataBarang.Rows
                    If Convert.ToInt32(dr("id_barang")) = barangId Then
                        dr("stok") = Convert.ToInt32(dr("stok")) + jumlah
                        dr("harga_beli_terakhir") = hargaBeli
                        Exit For
                    End If
                Next
            End If
        Next

        ' Update stock condition column after stock changes
        UpdateStockConditionColumn()

        ' Add to history grid
        AddRiwayatBarangMasuk()

        ' Success
        MessageBox.Show("Penerimaan stok berhasil disimpan (Design Mode)." & vbCrLf &
                        "Stok barang telah diperbarui di memori." & vbCrLf &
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
                Dim rptPath = Path.Combine(Application.StartupPath, "DashboardReport.rpt")
                Dim templatePath = Path.Combine(Application.StartupPath, "CrystalReport1.rpt")
                If Not File.Exists(templatePath) Then
                    templatePath = Path.Combine(Application.StartupPath, "CrystalReport2.rpt")
                End If

                If Not File.Exists(templatePath) Then
                    rpt.Dispose()
                    Throw New FileNotFoundException("Template laporan tidak ditemukan: CrystalReport1.rpt atau CrystalReport2.rpt")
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