Imports System.Data
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.ReportSource
Imports CrystalDecisions.Windows.Forms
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

    Private Const DashboardTopProdukHari As Integer = 30
    Private _viewerDashboard As CrystalReportViewer
    Private _laporanDashboard As ReportDocument
    Private _dataLaporanDashboard As DataSet
    Private _dashboardPerluDimuat As Boolean = True

    ' Riwayat Penerimaan filter state
    Private _riwayatFilterNomor As String = ""
    Private _riwayatFilterDari As DateTime? = Nothing
    Private _riwayatFilterSampai As DateTime? = Nothing
    Private _selectedRiwayatNoPenerimaan As String = ""

    Private Shared ReadOnly KulturBarangMasuk As New Globalization.CultureInfo("id-ID")
    Private Shared ReadOnly PrefiksBarangMasuk As New Dictionary(Of String, String)(StringComparer.OrdinalIgnoreCase) From {
        {"Pupuk", "PPK"}, {"Pestisida", "PST"}, {"Herbisida", "HRB"},
        {"Benih", "BNH"}, {"Perlengkapan", "ALT"}
    }
    Private _dtDraftPenerimaan As DataTable
    Private _itemMasukDiubah As DataRow
    Private _sedangSimpanPenerimaan As Boolean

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
        _viewerDashboard = TryCast(tlpDashboard.GetControlFromPosition(0, 1), CrystalReportViewer)
        If _viewerDashboard IsNot Nothing Then _viewerDashboard.ShowPrintButton = False
        btnCetakDashboard.Text = "Cetak Laporan"

        ' Luruskan posisi tombol & ikon sidebar
        LuruskanSidebar()

        ' Show default panel
        TampilkanPanel(pnlDashboard, btnDashboard, "Dashboard")

    End Sub

    Private Sub formUtamaAdmin_Shown(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Shown

        MuatLaporanDashboardJikaPerlu()
    End Sub

    Private Sub formUtamaAdmin_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        Try
            If _viewerDashboard IsNot Nothing AndAlso Not _viewerDashboard.IsDisposed Then
                _viewerDashboard.ReportSource = Nothing
            End If
        Finally
            LepasLaporanDashboard(_laporanDashboard, _dataLaporanDashboard)
            _laporanDashboard = Nothing
            _dataLaporanDashboard = Nothing
        End Try
    End Sub

#End Region

#Region "Data Barang UI Initialization"

    Private Sub InitializeDataBarangUI()
        ' Set default active status filter
        UpdateStatusFilterButtons("Semua")
        txtHargaBeliBarang.ReadOnly = False
        txtHargaBeliBarang.TabStop = True
        txtHargaBeliBarang.BackColor = SystemColors.Window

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

#Region "Barang Masuk"

    Private Sub InitializeBarangMasukUI()
        _dtDraftPenerimaan = New DataTable()
        _dtDraftPenerimaan.Columns.Add("BarangId", GetType(Integer))
        _dtDraftPenerimaan.Columns.Add("Kode", GetType(String))
        _dtDraftPenerimaan.Columns.Add("Nama", GetType(String))
        _dtDraftPenerimaan.Columns.Add("Kategori", GetType(String))
        _dtDraftPenerimaan.Columns.Add("Satuan", GetType(String))
        _dtDraftPenerimaan.Columns.Add("Jumlah", GetType(Integer))
        _dtDraftPenerimaan.Columns.Add("HargaBeli", GetType(Decimal))
        _dtDraftPenerimaan.Columns.Add("HargaJual", GetType(Decimal))
        _dtDraftPenerimaan.Columns.Add("Subtotal", GetType(Decimal), "Jumlah * HargaBeli")

        For Each kolom As DataGridViewColumn In New DataGridViewColumn() {
            colMasukHargaBeli, colMasukHargaJual, colMasukSubtotal
        }
            kolom.DefaultCellStyle.Format = "#,##0.##"
            kolom.DefaultCellStyle.FormatProvider = KulturBarangMasuk
        Next

        lblKodeBarangMasukForm.Text = "Kode"
        txtCariBarangMasuk.AutoCompleteSource = AutoCompleteSource.CustomSource
        txtCariBarangMasuk.AutoCompleteMode = AutoCompleteMode.Suggest
        MuatKategoriBarangMasuk()
        LoadBarangMasukComboBox()
        ResetPenerimaan()

        AddHandler txtCariBarangMasuk.TextChanged, AddressOf CariBarangMasuk
        AddHandler cmbBarangMasuk.SelectedIndexChanged, AddressOf PilihBarangMasuk
        AddHandler cmbKategoriMasuk.SelectedIndexChanged, AddressOf PilihKategoriBarangMasuk
        AddHandler nudJumlahMasuk.ValueChanged, AddressOf PerbaruiSubtotalBarangMasuk
        AddHandler nudJumlahDiterimaForm.ValueChanged, AddressOf PerbaruiSubtotalBarangMasuk
        AddHandler txtHargaBeliMasuk.TextChanged, AddressOf PerbaruiSubtotalBarangMasuk
        AddHandler txtHargaBeliMasukForm.TextChanged, AddressOf PerbaruiSubtotalBarangMasuk
        AddHandler dtpTanggalMasuk.ValueChanged, AddressOf TanggalBarangMasukBerubah
        AddHandler dgvDetailBarangMasuk.SelectionChanged, AddressOf SeleksiDaftarBarangMasuk
        AddHandler btnTambahBarangMasuk.Click, AddressOf TambahAtauUbahItemMasuk
        AddHandler btnTambahKeDaftarBaru.Click, AddressOf TambahAtauUbahItemMasuk
        AddHandler btnUbahItem.Click, AddressOf UbahItemMasuk
        AddHandler btnHapusItem.Click, AddressOf HapusItemMasuk
        AddHandler btnBatalUbahTerdaftar.Click, AddressOf BatalUbahItemMasuk
        AddHandler btnBatalPenerimaan.Click, AddressOf BatalUbahItemMasuk
        AddHandler btnBatalMasuk.Click, AddressOf BatalPenerimaan
        AddHandler btnSimpanMasuk.Click, AddressOf SimpanPenerimaan
    End Sub

    Private Sub MuatSaranBarangMasuk()
        Dim saran As New AutoCompleteStringCollection()
        For Each row As DataRow In _dtDataBarang.Rows
            If Convert.ToBoolean(row("status_aktif")) Then
                Dim kode = row("kode").ToString()
                Dim nama = row("nama").ToString()
                saran.Add(nama & " [" & kode & "]")
                saran.Add(kode & " - " & nama)
            End If
        Next
        txtCariBarangMasuk.AutoCompleteCustomSource = saran
    End Sub

    Private Sub LoadBarangMasukComboBox()
        If _itemMasukDiubah IsNot Nothing AndAlso CInt(_itemMasukDiubah("BarangId")) > 0 Then Return

        Dim pilihan = TryCast(cmbBarangMasuk.SelectedItem, BarangComboItem)
        Dim cari = txtCariBarangMasuk.Text.Trim()
        Dim barangAktif As New List(Of BarangComboItem)
        Dim namaNonaktif As String = ""
        Dim indeksTepat As Integer = -1

        If _dtDataBarang IsNot Nothing Then
            For Each row As DataRow In _dtDataBarang.Rows
                Dim kode = row("kode").ToString()
                Dim nama = row("nama").ToString()
                Dim tepat = String.Equals(cari, nama & " [" & kode & "]", StringComparison.OrdinalIgnoreCase) OrElse
                            String.Equals(cari, kode & " - " & nama, StringComparison.OrdinalIgnoreCase) OrElse
                            String.Equals(cari, kode, StringComparison.OrdinalIgnoreCase)
                If Not tepat AndAlso kode.IndexOf(cari, StringComparison.OrdinalIgnoreCase) < 0 AndAlso
                   nama.IndexOf(cari, StringComparison.OrdinalIgnoreCase) < 0 Then Continue For

                If Not Convert.ToBoolean(row("status_aktif")) Then
                    If namaNonaktif.Length = 0 Then namaNonaktif = nama
                    Continue For
                End If

                If tepat Then indeksTepat = barangAktif.Count
                barangAktif.Add(New BarangComboItem With {
                    .IdBarang = Convert.ToInt32(row("id_barang")),
                    .Kode = kode,
                    .Nama = nama,
                    .Satuan = row("satuan").ToString(),
                    .Stok = Convert.ToInt32(row("stok")),
                    .HargaBeliTerakhir = If(row.IsNull("harga_beli_terakhir"), 0D, Convert.ToDecimal(row("harga_beli_terakhir"))),
                    .HargaJual = If(row.IsNull("harga_jual"), 0D, Convert.ToDecimal(row("harga_jual")))
                })
            Next
        End If

        cmbBarangMasuk.BeginUpdate()
        Try
            cmbBarangMasuk.DisplayMember = NameOf(BarangComboItem.DisplayText)
            cmbBarangMasuk.Items.Clear()
            cmbBarangMasuk.Items.AddRange(barangAktif.ToArray())
            If indeksTepat >= 0 Then
                cmbBarangMasuk.SelectedIndex = indeksTepat
            ElseIf pilihan IsNot Nothing Then
                cmbBarangMasuk.SelectedIndex = barangAktif.FindIndex(Function(item) item.IdBarang = pilihan.IdBarang)
            End If
        Finally
            cmbBarangMasuk.EndUpdate()
        End Try

        PilihBarangMasuk(Nothing, EventArgs.Empty)
        If cari.Length > 0 AndAlso barangAktif.Count = 0 Then
            lblInfoBarangDiterima.Text = If(namaNonaktif.Length > 0,
                                          "Barang nonaktif. Aktifkan di Data Barang untuk menerima stok.",
                                          "Barang terdaftar tidak ditemukan.")
        End If
    End Sub

    Private Sub CariBarangMasuk(sender As Object, e As EventArgs)
        LoadBarangMasukComboBox()
    End Sub

    Private Sub PilihBarangMasuk(sender As Object, e As EventArgs)
        Dim barang = TryCast(cmbBarangMasuk.SelectedItem, BarangComboItem)
        If barang Is Nothing Then
            lblInfoBarangDiterima.Text = "Pilih barang terdaftar untuk melihat stok."
            txtHargaBeliMasuk.Clear()
            txtHargaJualTerdaftar.Clear()
            Return
        End If

        lblInfoBarangDiterima.Text = $"Stok saat ini: {barang.Stok.ToString("N0", KulturBarangMasuk)} {barang.Satuan}"
        txtHargaBeliMasuk.Text = barang.HargaBeliTerakhir.ToString("#,##0.##", KulturBarangMasuk)
        txtHargaJualTerdaftar.Text = barang.HargaJual.ToString("#,##0.##", KulturBarangMasuk)
    End Sub

    Private Sub MuatKategoriBarangMasuk()
        Dim kategori = _dtDataBarang.AsEnumerable().
            Select(Function(row) row("kategori").ToString()).
            Where(Function(nama) Not String.IsNullOrWhiteSpace(nama)).
            Distinct(StringComparer.OrdinalIgnoreCase).ToList()
        If kategori.Count = 0 Then kategori.AddRange(PrefiksBarangMasuk.Keys)
        kategori.Sort(StringComparer.CurrentCultureIgnoreCase)

        Dim pilihan = cmbKategoriMasuk.Text
        cmbKategoriMasuk.BeginUpdate()
        Try
            cmbKategoriMasuk.Items.Clear()
            cmbKategoriMasuk.Items.AddRange(kategori.ToArray())
            cmbKategoriMasuk.SelectedIndex = cmbKategoriMasuk.FindStringExact(pilihan)
        Finally
            cmbKategoriMasuk.EndUpdate()
        End Try
    End Sub

    Private Sub PilihKategoriBarangMasuk(sender As Object, e As EventArgs)
        Dim kategori = cmbKategoriMasuk.Text.Trim()
        If kategori.Length = 0 Then
            txtKodeBarangMasukForm.Clear()
            Return
        End If

        If _itemMasukDiubah IsNot Nothing AndAlso CInt(_itemMasukDiubah("BarangId")) = 0 AndAlso
           String.Equals(kategori, CStr(_itemMasukDiubah("Kategori")), StringComparison.OrdinalIgnoreCase) Then
            Dim kodeLama = CStr(_itemMasukDiubah("Kode"))
            If Not _dtDataBarang.AsEnumerable().Any(
                Function(row) String.Equals(row("kode").ToString(), kodeLama, StringComparison.OrdinalIgnoreCase)) Then
                txtKodeBarangMasukForm.Text = kodeLama
                Return
            End If
        End If

        txtKodeBarangMasukForm.Text = BuatKodeBarangMasuk(kategori)
    End Sub

    Private Function BuatKodeBarangMasuk(kategori As String) As String
        Dim prefiks As String = Nothing
        If Not PrefiksBarangMasuk.TryGetValue(kategori, prefiks) Then
            prefiks = kategori.Substring(0, Math.Min(3, kategori.Length)).ToUpperInvariant()
        End If
        prefiks &= "-"

        Dim nomorTerakhir As Long = 0
        Dim kodeTerpakai = _dtDataBarang.AsEnumerable().Select(Function(row) row("kode").ToString()).
            Concat(_dtDraftPenerimaan.AsEnumerable().
                   Where(Function(row) row IsNot _itemMasukDiubah).
                   Select(Function(row) CStr(row("Kode"))))
        For Each kode In kodeTerpakai
            Dim nomor As Integer
            If kode.StartsWith(prefiks, StringComparison.OrdinalIgnoreCase) AndAlso
               Integer.TryParse(kode.Substring(prefiks.Length), nomor) Then
                nomorTerakhir = Math.Max(nomorTerakhir, CLng(nomor))
            End If
        Next

        Return prefiks & (nomorTerakhir + 1).ToString("000", Globalization.CultureInfo.InvariantCulture)
    End Function

    Private Function BacaHargaBarangMasuk(teks As String, ByRef harga As Decimal, Optional izinkanNol As Boolean = False) As Boolean
        Dim nilai = teks.Trim()
        If Not System.Text.RegularExpressions.Regex.IsMatch(nilai, "^(?:[0-9]+|[0-9]{1,3}(?:\.[0-9]{3})+)(?:,[0-9]{1,2})?$") Then
            Return False
        End If
        Return Decimal.TryParse(nilai, Globalization.NumberStyles.Number, KulturBarangMasuk, harga) AndAlso (izinkanNol OrElse harga > 0D)
    End Function

    Private Sub PerbaruiSubtotalBarangMasuk(sender As Object, e As EventArgs)
        Dim hargaBeli As Decimal
        Dim subtotal As Decimal
        If BacaHargaBarangMasuk(txtHargaBeliMasuk.Text, hargaBeli) AndAlso hargaBeli <= Decimal.MaxValue / nudJumlahMasuk.Value Then
            subtotal = hargaBeli * nudJumlahMasuk.Value
        End If
        lblSubtotalTerdaftarValue.Text = "Rp " & subtotal.ToString("#,##0.##", KulturBarangMasuk)

        subtotal = 0D
        If BacaHargaBarangMasuk(txtHargaBeliMasukForm.Text, hargaBeli) AndAlso hargaBeli <= Decimal.MaxValue / nudJumlahDiterimaForm.Value Then
            subtotal = hargaBeli * nudJumlahDiterimaForm.Value
        End If
        lblTotalHargaBeliValue.Text = "Rp " & subtotal.ToString("#,##0.##", KulturBarangMasuk)
    End Sub

    Private Sub TambahAtauUbahItemMasuk(sender As Object, e As EventArgs)
        Dim barangBaru = sender Is btnTambahKeDaftarBaru
        Dim barang = TryCast(cmbBarangMasuk.SelectedItem, BarangComboItem)
        Dim kategori = cmbKategoriMasuk.Text.Trim()
        Dim nama = txtNamaBarangMasukForm.Text.Trim()
        Dim satuan = txtSatuanMasukForm.Text.Trim()

        If barangBaru Then
            If kategori.Length = 0 OrElse txtKodeBarangMasukForm.TextLength = 0 Then
                TampilkanValidasiBarangMasuk("Pilih kategori untuk mendapatkan kode barang.", cmbKategoriMasuk)
                Return
            End If
            If nama.Length = 0 Then
                TampilkanValidasiBarangMasuk("Isi nama barang.", txtNamaBarangMasukForm)
                Return
            End If
            If satuan.Length = 0 Then
                TampilkanValidasiBarangMasuk("Isi satuan barang.", txtSatuanMasukForm)
                Return
            End If
        ElseIf barang Is Nothing Then
            TampilkanValidasiBarangMasuk("Pilih barang yang akan direstok.", cmbBarangMasuk)
            Return
        End If

        Dim jumlah = CInt(If(barangBaru, nudJumlahDiterimaForm.Value, nudJumlahMasuk.Value))
        Dim kolomHargaBeli = If(barangBaru, txtHargaBeliMasukForm, txtHargaBeliMasuk)
        Dim kolomHargaJual = If(barangBaru, txtHargaJualMasukForm, txtHargaJualTerdaftar)
        Dim hargaBeli As Decimal
        Dim hargaJual As Decimal

        If Not BacaHargaBarangMasuk(kolomHargaBeli.Text, hargaBeli) OrElse hargaBeli > Decimal.MaxValue / jumlah Then
            TampilkanValidasiBarangMasuk("Masukkan harga beli yang valid, misalnya 12.500 atau 12.500,50.", kolomHargaBeli)
            Return
        End If
        If Not BacaHargaBarangMasuk(kolomHargaJual.Text, hargaJual) Then
            TampilkanValidasiBarangMasuk("Masukkan harga jual yang lebih dari nol.", kolomHargaJual)
            Return
        End If
        If hargaJual <= hargaBeli AndAlso MessageBox.Show(Me, "Harga jual sama dengan atau lebih rendah dari harga beli. Lanjutkan?",
            "Periksa Harga", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then
            kolomHargaJual.Focus()
            Return
        End If

        Dim kode = If(barangBaru, txtKodeBarangMasukForm.Text, barang.Kode)
        If _dtDraftPenerimaan.AsEnumerable().Any(Function(row) row IsNot _itemMasukDiubah AndAlso
            String.Equals(CStr(row("Kode")), kode, StringComparison.OrdinalIgnoreCase)) Then
            TampilkanValidasiBarangMasuk("Barang sudah ada dalam daftar. Pilih barisnya, lalu klik Ubah.", dgvDetailBarangMasuk)
            Return
        End If

        If barangBaru AndAlso _dtDataBarang.AsEnumerable().Any(
            Function(row) String.Equals(row("kode").ToString(), kode, StringComparison.OrdinalIgnoreCase)) Then
            PilihKategoriBarangMasuk(Nothing, EventArgs.Empty)
            TampilkanValidasiBarangMasuk("Kode sebelumnya sudah terpakai. Periksa kode baru, lalu coba lagi.", txtNamaBarangMasukForm)
            Return
        End If

        Dim totalItemLain = _dtDraftPenerimaan.AsEnumerable().
            Where(Function(row) row IsNot _itemMasukDiubah).
            Sum(Function(row) CDec(row("Subtotal")))
        If hargaBeli * jumlah > Decimal.MaxValue - totalItemLain Then
            TampilkanValidasiBarangMasuk("Total nilai penerimaan terlalu besar.", kolomHargaBeli)
            Return
        End If

        Dim item = If(_itemMasukDiubah, _dtDraftPenerimaan.NewRow())
        item("BarangId") = If(barangBaru, 0, barang.IdBarang)
        item("Kode") = kode
        item("Nama") = If(barangBaru, nama, barang.Nama)
        item("Kategori") = If(barangBaru, kategori, "")
        item("Satuan") = If(barangBaru, satuan, barang.Satuan)
        item("Jumlah") = jumlah
        item("HargaBeli") = hargaBeli
        item("HargaJual") = hargaJual
        If _itemMasukDiubah Is Nothing Then _dtDraftPenerimaan.Rows.Add(item)
        AkhiriUbahItemMasuk()
        ResetIsianBarangMasuk(barangBaru)
        TampilkanDaftarBarangMasuk()
    End Sub

    Private Sub TampilkanValidasiBarangMasuk(pesan As String, kontrol As Control)
        MessageBox.Show(Me, pesan, "Barang Masuk", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        kontrol.Focus()
    End Sub

    Private Sub TampilkanDaftarBarangMasuk()
        dgvDetailBarangMasuk.Rows.Clear()
        Dim total As Decimal = 0D
        For Each item As DataRow In _dtDraftPenerimaan.Rows
            Dim jenis = If(CInt(item("BarangId")) = 0, "Barang Baru", "Restok")
            Dim index = dgvDetailBarangMasuk.Rows.Add(item("Kode"), item("Nama"), jenis, item("Jumlah"),
                                                    item("HargaBeli"), item("HargaJual"), item("Subtotal"))
            dgvDetailBarangMasuk.Rows(index).Tag = item
            total += CDec(item("Subtotal"))
        Next
        dgvDetailBarangMasuk.ClearSelection()
        lblNominalBarangMasuk.Text = "Rp " & total.ToString("#,##0.##", KulturBarangMasuk)
        AturAksiBarangMasuk()
    End Sub

    Private Function ItemMasukTerpilih() As DataRow
        If dgvDetailBarangMasuk.SelectedRows.Count = 0 Then Return Nothing
        Return TryCast(dgvDetailBarangMasuk.SelectedRows(0).Tag, DataRow)
    End Function

    Private Sub SeleksiDaftarBarangMasuk(sender As Object, e As EventArgs)
        AturAksiBarangMasuk()
    End Sub

    Private Sub AturAksiBarangMasuk()
        Dim bolehUbah = Not _sedangSimpanPenerimaan AndAlso _itemMasukDiubah Is Nothing AndAlso ItemMasukTerpilih() IsNot Nothing
        btnUbahItem.Enabled = bolehUbah
        btnHapusItem.Enabled = bolehUbah
        btnSimpanMasuk.Enabled = Not _sedangSimpanPenerimaan AndAlso _itemMasukDiubah Is Nothing AndAlso _dtDraftPenerimaan.Rows.Count > 0
    End Sub

    Private Sub UbahItemMasuk(sender As Object, e As EventArgs)
        Dim item = ItemMasukTerpilih()
        If item Is Nothing OrElse _itemMasukDiubah IsNot Nothing Then Return

        Dim barangBaru = CInt(item("BarangId")) = 0
        If barangBaru Then
            tabBarangMasuk.SelectedTab = tabBaru
            _itemMasukDiubah = item
            cmbKategoriMasuk.SelectedIndex = cmbKategoriMasuk.FindStringExact(CStr(item("Kategori")))
            PilihKategoriBarangMasuk(Nothing, EventArgs.Empty)
            txtNamaBarangMasukForm.Text = CStr(item("Nama"))
            txtSatuanMasukForm.Text = CStr(item("Satuan"))
            nudJumlahDiterimaForm.Value = CDec(item("Jumlah"))
            txtHargaBeliMasukForm.Text = CDec(item("HargaBeli")).ToString("#,##0.##", KulturBarangMasuk)
            txtHargaJualMasukForm.Text = CDec(item("HargaJual")).ToString("#,##0.##", KulturBarangMasuk)
            btnTambahKeDaftarBaru.Text = "Simpan Perubahan"
            btnBatalPenerimaan.Visible = True
            btnTambahBarangMasuk.Enabled = False
            txtNamaBarangMasukForm.Focus()
        Else
            txtCariBarangMasuk.Clear()
            LoadBarangMasukComboBox()
            Dim idBarang = CInt(item("BarangId"))
            Dim cocok = cmbBarangMasuk.Items.OfType(Of BarangComboItem)().FirstOrDefault(Function(barang) barang.IdBarang = idBarang)
            If cocok Is Nothing Then
                TampilkanValidasiBarangMasuk("Barang sudah nonaktif atau tidak tersedia. Hapus dari daftar sebelum menyimpan.", dgvDetailBarangMasuk)
                Return
            End If

            tabBarangMasuk.SelectedTab = tabTerdaftar
            _itemMasukDiubah = item
            cmbBarangMasuk.SelectedItem = cocok
            cmbBarangMasuk.Enabled = False
            txtCariBarangMasuk.Enabled = False
            nudJumlahMasuk.Value = CDec(item("Jumlah"))
            txtHargaBeliMasuk.Text = CDec(item("HargaBeli")).ToString("#,##0.##", KulturBarangMasuk)
            txtHargaJualTerdaftar.Text = CDec(item("HargaJual")).ToString("#,##0.##", KulturBarangMasuk)
            btnTambahBarangMasuk.Text = "Simpan Perubahan"
            btnBatalUbahTerdaftar.Visible = True
            btnTambahKeDaftarBaru.Enabled = False
            nudJumlahMasuk.Focus()
        End If
        AturAksiBarangMasuk()
    End Sub

    Private Sub AkhiriUbahItemMasuk()
        _itemMasukDiubah = Nothing
        txtCariBarangMasuk.Enabled = True
        cmbBarangMasuk.Enabled = True
        btnTambahBarangMasuk.Text = "Tambah ke Daftar"
        btnTambahKeDaftarBaru.Text = "Tambah ke Daftar"
        btnTambahBarangMasuk.Enabled = True
        btnTambahKeDaftarBaru.Enabled = True
        btnBatalUbahTerdaftar.Visible = False
        btnBatalPenerimaan.Visible = False
        AturAksiBarangMasuk()
    End Sub

    Private Sub ResetIsianBarangMasuk(barangBaru As Boolean)
        If barangBaru Then
            cmbKategoriMasuk.SelectedIndex = -1
            txtKodeBarangMasukForm.Clear()
            txtNamaBarangMasukForm.Clear()
            txtSatuanMasukForm.Clear()
            nudJumlahDiterimaForm.Value = 1D
            txtHargaBeliMasukForm.Clear()
            txtHargaJualMasukForm.Clear()
        Else
            cmbBarangMasuk.SelectedIndex = -1
            txtCariBarangMasuk.Clear()
            nudJumlahMasuk.Value = 1D
            txtHargaBeliMasuk.Clear()
            txtHargaJualTerdaftar.Clear()
            lblInfoBarangDiterima.Text = "Pilih barang terdaftar untuk melihat stok."
        End If
        PerbaruiSubtotalBarangMasuk(Nothing, EventArgs.Empty)
    End Sub

    Private Sub BatalUbahItemMasuk(sender As Object, e As EventArgs)
        If _itemMasukDiubah Is Nothing Then Return
        Dim barangBaru = CInt(_itemMasukDiubah("BarangId")) = 0
        AkhiriUbahItemMasuk()
        ResetIsianBarangMasuk(barangBaru)
    End Sub

    Private Sub HapusItemMasuk(sender As Object, e As EventArgs)
        Dim item = ItemMasukTerpilih()
        If item Is Nothing OrElse _itemMasukDiubah IsNot Nothing Then Return
        If MessageBox.Show(Me, $"Hapus {item("Nama")} dari daftar penerimaan?", "Hapus Barang",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return

        _dtDraftPenerimaan.Rows.Remove(item)
        TampilkanDaftarBarangMasuk()
    End Sub

    Private Sub ResetPenerimaan()
        AkhiriUbahItemMasuk()
        _dtDraftPenerimaan.Clear()
        ResetIsianBarangMasuk(False)
        ResetIsianBarangMasuk(True)
        tabBarangMasuk.SelectedTab = tabTerdaftar
        If dtpTanggalMasuk.Value.Date <> Date.Today Then
            dtpTanggalMasuk.Value = Date.Today
        ElseIf pnlBarangMasuk.Visible Then
            TampilkanNomorPenerimaan()
        End If
        txtPetugasMasuk.Text = Database.SesiNamaPengguna
        TampilkanDaftarBarangMasuk()
    End Sub

    Private Sub BatalPenerimaan(sender As Object, e As EventArgs)
        If _dtDraftPenerimaan.Rows.Count > 0 AndAlso
           MessageBox.Show(Me, "Batalkan penerimaan dan kosongkan daftar barang?", "Batal Penerimaan",
                           MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
        ResetPenerimaan()
    End Sub

    Private Sub TanggalBarangMasukBerubah(sender As Object, e As EventArgs)
        If pnlBarangMasuk.Visible Then TampilkanNomorPenerimaan()
    End Sub

    Private Sub TampilkanNomorPenerimaan()
        txtNomorMasuk.Clear()
        Try
            Dim prefiks = "BM-" & dtpTanggalMasuk.Value.ToString("yyyyMMdd", Globalization.CultureInfo.InvariantCulture) & "-"
            Using koneksi As New MySqlConnection(Database.ConnString)
                koneksi.Open()
                Using cmd As New MySqlCommand("
                    SELECT COALESCE(MAX(CAST(SUBSTRING_INDEX(no_penerimaan, '-', -1) AS UNSIGNED)), 0)
                    FROM BARANG_MASUK WHERE no_penerimaan LIKE @prefiks", koneksi)
                    cmd.Parameters.AddWithValue("@prefiks", prefiks & "%")
                    Dim urutan = Convert.ToInt64(cmd.ExecuteScalar()) + 1
                    txtNomorMasuk.Text = prefiks & urutan.ToString("000", Globalization.CultureInfo.InvariantCulture)
                End Using
            End Using
        Catch ex As MySqlException
            MessageBox.Show(Me, "Nomor penerimaan belum bisa dimuat. " & ex.Message,
                            "Penerimaan Stok", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    Private Sub SimpanPenerimaan(sender As Object, e As EventArgs)
        If _sedangSimpanPenerimaan OrElse _itemMasukDiubah IsNot Nothing OrElse _dtDraftPenerimaan.Rows.Count = 0 Then Return

        _sedangSimpanPenerimaan = True
        AturAksiBarangMasuk()
        Try
            If txtNomorMasuk.TextLength = 0 Then TampilkanNomorPenerimaan()
            Dim noPenerimaan = txtNomorMasuk.Text
            If noPenerimaan.Length = 0 Then Return
            Dim konfirmasi = $"Simpan penerimaan {noPenerimaan} berisi {_dtDraftPenerimaan.Rows.Count} jenis barang dengan total {lblNominalBarangMasuk.Text}?"
            If MessageBox.Show(Me, konfirmasi, "Simpan Penerimaan",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return

            Try
                If Not SimpanDraftBarangMasuk(dtpTanggalMasuk.Value.Date.Add(Date.Now.TimeOfDay), noPenerimaan) Then
                    TampilkanNomorPenerimaan()
                    MessageBox.Show(Me, "Nomor sebelumnya sudah terpakai. Daftar barang masih tersedia. Periksa nomor lalu klik Simpan lagi.",
                                    "Penerimaan Stok", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Return
                End If
            Catch ex As MySqlException When ex.Number = 1062
                LoadDataBarang()
                MessageBox.Show(Me, "Kode barang baru sudah digunakan. Pilih item tersebut, klik Ubah untuk mengambil kode baru, lalu coba lagi.",
                                "Konflik Kode Barang", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            Catch ex As Exception
                MessageBox.Show(Me, "Gagal menyimpan penerimaan. " & ex.Message,
                                "Barang Masuk", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End Try

            Try
                ResetPenerimaan()
                LoadDataBarang()
                PopulateCategoryComboBoxes()
                ApplyDataBarangFilters()
                LoadBarangMasukComboBox()
                MuatKategoriBarangMasuk()
                RefreshDashboard()
            Catch ex As Exception
                MessageBox.Show(Me, $"Penerimaan {noPenerimaan} tersimpan, tetapi tampilan gagal diperbarui. {ex.Message}",
                                "Barang Masuk", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End Try
            MessageBox.Show(Me, $"Penerimaan {noPenerimaan} berhasil disimpan.",
                            "Barang Masuk", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Finally
            _sedangSimpanPenerimaan = False
            AturAksiBarangMasuk()
        End Try
    End Sub

    Private Function SimpanDraftBarangMasuk(tanggal As DateTime, noPenerimaan As String) As Boolean
        Using koneksi As New MySqlConnection(Database.ConnString)
            koneksi.Open()
            Using transaksi = koneksi.BeginTransaction(IsolationLevel.ReadCommitted)
                Dim pengguna = Database.SesiIdPengguna
                If pengguna <= 0 Then
                    Using cmd As New MySqlCommand("SELECT id_pengguna FROM PENGGUNA WHERE nama_pengguna = @nama", koneksi, transaksi)
                        cmd.Parameters.AddWithValue("@nama", Database.SesiNamaPengguna)
                        pengguna = Convert.ToInt32(cmd.ExecuteScalar())
                    End Using
                End If
                If pengguna <= 0 Then Throw New InvalidOperationException("Sesi admin tidak tersedia. Masuk kembali.")

                Dim penerimaanId As Long
                Try
                    Using cmd As New MySqlCommand("
                        INSERT INTO BARANG_MASUK (no_penerimaan, tanggal_masuk, id_pengguna)
                        VALUES (@nomor, @tanggal, @pengguna)", koneksi, transaksi)
                        cmd.Parameters.AddWithValue("@nomor", noPenerimaan)
                        cmd.Parameters.AddWithValue("@tanggal", tanggal)
                        cmd.Parameters.AddWithValue("@pengguna", pengguna)
                        cmd.ExecuteNonQuery()
                        penerimaanId = cmd.LastInsertedId
                    End Using
                Catch ex As MySqlException When ex.Number = 1062
                    transaksi.Rollback()
                    Return False
                End Try

                For Each item As DataRow In _dtDraftPenerimaan.Rows
                    SimpanDetailBarangMasuk(koneksi, transaksi, penerimaanId, item)
                Next
                transaksi.Commit()
                Return True
            End Using
        End Using
    End Function

    Private Sub SimpanDetailBarangMasuk(koneksi As MySqlConnection, transaksi As MySqlTransaction, penerimaanId As Long, item As DataRow)
        Dim barangId As Long = CLng(item("BarangId"))

        If barangId = 0 Then
            Using cmd As New MySqlCommand("
                INSERT INTO BARANG (kode_barang, nama_barang, kategori, satuan, harga_beli, harga_jual, stok, status_aktif)
                VALUES (@kode, @nama, @kategori, @satuan, @beli, @jual, @jumlah, 1)", koneksi, transaksi)
                cmd.Parameters.AddWithValue("@kode", item("Kode"))
                cmd.Parameters.AddWithValue("@nama", item("Nama"))
                cmd.Parameters.AddWithValue("@kategori", item("Kategori"))
                cmd.Parameters.AddWithValue("@satuan", item("Satuan"))
                cmd.Parameters.AddWithValue("@beli", item("HargaBeli"))
                cmd.Parameters.AddWithValue("@jual", item("HargaJual"))
                cmd.Parameters.AddWithValue("@jumlah", item("Jumlah"))
                cmd.ExecuteNonQuery()
                barangId = cmd.LastInsertedId
            End Using
        Else
            Using cmd As New MySqlCommand("
                UPDATE BARANG
                SET stok = stok + @jumlah, harga_beli = @beli, harga_jual = @jual
                WHERE id_barang = @barang AND status_aktif = 1", koneksi, transaksi)
                cmd.Parameters.AddWithValue("@jumlah", item("Jumlah"))
                cmd.Parameters.AddWithValue("@beli", item("HargaBeli"))
                cmd.Parameters.AddWithValue("@jual", item("HargaJual"))
                cmd.Parameters.AddWithValue("@barang", barangId)
                If cmd.ExecuteNonQuery() <> 1 Then
                    Throw New InvalidOperationException($"Barang {item("Kode")} sudah nonaktif atau tidak tersedia. Hapus dari daftar.")
                End If
            End Using
        End If

        Using cmd As New MySqlCommand("
            INSERT INTO DETAIL_BARANG_MASUK (id_barang_masuk, id_barang, jumlah, harga_beli)
            VALUES (@penerimaan, @barang, @jumlah, @beli)", koneksi, transaksi)
            cmd.Parameters.AddWithValue("@penerimaan", penerimaanId)
            cmd.Parameters.AddWithValue("@barang", barangId)
            cmd.Parameters.AddWithValue("@jumlah", item("Jumlah"))
            cmd.Parameters.AddWithValue("@beli", item("HargaBeli"))
            cmd.ExecuteNonQuery()
        End Using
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
        colBarangHargaBeli.DataPropertyName = "harga_beli_terakhir"
        colBarangHargaBeli.DefaultCellStyle.Format = "#,##0.##"
        colBarangHargaBeli.DefaultCellStyle.FormatProvider = KulturBarangMasuk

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
        MuatSaranBarangMasuk()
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
        txtHargaBeliBarang.Text = If(row.IsNull("harga_beli_terakhir"), "", Convert.ToDecimal(row("harga_beli_terakhir")).ToString("#,##0.##", KulturBarangMasuk))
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

        Dim hargaBeli As Decimal = 0
        If Not String.IsNullOrWhiteSpace(txtHargaBeliBarang.Text) Then
            If Not BacaHargaBarangMasuk(txtHargaBeliBarang.Text, hargaBeli, izinkanNol:=True) Then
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

    Private Sub RefreshDashboard()
        _dashboardPerluDimuat = True
        If pnlDashboard.Visible Then MuatLaporanDashboardJikaPerlu()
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
                For Each picSidebar As PictureBox In sidebarPics
                    picSidebar.Left = minPicX
                Next
            End If
        End If
    End Sub

    Private Sub btnDashboard_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDashboard.Click

        TampilkanPanel(pnlDashboard, btnDashboard, "Dashboard")
        RefreshDashboard()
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
        If _dtDraftPenerimaan.Rows.Count = 0 OrElse txtNomorMasuk.TextLength = 0 Then TampilkanNomorPenerimaan()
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
        If Not MuatLaporanDashboardJikaPerlu() Then Return

        Try
            _viewerDashboard.PrintReport()
        Catch ex As Exception
            MessageBox.Show(Me, "Gagal membuka dialog cetak. " & ex.Message,
                            "Cetak Laporan", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub lnkKembaliDataStok_LinkClicked(
        sender As Object,
        e As LinkLabelLinkClickedEventArgs
    ) Handles lnkKembaliDataStok.LinkClicked

        TampilkanPanel(pnlDataBarang, btnDataBarang, "Kelola Data Barang")
    End Sub

    Private Sub btnCatatBarangMasuk_Click(sender As Object, e As EventArgs) Handles btnCatatBarangMasuk.Click
        pnlBerandaStok.Visible = False
        pnlFormPenerimaanStok.Visible = True
        pnlFormPenerimaanStok.BringToFront()
        ResetPenerimaan()
    End Sub

    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim result = MessageBox.Show("Keluar dari aplikasi?", "Konfirmasi Keluar", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then Application.Exit()
    End Sub

#End Region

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

#Region "Crystal Report Generation"

    ' ============================================================
    ' CRYSTAL REPORT GENERATION - Dashboard Report (3 Charts)
    ' DataSet: 
    '   - KondisiStokChart (Kondisi, JumlahJenis, Urutan, WarnaHex)
    '   - TopProdukChart (NamaBarang, JumlahNota, Urutan)
    '   - TrenTransaksiChart (Bulan, JumlahTransaksi, Urutan, IsCurrentMonth, IsFutureMonth)
    '   - Summary (ReportTitle, ReportDate, ReportTime, TopProdukPeriod, TrenTransaksiYear)
    ' ============================================================
    Private Function MuatLaporanDashboardJikaPerlu() As Boolean
        If Not _dashboardPerluDimuat Then Return True

        Dim peringatan As New List(Of String)
        Dim laporanBaru As ReportDocument = Nothing
        Dim dataBaru As DataSet = Nothing

        Try
            If _viewerDashboard Is Nothing Then
                Throw New InvalidOperationException("CrystalReportViewer belum terpasang di baris kedua panel Dashboard.")
            End If

            Dim templatePath As String = Path.Combine(Application.StartupPath, "CrystalReportDashboard.rpt")
            If Not File.Exists(templatePath) Then
                Throw New FileNotFoundException("Template Dashboard tidak ditemukan di " & templatePath)
            End If

            dataBaru = BuatDataDashboard(peringatan)
            laporanBaru = New ReportDocument()
            laporanBaru.Load(templatePath)

            If laporanBaru.Database.Tables.Count > 0 Then
                laporanBaru.SetDataSource(dataBaru)
            End If

            For Each bagian As Section In laporanBaru.ReportDefinition.Sections
                For Each objek As ReportObject In bagian.ReportObjects
                    Dim sublaporan As SubreportObject = TryCast(objek, SubreportObject)
                    If sublaporan Is Nothing Then Continue For

                    ' Trim to handle trailing spaces in template subreport names
                    Dim srName As String = sublaporan.SubreportName.Trim()

                    Dim namaTabel As String
                    Select Case srName
                        Case "KondisiStokSubreport"
                            namaTabel = "KondisiStokChart"
                        Case "TopProdukSubreport"
                            namaTabel = "TopProdukChart"
                        Case "TrenTransaksiSubreport"
                            namaTabel = "TrenTransaksiChart"
                        Case Else
                            Continue For
                    End Select

                    Try
                        Dim srpt = laporanBaru.OpenSubreport(srName)
                        If srpt IsNot Nothing AndAlso dataBaru.Tables.Contains(namaTabel) Then
                            ' Clear wrong RecordSelectionFormula from template (filters out all data)
                            If srName = "TopProdukSubreport" OrElse srName = "TrenTransaksiSubreport" Then
                                srpt.RecordSelectionFormula = ""
                            End If
                            srpt.SetDataSource(dataBaru.Tables(namaTabel))
                            System.Diagnostics.Debug.WriteLine("Subreport bound: " & srName & " -> " & namaTabel & " (" & dataBaru.Tables(namaTabel).Rows.Count & " rows)")
                        Else
                            System.Diagnostics.Debug.WriteLine("Subreport NOT bound: " & srName & " -> " & namaTabel & " (srpt=" & If(srpt Is Nothing, "null", "ok") & ", table exists=" & dataBaru.Tables.Contains(namaTabel) & ")")
                        End If
                    Catch ex As Exception
                        System.Diagnostics.Debug.WriteLine("Subreport BIND ERROR: " & srName & " -> " & ex.Message)
                    End Try
                Next
            Next

            Dim ringkasan As DataRow = dataBaru.Tables("Summary").Rows(0)
            For Each parameter As ParameterFieldDefinition In laporanBaru.DataDefinition.ParameterFields
                If Not String.IsNullOrEmpty(parameter.ReportName) Then Continue For

                Dim kolom As String = If(parameter.Name = "PrintTime", "ReportTime", parameter.Name)
                If ringkasan.Table.Columns.Contains(kolom) Then
                    laporanBaru.SetParameterValue(parameter.Name, ringkasan(kolom))
                End If
            Next

            Dim laporanLama As ReportDocument = _laporanDashboard
            Dim dataLama As DataSet = _dataLaporanDashboard

            _viewerDashboard.ReportSource = laporanBaru
            _laporanDashboard = laporanBaru
            _dataLaporanDashboard = dataBaru
            laporanBaru = Nothing
            dataBaru = Nothing
            LepasLaporanDashboard(laporanLama, dataLama)

            _viewerDashboard.Visible = True
            _dashboardPerluDimuat = False
        Catch ex As Exception
            If _viewerDashboard IsNot Nothing Then _viewerDashboard.Visible = False
            MessageBox.Show(Me, ex.Message, "Gagal memuat Dashboard",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return False
        Finally
            LepasLaporanDashboard(laporanBaru, dataBaru)
        End Try

        If peringatan.Count > 0 Then
            MessageBox.Show(Me, String.Join(Environment.NewLine, peringatan), "Data Dashboard",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
        Return True
    End Function

    Private Shared Sub LepasLaporanDashboard(laporan As ReportDocument, data As DataSet)
        Try
            If laporan IsNot Nothing Then
                Try
                    laporan.Close()
                Finally
                    laporan.Dispose()
                End Try
            End If
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine(ex.ToString())
        Finally
            If data IsNot Nothing Then data.Dispose()
        End Try
    End Sub

    Private Function BuatDataDashboard(peringatan As List(Of String)) As DataSet
        Dim ds As New DataSet("DashboardDataSet")
        Dim hariIni As DateTime = Date.Today
        Dim tahunTren As Integer = hariIni.Year
        Dim budayaIndonesia = Globalization.CultureInfo.GetCultureInfo("id-ID")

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

                Dim startDate As DateTime = hariIni.AddDays(1 - DashboardTopProdukHari)
                Dim endDate As DateTime = hariIni.AddDays(1)
                Dim query2 As String = "
                    SELECT 
                        b.nama_barang,
                        COUNT(DISTINCT t.id_transaksi) AS jumlah_nota
                    FROM DETAIL_TRANSAKSI dt
                    INNER JOIN TRANSAKSI t ON dt.id_transaksi = t.id_transaksi
                    INNER JOIN BARANG b ON dt.id_barang = b.id_barang
                    WHERE t.tanggal_transaksi >= @startDate AND t.tanggal_transaksi < @endDate
                    GROUP BY b.id_barang, b.nama_barang
                    ORDER BY jumlah_nota DESC, b.nama_barang ASC, b.id_barang ASC
                    LIMIT 5"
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
                Catch ex As MySqlException When ex.Number = 1044 OrElse ex.Number = 1142 OrElse ex.Number = 1143
                    peringatan.Add("Top 5 Produk memerlukan akses baca data transaksi dan detail transaksi.")
                    System.Diagnostics.Debug.WriteLine(ex.ToString())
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
                    WHERE tanggal_transaksi >= @awalTahun AND tanggal_transaksi < @awalTahunBerikutnya
                    GROUP BY MONTH(tanggal_transaksi)
                    ORDER BY MONTH(tanggal_transaksi)"
                Try
                    Using cmd As New MySqlCommand(query3, conn)
                        Dim awalTahun As New DateTime(tahunTren, 1, 1)
                        cmd.Parameters.AddWithValue("@awalTahun", awalTahun)
                        cmd.Parameters.AddWithValue("@awalTahunBerikutnya", awalTahun.AddYears(1))
                        Using rd = cmd.ExecuteReader()
                            Dim transaksiByMonth As New Dictionary(Of Integer, Integer)
                            While rd.Read()
                                transaksiByMonth(Convert.ToInt32(rd("bulan"))) = Convert.ToInt32(rd("jumlah_transaksi"))
                            End While

                            Dim currentMonth = hariIni.Month
                            For m = 1 To 12
                                Dim count = 0
                                transaksiByMonth.TryGetValue(m, count)
                                Dim isCurrent = (m = currentMonth)
                                Dim isFuture = (m > currentMonth)
                                Dim monthName = New DateTime(tahunTren, m, 1).ToString("MMM", budayaIndonesia)
                                dtChart3.Rows.Add(monthName, count, m, isCurrent, isFuture)
                            Next
                        End Using
                    End Using
                Catch ex As MySqlException When ex.Number = 1044 OrElse ex.Number = 1142 OrElse ex.Number = 1143
                    peringatan.Add("Tren Transaksi memerlukan akses baca data transaksi.")
                    System.Diagnostics.Debug.WriteLine(ex.ToString())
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
                Dim periodText As String = $"{DashboardTopProdukHari} hari terakhir"
                dtSummary.Rows.Add("DASHBOARD ADMIN",
                                   hariIni.ToString("dd MMMM yyyy", budayaIndonesia),
                                   DateTime.Now.ToString("HH:mm"),
                                   habisCount + menipisCount + tersediaCount + nonaktifCount,
                                   periodText,
                                   tahunTren)
                ds.Tables.Add(dtSummary)
            End Using
            Return ds
        Catch
            ds.Dispose()
            Throw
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

                Dim query As String = "
                    SELECT 
                        bm.no_penerimaan,
                        bm.tanggal_masuk,
                        p.nama_pengguna AS petugas,
                        b.kode_barang,
                        b.nama_barang,
                        dbm.jumlah,
                        b.satuan,
                        dbm.harga_beli,
                        (dbm.jumlah * dbm.harga_beli) AS subtotal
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
        With CrystalDashboard
            .Dock = DockStyle.Fill
            .ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
            .ShowGroupTreeButton = False
            .ShowCloseButton = False
            .ShowParameterPanelButton = False
            .Zoom(1) ' 1 = page width, 2 = whole page
        End With
    End Sub

    Private Sub CrystalDashboard_Load(sender As Object, e As EventArgs) Handles CrystalDashboard.Load

    End Sub

    Private Sub pnlDashboard_Paint(sender As Object, e As PaintEventArgs) Handles pnlDashboard.Paint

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
    Public Property HargaJual As Decimal

    Public ReadOnly Property DisplayText As String
        Get
            Dim hargaFormatted = HargaBeliTerakhir.ToString("C0", New Globalization.CultureInfo("id-ID"))
            Return $"{Kode} - {Nama} | Stok: {Stok:N0} {Satuan} | Harga Beli: {hargaFormatted}"
        End Get
    End Property
End Class

#End Region