Imports System.Data
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class formUtamaAdmin

    ' Status filter state
    Private _currentStatusFilter As String = "Semua"
    Private _currentStockConditionFilter As String = "Semua"

    ' In-memory DataTable for Data Barang (design phase)
    Private _dtDataBarang As DataTable = Nothing

    ' In-memory DataTable for Barang Masuk combo box (design phase)
    Private _dtBarangMasuk As DataTable = Nothing

    Private Sub formUtamaAdmin_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        ' Initialize Data Barang UI
        InitializeDataBarangUI()

        ' Initialize Barang Masuk UI
        InitializeBarangMasukUI()

        ' Populate Dashboard on initial load
        RefreshDashboard()

        TampilkanPanel(
            pnlDashboard,
            btnDashboard,
            "Dashboard"
        )

    End Sub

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
        txtPetugasMasuk.Text = lblNamaPengguna.Text

        ' Load data from in-memory DataTable (design phase)
        LoadBarangMasukComboBox()
        LoadRiwayatBarangMasuk()

        ' Clear form
        ClearBarangMasukForm()
    End Sub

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

        ' Update stock condition for all rows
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

    ' Refresh Dashboard KPIs and monitoring tabs from in-memory data
    Private Sub RefreshDashboard()
        If _dtDataBarang Is Nothing Then Return

        ' Count active items
        Dim activeRows = _dtDataBarang.Select("status = 'Aktif'")
        Dim totalAktif = activeRows.Length

        ' Count menipis (stok 1-10, Aktif)
        Dim menipisCount = activeRows.Count(Function(r) Convert.ToInt32(r("stok")) > 0 AndAlso Convert.ToInt32(r("stok")) <= 10)

        ' Count habis (stok = 0, Aktif)
        Dim habisCount = activeRows.Count(Function(r) Convert.ToInt32(r("stok")) = 0)

        ' Count nonaktif
        Dim nonaktifRows = _dtDataBarang.Select("status = 'Nonaktif'")
        Dim totalNonaktif = nonaktifRows.Length

        ' Update KPI labels
        Label1.Text = totalAktif.ToString()
        lblStokMenipis.Text = menipisCount.ToString()
        lblStokHabisDashboard.Text = habisCount.ToString()
        lblBarangNonaktifDashboard.Text = totalNonaktif.ToString()

        ' Update notes
        lblCatatanBarang.Text = "Jumlah barang dengan status Aktif"
        lblCatatanMenipis.Text = "Perlu restok segera"
        lblCatatanHabisDashboard.Text = "Stok habis, butuh penerimaan"
        lblCatatanNonaktifDashboard.Text = "Barang nonaktif masih memiliki data"

        ' Populate Perlu Restok tab (Aktif items with stok <= 10)
        dgvRestokDashboard.Rows.Clear()
        Dim restokRows = activeRows.Where(Function(r) Convert.ToInt32(r("stok")) <= 10).OrderBy(Function(r) Convert.ToInt32(r("stok"))).ToList()
        For Each row In restokRows
            Dim kode = row("kode").ToString()
            Dim nama = row("nama").ToString()
            Dim satuan = row("satuan").ToString()
            Dim stok = Convert.ToInt32(row("stok"))
            Dim kondisi = If(stok = 0, "Habis", "Menipis")
            dgvRestokDashboard.Rows.Add(kode, nama, satuan, stok, kondisi, "Restok")
        Next

        ' Populate Nonaktif tab
        dgvNonaktifDashboard.Rows.Clear()
        For Each row In nonaktifRows
            Dim kode = row("kode").ToString()
            Dim nama = row("nama").ToString()
            Dim kategori = row("kategori").ToString()
            Dim stok = Convert.ToInt32(row("stok"))
            Dim satuan = row("satuan").ToString()
            dgvNonaktifDashboard.Rows.Add(kode, nama, kategori, stok, satuan, "Aktifkan")
        Next

        ' Populate Riwayat Penerimaan (recent history)
        ' Already loaded via LoadRiwayatBarangMasuk in InitializeBarangMasukUI
    End Sub

    Private Sub btnDashboard_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDashboard.Click

        TampilkanPanel(
            pnlDashboard,
            btnDashboard,
            "Dashboard"
        )

        RefreshDashboard()
    End Sub

    Private Sub btnDataBarang_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDataBarang.Click

        TampilkanPanel(
            pnlDataBarang,
            btnDataBarang,
            "Kelola Data Barang"
        )

    End Sub

    Private Sub btnBarangMasuk_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnBarangMasuk.Click

        TampilkanPanel(
            pnlBarangMasuk,
            btnBarangMasuk,
            "Penerimaan Stok"
        )

    End Sub

    Private Sub lnkKembaliDataStok_LinkClicked(
        sender As Object,
        e As LinkLabelLinkClickedEventArgs
    ) Handles lnkKembaliDataStok.LinkClicked

        TampilkanPanel(
            pnlDataBarang,
            btnDataBarang,
            "Kelola Data Barang"
        )

    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim result = MessageBox.Show("Keluar dari aplikasi?", "Konfirmasi Keluar", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub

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

        dgvRiwayatMasuk.Rows.Insert(0, txtNomorMasuk.Text, tanggalText, txtPetugasMasuk.Text, totalUnit.ToString("N0"), totalFormatted)
    End Sub

    ' ========== BARANG MASUK IN-MEMORY METHODS (DESIGN PHASE) ==========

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

    ' Load receiving history into dgvRiwayatBarangMasuk & dashboard dgvRiwayatMasuk (in-memory stub)
    Private Sub LoadRiwayatBarangMasuk()
        ' Design phase: add sample history rows
        dgvRiwayatBarangMasuk.Rows.Clear()
        dgvRiwayatBarangMasuk.Rows.Add("BM-20261128-001", "28/11/2026", "admin", "Rp 3.500.000")
        dgvRiwayatBarangMasuk.Rows.Add("BM-20261125-002", "25/11/2026", "admin", "Rp 1.250.000")
        dgvRiwayatBarangMasuk.Rows.Add("BM-20261120-001", "20/11/2026", "admin", "Rp 2.100.000")

        dgvRiwayatMasuk.Rows.Clear()
        dgvRiwayatMasuk.Rows.Add("BM-20261128-001", "28/11/2026", "admin", "30", "Rp 3.500.000")
        dgvRiwayatMasuk.Rows.Add("BM-20261125-002", "25/11/2026", "admin", "15", "Rp 1.250.000")
        dgvRiwayatMasuk.Rows.Add("BM-20261120-001", "20/11/2026", "admin", "25", "Rp 2.100.000")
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
End Class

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