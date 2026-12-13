Imports System.Drawing
Imports System.Windows.Forms
Imports System.ComponentModel

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class formUtamaAdmin
    Inherits Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(formUtamaAdmin))
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle19 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle23 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle20 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle21 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle22 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle24 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle25 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle28 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle26 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle27 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle29 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle30 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle32 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle31 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle33 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.picLogo = New System.Windows.Forms.PictureBox()
        Me.lblBrand = New System.Windows.Forms.Label()
        Me.lblKeterangan = New System.Windows.Forms.Label()
        Me.lblMenu = New System.Windows.Forms.Label()
        Me.btnDashboard = New System.Windows.Forms.Button()
        Me.btnDataBarang = New System.Windows.Forms.Button()
        Me.btnBarangMasuk = New System.Windows.Forms.Button()
        Me.btnRiwayatPenerimaan = New System.Windows.Forms.Button()
        Me.pnlKeluar = New System.Windows.Forms.Panel()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.pnlUtama = New System.Windows.Forms.Panel()
        Me.pnlKonten = New System.Windows.Forms.Panel()
        Me.pnlDashboard = New System.Windows.Forms.Panel()
        Me.tlpDashboard = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlDashboardHeader = New System.Windows.Forms.Panel()
        Me.lblDashboardTitle = New System.Windows.Forms.Label()
        Me.btnCetakDashboard = New System.Windows.Forms.Button()
        Me.tlpChartsGrid = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlChartTopLeft = New System.Windows.Forms.Panel()
        Me.chartKondisiStok = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.pnlChartTopRight = New System.Windows.Forms.Panel()
        Me.chartTopProduk = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.pnlTopProdukHeader = New System.Windows.Forms.Panel()
        Me.cmbTopProdukPeriod = New System.Windows.Forms.ComboBox()
        Me.pnlChartBottom = New System.Windows.Forms.Panel()
        Me.chartTrenTransaksi = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.pnlTrenHeader = New System.Windows.Forms.Panel()
        Me.cmbTrenTransaksiYear = New System.Windows.Forms.ComboBox()
        Me.pnlRiwayatPenerimaan = New System.Windows.Forms.Panel()
        Me.tlpRiwayatPenerimaan = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlRiwayatHeader = New System.Windows.Forms.Panel()
        Me.btnCetakRiwayat = New System.Windows.Forms.Button()
        Me.lblJudulRiwayatPenerimaan = New System.Windows.Forms.Label()
        Me.lblDeskripsiRiwayatPenerimaan = New System.Windows.Forms.Label()
        Me.pnlRiwayatFilter = New System.Windows.Forms.Panel()
        Me.tlpRiwayatFilter = New System.Windows.Forms.TableLayoutPanel()
        Me.lblCariNomor = New System.Windows.Forms.Label()
        Me.txtCariNomor = New System.Windows.Forms.TextBox()
        Me.lblDariTanggal = New System.Windows.Forms.Label()
        Me.dtpDariTanggal = New System.Windows.Forms.DateTimePicker()
        Me.lblSampaiTanggal = New System.Windows.Forms.Label()
        Me.dtpSampaiTanggal = New System.Windows.Forms.DateTimePicker()
        Me.btnTerapkanFilter = New System.Windows.Forms.Button()
        Me.btnResetFilter = New System.Windows.Forms.Button()
        Me.dgvRiwayatPenerimaan = New System.Windows.Forms.DataGridView()
        Me.colRiwayatNomor = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRiwayatTanggal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRiwayatPetugas = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRiwayatJenisBarang = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRiwayatTotal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pnlRiwayatDetail = New System.Windows.Forms.Panel()
        Me.dgvRiwayatDetail = New System.Windows.Forms.DataGridView()
        Me.colDetailKode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDetailNama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDetailJumlah = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDetailSatuan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDetailHargaBeli = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colDetailSubtotal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lblDetailTanggalValue = New System.Windows.Forms.Label()
        Me.lblDetailTanggal = New System.Windows.Forms.Label()
        Me.lblDetailNomorValue = New System.Windows.Forms.Label()
        Me.lblDetailNomor = New System.Windows.Forms.Label()
        Me.lblDetailJudul = New System.Windows.Forms.Label()
        Me.pnlDataBarang = New System.Windows.Forms.Panel()
        Me.tlpDataBarang = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlJudulDataBarang = New System.Windows.Forms.Panel()
        Me.lblDeskripsiDataBarang = New System.Windows.Forms.Label()
        Me.lblPersiapanData = New System.Windows.Forms.Label()
        Me.pnlFormEditBarang = New System.Windows.Forms.Panel()
        Me.tlpFormEditBarang = New System.Windows.Forms.TableLayoutPanel()
        Me.lblFormEditTitle = New System.Windows.Forms.Label()
        Me.lblKodeBarang = New System.Windows.Forms.Label()
        Me.lblNamaBarang = New System.Windows.Forms.Label()
        Me.lblKategoriBarang = New System.Windows.Forms.Label()
        Me.lblSatuanBarang = New System.Windows.Forms.Label()
        Me.txtKodeBarang = New System.Windows.Forms.TextBox()
        Me.txtNamaBarang = New System.Windows.Forms.TextBox()
        Me.cmbKategoriBarang = New System.Windows.Forms.ComboBox()
        Me.txtSatuanBarang = New System.Windows.Forms.TextBox()
        Me.lblStokBarang = New System.Windows.Forms.Label()
        Me.lblHargaBeliBarang = New System.Windows.Forms.Label()
        Me.lblHargaJualBarang = New System.Windows.Forms.Label()
        Me.lblStatusBarang = New System.Windows.Forms.Label()
        Me.txtStokBarang = New System.Windows.Forms.TextBox()
        Me.txtHargaBeliBarang = New System.Windows.Forms.TextBox()
        Me.txtHargaJualBarang = New System.Windows.Forms.TextBox()
        Me.cmbStatusBarang = New System.Windows.Forms.ComboBox()
        Me.tlpTombolEditBarang = New System.Windows.Forms.TableLayoutPanel()
        Me.btnBatalBarang = New System.Windows.Forms.Button()
        Me.btnSimpanBarang = New System.Windows.Forms.Button()
        Me.pnlDaftarBarang = New System.Windows.Forms.Panel()
        Me.tlpDaftarBarang = New System.Windows.Forms.TableLayoutPanel()
        Me.lblJudulDaftarBarang = New System.Windows.Forms.Label()
        Me.pnlSearchFilter = New System.Windows.Forms.Panel()
        Me.tlpSearchFilter = New System.Windows.Forms.TableLayoutPanel()
        Me.picSearchBarang = New System.Windows.Forms.PictureBox()
        Me.txtCariDataBarang = New System.Windows.Forms.TextBox()
        Me.btnClearSearchBarang = New System.Windows.Forms.Button()
        Me.cmbFilterKategoriBarang = New System.Windows.Forms.ComboBox()
        Me.cmbFilterStatusBarang = New System.Windows.Forms.ComboBox()
        Me.btnRefreshBarang = New System.Windows.Forms.Button()
        Me.dgvDataBarang = New System.Windows.Forms.DataGridView()
        Me.colBarangKode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangNama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangKategori = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangSatuan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangHargaBeli = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangHargaJual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangStok = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pnlBarangMasuk = New System.Windows.Forms.Panel()
        Me.pnlFormPenerimaanStok = New System.Windows.Forms.Panel()
        Me.tlpBarangMasukContainer = New System.Windows.Forms.TableLayoutPanel()
        Me.tlpBarangMasuk = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlJudulBarangMasuk = New System.Windows.Forms.Panel()
        Me.lblDeskripsiBarangMasuk = New System.Windows.Forms.Label()
        Me.lblPersiapanMasuk = New System.Windows.Forms.Label()
        Me.lnkKembaliDataStok = New System.Windows.Forms.LinkLabel()
        Me.grpInformasiMasuk = New System.Windows.Forms.GroupBox()
        Me.tlpInformasiMasuk = New System.Windows.Forms.TableLayoutPanel()
        Me.lblNomorMasuk = New System.Windows.Forms.Label()
        Me.txtNomorMasuk = New System.Windows.Forms.TextBox()
        Me.lblTanggalMasuk = New System.Windows.Forms.Label()
        Me.dtpTanggalMasuk = New System.Windows.Forms.DateTimePicker()
        Me.lblPetugasMasuk = New System.Windows.Forms.Label()
        Me.txtPetugasMasuk = New System.Windows.Forms.TextBox()
        Me.grpFormPenerimaan = New System.Windows.Forms.GroupBox()
        Me.tlpFormPenerimaan = New System.Windows.Forms.TableLayoutPanel()
        Me.lblKategoriMasuk = New System.Windows.Forms.Label()
        Me.cmbKategoriMasuk = New System.Windows.Forms.ComboBox()
        Me.lblKodeBarangMasukForm = New System.Windows.Forms.Label()
        Me.txtKodeBarangMasukForm = New System.Windows.Forms.TextBox()
        Me.lblNamaBarangMasukForm = New System.Windows.Forms.Label()
        Me.txtNamaBarangMasukForm = New System.Windows.Forms.TextBox()
        Me.lblSatuanMasukForm = New System.Windows.Forms.Label()
        Me.txtSatuanMasukForm = New System.Windows.Forms.TextBox()
        Me.lblHargaBeliMasukForm = New System.Windows.Forms.Label()
        Me.txtHargaBeliMasukForm = New System.Windows.Forms.TextBox()
        Me.lblHargaJualMasukForm = New System.Windows.Forms.Label()
        Me.txtHargaJualMasukForm = New System.Windows.Forms.TextBox()
        Me.lblJumlahDiterimaForm = New System.Windows.Forms.Label()
        Me.nudJumlahDiterimaForm = New System.Windows.Forms.NumericUpDown()
        Me.lblTotalHargaBeliForm = New System.Windows.Forms.Label()
        Me.lblTotalHargaBeliValue = New System.Windows.Forms.Label()
        Me.pnlButtonsPenerimaan = New System.Windows.Forms.Panel()
        Me.btnBatalPenerimaan = New System.Windows.Forms.Button()
        Me.btnSimpanPenerimaan = New System.Windows.Forms.Button()
        Me.pnlDetailBarangMasuk = New System.Windows.Forms.Panel()
        Me.dgvDetailBarangMasuk = New System.Windows.Forms.DataGridView()
        Me.colMasukKode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMasukNama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMasukJumlah = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMasukHarga = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMasukSubtotal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colMasukHapus = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.lblJudulDetailMasuk = New System.Windows.Forms.Label()
        Me.pnlFooterBarangMasuk = New System.Windows.Forms.Panel()
        Me.lblNominalBarangMasuk = New System.Windows.Forms.Label()
        Me.lblTotalBarangMasuk = New System.Windows.Forms.Label()
        Me.btnBatalMasuk = New System.Windows.Forms.Button()
        Me.pnlJarakTombolMasuk = New System.Windows.Forms.Panel()
        Me.btnSimpanMasuk = New System.Windows.Forms.Button()
        Me.pnlFormDaftarBarangMasuk = New System.Windows.Forms.Panel()
        Me.tlpFormDaftarBarangMasuk = New System.Windows.Forms.TableLayoutPanel()
        Me.lblJudulFormBarangMasuk = New System.Windows.Forms.Label()
        Me.lblKodeBarangMasuk = New System.Windows.Forms.Label()
        Me.txtKodeBarangMasuk = New System.Windows.Forms.TextBox()
        Me.lblNamaBarangMasuk = New System.Windows.Forms.Label()
        Me.txtNamaBarangMasuk = New System.Windows.Forms.TextBox()
        Me.lblKategoriBarangMasuk = New System.Windows.Forms.Label()
        Me.cmbKategoriBarangMasuk = New System.Windows.Forms.ComboBox()
        Me.lblSatuanBarangMasuk = New System.Windows.Forms.Label()
        Me.txtSatuanBarangMasuk = New System.Windows.Forms.TextBox()
        Me.lblHargaBeliBarangMasuk = New System.Windows.Forms.Label()
        Me.txtHargaBeliBarangMasuk = New System.Windows.Forms.TextBox()
        Me.lblHargaJualBarangMasuk = New System.Windows.Forms.Label()
        Me.txtHargaJualBarangMasuk = New System.Windows.Forms.TextBox()
        Me.lblStatusBarangMasuk = New System.Windows.Forms.Label()
        Me.cmbStatusBarangMasuk = New System.Windows.Forms.ComboBox()
        Me.tlpTombolDaftarBarangMasuk = New System.Windows.Forms.TableLayoutPanel()
        Me.btnBatalDaftarBarangMasuk = New System.Windows.Forms.Button()
        Me.btnSimpanDaftarBarangMasuk = New System.Windows.Forms.Button()
        Me.pnlBerandaStok = New System.Windows.Forms.Panel()
        Me.tlpDataStok = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlJudulDataStok = New System.Windows.Forms.Panel()
        Me.lblDeskripsiDataStok = New System.Windows.Forms.Label()
        Me.lblJudulDataStok = New System.Windows.Forms.Label()
        Me.pnlAksiJudulStok = New System.Windows.Forms.Panel()
        Me.btnCatatBarangMasuk = New System.Windows.Forms.Button()
        Me.tlpRingkasanDataStok = New System.Windows.Forms.TableLayoutPanel()
        Me.lblStokTersedia = New System.Windows.Forms.Label()
        Me.lblStokMenipisRingkasan = New System.Windows.Forms.Label()
        Me.lblStokHabis = New System.Windows.Forms.Label()
        Me.tlpFilterDataStok = New System.Windows.Forms.TableLayoutPanel()
        Me.lblCariDataStok = New System.Windows.Forms.Label()
        Me.lblFilterKondisiStok = New System.Windows.Forms.Label()
        Me.txtCariDataStok = New System.Windows.Forms.TextBox()
        Me.cmbKondisiStok = New System.Windows.Forms.ComboBox()
        Me.pnlTabelDataStok = New System.Windows.Forms.Panel()
        Me.dgvDataStok = New System.Windows.Forms.DataGridView()
        Me.colStokKode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStokNama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStokSatuan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStokJumlah = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStokKondisi = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStokRiwayat = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.lblJudulTabelStok = New System.Windows.Forms.Label()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblJudulHalaman = New System.Windows.Forms.Label()
        Me.lblNamaPengguna = New System.Windows.Forms.Label()
        Me.grpTambahBarangMasuk = New System.Windows.Forms.GroupBox()
        Me.tlpTambahBarangMasuk = New System.Windows.Forms.TableLayoutPanel()
        Me.txtCariBarangMasuk = New System.Windows.Forms.TextBox()
        Me.lblInfoBarangDiterima = New System.Windows.Forms.Label()
        Me.btnDaftarBarangBaruMasuk = New System.Windows.Forms.Button()
        Me.lblPilihBarangMasuk = New System.Windows.Forms.Label()
        Me.lblJumlahBarangMasuk = New System.Windows.Forms.Label()
        Me.lblHargaBeliMasuk = New System.Windows.Forms.Label()
        Me.cmbBarangMasuk = New System.Windows.Forms.ComboBox()
        Me.nudJumlahMasuk = New System.Windows.Forms.NumericUpDown()
        Me.txtHargaBeliMasuk = New System.Windows.Forms.TextBox()
        Me.btnTambahBarangMasuk = New System.Windows.Forms.Button()
        Me.pnlRiwayatBarangMasuk = New System.Windows.Forms.Panel()
        Me.dgvRiwayatBarangMasuk = New System.Windows.Forms.DataGridView()
        Me.colRiwayatMasukNomor = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRiwayatMasukTanggal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRiwayatMasukPetugas = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRiwayatMasukTotal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lblJudulRiwayatMasuk = New System.Windows.Forms.Label()
        Me.pnlAksiJudulDataBarang = New System.Windows.Forms.Panel()
        Me.pnlFilterStatusBarang = New System.Windows.Forms.Panel()
        Me.tlpFilterStatusBarang = New System.Windows.Forms.TableLayoutPanel()
        Me.lblGrupStatusDataBarang = New System.Windows.Forms.Label()
        Me.btnFilterSemua = New System.Windows.Forms.Button()
        Me.btnFilterAktif = New System.Windows.Forms.Button()
        Me.btnFilterNonaktif = New System.Windows.Forms.Button()
        Me.tlpFilterDataBarang = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlFilterKondisiStok = New System.Windows.Forms.Panel()
        Me.tlpFilterKondisiStok = New System.Windows.Forms.TableLayoutPanel()
        Me.lblGrupKondisiDataBarang = New System.Windows.Forms.Label()
        Me.btnFilterStokSemua = New System.Windows.Forms.Button()
        Me.btnFilterTersedia = New System.Windows.Forms.Button()
        Me.btnFilterMenipis = New System.Windows.Forms.Button()
        Me.btnFilterHabis = New System.Windows.Forms.Button()
        Me.colBarangKondisiStok = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangHargaBeliTerakhir = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangUbah = New System.Windows.Forms.DataGridViewImageColumn()
        Me.pnlFormDataBarang = New System.Windows.Forms.Panel()
        Me.tlpFormDataBarang = New System.Windows.Forms.TableLayoutPanel()
        Me.lblJudulFormBarang = New System.Windows.Forms.Label()
        Me.nudStokBarang = New System.Windows.Forms.NumericUpDown()
        Me.tlpTombolDataBarang = New System.Windows.Forms.TableLayoutPanel()
        Me.btnUbahBarang = New System.Windows.Forms.Button()
        Me.btnHapusBarang = New System.Windows.Forms.Button()
        Me.DataGridViewImageColumn1 = New System.Windows.Forms.DataGridViewImageColumn()
        Me.pnlSidebar.SuspendLayout()
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlKeluar.SuspendLayout()
        Me.pnlUtama.SuspendLayout()
        Me.pnlKonten.SuspendLayout()
        Me.pnlDashboard.SuspendLayout()
        Me.tlpDashboard.SuspendLayout()
        Me.pnlDashboardHeader.SuspendLayout()
        Me.tlpChartsGrid.SuspendLayout()
        Me.pnlChartTopLeft.SuspendLayout()
        CType(Me.chartKondisiStok, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlChartTopRight.SuspendLayout()
        CType(Me.chartTopProduk, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTopProdukHeader.SuspendLayout()
        Me.pnlChartBottom.SuspendLayout()
        CType(Me.chartTrenTransaksi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTrenHeader.SuspendLayout()
        Me.pnlRiwayatPenerimaan.SuspendLayout()
        Me.tlpRiwayatPenerimaan.SuspendLayout()
        Me.pnlRiwayatHeader.SuspendLayout()
        Me.pnlRiwayatFilter.SuspendLayout()
        Me.tlpRiwayatFilter.SuspendLayout()
        CType(Me.dgvRiwayatPenerimaan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlRiwayatDetail.SuspendLayout()
        CType(Me.dgvRiwayatDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDataBarang.SuspendLayout()
        Me.tlpDataBarang.SuspendLayout()
        Me.pnlJudulDataBarang.SuspendLayout()
        Me.pnlFormEditBarang.SuspendLayout()
        Me.tlpFormEditBarang.SuspendLayout()
        Me.tlpTombolEditBarang.SuspendLayout()
        Me.pnlDaftarBarang.SuspendLayout()
        Me.tlpDaftarBarang.SuspendLayout()
        Me.pnlSearchFilter.SuspendLayout()
        Me.tlpSearchFilter.SuspendLayout()
        CType(Me.picSearchBarang, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.dgvDataBarang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlBarangMasuk.SuspendLayout()
        Me.pnlFormPenerimaanStok.SuspendLayout()
        Me.tlpBarangMasukContainer.SuspendLayout()
        Me.tlpBarangMasuk.SuspendLayout()
        Me.pnlJudulBarangMasuk.SuspendLayout()
        Me.grpInformasiMasuk.SuspendLayout()
        Me.tlpInformasiMasuk.SuspendLayout()
        Me.grpFormPenerimaan.SuspendLayout()
        Me.tlpFormPenerimaan.SuspendLayout()
        CType(Me.nudJumlahDiterimaForm, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlButtonsPenerimaan.SuspendLayout()
        Me.pnlDetailBarangMasuk.SuspendLayout()
        CType(Me.dgvDetailBarangMasuk, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlFooterBarangMasuk.SuspendLayout()
        Me.pnlFormDaftarBarangMasuk.SuspendLayout()
        Me.tlpFormDaftarBarangMasuk.SuspendLayout()
        Me.tlpTombolDaftarBarangMasuk.SuspendLayout()
        Me.pnlBerandaStok.SuspendLayout()
        Me.tlpDataStok.SuspendLayout()
        Me.pnlJudulDataStok.SuspendLayout()
        Me.pnlAksiJudulStok.SuspendLayout()
        Me.tlpRingkasanDataStok.SuspendLayout()
        Me.tlpFilterDataStok.SuspendLayout()
        Me.pnlTabelDataStok.SuspendLayout()
        CType(Me.dgvDataStok, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHeader.SuspendLayout()
        CType(Me.nudJumlahMasuk, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlRiwayatBarangMasuk.SuspendLayout()
        CType(Me.dgvRiwayatBarangMasuk, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.nudStokBarang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlSidebar
        '
        Me.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.pnlSidebar.Controls.Add(Me.picLogo)
        Me.pnlSidebar.Controls.Add(Me.lblBrand)
        Me.pnlSidebar.Controls.Add(Me.lblKeterangan)
        Me.pnlSidebar.Controls.Add(Me.lblMenu)
        Me.pnlSidebar.Controls.Add(Me.btnDashboard)
        Me.pnlSidebar.Controls.Add(Me.btnDataBarang)
        Me.pnlSidebar.Controls.Add(Me.btnBarangMasuk)
        Me.pnlSidebar.Controls.Add(Me.btnRiwayatPenerimaan)
        Me.pnlSidebar.Controls.Add(Me.pnlKeluar)
        Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 0)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Padding = New System.Windows.Forms.Padding(14)
        Me.pnlSidebar.Size = New System.Drawing.Size(220, 800)
        Me.pnlSidebar.TabIndex = 1
        '
        'picLogo
        '
        Me.picLogo.BackColor = System.Drawing.Color.Transparent
        Me.picLogo.Image = Global.AgriMartv2.My.Resources.Resources.logo_agri_1
        Me.picLogo.Location = New System.Drawing.Point(20, 28)
        Me.picLogo.Name = "picLogo"
        Me.picLogo.Padding = New System.Windows.Forms.Padding(6)
        Me.picLogo.Size = New System.Drawing.Size(42, 42)
        Me.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picLogo.TabIndex = 0
        Me.picLogo.TabStop = False
        '
        'lblBrand
        '
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 19.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.White
        Me.lblBrand.Location = New System.Drawing.Point(70, 27)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Size = New System.Drawing.Size(140, 40)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "AgriMart"
        '
        'lblKeterangan
        '
        Me.lblKeterangan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(194, Byte), Integer), CType(CType(215, Byte), Integer), CType(CType(199, Byte), Integer))
        Me.lblKeterangan.Location = New System.Drawing.Point(22, 84)
        Me.lblKeterangan.Name = "lblKeterangan"
        Me.lblKeterangan.Size = New System.Drawing.Size(180, 42)
        Me.lblKeterangan.TabIndex = 2
        Me.lblKeterangan.Text = "Sistem Informasi" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Toko Pertanian"
        '
        'lblMenu
        '
        Me.lblMenu.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.lblMenu.ForeColor = System.Drawing.Color.FromArgb(CType(CType(162, Byte), Integer), CType(CType(194, Byte), Integer), CType(CType(169, Byte), Integer))
        Me.lblMenu.Location = New System.Drawing.Point(24, 148)
        Me.lblMenu.Name = "lblMenu"
        Me.lblMenu.Size = New System.Drawing.Size(170, 22)
        Me.lblMenu.TabIndex = 3
        Me.lblMenu.Text = "MENU UTAMA"
        '
        'btnDashboard
        '
        Me.btnDashboard.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDashboard.FlatAppearance.BorderSize = 0
        Me.btnDashboard.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDashboard.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnDashboard.ForeColor = System.Drawing.Color.White
        Me.btnDashboard.Image = CType(resources.GetObject("btnDashboard.Image"), System.Drawing.Image)
        Me.btnDashboard.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDashboard.Location = New System.Drawing.Point(14, 180)
        Me.btnDashboard.Name = "btnDashboard"
        Me.btnDashboard.Padding = New System.Windows.Forms.Padding(12, 0, 8, 0)
        Me.btnDashboard.Size = New System.Drawing.Size(192, 48)
        Me.btnDashboard.TabIndex = 0
        Me.btnDashboard.Text = "   Dashboard"
        Me.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDashboard.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnDashboard.UseVisualStyleBackColor = False
        '
        'btnDataBarang
        '
        Me.btnDataBarang.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnDataBarang.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDataBarang.FlatAppearance.BorderSize = 0
        Me.btnDataBarang.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnDataBarang.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnDataBarang.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDataBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnDataBarang.ForeColor = System.Drawing.Color.White
        Me.btnDataBarang.Image = CType(resources.GetObject("btnDataBarang.Image"), System.Drawing.Image)
        Me.btnDataBarang.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDataBarang.Location = New System.Drawing.Point(14, 238)
        Me.btnDataBarang.Name = "btnDataBarang"
        Me.btnDataBarang.Padding = New System.Windows.Forms.Padding(12, 0, 8, 0)
        Me.btnDataBarang.Size = New System.Drawing.Size(192, 48)
        Me.btnDataBarang.TabIndex = 1
        Me.btnDataBarang.Text = "   Data Barang"
        Me.btnDataBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnDataBarang.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnDataBarang.UseVisualStyleBackColor = False
        '
        'btnBarangMasuk
        '
        Me.btnBarangMasuk.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnBarangMasuk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBarangMasuk.FlatAppearance.BorderSize = 0
        Me.btnBarangMasuk.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnBarangMasuk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnBarangMasuk.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnBarangMasuk.ForeColor = System.Drawing.Color.White
        Me.btnBarangMasuk.Image = CType(resources.GetObject("btnBarangMasuk.Image"), System.Drawing.Image)
        Me.btnBarangMasuk.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBarangMasuk.Location = New System.Drawing.Point(14, 296)
        Me.btnBarangMasuk.Name = "btnBarangMasuk"
        Me.btnBarangMasuk.Padding = New System.Windows.Forms.Padding(12, 0, 8, 0)
        Me.btnBarangMasuk.Size = New System.Drawing.Size(192, 48)
        Me.btnBarangMasuk.TabIndex = 2
        Me.btnBarangMasuk.Text = "   Barang Masuk"
        Me.btnBarangMasuk.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnBarangMasuk.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnBarangMasuk.UseVisualStyleBackColor = False
        '
        'btnRiwayatPenerimaan
        '
        Me.btnRiwayatPenerimaan.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnRiwayatPenerimaan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRiwayatPenerimaan.FlatAppearance.BorderSize = 0
        Me.btnRiwayatPenerimaan.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.btnRiwayatPenerimaan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnRiwayatPenerimaan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRiwayatPenerimaan.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnRiwayatPenerimaan.ForeColor = System.Drawing.Color.White
        Me.btnRiwayatPenerimaan.Image = CType(resources.GetObject("btnRiwayatPenerimaan.Image"), System.Drawing.Image)
        Me.btnRiwayatPenerimaan.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRiwayatPenerimaan.Location = New System.Drawing.Point(14, 350)
        Me.btnRiwayatPenerimaan.Name = "btnRiwayatPenerimaan"
        Me.btnRiwayatPenerimaan.Padding = New System.Windows.Forms.Padding(12, 0, 8, 0)
        Me.btnRiwayatPenerimaan.Size = New System.Drawing.Size(192, 48)
        Me.btnRiwayatPenerimaan.TabIndex = 3
        Me.btnRiwayatPenerimaan.Text = "   Riwayat"
        Me.btnRiwayatPenerimaan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRiwayatPenerimaan.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnRiwayatPenerimaan.UseVisualStyleBackColor = False
        '
        'pnlKeluar
        '
        Me.pnlKeluar.BackColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(67, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.pnlKeluar.Controls.Add(Me.btnLogout)
        Me.pnlKeluar.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlKeluar.Location = New System.Drawing.Point(14, 738)
        Me.pnlKeluar.Name = "pnlKeluar"
        Me.pnlKeluar.Size = New System.Drawing.Size(192, 48)
        Me.pnlKeluar.TabIndex = 5
        '
        'btnLogout
        '
        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(67, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnLogout.ForeColor = System.Drawing.Color.White
        Me.btnLogout.Image = CType(resources.GetObject("btnLogout.Image"), System.Drawing.Image)
        Me.btnLogout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLogout.Location = New System.Drawing.Point(0, 0)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Padding = New System.Windows.Forms.Padding(12, 0, 8, 0)
        Me.btnLogout.Size = New System.Drawing.Size(192, 48)
        Me.btnLogout.TabIndex = 3
        Me.btnLogout.Text = "   Keluar"
        Me.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLogout.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'pnlUtama
        '
        Me.pnlUtama.Controls.Add(Me.pnlKonten)
        Me.pnlUtama.Controls.Add(Me.pnlHeader)
        Me.pnlUtama.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlUtama.Location = New System.Drawing.Point(220, 0)
        Me.pnlUtama.Name = "pnlUtama"
        Me.pnlUtama.Size = New System.Drawing.Size(1100, 800)
        Me.pnlUtama.TabIndex = 0
        '
        'pnlKonten
        '
        Me.pnlKonten.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.pnlKonten.Controls.Add(Me.pnlDashboard)
        Me.pnlKonten.Controls.Add(Me.pnlRiwayatPenerimaan)
        Me.pnlKonten.Controls.Add(Me.pnlDataBarang)
        Me.pnlKonten.Controls.Add(Me.pnlBarangMasuk)
        Me.pnlKonten.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKonten.Location = New System.Drawing.Point(0, 68)
        Me.pnlKonten.Name = "pnlKonten"
        Me.pnlKonten.Size = New System.Drawing.Size(1100, 732)
        Me.pnlKonten.TabIndex = 0
        '
        'pnlDashboard
        '
        Me.pnlDashboard.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.pnlDashboard.Controls.Add(Me.tlpDashboard)
        Me.pnlDashboard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDashboard.Location = New System.Drawing.Point(0, 0)
        Me.pnlDashboard.Name = "pnlDashboard"
        Me.pnlDashboard.Padding = New System.Windows.Forms.Padding(24, 18, 24, 18)
        Me.pnlDashboard.Size = New System.Drawing.Size(1100, 732)
        Me.pnlDashboard.TabIndex = 2
        '
        'tlpDashboard
        '
        Me.tlpDashboard.ColumnCount = 1
        Me.tlpDashboard.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpDashboard.Controls.Add(Me.pnlDashboardHeader, 0, 0)
        Me.tlpDashboard.Controls.Add(Me.tlpChartsGrid, 0, 1)
        Me.tlpDashboard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpDashboard.Location = New System.Drawing.Point(24, 18)
        Me.tlpDashboard.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpDashboard.Name = "tlpDashboard"
        Me.tlpDashboard.RowCount = 2
        Me.tlpDashboard.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60.0!))
        Me.tlpDashboard.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpDashboard.Size = New System.Drawing.Size(1052, 696)
        Me.tlpDashboard.TabIndex = 0
        '
        'pnlDashboardHeader
        '
        Me.pnlDashboardHeader.BackColor = System.Drawing.Color.Transparent
        Me.pnlDashboardHeader.Controls.Add(Me.lblDashboardTitle)
        Me.pnlDashboardHeader.Controls.Add(Me.btnCetakDashboard)
        Me.pnlDashboardHeader.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDashboardHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlDashboardHeader.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlDashboardHeader.Name = "pnlDashboardHeader"
        Me.pnlDashboardHeader.Padding = New System.Windows.Forms.Padding(0, 8, 0, 0)
        Me.pnlDashboardHeader.Size = New System.Drawing.Size(1052, 60)
        Me.pnlDashboardHeader.TabIndex = 0
        '
        'lblDashboardTitle
        '
        Me.lblDashboardTitle.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblDashboardTitle.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblDashboardTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDashboardTitle.Location = New System.Drawing.Point(0, 8)
        Me.lblDashboardTitle.Name = "lblDashboardTitle"
        Me.lblDashboardTitle.Size = New System.Drawing.Size(300, 52)
        Me.lblDashboardTitle.TabIndex = 0
        Me.lblDashboardTitle.Text = "Dashboard"
        Me.lblDashboardTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnCetakDashboard
        '
        Me.btnCetakDashboard.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCetakDashboard.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.btnCetakDashboard.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCetakDashboard.FlatAppearance.BorderSize = 0
        Me.btnCetakDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCetakDashboard.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCetakDashboard.ForeColor = System.Drawing.Color.White
        Me.btnCetakDashboard.Location = New System.Drawing.Point(900, 12)
        Me.btnCetakDashboard.Name = "btnCetakDashboard"
        Me.btnCetakDashboard.Size = New System.Drawing.Size(140, 36)
        Me.btnCetakDashboard.TabIndex = 1
        Me.btnCetakDashboard.Text = "Cetak Diagram"
        Me.btnCetakDashboard.UseVisualStyleBackColor = False
        '
        'tlpChartsGrid
        '
        Me.tlpChartsGrid.ColumnCount = 2
        Me.tlpChartsGrid.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpChartsGrid.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpChartsGrid.Controls.Add(Me.pnlChartTopLeft, 0, 0)
        Me.tlpChartsGrid.Controls.Add(Me.pnlChartTopRight, 1, 0)
        Me.tlpChartsGrid.Controls.Add(Me.pnlChartBottom, 0, 1)
        Me.tlpChartsGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpChartsGrid.Location = New System.Drawing.Point(0, 60)
        Me.tlpChartsGrid.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpChartsGrid.Name = "tlpChartsGrid"
        Me.tlpChartsGrid.RowCount = 2
        Me.tlpChartsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55.0!))
        Me.tlpChartsGrid.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45.0!))
        Me.tlpChartsGrid.Size = New System.Drawing.Size(1052, 636)
        Me.tlpChartsGrid.TabIndex = 1
        '
        'pnlChartTopLeft
        '
        Me.pnlChartTopLeft.BackColor = System.Drawing.Color.White
        Me.pnlChartTopLeft.Controls.Add(Me.chartKondisiStok)
        Me.pnlChartTopLeft.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlChartTopLeft.Location = New System.Drawing.Point(0, 0)
        Me.pnlChartTopLeft.Margin = New System.Windows.Forms.Padding(0, 0, 6, 6)
        Me.pnlChartTopLeft.Name = "pnlChartTopLeft"
        Me.pnlChartTopLeft.Padding = New System.Windows.Forms.Padding(0, 12, 0, 12)
        Me.pnlChartTopLeft.Size = New System.Drawing.Size(520, 343)
        Me.pnlChartTopLeft.TabIndex = 0
        '
        'chartKondisiStok
        '
        Me.chartKondisiStok.BackColor = System.Drawing.Color.Transparent
        Me.chartKondisiStok.BorderlineColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.chartKondisiStok.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid
        Me.chartKondisiStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.chartKondisiStok.Location = New System.Drawing.Point(0, 12)
        Me.chartKondisiStok.Margin = New System.Windows.Forms.Padding(0)
        Me.chartKondisiStok.Name = "chartKondisiStok"
        Me.chartKondisiStok.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None
        Me.chartKondisiStok.Size = New System.Drawing.Size(520, 319)
        Me.chartKondisiStok.TabIndex = 0
        Me.chartKondisiStok.Text = "Kondisi Stok Barang"
        '
        'pnlChartTopRight
        '
        Me.pnlChartTopRight.BackColor = System.Drawing.Color.White
        Me.pnlChartTopRight.Controls.Add(Me.chartTopProduk)
        Me.pnlChartTopRight.Controls.Add(Me.pnlTopProdukHeader)
        Me.pnlChartTopRight.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlChartTopRight.Location = New System.Drawing.Point(532, 0)
        Me.pnlChartTopRight.Margin = New System.Windows.Forms.Padding(6, 0, 0, 6)
        Me.pnlChartTopRight.Name = "pnlChartTopRight"
        Me.pnlChartTopRight.Padding = New System.Windows.Forms.Padding(0, 12, 0, 12)
        Me.pnlChartTopRight.Size = New System.Drawing.Size(520, 343)
        Me.pnlChartTopRight.TabIndex = 1
        '
        'chartTopProduk
        '
        Me.chartTopProduk.BackColor = System.Drawing.Color.Transparent
        Me.chartTopProduk.BorderlineColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.chartTopProduk.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid
        Me.chartTopProduk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.chartTopProduk.Location = New System.Drawing.Point(0, 48)
        Me.chartTopProduk.Margin = New System.Windows.Forms.Padding(0)
        Me.chartTopProduk.Name = "chartTopProduk"
        Me.chartTopProduk.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None
        Me.chartTopProduk.Size = New System.Drawing.Size(520, 283)
        Me.chartTopProduk.TabIndex = 1
        Me.chartTopProduk.Text = "5 Produk Paling Sering Dibeli"
        '
        'pnlTopProdukHeader
        '
        Me.pnlTopProdukHeader.BackColor = System.Drawing.Color.Transparent
        Me.pnlTopProdukHeader.Controls.Add(Me.cmbTopProdukPeriod)
        Me.pnlTopProdukHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTopProdukHeader.Location = New System.Drawing.Point(0, 12)
        Me.pnlTopProdukHeader.Name = "pnlTopProdukHeader"
        Me.pnlTopProdukHeader.Padding = New System.Windows.Forms.Padding(8, 0, 8, 8)
        Me.pnlTopProdukHeader.Size = New System.Drawing.Size(520, 36)
        Me.pnlTopProdukHeader.TabIndex = 0
        '
        'cmbTopProdukPeriod
        '
        Me.cmbTopProdukPeriod.Dock = System.Windows.Forms.DockStyle.Right
        Me.cmbTopProdukPeriod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTopProdukPeriod.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbTopProdukPeriod.FormattingEnabled = True
        Me.cmbTopProdukPeriod.Location = New System.Drawing.Point(332, 0)
        Me.cmbTopProdukPeriod.Name = "cmbTopProdukPeriod"
        Me.cmbTopProdukPeriod.Size = New System.Drawing.Size(180, 28)
        Me.cmbTopProdukPeriod.TabIndex = 0
        '
        'pnlChartBottom
        '
        Me.pnlChartBottom.BackColor = System.Drawing.Color.White
        Me.tlpChartsGrid.SetColumnSpan(Me.pnlChartBottom, 2)
        Me.pnlChartBottom.Controls.Add(Me.chartTrenTransaksi)
        Me.pnlChartBottom.Controls.Add(Me.pnlTrenHeader)
        Me.pnlChartBottom.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlChartBottom.Location = New System.Drawing.Point(0, 349)
        Me.pnlChartBottom.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlChartBottom.Name = "pnlChartBottom"
        Me.pnlChartBottom.Padding = New System.Windows.Forms.Padding(0, 12, 0, 12)
        Me.pnlChartBottom.Size = New System.Drawing.Size(1052, 287)
        Me.pnlChartBottom.TabIndex = 2
        '
        'chartTrenTransaksi
        '
        Me.chartTrenTransaksi.BackColor = System.Drawing.Color.Transparent
        Me.chartTrenTransaksi.BorderlineColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.chartTrenTransaksi.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid
        Me.chartTrenTransaksi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.chartTrenTransaksi.Location = New System.Drawing.Point(0, 48)
        Me.chartTrenTransaksi.Margin = New System.Windows.Forms.Padding(0)
        Me.chartTrenTransaksi.Name = "chartTrenTransaksi"
        Me.chartTrenTransaksi.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.None
        Me.chartTrenTransaksi.Size = New System.Drawing.Size(1052, 227)
        Me.chartTrenTransaksi.TabIndex = 1
        Me.chartTrenTransaksi.Text = "Tren Transaksi"
        '
        'pnlTrenHeader
        '
        Me.pnlTrenHeader.BackColor = System.Drawing.Color.Transparent
        Me.pnlTrenHeader.Controls.Add(Me.cmbTrenTransaksiYear)
        Me.pnlTrenHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlTrenHeader.Location = New System.Drawing.Point(0, 12)
        Me.pnlTrenHeader.Name = "pnlTrenHeader"
        Me.pnlTrenHeader.Padding = New System.Windows.Forms.Padding(8, 0, 8, 8)
        Me.pnlTrenHeader.Size = New System.Drawing.Size(1052, 36)
        Me.pnlTrenHeader.TabIndex = 0
        '
        'cmbTrenTransaksiYear
        '
        Me.cmbTrenTransaksiYear.Dock = System.Windows.Forms.DockStyle.Right
        Me.cmbTrenTransaksiYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTrenTransaksiYear.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbTrenTransaksiYear.FormattingEnabled = True
        Me.cmbTrenTransaksiYear.Location = New System.Drawing.Point(864, 0)
        Me.cmbTrenTransaksiYear.Name = "cmbTrenTransaksiYear"
        Me.cmbTrenTransaksiYear.Size = New System.Drawing.Size(180, 28)
        Me.cmbTrenTransaksiYear.TabIndex = 0
        '
        'pnlRiwayatPenerimaan
        '
        Me.pnlRiwayatPenerimaan.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.pnlRiwayatPenerimaan.Controls.Add(Me.tlpRiwayatPenerimaan)
        Me.pnlRiwayatPenerimaan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRiwayatPenerimaan.Location = New System.Drawing.Point(0, 0)
        Me.pnlRiwayatPenerimaan.Name = "pnlRiwayatPenerimaan"
        Me.pnlRiwayatPenerimaan.Padding = New System.Windows.Forms.Padding(24, 18, 24, 18)
        Me.pnlRiwayatPenerimaan.Size = New System.Drawing.Size(1100, 732)
        Me.pnlRiwayatPenerimaan.TabIndex = 6
        Me.pnlRiwayatPenerimaan.Visible = False
        '
        'tlpRiwayatPenerimaan
        '
        Me.tlpRiwayatPenerimaan.ColumnCount = 1
        Me.tlpRiwayatPenerimaan.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpRiwayatPenerimaan.Controls.Add(Me.pnlRiwayatHeader, 0, 0)
        Me.tlpRiwayatPenerimaan.Controls.Add(Me.pnlRiwayatFilter, 0, 1)
        Me.tlpRiwayatPenerimaan.Controls.Add(Me.dgvRiwayatPenerimaan, 0, 2)
        Me.tlpRiwayatPenerimaan.Controls.Add(Me.pnlRiwayatDetail, 0, 3)
        Me.tlpRiwayatPenerimaan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpRiwayatPenerimaan.Location = New System.Drawing.Point(24, 18)
        Me.tlpRiwayatPenerimaan.Name = "tlpRiwayatPenerimaan"
        Me.tlpRiwayatPenerimaan.RowCount = 4
        Me.tlpRiwayatPenerimaan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.tlpRiwayatPenerimaan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84.0!))
        Me.tlpRiwayatPenerimaan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55.0!))
        Me.tlpRiwayatPenerimaan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45.0!))
        Me.tlpRiwayatPenerimaan.Size = New System.Drawing.Size(1052, 696)
        Me.tlpRiwayatPenerimaan.TabIndex = 0
        '
        'pnlRiwayatHeader
        '
        Me.pnlRiwayatHeader.Controls.Add(Me.btnCetakRiwayat)
        Me.pnlRiwayatHeader.Controls.Add(Me.lblJudulRiwayatPenerimaan)
        Me.pnlRiwayatHeader.Controls.Add(Me.lblDeskripsiRiwayatPenerimaan)
        Me.pnlRiwayatHeader.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRiwayatHeader.Location = New System.Drawing.Point(3, 3)
        Me.pnlRiwayatHeader.Name = "pnlRiwayatHeader"
        Me.pnlRiwayatHeader.Size = New System.Drawing.Size(1046, 66)
        Me.pnlRiwayatHeader.TabIndex = 0
        '
        'btnCetakRiwayat
        '
        Me.btnCetakRiwayat.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnCetakRiwayat.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.btnCetakRiwayat.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCetakRiwayat.FlatAppearance.BorderSize = 0
        Me.btnCetakRiwayat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCetakRiwayat.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnCetakRiwayat.ForeColor = System.Drawing.Color.White
        Me.btnCetakRiwayat.Location = New System.Drawing.Point(886, 6)
        Me.btnCetakRiwayat.Name = "btnCetakRiwayat"
        Me.btnCetakRiwayat.Size = New System.Drawing.Size(150, 36)
        Me.btnCetakRiwayat.TabIndex = 2
        Me.btnCetakRiwayat.Text = "CETAK LAPORAN"
        Me.btnCetakRiwayat.UseVisualStyleBackColor = False
        '
        'lblJudulRiwayatPenerimaan
        '
        Me.lblJudulRiwayatPenerimaan.AutoSize = True
        Me.lblJudulRiwayatPenerimaan.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulRiwayatPenerimaan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJudulRiwayatPenerimaan.Location = New System.Drawing.Point(0, 0)
        Me.lblJudulRiwayatPenerimaan.Name = "lblJudulRiwayatPenerimaan"
        Me.lblJudulRiwayatPenerimaan.Size = New System.Drawing.Size(356, 41)
        Me.lblJudulRiwayatPenerimaan.TabIndex = 0
        Me.lblJudulRiwayatPenerimaan.Text = "RIWAYAT PENERIMAAN"
        '
        'lblDeskripsiRiwayatPenerimaan
        '
        Me.lblDeskripsiRiwayatPenerimaan.AutoSize = True
        Me.lblDeskripsiRiwayatPenerimaan.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDeskripsiRiwayatPenerimaan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblDeskripsiRiwayatPenerimaan.Location = New System.Drawing.Point(0, 44)
        Me.lblDeskripsiRiwayatPenerimaan.Name = "lblDeskripsiRiwayatPenerimaan"
        Me.lblDeskripsiRiwayatPenerimaan.Size = New System.Drawing.Size(406, 20)
        Me.lblDeskripsiRiwayatPenerimaan.TabIndex = 1
        Me.lblDeskripsiRiwayatPenerimaan.Text = "Daftar riwayat penerimaan stok barang yang telah disimpan"
        '
        'pnlRiwayatFilter
        '
        Me.pnlRiwayatFilter.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.pnlRiwayatFilter.Controls.Add(Me.tlpRiwayatFilter)
        Me.pnlRiwayatFilter.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRiwayatFilter.Location = New System.Drawing.Point(3, 75)
        Me.pnlRiwayatFilter.Name = "pnlRiwayatFilter"
        Me.pnlRiwayatFilter.Padding = New System.Windows.Forms.Padding(12, 10, 12, 10)
        Me.pnlRiwayatFilter.Size = New System.Drawing.Size(1046, 78)
        Me.pnlRiwayatFilter.TabIndex = 2
        '
        'tlpRiwayatFilter
        '
        Me.tlpRiwayatFilter.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.tlpRiwayatFilter.AutoSize = True
        Me.tlpRiwayatFilter.ColumnCount = 7
        Me.tlpRiwayatFilter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120.0!))
        Me.tlpRiwayatFilter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 200.0!))
        Me.tlpRiwayatFilter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100.0!))
        Me.tlpRiwayatFilter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180.0!))
        Me.tlpRiwayatFilter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100.0!))
        Me.tlpRiwayatFilter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180.0!))
        Me.tlpRiwayatFilter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpRiwayatFilter.Controls.Add(Me.lblCariNomor, 0, 0)
        Me.tlpRiwayatFilter.Controls.Add(Me.txtCariNomor, 1, 0)
        Me.tlpRiwayatFilter.Controls.Add(Me.lblDariTanggal, 2, 0)
        Me.tlpRiwayatFilter.Controls.Add(Me.dtpDariTanggal, 3, 0)
        Me.tlpRiwayatFilter.Controls.Add(Me.lblSampaiTanggal, 4, 0)
        Me.tlpRiwayatFilter.Controls.Add(Me.dtpSampaiTanggal, 5, 0)
        Me.tlpRiwayatFilter.Controls.Add(Me.btnTerapkanFilter, 0, 1)
        Me.tlpRiwayatFilter.Controls.Add(Me.btnResetFilter, 2, 1)
        Me.tlpRiwayatFilter.Location = New System.Drawing.Point(12, 10)
        Me.tlpRiwayatFilter.Name = "tlpRiwayatFilter"
        Me.tlpRiwayatFilter.RowCount = 2
        Me.tlpRiwayatFilter.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpRiwayatFilter.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.tlpRiwayatFilter.Size = New System.Drawing.Size(1022, 74)
        Me.tlpRiwayatFilter.TabIndex = 0
        '
        'lblCariNomor
        '
        Me.lblCariNomor.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblCariNomor.AutoSize = True
        Me.lblCariNomor.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblCariNomor.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblCariNomor.Location = New System.Drawing.Point(3, 0)
        Me.lblCariNomor.Name = "lblCariNomor"
        Me.lblCariNomor.Size = New System.Drawing.Size(92, 34)
        Me.lblCariNomor.TabIndex = 0
        Me.lblCariNomor.Text = "No. Penerimaan"
        '
        'txtCariNomor
        '
        Me.txtCariNomor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCariNomor.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtCariNomor.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtCariNomor.Location = New System.Drawing.Point(123, 3)
        Me.txtCariNomor.Name = "txtCariNomor"
        Me.txtCariNomor.Size = New System.Drawing.Size(194, 27)
        Me.txtCariNomor.TabIndex = 1
        '
        'lblDariTanggal
        '
        Me.lblDariTanggal.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblDariTanggal.AutoSize = True
        Me.lblDariTanggal.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblDariTanggal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDariTanggal.Location = New System.Drawing.Point(323, 0)
        Me.lblDariTanggal.Name = "lblDariTanggal"
        Me.lblDariTanggal.Size = New System.Drawing.Size(64, 34)
        Me.lblDariTanggal.TabIndex = 2
        Me.lblDariTanggal.Text = "Dari Tanggal"
        '
        'dtpDariTanggal
        '
        Me.dtpDariTanggal.CustomFormat = "dd/MM/yyyy"
        Me.dtpDariTanggal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtpDariTanggal.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpDariTanggal.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDariTanggal.Location = New System.Drawing.Point(423, 3)
        Me.dtpDariTanggal.Name = "dtpDariTanggal"
        Me.dtpDariTanggal.Size = New System.Drawing.Size(174, 27)
        Me.dtpDariTanggal.TabIndex = 3
        '
        'lblSampaiTanggal
        '
        Me.lblSampaiTanggal.Anchor = System.Windows.Forms.AnchorStyles.Left
        Me.lblSampaiTanggal.AutoSize = True
        Me.lblSampaiTanggal.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblSampaiTanggal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSampaiTanggal.Location = New System.Drawing.Point(603, 0)
        Me.lblSampaiTanggal.Name = "lblSampaiTanggal"
        Me.lblSampaiTanggal.Size = New System.Drawing.Size(64, 34)
        Me.lblSampaiTanggal.TabIndex = 4
        Me.lblSampaiTanggal.Text = "Sampai Tanggal"
        '
        'dtpSampaiTanggal
        '
        Me.dtpSampaiTanggal.CustomFormat = "dd/MM/yyyy"
        Me.dtpSampaiTanggal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtpSampaiTanggal.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dtpSampaiTanggal.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpSampaiTanggal.Location = New System.Drawing.Point(703, 3)
        Me.dtpSampaiTanggal.Name = "dtpSampaiTanggal"
        Me.dtpSampaiTanggal.Size = New System.Drawing.Size(174, 27)
        Me.dtpSampaiTanggal.TabIndex = 5
        '
        'btnTerapkanFilter
        '
        Me.btnTerapkanFilter.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(50, Byte), Integer))
        Me.btnTerapkanFilter.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTerapkanFilter.FlatAppearance.BorderSize = 0
        Me.btnTerapkanFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTerapkanFilter.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnTerapkanFilter.ForeColor = System.Drawing.Color.White
        Me.btnTerapkanFilter.Location = New System.Drawing.Point(3, 37)
        Me.btnTerapkanFilter.Name = "btnTerapkanFilter"
        Me.btnTerapkanFilter.Size = New System.Drawing.Size(114, 28)
        Me.btnTerapkanFilter.TabIndex = 6
        Me.btnTerapkanFilter.Text = "Terapkan"
        Me.btnTerapkanFilter.UseVisualStyleBackColor = False
        '
        'btnResetFilter
        '
        Me.btnResetFilter.BackColor = System.Drawing.Color.White
        Me.btnResetFilter.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnResetFilter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.btnResetFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnResetFilter.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnResetFilter.ForeColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.btnResetFilter.Location = New System.Drawing.Point(323, 37)
        Me.btnResetFilter.Name = "btnResetFilter"
        Me.btnResetFilter.Size = New System.Drawing.Size(94, 28)
        Me.btnResetFilter.TabIndex = 7
        Me.btnResetFilter.Text = "Reset"
        Me.btnResetFilter.UseVisualStyleBackColor = False
        '
        'dgvRiwayatPenerimaan
        '
        Me.dgvRiwayatPenerimaan.AllowUserToAddRows = False
        Me.dgvRiwayatPenerimaan.AllowUserToDeleteRows = False
        Me.dgvRiwayatPenerimaan.AllowUserToResizeRows = False
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.dgvRiwayatPenerimaan.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvRiwayatPenerimaan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRiwayatPenerimaan.BackgroundColor = System.Drawing.Color.White
        Me.dgvRiwayatPenerimaan.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dgvRiwayatPenerimaan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvRiwayatPenerimaan.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvRiwayatPenerimaan.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvRiwayatPenerimaan.ColumnHeadersHeight = 52
        Me.dgvRiwayatPenerimaan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvRiwayatPenerimaan.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colRiwayatNomor, Me.colRiwayatTanggal, Me.colRiwayatPetugas, Me.colRiwayatJenisBarang, Me.colRiwayatTotal})
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvRiwayatPenerimaan.DefaultCellStyle = DataGridViewCellStyle4
        Me.dgvRiwayatPenerimaan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvRiwayatPenerimaan.EnableHeadersVisualStyles = False
        Me.dgvRiwayatPenerimaan.GridColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvRiwayatPenerimaan.Location = New System.Drawing.Point(3, 159)
        Me.dgvRiwayatPenerimaan.MultiSelect = False
        Me.dgvRiwayatPenerimaan.Name = "dgvRiwayatPenerimaan"
        Me.dgvRiwayatPenerimaan.ReadOnly = True
        Me.dgvRiwayatPenerimaan.RowHeadersVisible = False
        Me.dgvRiwayatPenerimaan.RowHeadersWidth = 51
        Me.dgvRiwayatPenerimaan.RowTemplate.Height = 36
        Me.dgvRiwayatPenerimaan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRiwayatPenerimaan.Size = New System.Drawing.Size(1046, 291)
        Me.dgvRiwayatPenerimaan.TabIndex = 2
        '
        'colRiwayatNomor
        '
        Me.colRiwayatNomor.FillWeight = 180.0!
        Me.colRiwayatNomor.HeaderText = "Nomor Penerimaan"
        Me.colRiwayatNomor.MinimumWidth = 120
        Me.colRiwayatNomor.Name = "colRiwayatNomor"
        Me.colRiwayatNomor.ReadOnly = True
        '
        'colRiwayatTanggal
        '
        Me.colRiwayatTanggal.FillWeight = 160.0!
        Me.colRiwayatTanggal.HeaderText = "Tanggal Penerimaan"
        Me.colRiwayatTanggal.MinimumWidth = 120
        Me.colRiwayatTanggal.Name = "colRiwayatTanggal"
        Me.colRiwayatTanggal.ReadOnly = True
        '
        'colRiwayatPetugas
        '
        Me.colRiwayatPetugas.FillWeight = 220.0!
        Me.colRiwayatPetugas.HeaderText = "Petugas Penerima"
        Me.colRiwayatPetugas.MinimumWidth = 150
        Me.colRiwayatPetugas.Name = "colRiwayatPetugas"
        Me.colRiwayatPetugas.ReadOnly = True
        '
        'colRiwayatJenisBarang
        '
        Me.colRiwayatJenisBarang.FillWeight = 140.0!
        Me.colRiwayatJenisBarang.HeaderText = "Jenis Barang"
        Me.colRiwayatJenisBarang.MinimumWidth = 100
        Me.colRiwayatJenisBarang.Name = "colRiwayatJenisBarang"
        Me.colRiwayatJenisBarang.ReadOnly = True
        '
        'colRiwayatTotal
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle3.Format = "N0"
        Me.colRiwayatTotal.DefaultCellStyle = DataGridViewCellStyle3
        Me.colRiwayatTotal.FillWeight = 180.0!
        Me.colRiwayatTotal.HeaderText = "Total (Rp)"
        Me.colRiwayatTotal.MinimumWidth = 140
        Me.colRiwayatTotal.Name = "colRiwayatTotal"
        Me.colRiwayatTotal.ReadOnly = True
        '
        'pnlRiwayatDetail
        '
        Me.pnlRiwayatDetail.BackColor = System.Drawing.Color.White
        Me.pnlRiwayatDetail.Controls.Add(Me.dgvRiwayatDetail)
        Me.pnlRiwayatDetail.Controls.Add(Me.lblDetailTanggalValue)
        Me.pnlRiwayatDetail.Controls.Add(Me.lblDetailTanggal)
        Me.pnlRiwayatDetail.Controls.Add(Me.lblDetailNomorValue)
        Me.pnlRiwayatDetail.Controls.Add(Me.lblDetailNomor)
        Me.pnlRiwayatDetail.Controls.Add(Me.lblDetailJudul)
        Me.pnlRiwayatDetail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRiwayatDetail.Location = New System.Drawing.Point(3, 456)
        Me.pnlRiwayatDetail.Name = "pnlRiwayatDetail"
        Me.pnlRiwayatDetail.Padding = New System.Windows.Forms.Padding(12, 10, 12, 10)
        Me.pnlRiwayatDetail.Size = New System.Drawing.Size(1046, 237)
        Me.pnlRiwayatDetail.TabIndex = 3
        '
        'dgvRiwayatDetail
        '
        Me.dgvRiwayatDetail.AllowUserToAddRows = False
        Me.dgvRiwayatDetail.AllowUserToDeleteRows = False
        Me.dgvRiwayatDetail.AllowUserToResizeRows = False
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvRiwayatDetail.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle5
        Me.dgvRiwayatDetail.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.dgvRiwayatDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRiwayatDetail.BackgroundColor = System.Drawing.Color.White
        Me.dgvRiwayatDetail.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.dgvRiwayatDetail.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvRiwayatDetail.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle6.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle6.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle6.NullValue = Nothing
        DataGridViewCellStyle6.Padding = New System.Windows.Forms.Padding(8)
        DataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(220, Byte), Integer))
        DataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvRiwayatDetail.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle6
        Me.dgvRiwayatDetail.ColumnHeadersHeight = 40
        Me.dgvRiwayatDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvRiwayatDetail.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colDetailKode, Me.colDetailNama, Me.colDetailJumlah, Me.colDetailSatuan, Me.colDetailHargaBeli, Me.colDetailSubtotal})
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvRiwayatDetail.DefaultCellStyle = DataGridViewCellStyle10
        Me.dgvRiwayatDetail.EnableHeadersVisualStyles = False
        Me.dgvRiwayatDetail.GridColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvRiwayatDetail.Location = New System.Drawing.Point(12, 72)
        Me.dgvRiwayatDetail.MultiSelect = False
        Me.dgvRiwayatDetail.Name = "dgvRiwayatDetail"
        Me.dgvRiwayatDetail.ReadOnly = True
        Me.dgvRiwayatDetail.RowHeadersVisible = False
        Me.dgvRiwayatDetail.RowHeadersWidth = 51
        Me.dgvRiwayatDetail.RowTemplate.Height = 32
        Me.dgvRiwayatDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRiwayatDetail.Size = New System.Drawing.Size(1022, 153)
        Me.dgvRiwayatDetail.TabIndex = 5
        '
        'colDetailKode
        '
        Me.colDetailKode.HeaderText = "Kode"
        Me.colDetailKode.MinimumWidth = 80
        Me.colDetailKode.Name = "colDetailKode"
        Me.colDetailKode.ReadOnly = True
        '
        'colDetailNama
        '
        Me.colDetailNama.FillWeight = 220.0!
        Me.colDetailNama.HeaderText = "Nama Barang"
        Me.colDetailNama.MinimumWidth = 150
        Me.colDetailNama.Name = "colDetailNama"
        Me.colDetailNama.ReadOnly = True
        '
        'colDetailJumlah
        '
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colDetailJumlah.DefaultCellStyle = DataGridViewCellStyle7
        Me.colDetailJumlah.FillWeight = 80.0!
        Me.colDetailJumlah.HeaderText = "Jumlah"
        Me.colDetailJumlah.MinimumWidth = 70
        Me.colDetailJumlah.Name = "colDetailJumlah"
        Me.colDetailJumlah.ReadOnly = True
        '
        'colDetailSatuan
        '
        Me.colDetailSatuan.FillWeight = 80.0!
        Me.colDetailSatuan.HeaderText = "Satuan"
        Me.colDetailSatuan.MinimumWidth = 70
        Me.colDetailSatuan.Name = "colDetailSatuan"
        Me.colDetailSatuan.ReadOnly = True
        '
        'colDetailHargaBeli
        '
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colDetailHargaBeli.DefaultCellStyle = DataGridViewCellStyle8
        Me.colDetailHargaBeli.FillWeight = 120.0!
        Me.colDetailHargaBeli.HeaderText = "Harga Beli"
        Me.colDetailHargaBeli.MinimumWidth = 100
        Me.colDetailHargaBeli.Name = "colDetailHargaBeli"
        Me.colDetailHargaBeli.ReadOnly = True
        '
        'colDetailSubtotal
        '
        DataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colDetailSubtotal.DefaultCellStyle = DataGridViewCellStyle9
        Me.colDetailSubtotal.FillWeight = 140.0!
        Me.colDetailSubtotal.HeaderText = "Subtotal"
        Me.colDetailSubtotal.MinimumWidth = 110
        Me.colDetailSubtotal.Name = "colDetailSubtotal"
        Me.colDetailSubtotal.ReadOnly = True
        '
        'lblDetailTanggalValue
        '
        Me.lblDetailTanggalValue.AutoSize = True
        Me.lblDetailTanggalValue.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDetailTanggalValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDetailTanggalValue.Location = New System.Drawing.Point(546, 42)
        Me.lblDetailTanggalValue.Name = "lblDetailTanggalValue"
        Me.lblDetailTanggalValue.Size = New System.Drawing.Size(109, 20)
        Me.lblDetailTanggalValue.TabIndex = 4
        Me.lblDetailTanggalValue.Text = "— Pilih data —"
        '
        'lblDetailTanggal
        '
        Me.lblDetailTanggal.AutoSize = True
        Me.lblDetailTanggal.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblDetailTanggal.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblDetailTanggal.Location = New System.Drawing.Point(400, 42)
        Me.lblDetailTanggal.Name = "lblDetailTanggal"
        Me.lblDetailTanggal.Size = New System.Drawing.Size(155, 20)
        Me.lblDetailTanggal.TabIndex = 3
        Me.lblDetailTanggal.Text = "Tanggal Penerimaan:"
        '
        'lblDetailNomorValue
        '
        Me.lblDetailNomorValue.AutoSize = True
        Me.lblDetailNomorValue.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDetailNomorValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDetailNomorValue.Location = New System.Drawing.Point(153, 42)
        Me.lblDetailNomorValue.Name = "lblDetailNomorValue"
        Me.lblDetailNomorValue.Size = New System.Drawing.Size(109, 20)
        Me.lblDetailNomorValue.TabIndex = 2
        Me.lblDetailNomorValue.Text = "— Pilih data —"
        '
        'lblDetailNomor
        '
        Me.lblDetailNomor.AutoSize = True
        Me.lblDetailNomor.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblDetailNomor.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblDetailNomor.Location = New System.Drawing.Point(12, 42)
        Me.lblDetailNomor.Name = "lblDetailNomor"
        Me.lblDetailNomor.Size = New System.Drawing.Size(150, 20)
        Me.lblDetailNomor.TabIndex = 1
        Me.lblDetailNomor.Text = "Nomor Penerimaan:"
        '
        'lblDetailJudul
        '
        Me.lblDetailJudul.AutoSize = True
        Me.lblDetailJudul.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblDetailJudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblDetailJudul.Location = New System.Drawing.Point(12, 10)
        Me.lblDetailJudul.Name = "lblDetailJudul"
        Me.lblDetailJudul.Size = New System.Drawing.Size(220, 25)
        Me.lblDetailJudul.TabIndex = 0
        Me.lblDetailJudul.Text = "RINCIAN PENERIMAAN"
        '
        'pnlDataBarang
        '
        Me.pnlDataBarang.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.pnlDataBarang.Controls.Add(Me.tlpDataBarang)
        Me.pnlDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDataBarang.Location = New System.Drawing.Point(0, 0)
        Me.pnlDataBarang.Name = "pnlDataBarang"
        Me.pnlDataBarang.Padding = New System.Windows.Forms.Padding(24, 18, 24, 18)
        Me.pnlDataBarang.Size = New System.Drawing.Size(1100, 732)
        Me.pnlDataBarang.TabIndex = 1
        Me.pnlDataBarang.Visible = False
        '
        'tlpDataBarang
        '
        Me.tlpDataBarang.ColumnCount = 1
        Me.tlpDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpDataBarang.Controls.Add(Me.pnlJudulDataBarang, 0, 0)
        Me.tlpDataBarang.Controls.Add(Me.pnlFormEditBarang, 0, 1)
        Me.tlpDataBarang.Controls.Add(Me.pnlDaftarBarang, 0, 2)
        Me.tlpDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpDataBarang.Location = New System.Drawing.Point(24, 18)
        Me.tlpDataBarang.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpDataBarang.Name = "tlpDataBarang"
        Me.tlpDataBarang.RowCount = 3
        Me.tlpDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.tlpDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 220.0!))
        Me.tlpDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpDataBarang.Size = New System.Drawing.Size(1052, 696)
        Me.tlpDataBarang.TabIndex = 0
        '
        'pnlJudulDataBarang
        '
        Me.pnlJudulDataBarang.Controls.Add(Me.lblDeskripsiDataBarang)
        Me.pnlJudulDataBarang.Controls.Add(Me.lblPersiapanData)
        Me.pnlJudulDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlJudulDataBarang.Location = New System.Drawing.Point(0, 0)
        Me.pnlJudulDataBarang.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlJudulDataBarang.Name = "pnlJudulDataBarang"
        Me.pnlJudulDataBarang.Padding = New System.Windows.Forms.Padding(0, 4, 0, 0)
        Me.pnlJudulDataBarang.Size = New System.Drawing.Size(1052, 72)
        Me.pnlJudulDataBarang.TabIndex = 0
        '
        'lblDeskripsiDataBarang
        '
        Me.lblDeskripsiDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblDeskripsiDataBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDeskripsiDataBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblDeskripsiDataBarang.Location = New System.Drawing.Point(0, 42)
        Me.lblDeskripsiDataBarang.Name = "lblDeskripsiDataBarang"
        Me.lblDeskripsiDataBarang.Size = New System.Drawing.Size(1052, 30)
        Me.lblDeskripsiDataBarang.TabIndex = 0
        Me.lblDeskripsiDataBarang.Text = "Kelola produk, harga, dan pantau persediaan barang."
        '
        'lblPersiapanData
        '
        Me.lblPersiapanData.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblPersiapanData.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblPersiapanData.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPersiapanData.Location = New System.Drawing.Point(0, 4)
        Me.lblPersiapanData.Name = "lblPersiapanData"
        Me.lblPersiapanData.Size = New System.Drawing.Size(1052, 38)
        Me.lblPersiapanData.TabIndex = 1
        Me.lblPersiapanData.Text = "Data Barang"
        Me.lblPersiapanData.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlFormEditBarang
        '
        Me.pnlFormEditBarang.BackColor = System.Drawing.Color.White
        Me.pnlFormEditBarang.Controls.Add(Me.tlpFormEditBarang)
        Me.pnlFormEditBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlFormEditBarang.Location = New System.Drawing.Point(0, 72)
        Me.pnlFormEditBarang.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.pnlFormEditBarang.Name = "pnlFormEditBarang"
        Me.pnlFormEditBarang.Padding = New System.Windows.Forms.Padding(12)
        Me.pnlFormEditBarang.Size = New System.Drawing.Size(1052, 210)
        Me.pnlFormEditBarang.TabIndex = 2
        '
        'tlpFormEditBarang
        '
        Me.tlpFormEditBarang.BackColor = System.Drawing.Color.Transparent
        Me.tlpFormEditBarang.ColumnCount = 4
        Me.tlpFormEditBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.tlpFormEditBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35.0!))
        Me.tlpFormEditBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpFormEditBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.tlpFormEditBarang.Controls.Add(Me.lblFormEditTitle, 0, 0)
        Me.tlpFormEditBarang.Controls.Add(Me.lblKodeBarang, 0, 1)
        Me.tlpFormEditBarang.Controls.Add(Me.lblNamaBarang, 1, 1)
        Me.tlpFormEditBarang.Controls.Add(Me.lblKategoriBarang, 2, 1)
        Me.tlpFormEditBarang.Controls.Add(Me.lblSatuanBarang, 3, 1)
        Me.tlpFormEditBarang.Controls.Add(Me.txtKodeBarang, 0, 2)
        Me.tlpFormEditBarang.Controls.Add(Me.txtNamaBarang, 1, 2)
        Me.tlpFormEditBarang.Controls.Add(Me.cmbKategoriBarang, 2, 2)
        Me.tlpFormEditBarang.Controls.Add(Me.txtSatuanBarang, 3, 2)
        Me.tlpFormEditBarang.Controls.Add(Me.lblStokBarang, 0, 3)
        Me.tlpFormEditBarang.Controls.Add(Me.lblHargaBeliBarang, 1, 3)
        Me.tlpFormEditBarang.Controls.Add(Me.lblHargaJualBarang, 2, 3)
        Me.tlpFormEditBarang.Controls.Add(Me.lblStatusBarang, 3, 3)
        Me.tlpFormEditBarang.Controls.Add(Me.txtStokBarang, 0, 4)
        Me.tlpFormEditBarang.Controls.Add(Me.txtHargaBeliBarang, 1, 4)
        Me.tlpFormEditBarang.Controls.Add(Me.txtHargaJualBarang, 2, 4)
        Me.tlpFormEditBarang.Controls.Add(Me.cmbStatusBarang, 3, 4)
        Me.tlpFormEditBarang.Controls.Add(Me.tlpTombolEditBarang, 0, 5)
        Me.tlpFormEditBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpFormEditBarang.Location = New System.Drawing.Point(12, 12)
        Me.tlpFormEditBarang.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpFormEditBarang.Name = "tlpFormEditBarang"
        Me.tlpFormEditBarang.RowCount = 6
        Me.tlpFormEditBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32.0!))
        Me.tlpFormEditBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpFormEditBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32.0!))
        Me.tlpFormEditBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20.0!))
        Me.tlpFormEditBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32.0!))
        Me.tlpFormEditBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42.0!))
        Me.tlpFormEditBarang.Size = New System.Drawing.Size(1028, 186)
        Me.tlpFormEditBarang.TabIndex = 0
        '
        'lblFormEditTitle
        '
        Me.tlpFormEditBarang.SetColumnSpan(Me.lblFormEditTitle, 4)
        Me.lblFormEditTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblFormEditTitle.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblFormEditTitle.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblFormEditTitle.Location = New System.Drawing.Point(3, 0)
        Me.lblFormEditTitle.Name = "lblFormEditTitle"
        Me.lblFormEditTitle.Size = New System.Drawing.Size(1022, 32)
        Me.lblFormEditTitle.TabIndex = 0
        Me.lblFormEditTitle.Text = "Edit Data Barang"
        Me.lblFormEditTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblKodeBarang
        '
        Me.lblKodeBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKodeBarang.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblKodeBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblKodeBarang.Location = New System.Drawing.Point(3, 32)
        Me.lblKodeBarang.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.lblKodeBarang.Name = "lblKodeBarang"
        Me.lblKodeBarang.Size = New System.Drawing.Size(194, 20)
        Me.lblKodeBarang.TabIndex = 1
        Me.lblKodeBarang.Text = "Kode Barang"
        Me.lblKodeBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblNamaBarang
        '
        Me.lblNamaBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNamaBarang.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblNamaBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblNamaBarang.Location = New System.Drawing.Point(208, 32)
        Me.lblNamaBarang.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.lblNamaBarang.Name = "lblNamaBarang"
        Me.lblNamaBarang.Size = New System.Drawing.Size(348, 20)
        Me.lblNamaBarang.TabIndex = 2
        Me.lblNamaBarang.Text = "Nama Barang"
        Me.lblNamaBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblKategoriBarang
        '
        Me.lblKategoriBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKategoriBarang.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblKategoriBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblKategoriBarang.Location = New System.Drawing.Point(567, 32)
        Me.lblKategoriBarang.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.lblKategoriBarang.Name = "lblKategoriBarang"
        Me.lblKategoriBarang.Size = New System.Drawing.Size(246, 20)
        Me.lblKategoriBarang.TabIndex = 3
        Me.lblKategoriBarang.Text = "Kategori"
        Me.lblKategoriBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblSatuanBarang
        '
        Me.lblSatuanBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblSatuanBarang.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblSatuanBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblSatuanBarang.Location = New System.Drawing.Point(824, 32)
        Me.lblSatuanBarang.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.lblSatuanBarang.Name = "lblSatuanBarang"
        Me.lblSatuanBarang.Size = New System.Drawing.Size(196, 20)
        Me.lblSatuanBarang.TabIndex = 4
        Me.lblSatuanBarang.Text = "Satuan"
        Me.lblSatuanBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtKodeBarang
        '
        Me.txtKodeBarang.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.txtKodeBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtKodeBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtKodeBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtKodeBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.txtKodeBarang.Location = New System.Drawing.Point(3, 54)
        Me.txtKodeBarang.Margin = New System.Windows.Forms.Padding(3, 2, 8, 3)
        Me.txtKodeBarang.Name = "txtKodeBarang"
        Me.txtKodeBarang.ReadOnly = True
        Me.txtKodeBarang.Size = New System.Drawing.Size(194, 27)
        Me.txtKodeBarang.TabIndex = 5
        Me.txtKodeBarang.TabStop = False
        '
        'txtNamaBarang
        '
        Me.txtNamaBarang.BackColor = System.Drawing.Color.White
        Me.txtNamaBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNamaBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtNamaBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtNamaBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.txtNamaBarang.Location = New System.Drawing.Point(208, 54)
        Me.txtNamaBarang.Margin = New System.Windows.Forms.Padding(3, 2, 8, 3)
        Me.txtNamaBarang.MaxLength = 100
        Me.txtNamaBarang.Name = "txtNamaBarang"
        Me.txtNamaBarang.Size = New System.Drawing.Size(348, 27)
        Me.txtNamaBarang.TabIndex = 6
        '
        'cmbKategoriBarang
        '
        Me.cmbKategoriBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbKategoriBarang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKategoriBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbKategoriBarang.Location = New System.Drawing.Point(567, 54)
        Me.cmbKategoriBarang.Margin = New System.Windows.Forms.Padding(3, 2, 8, 3)
        Me.cmbKategoriBarang.Name = "cmbKategoriBarang"
        Me.cmbKategoriBarang.Size = New System.Drawing.Size(246, 28)
        Me.cmbKategoriBarang.TabIndex = 7
        '
        'txtSatuanBarang
        '
        Me.txtSatuanBarang.BackColor = System.Drawing.Color.White
        Me.txtSatuanBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSatuanBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtSatuanBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtSatuanBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.txtSatuanBarang.Location = New System.Drawing.Point(824, 54)
        Me.txtSatuanBarang.Margin = New System.Windows.Forms.Padding(3, 2, 8, 3)
        Me.txtSatuanBarang.Name = "txtSatuanBarang"
        Me.txtSatuanBarang.Size = New System.Drawing.Size(196, 27)
        Me.txtSatuanBarang.TabIndex = 8
        '
        'lblStokBarang
        '
        Me.lblStokBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblStokBarang.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblStokBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblStokBarang.Location = New System.Drawing.Point(3, 84)
        Me.lblStokBarang.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.lblStokBarang.Name = "lblStokBarang"
        Me.lblStokBarang.Size = New System.Drawing.Size(194, 20)
        Me.lblStokBarang.TabIndex = 9
        Me.lblStokBarang.Text = "Stok Saat Ini"
        Me.lblStokBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblHargaBeliBarang
        '
        Me.lblHargaBeliBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHargaBeliBarang.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblHargaBeliBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblHargaBeliBarang.Location = New System.Drawing.Point(208, 84)
        Me.lblHargaBeliBarang.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.lblHargaBeliBarang.Name = "lblHargaBeliBarang"
        Me.lblHargaBeliBarang.Size = New System.Drawing.Size(348, 20)
        Me.lblHargaBeliBarang.TabIndex = 10
        Me.lblHargaBeliBarang.Text = "Harga Beli (Rp)"
        Me.lblHargaBeliBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblHargaJualBarang
        '
        Me.lblHargaJualBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHargaJualBarang.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblHargaJualBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblHargaJualBarang.Location = New System.Drawing.Point(567, 84)
        Me.lblHargaJualBarang.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.lblHargaJualBarang.Name = "lblHargaJualBarang"
        Me.lblHargaJualBarang.Size = New System.Drawing.Size(246, 20)
        Me.lblHargaJualBarang.TabIndex = 11
        Me.lblHargaJualBarang.Text = "Harga Jual (Rp)"
        Me.lblHargaJualBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblStatusBarang
        '
        Me.lblStatusBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblStatusBarang.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblStatusBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblStatusBarang.Location = New System.Drawing.Point(824, 84)
        Me.lblStatusBarang.Margin = New System.Windows.Forms.Padding(3, 0, 8, 0)
        Me.lblStatusBarang.Name = "lblStatusBarang"
        Me.lblStatusBarang.Size = New System.Drawing.Size(196, 20)
        Me.lblStatusBarang.TabIndex = 12
        Me.lblStatusBarang.Text = "Status"
        Me.lblStatusBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtStokBarang
        '
        Me.txtStokBarang.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.txtStokBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStokBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtStokBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtStokBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.txtStokBarang.Location = New System.Drawing.Point(3, 106)
        Me.txtStokBarang.Margin = New System.Windows.Forms.Padding(3, 2, 8, 3)
        Me.txtStokBarang.Name = "txtStokBarang"
        Me.txtStokBarang.ReadOnly = True
        Me.txtStokBarang.Size = New System.Drawing.Size(194, 27)
        Me.txtStokBarang.TabIndex = 13
        Me.txtStokBarang.TabStop = False
        Me.txtStokBarang.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtHargaBeliBarang
        '
        Me.txtHargaBeliBarang.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(245, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.txtHargaBeliBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtHargaBeliBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtHargaBeliBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtHargaBeliBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.txtHargaBeliBarang.Location = New System.Drawing.Point(208, 106)
        Me.txtHargaBeliBarang.Margin = New System.Windows.Forms.Padding(3, 2, 8, 3)
        Me.txtHargaBeliBarang.Name = "txtHargaBeliBarang"
        Me.txtHargaBeliBarang.ReadOnly = True
        Me.txtHargaBeliBarang.Size = New System.Drawing.Size(348, 27)
        Me.txtHargaBeliBarang.TabIndex = 14
        Me.txtHargaBeliBarang.TabStop = False
        Me.txtHargaBeliBarang.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'txtHargaJualBarang
        '
        Me.txtHargaJualBarang.BackColor = System.Drawing.Color.White
        Me.txtHargaJualBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtHargaJualBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtHargaJualBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.txtHargaJualBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(55, Byte), Integer), CType(CType(72, Byte), Integer), CType(CType(61, Byte), Integer))
        Me.txtHargaJualBarang.Location = New System.Drawing.Point(567, 106)
        Me.txtHargaJualBarang.Margin = New System.Windows.Forms.Padding(3, 2, 8, 3)
        Me.txtHargaJualBarang.Name = "txtHargaJualBarang"
        Me.txtHargaJualBarang.Size = New System.Drawing.Size(246, 27)
        Me.txtHargaJualBarang.TabIndex = 15
        Me.txtHargaJualBarang.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'cmbStatusBarang
        '
        Me.cmbStatusBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbStatusBarang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatusBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbStatusBarang.Items.AddRange(New Object() {"Aktif", "Nonaktif"})
        Me.cmbStatusBarang.Location = New System.Drawing.Point(824, 106)
        Me.cmbStatusBarang.Margin = New System.Windows.Forms.Padding(3, 2, 8, 3)
        Me.cmbStatusBarang.Name = "cmbStatusBarang"
        Me.cmbStatusBarang.Size = New System.Drawing.Size(196, 28)
        Me.cmbStatusBarang.TabIndex = 16
        '
        'tlpTombolEditBarang
        '
        Me.tlpTombolEditBarang.ColumnCount = 3
        Me.tlpFormEditBarang.SetColumnSpan(Me.tlpTombolEditBarang, 4)
        Me.tlpTombolEditBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpTombolEditBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 112.0!))
        Me.tlpTombolEditBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160.0!))
        Me.tlpTombolEditBarang.Controls.Add(Me.btnBatalBarang, 1, 0)
        Me.tlpTombolEditBarang.Controls.Add(Me.btnSimpanBarang, 2, 0)
        Me.tlpTombolEditBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpTombolEditBarang.Location = New System.Drawing.Point(0, 144)
        Me.tlpTombolEditBarang.Margin = New System.Windows.Forms.Padding(0, 8, 0, 0)
        Me.tlpTombolEditBarang.Name = "tlpTombolEditBarang"
        Me.tlpTombolEditBarang.RowCount = 1
        Me.tlpTombolEditBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpTombolEditBarang.Size = New System.Drawing.Size(1028, 42)
        Me.tlpTombolEditBarang.TabIndex = 18
        '
        'btnBatalBarang
        '
        Me.btnBatalBarang.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.btnBatalBarang.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBatalBarang.Enabled = False
        Me.btnBatalBarang.FlatAppearance.BorderSize = 0
        Me.btnBatalBarang.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatalBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnBatalBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.btnBatalBarang.Location = New System.Drawing.Point(759, 3)
        Me.btnBatalBarang.Name = "btnBatalBarang"
        Me.btnBatalBarang.Size = New System.Drawing.Size(97, 36)
        Me.btnBatalBarang.TabIndex = 0
        Me.btnBatalBarang.Text = "Batal"
        Me.btnBatalBarang.UseVisualStyleBackColor = False
        '
        'btnSimpanBarang
        '
        Me.btnSimpanBarang.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnSimpanBarang.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSimpanBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnSimpanBarang.Enabled = False
        Me.btnSimpanBarang.FlatAppearance.BorderSize = 0
        Me.btnSimpanBarang.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpanBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSimpanBarang.ForeColor = System.Drawing.Color.White
        Me.btnSimpanBarang.Location = New System.Drawing.Point(871, 3)
        Me.btnSimpanBarang.Name = "btnSimpanBarang"
        Me.btnSimpanBarang.Size = New System.Drawing.Size(154, 36)
        Me.btnSimpanBarang.TabIndex = 1
        Me.btnSimpanBarang.Text = "Simpan "
        Me.btnSimpanBarang.UseVisualStyleBackColor = False
        '
        'pnlDaftarBarang
        '
        Me.pnlDaftarBarang.BackColor = System.Drawing.Color.White
        Me.pnlDaftarBarang.Controls.Add(Me.tlpDaftarBarang)
        Me.pnlDaftarBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDaftarBarang.Location = New System.Drawing.Point(0, 292)
        Me.pnlDaftarBarang.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlDaftarBarang.Name = "pnlDaftarBarang"
        Me.pnlDaftarBarang.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlDaftarBarang.Size = New System.Drawing.Size(1052, 404)
        Me.pnlDaftarBarang.TabIndex = 3
        '
        'tlpDaftarBarang
        '
        Me.tlpDaftarBarang.BackColor = System.Drawing.Color.White
        Me.tlpDaftarBarang.ColumnCount = 1
        Me.tlpDaftarBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpDaftarBarang.Controls.Add(Me.lblJudulDaftarBarang, 0, 0)
        Me.tlpDaftarBarang.Controls.Add(Me.pnlSearchFilter, 0, 1)
        Me.tlpDaftarBarang.Controls.Add(Me.dgvDataBarang, 0, 2)
        Me.tlpDaftarBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpDaftarBarang.Location = New System.Drawing.Point(16, 16)
        Me.tlpDaftarBarang.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpDaftarBarang.Name = "tlpDaftarBarang"
        Me.tlpDaftarBarang.RowCount = 3
        Me.tlpDaftarBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpDaftarBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58.0!))
        Me.tlpDaftarBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpDaftarBarang.Size = New System.Drawing.Size(1020, 372)
        Me.tlpDaftarBarang.TabIndex = 0
        '
        'lblJudulDaftarBarang
        '
        Me.lblJudulDaftarBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJudulDaftarBarang.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulDaftarBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJudulDaftarBarang.Location = New System.Drawing.Point(0, 0)
        Me.lblJudulDaftarBarang.Margin = New System.Windows.Forms.Padding(0, 0, 0, 4)
        Me.lblJudulDaftarBarang.Name = "lblJudulDaftarBarang"
        Me.lblJudulDaftarBarang.Size = New System.Drawing.Size(1020, 30)
        Me.lblJudulDaftarBarang.TabIndex = 4
        Me.lblJudulDaftarBarang.Text = "Daftar Barang Terdaftar"
        Me.lblJudulDaftarBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlSearchFilter
        '
        Me.pnlSearchFilter.BackColor = System.Drawing.Color.White
        Me.pnlSearchFilter.Controls.Add(Me.tlpSearchFilter)
        Me.pnlSearchFilter.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlSearchFilter.Location = New System.Drawing.Point(0, 34)
        Me.pnlSearchFilter.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.pnlSearchFilter.Name = "pnlSearchFilter"
        Me.pnlSearchFilter.Padding = New System.Windows.Forms.Padding(4)
        Me.pnlSearchFilter.Size = New System.Drawing.Size(1020, 50)
        Me.pnlSearchFilter.TabIndex = 1
        '
        'tlpSearchFilter
        '
        Me.tlpSearchFilter.BackColor = System.Drawing.Color.Transparent
        Me.tlpSearchFilter.ColumnCount = 6
        Me.tlpSearchFilter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.tlpSearchFilter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpSearchFilter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36.0!))
        Me.tlpSearchFilter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpSearchFilter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpSearchFilter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120.0!))
        Me.tlpSearchFilter.Controls.Add(Me.picSearchBarang, 0, 0)
        Me.tlpSearchFilter.Controls.Add(Me.txtCariDataBarang, 1, 0)
        Me.tlpSearchFilter.Controls.Add(Me.btnClearSearchBarang, 2, 0)
        Me.tlpSearchFilter.Controls.Add(Me.cmbFilterKategoriBarang, 3, 0)
        Me.tlpSearchFilter.Controls.Add(Me.cmbFilterStatusBarang, 4, 0)
        Me.tlpSearchFilter.Controls.Add(Me.btnRefreshBarang, 5, 0)
        Me.tlpSearchFilter.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpSearchFilter.Location = New System.Drawing.Point(4, 4)
        Me.tlpSearchFilter.Name = "tlpSearchFilter"
        Me.tlpSearchFilter.RowCount = 1
        Me.tlpSearchFilter.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpSearchFilter.Size = New System.Drawing.Size(1012, 42)
        Me.tlpSearchFilter.TabIndex = 0
        '
        'picSearchBarang
        '
        Me.picSearchBarang.BackColor = System.Drawing.Color.Transparent
        Me.picSearchBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.picSearchBarang.Image = Global.AgriMartv2.My.Resources.Resources.ic_search
        Me.picSearchBarang.Location = New System.Drawing.Point(3, 3)
        Me.picSearchBarang.Name = "picSearchBarang"
        Me.picSearchBarang.Padding = New System.Windows.Forms.Padding(8, 6, 8, 6)
        Me.picSearchBarang.Size = New System.Drawing.Size(34, 36)
        Me.picSearchBarang.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picSearchBarang.TabIndex = 0
        Me.picSearchBarang.TabStop = False
        '
        'txtCariDataBarang
        '
        Me.txtCariDataBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCariDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtCariDataBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtCariDataBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(64, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(70, Byte), Integer))
        Me.txtCariDataBarang.Location = New System.Drawing.Point(48, 6)
        Me.txtCariDataBarang.Margin = New System.Windows.Forms.Padding(8, 6, 8, 6)
        Me.txtCariDataBarang.Name = "txtCariDataBarang"
        Me.txtCariDataBarang.Size = New System.Drawing.Size(392, 30)
        Me.txtCariDataBarang.TabIndex = 1
        '
        'btnClearSearchBarang
        '
        Me.btnClearSearchBarang.BackColor = System.Drawing.Color.Transparent
        Me.btnClearSearchBarang.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClearSearchBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnClearSearchBarang.FlatAppearance.BorderSize = 0
        Me.btnClearSearchBarang.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.btnClearSearchBarang.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClearSearchBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnClearSearchBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.btnClearSearchBarang.Location = New System.Drawing.Point(451, 3)
        Me.btnClearSearchBarang.Name = "btnClearSearchBarang"
        Me.btnClearSearchBarang.Size = New System.Drawing.Size(30, 36)
        Me.btnClearSearchBarang.TabIndex = 2
        Me.btnClearSearchBarang.Text = "✕"
        Me.btnClearSearchBarang.UseVisualStyleBackColor = False
        '
        'cmbFilterKategoriBarang
        '
        Me.cmbFilterKategoriBarang.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbFilterKategoriBarang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterKategoriBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbFilterKategoriBarang.Items.AddRange(New Object() {"Semua kategori"})
        Me.cmbFilterKategoriBarang.Location = New System.Drawing.Point(487, 7)
        Me.cmbFilterKategoriBarang.Name = "cmbFilterKategoriBarang"
        Me.cmbFilterKategoriBarang.Size = New System.Drawing.Size(198, 28)
        Me.cmbFilterKategoriBarang.TabIndex = 3
        '
        'cmbFilterStatusBarang
        '
        Me.cmbFilterStatusBarang.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.cmbFilterStatusBarang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterStatusBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbFilterStatusBarang.Items.AddRange(New Object() {"Semua status", "Aktif", "Nonaktif"})
        Me.cmbFilterStatusBarang.Location = New System.Drawing.Point(691, 7)
        Me.cmbFilterStatusBarang.Name = "cmbFilterStatusBarang"
        Me.cmbFilterStatusBarang.Size = New System.Drawing.Size(198, 28)
        Me.cmbFilterStatusBarang.TabIndex = 5
        '
        'btnRefreshBarang
        '
        Me.btnRefreshBarang.BackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.btnRefreshBarang.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRefreshBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnRefreshBarang.FlatAppearance.BorderSize = 0
        Me.btnRefreshBarang.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(218, Byte), Integer))
        Me.btnRefreshBarang.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRefreshBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnRefreshBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnRefreshBarang.Location = New System.Drawing.Point(895, 3)
        Me.btnRefreshBarang.Name = "btnRefreshBarang"
        Me.btnRefreshBarang.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.btnRefreshBarang.Size = New System.Drawing.Size(114, 36)
        Me.btnRefreshBarang.TabIndex = 4
        Me.btnRefreshBarang.Text = "  Segarkan"
        Me.btnRefreshBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefreshBarang.UseVisualStyleBackColor = False
        '
        'dgvDataBarang
        '
        Me.dgvDataBarang.AllowUserToAddRows = False
        Me.dgvDataBarang.AllowUserToDeleteRows = False
        Me.dgvDataBarang.AllowUserToResizeRows = False
        DataGridViewCellStyle11.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgvDataBarang.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle11
        Me.dgvDataBarang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDataBarang.BackgroundColor = System.Drawing.Color.White
        Me.dgvDataBarang.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvDataBarang.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvDataBarang.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(229, Byte), Integer))
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle12.Padding = New System.Windows.Forms.Padding(4, 0, 4, 0)
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(229, Byte), Integer))
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDataBarang.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle12
        Me.dgvDataBarang.ColumnHeadersHeight = 36
        Me.dgvDataBarang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDataBarang.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colBarangKode, Me.colBarangNama, Me.colBarangKategori, Me.colBarangSatuan, Me.colBarangHargaBeli, Me.colBarangHargaJual, Me.colBarangStok, Me.colBarangStatus})
        DataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle17.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle17.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle17.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle17.Padding = New System.Windows.Forms.Padding(6, 0, 6, 0)
        DataGridViewCellStyle17.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(207, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(214, Byte), Integer))
        DataGridViewCellStyle17.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDataBarang.DefaultCellStyle = DataGridViewCellStyle17
        Me.dgvDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvDataBarang.EnableHeadersVisualStyles = False
        Me.dgvDataBarang.GridColor = System.Drawing.Color.FromArgb(CType(CType(223, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(226, Byte), Integer))
        Me.dgvDataBarang.Location = New System.Drawing.Point(0, 92)
        Me.dgvDataBarang.Margin = New System.Windows.Forms.Padding(0)
        Me.dgvDataBarang.MinimumSize = New System.Drawing.Size(130, 0)
        Me.dgvDataBarang.MultiSelect = False
        Me.dgvDataBarang.Name = "dgvDataBarang"
        Me.dgvDataBarang.ReadOnly = True
        Me.dgvDataBarang.RowHeadersVisible = False
        Me.dgvDataBarang.RowHeadersWidth = 51
        Me.dgvDataBarang.RowTemplate.Height = 32
        Me.dgvDataBarang.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvDataBarang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDataBarang.Size = New System.Drawing.Size(1020, 280)
        Me.dgvDataBarang.TabIndex = 2
        '
        'colBarangKode
        '
        Me.colBarangKode.FillWeight = 12.0!
        Me.colBarangKode.HeaderText = "Kode Barang"
        Me.colBarangKode.MinimumWidth = 98
        Me.colBarangKode.Name = "colBarangKode"
        Me.colBarangKode.ReadOnly = True
        '
        'colBarangNama
        '
        Me.colBarangNama.FillWeight = 25.0!
        Me.colBarangNama.HeaderText = "Nama Barang"
        Me.colBarangNama.MinimumWidth = 142
        Me.colBarangNama.Name = "colBarangNama"
        Me.colBarangNama.ReadOnly = True
        '
        'colBarangKategori
        '
        Me.colBarangKategori.FillWeight = 13.0!
        Me.colBarangKategori.HeaderText = "Kategori"
        Me.colBarangKategori.MinimumWidth = 88
        Me.colBarangKategori.Name = "colBarangKategori"
        Me.colBarangKategori.ReadOnly = True
        '
        'colBarangSatuan
        '
        Me.colBarangSatuan.FillWeight = 9.0!
        Me.colBarangSatuan.HeaderText = "Satuan"
        Me.colBarangSatuan.MinimumWidth = 65
        Me.colBarangSatuan.Name = "colBarangSatuan"
        Me.colBarangSatuan.ReadOnly = True
        '
        'colBarangHargaBeli
        '
        DataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle13.Format = "N0"
        DataGridViewCellStyle13.FormatProvider = New System.Globalization.CultureInfo("id-ID")
        DataGridViewCellStyle13.NullValue = "—"
        Me.colBarangHargaBeli.DefaultCellStyle = DataGridViewCellStyle13
        Me.colBarangHargaBeli.FillWeight = 13.0!
        Me.colBarangHargaBeli.HeaderText = "Harga Beli (Rp)"
        Me.colBarangHargaBeli.MinimumWidth = 116
        Me.colBarangHargaBeli.Name = "colBarangHargaBeli"
        Me.colBarangHargaBeli.ReadOnly = True
        '
        'colBarangHargaJual
        '
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle14.Format = "N0"
        DataGridViewCellStyle14.FormatProvider = New System.Globalization.CultureInfo("id-ID")
        DataGridViewCellStyle14.NullValue = "—"
        Me.colBarangHargaJual.DefaultCellStyle = DataGridViewCellStyle14
        Me.colBarangHargaJual.FillWeight = 13.0!
        Me.colBarangHargaJual.HeaderText = "Harga Jual (Rp)"
        Me.colBarangHargaJual.MinimumWidth = 116
        Me.colBarangHargaJual.Name = "colBarangHargaJual"
        Me.colBarangHargaJual.ReadOnly = True
        '
        'colBarangStok
        '
        DataGridViewCellStyle15.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle15.Format = "N0"
        DataGridViewCellStyle15.FormatProvider = New System.Globalization.CultureInfo("id-ID")
        DataGridViewCellStyle15.NullValue = Nothing
        Me.colBarangStok.DefaultCellStyle = DataGridViewCellStyle15
        Me.colBarangStok.FillWeight = 6.0!
        Me.colBarangStok.HeaderText = "Stok"
        Me.colBarangStok.MinimumWidth = 54
        Me.colBarangStok.Name = "colBarangStok"
        Me.colBarangStok.ReadOnly = True
        '
        'colBarangStatus
        '
        DataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        Me.colBarangStatus.DefaultCellStyle = DataGridViewCellStyle16
        Me.colBarangStatus.FillWeight = 9.0!
        Me.colBarangStatus.HeaderText = "Status"
        Me.colBarangStatus.MinimumWidth = 82
        Me.colBarangStatus.Name = "colBarangStatus"
        Me.colBarangStatus.ReadOnly = True
        '
        'pnlBarangMasuk
        '
        Me.pnlBarangMasuk.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.pnlBarangMasuk.Controls.Add(Me.pnlFormPenerimaanStok)
        Me.pnlBarangMasuk.Controls.Add(Me.pnlBerandaStok)
        Me.pnlBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBarangMasuk.Location = New System.Drawing.Point(0, 0)
        Me.pnlBarangMasuk.Name = "pnlBarangMasuk"
        Me.pnlBarangMasuk.Padding = New System.Windows.Forms.Padding(24, 18, 24, 18)
        Me.pnlBarangMasuk.Size = New System.Drawing.Size(1100, 732)
        Me.pnlBarangMasuk.TabIndex = 2
        Me.pnlBarangMasuk.Visible = False
        '
        'pnlFormPenerimaanStok
        '
        Me.pnlFormPenerimaanStok.AutoScroll = True
        Me.pnlFormPenerimaanStok.Controls.Add(Me.tlpBarangMasukContainer)
        Me.pnlFormPenerimaanStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlFormPenerimaanStok.Location = New System.Drawing.Point(24, 18)
        Me.pnlFormPenerimaanStok.Name = "pnlFormPenerimaanStok"
        Me.pnlFormPenerimaanStok.Size = New System.Drawing.Size(1052, 696)
        Me.pnlFormPenerimaanStok.TabIndex = 0
        '
        'tlpBarangMasukContainer
        '
        Me.tlpBarangMasukContainer.AutoSize = True
        Me.tlpBarangMasukContainer.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.tlpBarangMasukContainer.ColumnCount = 2
        Me.tlpBarangMasukContainer.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpBarangMasukContainer.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.tlpBarangMasukContainer.Controls.Add(Me.tlpBarangMasuk, 0, 0)
        Me.tlpBarangMasukContainer.Controls.Add(Me.pnlFormDaftarBarangMasuk, 1, 0)
        Me.tlpBarangMasukContainer.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpBarangMasukContainer.Location = New System.Drawing.Point(0, 0)
        Me.tlpBarangMasukContainer.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpBarangMasukContainer.Name = "tlpBarangMasukContainer"
        Me.tlpBarangMasukContainer.RowCount = 1
        Me.tlpBarangMasukContainer.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpBarangMasukContainer.Size = New System.Drawing.Size(1031, 928)
        Me.tlpBarangMasukContainer.TabIndex = 0
        '
        'tlpBarangMasuk
        '
        Me.tlpBarangMasuk.AutoSize = True
        Me.tlpBarangMasuk.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.tlpBarangMasuk.ColumnCount = 1
        Me.tlpBarangMasuk.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpBarangMasuk.Controls.Add(Me.pnlJudulBarangMasuk, 0, 0)
        Me.tlpBarangMasuk.Controls.Add(Me.grpInformasiMasuk, 0, 1)
        Me.tlpBarangMasuk.Controls.Add(Me.grpFormPenerimaan, 0, 2)
        Me.tlpBarangMasuk.Controls.Add(Me.pnlDetailBarangMasuk, 0, 3)
        Me.tlpBarangMasuk.Controls.Add(Me.pnlFooterBarangMasuk, 0, 4)
        Me.tlpBarangMasuk.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpBarangMasuk.Location = New System.Drawing.Point(0, 0)
        Me.tlpBarangMasuk.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpBarangMasuk.Name = "tlpBarangMasuk"
        Me.tlpBarangMasuk.RowCount = 5
        Me.tlpBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84.0!))
        Me.tlpBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112.0!))
        Me.tlpBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 254.0!))
        Me.tlpBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 82.0!))
        Me.tlpBarangMasuk.Size = New System.Drawing.Size(643, 762)
        Me.tlpBarangMasuk.TabIndex = 0
        '
        'pnlJudulBarangMasuk
        '
        Me.pnlJudulBarangMasuk.Controls.Add(Me.lblDeskripsiBarangMasuk)
        Me.pnlJudulBarangMasuk.Controls.Add(Me.lblPersiapanMasuk)
        Me.pnlJudulBarangMasuk.Controls.Add(Me.lnkKembaliDataStok)
        Me.pnlJudulBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlJudulBarangMasuk.Location = New System.Drawing.Point(0, 0)
        Me.pnlJudulBarangMasuk.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlJudulBarangMasuk.Name = "pnlJudulBarangMasuk"
        Me.pnlJudulBarangMasuk.Size = New System.Drawing.Size(643, 84)
        Me.pnlJudulBarangMasuk.TabIndex = 0
        '
        'lblDeskripsiBarangMasuk
        '
        Me.lblDeskripsiBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblDeskripsiBarangMasuk.Location = New System.Drawing.Point(0, 44)
        Me.lblDeskripsiBarangMasuk.Name = "lblDeskripsiBarangMasuk"
        Me.lblDeskripsiBarangMasuk.Size = New System.Drawing.Size(473, 40)
        Me.lblDeskripsiBarangMasuk.TabIndex = 0
        Me.lblDeskripsiBarangMasuk.Text = "Pilih barang terdaftar, lalu catat jumlah diterima dan harga belinya."
        '
        'lblPersiapanMasuk
        '
        Me.lblPersiapanMasuk.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblPersiapanMasuk.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblPersiapanMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPersiapanMasuk.Location = New System.Drawing.Point(0, 0)
        Me.lblPersiapanMasuk.Name = "lblPersiapanMasuk"
        Me.lblPersiapanMasuk.Size = New System.Drawing.Size(473, 44)
        Me.lblPersiapanMasuk.TabIndex = 1
        Me.lblPersiapanMasuk.Text = "Penerimaan Stok"
        Me.lblPersiapanMasuk.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lnkKembaliDataStok
        '
        Me.lnkKembaliDataStok.ActiveLinkColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.lnkKembaliDataStok.Dock = System.Windows.Forms.DockStyle.Right
        Me.lnkKembaliDataStok.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lnkKembaliDataStok.LinkColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lnkKembaliDataStok.Location = New System.Drawing.Point(473, 0)
        Me.lnkKembaliDataStok.Name = "lnkKembaliDataStok"
        Me.lnkKembaliDataStok.Padding = New System.Windows.Forms.Padding(0, 16, 0, 0)
        Me.lnkKembaliDataStok.Size = New System.Drawing.Size(170, 84)
        Me.lnkKembaliDataStok.TabIndex = 2
        Me.lnkKembaliDataStok.TabStop = True
        Me.lnkKembaliDataStok.Text = "Kembali ke Data Barang"
        Me.lnkKembaliDataStok.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'grpInformasiMasuk
        '
        Me.grpInformasiMasuk.BackColor = System.Drawing.Color.White
        Me.grpInformasiMasuk.Controls.Add(Me.tlpInformasiMasuk)
        Me.grpInformasiMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpInformasiMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.grpInformasiMasuk.Location = New System.Drawing.Point(0, 84)
        Me.grpInformasiMasuk.Margin = New System.Windows.Forms.Padding(0, 0, 0, 14)
        Me.grpInformasiMasuk.Name = "grpInformasiMasuk"
        Me.grpInformasiMasuk.Padding = New System.Windows.Forms.Padding(12, 6, 12, 10)
        Me.grpInformasiMasuk.Size = New System.Drawing.Size(643, 98)
        Me.grpInformasiMasuk.TabIndex = 1
        Me.grpInformasiMasuk.TabStop = False
        Me.grpInformasiMasuk.Text = "Informasi Penerimaan"
        '
        'tlpInformasiMasuk
        '
        Me.tlpInformasiMasuk.ColumnCount = 3
        Me.tlpInformasiMasuk.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlpInformasiMasuk.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlpInformasiMasuk.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334!))
        Me.tlpInformasiMasuk.Controls.Add(Me.lblNomorMasuk, 0, 0)
        Me.tlpInformasiMasuk.Controls.Add(Me.txtNomorMasuk, 0, 1)
        Me.tlpInformasiMasuk.Controls.Add(Me.lblTanggalMasuk, 1, 0)
        Me.tlpInformasiMasuk.Controls.Add(Me.dtpTanggalMasuk, 1, 1)
        Me.tlpInformasiMasuk.Controls.Add(Me.lblPetugasMasuk, 2, 0)
        Me.tlpInformasiMasuk.Controls.Add(Me.txtPetugasMasuk, 2, 1)
        Me.tlpInformasiMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpInformasiMasuk.Location = New System.Drawing.Point(12, 26)
        Me.tlpInformasiMasuk.Name = "tlpInformasiMasuk"
        Me.tlpInformasiMasuk.RowCount = 2
        Me.tlpInformasiMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpInformasiMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpInformasiMasuk.Size = New System.Drawing.Size(619, 62)
        Me.tlpInformasiMasuk.TabIndex = 0
        '
        'lblNomorMasuk
        '
        Me.lblNomorMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNomorMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblNomorMasuk.Location = New System.Drawing.Point(3, 0)
        Me.lblNomorMasuk.Name = "lblNomorMasuk"
        Me.lblNomorMasuk.Size = New System.Drawing.Size(200, 24)
        Me.lblNomorMasuk.TabIndex = 0
        Me.lblNomorMasuk.Text = "Nomor Penerimaan"
        '
        'txtNomorMasuk
        '
        Me.txtNomorMasuk.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.txtNomorMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtNomorMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtNomorMasuk.Location = New System.Drawing.Point(3, 27)
        Me.txtNomorMasuk.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.txtNomorMasuk.Name = "txtNomorMasuk"
        Me.txtNomorMasuk.ReadOnly = True
        Me.txtNomorMasuk.Size = New System.Drawing.Size(191, 30)
        Me.txtNomorMasuk.TabIndex = 1
        Me.txtNomorMasuk.TabStop = False
        '
        'lblTanggalMasuk
        '
        Me.lblTanggalMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTanggalMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblTanggalMasuk.Location = New System.Drawing.Point(209, 0)
        Me.lblTanggalMasuk.Name = "lblTanggalMasuk"
        Me.lblTanggalMasuk.Size = New System.Drawing.Size(200, 24)
        Me.lblTanggalMasuk.TabIndex = 2
        Me.lblTanggalMasuk.Text = "Tanggal Penerimaan"
        '
        'dtpTanggalMasuk
        '
        Me.dtpTanggalMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtpTanggalMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpTanggalMasuk.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpTanggalMasuk.Location = New System.Drawing.Point(209, 27)
        Me.dtpTanggalMasuk.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.dtpTanggalMasuk.Name = "dtpTanggalMasuk"
        Me.dtpTanggalMasuk.Size = New System.Drawing.Size(191, 30)
        Me.dtpTanggalMasuk.TabIndex = 0
        '
        'lblPetugasMasuk
        '
        Me.lblPetugasMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblPetugasMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblPetugasMasuk.Location = New System.Drawing.Point(415, 0)
        Me.lblPetugasMasuk.Name = "lblPetugasMasuk"
        Me.lblPetugasMasuk.Size = New System.Drawing.Size(201, 24)
        Me.lblPetugasMasuk.TabIndex = 3
        Me.lblPetugasMasuk.Text = "Petugas Penerima"
        '
        'txtPetugasMasuk
        '
        Me.txtPetugasMasuk.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.txtPetugasMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtPetugasMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtPetugasMasuk.Location = New System.Drawing.Point(415, 27)
        Me.txtPetugasMasuk.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.txtPetugasMasuk.Name = "txtPetugasMasuk"
        Me.txtPetugasMasuk.ReadOnly = True
        Me.txtPetugasMasuk.Size = New System.Drawing.Size(192, 30)
        Me.txtPetugasMasuk.TabIndex = 4
        Me.txtPetugasMasuk.TabStop = False
        '
        'grpFormPenerimaan
        '
        Me.grpFormPenerimaan.BackColor = System.Drawing.Color.White
        Me.grpFormPenerimaan.Controls.Add(Me.tlpFormPenerimaan)
        Me.grpFormPenerimaan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpFormPenerimaan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.grpFormPenerimaan.Location = New System.Drawing.Point(0, 196)
        Me.grpFormPenerimaan.Margin = New System.Windows.Forms.Padding(0, 0, 0, 14)
        Me.grpFormPenerimaan.Name = "grpFormPenerimaan"
        Me.grpFormPenerimaan.Padding = New System.Windows.Forms.Padding(12, 6, 12, 10)
        Me.grpFormPenerimaan.Size = New System.Drawing.Size(643, 240)
        Me.grpFormPenerimaan.TabIndex = 2
        Me.grpFormPenerimaan.TabStop = False
        Me.grpFormPenerimaan.Text = "Form Penerimaan Barang"
        '
        'tlpFormPenerimaan
        '
        Me.tlpFormPenerimaan.ColumnCount = 2
        Me.tlpFormPenerimaan.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpFormPenerimaan.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpFormPenerimaan.Controls.Add(Me.lblKategoriMasuk, 0, 0)
        Me.tlpFormPenerimaan.Controls.Add(Me.cmbKategoriMasuk, 0, 1)
        Me.tlpFormPenerimaan.Controls.Add(Me.lblKodeBarangMasukForm, 1, 0)
        Me.tlpFormPenerimaan.Controls.Add(Me.txtKodeBarangMasukForm, 1, 1)
        Me.tlpFormPenerimaan.Controls.Add(Me.lblNamaBarangMasukForm, 0, 2)
        Me.tlpFormPenerimaan.Controls.Add(Me.txtNamaBarangMasukForm, 0, 3)
        Me.tlpFormPenerimaan.Controls.Add(Me.lblSatuanMasukForm, 1, 2)
        Me.tlpFormPenerimaan.Controls.Add(Me.txtSatuanMasukForm, 1, 3)
        Me.tlpFormPenerimaan.Controls.Add(Me.lblHargaBeliMasukForm, 0, 4)
        Me.tlpFormPenerimaan.Controls.Add(Me.txtHargaBeliMasukForm, 0, 5)
        Me.tlpFormPenerimaan.Controls.Add(Me.lblHargaJualMasukForm, 1, 4)
        Me.tlpFormPenerimaan.Controls.Add(Me.txtHargaJualMasukForm, 1, 5)
        Me.tlpFormPenerimaan.Controls.Add(Me.lblJumlahDiterimaForm, 0, 6)
        Me.tlpFormPenerimaan.Controls.Add(Me.nudJumlahDiterimaForm, 0, 7)
        Me.tlpFormPenerimaan.Controls.Add(Me.lblTotalHargaBeliForm, 1, 6)
        Me.tlpFormPenerimaan.Controls.Add(Me.lblTotalHargaBeliValue, 1, 7)
        Me.tlpFormPenerimaan.Controls.Add(Me.pnlButtonsPenerimaan, 0, 8)
        Me.tlpFormPenerimaan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpFormPenerimaan.Location = New System.Drawing.Point(12, 26)
        Me.tlpFormPenerimaan.Name = "tlpFormPenerimaan"
        Me.tlpFormPenerimaan.RowCount = 9
        Me.tlpFormPenerimaan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.tlpFormPenerimaan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.tlpFormPenerimaan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.tlpFormPenerimaan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.tlpFormPenerimaan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.tlpFormPenerimaan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.tlpFormPenerimaan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 22.0!))
        Me.tlpFormPenerimaan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30.0!))
        Me.tlpFormPenerimaan.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.tlpFormPenerimaan.Size = New System.Drawing.Size(619, 204)
        Me.tlpFormPenerimaan.TabIndex = 0
        '
        'lblKategoriMasuk
        '
        Me.lblKategoriMasuk.AutoSize = True
        Me.lblKategoriMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKategoriMasuk.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblKategoriMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblKategoriMasuk.Location = New System.Drawing.Point(3, 0)
        Me.lblKategoriMasuk.Margin = New System.Windows.Forms.Padding(3, 0, 3, 4)
        Me.lblKategoriMasuk.Name = "lblKategoriMasuk"
        Me.lblKategoriMasuk.Size = New System.Drawing.Size(303, 18)
        Me.lblKategoriMasuk.TabIndex = 0
        Me.lblKategoriMasuk.Text = "Kategori"
        Me.lblKategoriMasuk.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'cmbKategoriMasuk
        '
        Me.cmbKategoriMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbKategoriMasuk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKategoriMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbKategoriMasuk.FormattingEnabled = True
        Me.cmbKategoriMasuk.Location = New System.Drawing.Point(3, 25)
        Me.cmbKategoriMasuk.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.cmbKategoriMasuk.Name = "cmbKategoriMasuk"
        Me.cmbKategoriMasuk.Size = New System.Drawing.Size(294, 31)
        Me.cmbKategoriMasuk.TabIndex = 1
        '
        'lblKodeBarangMasukForm
        '
        Me.lblKodeBarangMasukForm.AutoSize = True
        Me.lblKodeBarangMasukForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKodeBarangMasukForm.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblKodeBarangMasukForm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblKodeBarangMasukForm.Location = New System.Drawing.Point(312, 0)
        Me.lblKodeBarangMasukForm.Margin = New System.Windows.Forms.Padding(3, 0, 3, 4)
        Me.lblKodeBarangMasukForm.Name = "lblKodeBarangMasukForm"
        Me.lblKodeBarangMasukForm.Size = New System.Drawing.Size(304, 18)
        Me.lblKodeBarangMasukForm.TabIndex = 2
        Me.lblKodeBarangMasukForm.Text = "Kode Barang"
        Me.lblKodeBarangMasukForm.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtKodeBarangMasukForm
        '
        Me.txtKodeBarangMasukForm.BackColor = System.Drawing.SystemColors.Control
        Me.txtKodeBarangMasukForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtKodeBarangMasukForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtKodeBarangMasukForm.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtKodeBarangMasukForm.Location = New System.Drawing.Point(312, 25)
        Me.txtKodeBarangMasukForm.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.txtKodeBarangMasukForm.Name = "txtKodeBarangMasukForm"
        Me.txtKodeBarangMasukForm.ReadOnly = True
        Me.txtKodeBarangMasukForm.Size = New System.Drawing.Size(295, 30)
        Me.txtKodeBarangMasukForm.TabIndex = 3
        Me.txtKodeBarangMasukForm.TabStop = False
        '
        'lblNamaBarangMasukForm
        '
        Me.lblNamaBarangMasukForm.AutoSize = True
        Me.lblNamaBarangMasukForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNamaBarangMasukForm.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblNamaBarangMasukForm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNamaBarangMasukForm.Location = New System.Drawing.Point(3, 52)
        Me.lblNamaBarangMasukForm.Margin = New System.Windows.Forms.Padding(3, 0, 3, 4)
        Me.lblNamaBarangMasukForm.Name = "lblNamaBarangMasukForm"
        Me.lblNamaBarangMasukForm.Size = New System.Drawing.Size(303, 18)
        Me.lblNamaBarangMasukForm.TabIndex = 4
        Me.lblNamaBarangMasukForm.Text = "Nama Barang"
        Me.lblNamaBarangMasukForm.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtNamaBarangMasukForm
        '
        Me.txtNamaBarangMasukForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNamaBarangMasukForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtNamaBarangMasukForm.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtNamaBarangMasukForm.Location = New System.Drawing.Point(3, 77)
        Me.txtNamaBarangMasukForm.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.txtNamaBarangMasukForm.Name = "txtNamaBarangMasukForm"
        Me.txtNamaBarangMasukForm.Size = New System.Drawing.Size(294, 30)
        Me.txtNamaBarangMasukForm.TabIndex = 5
        '
        'lblSatuanMasukForm
        '
        Me.lblSatuanMasukForm.AutoSize = True
        Me.lblSatuanMasukForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblSatuanMasukForm.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblSatuanMasukForm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblSatuanMasukForm.Location = New System.Drawing.Point(312, 52)
        Me.lblSatuanMasukForm.Margin = New System.Windows.Forms.Padding(3, 0, 3, 4)
        Me.lblSatuanMasukForm.Name = "lblSatuanMasukForm"
        Me.lblSatuanMasukForm.Size = New System.Drawing.Size(304, 18)
        Me.lblSatuanMasukForm.TabIndex = 6
        Me.lblSatuanMasukForm.Text = "Satuan"
        Me.lblSatuanMasukForm.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtSatuanMasukForm
        '
        Me.txtSatuanMasukForm.BackColor = System.Drawing.SystemColors.Control
        Me.txtSatuanMasukForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSatuanMasukForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtSatuanMasukForm.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSatuanMasukForm.Location = New System.Drawing.Point(312, 77)
        Me.txtSatuanMasukForm.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.txtSatuanMasukForm.Name = "txtSatuanMasukForm"
        Me.txtSatuanMasukForm.ReadOnly = True
        Me.txtSatuanMasukForm.Size = New System.Drawing.Size(295, 30)
        Me.txtSatuanMasukForm.TabIndex = 7
        Me.txtSatuanMasukForm.TabStop = False
        '
        'lblHargaBeliMasukForm
        '
        Me.lblHargaBeliMasukForm.AutoSize = True
        Me.lblHargaBeliMasukForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHargaBeliMasukForm.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblHargaBeliMasukForm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblHargaBeliMasukForm.Location = New System.Drawing.Point(3, 104)
        Me.lblHargaBeliMasukForm.Margin = New System.Windows.Forms.Padding(3, 0, 3, 4)
        Me.lblHargaBeliMasukForm.Name = "lblHargaBeliMasukForm"
        Me.lblHargaBeliMasukForm.Size = New System.Drawing.Size(303, 18)
        Me.lblHargaBeliMasukForm.TabIndex = 8
        Me.lblHargaBeliMasukForm.Text = "Harga Beli per Unit (Rp)"
        Me.lblHargaBeliMasukForm.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtHargaBeliMasukForm
        '
        Me.txtHargaBeliMasukForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtHargaBeliMasukForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtHargaBeliMasukForm.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtHargaBeliMasukForm.Location = New System.Drawing.Point(3, 129)
        Me.txtHargaBeliMasukForm.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.txtHargaBeliMasukForm.Name = "txtHargaBeliMasukForm"
        Me.txtHargaBeliMasukForm.Size = New System.Drawing.Size(294, 30)
        Me.txtHargaBeliMasukForm.TabIndex = 9
        Me.txtHargaBeliMasukForm.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblHargaJualMasukForm
        '
        Me.lblHargaJualMasukForm.AutoSize = True
        Me.lblHargaJualMasukForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHargaJualMasukForm.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblHargaJualMasukForm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblHargaJualMasukForm.Location = New System.Drawing.Point(312, 104)
        Me.lblHargaJualMasukForm.Margin = New System.Windows.Forms.Padding(3, 0, 3, 4)
        Me.lblHargaJualMasukForm.Name = "lblHargaJualMasukForm"
        Me.lblHargaJualMasukForm.Size = New System.Drawing.Size(304, 18)
        Me.lblHargaJualMasukForm.TabIndex = 10
        Me.lblHargaJualMasukForm.Text = "Harga Jual per Unit (Rp)"
        Me.lblHargaJualMasukForm.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'txtHargaJualMasukForm
        '
        Me.txtHargaJualMasukForm.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtHargaJualMasukForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtHargaJualMasukForm.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtHargaJualMasukForm.Location = New System.Drawing.Point(312, 129)
        Me.txtHargaJualMasukForm.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.txtHargaJualMasukForm.Name = "txtHargaJualMasukForm"
        Me.txtHargaJualMasukForm.Size = New System.Drawing.Size(295, 30)
        Me.txtHargaJualMasukForm.TabIndex = 11
        Me.txtHargaJualMasukForm.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblJumlahDiterimaForm
        '
        Me.lblJumlahDiterimaForm.AutoSize = True
        Me.lblJumlahDiterimaForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJumlahDiterimaForm.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblJumlahDiterimaForm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJumlahDiterimaForm.Location = New System.Drawing.Point(3, 156)
        Me.lblJumlahDiterimaForm.Margin = New System.Windows.Forms.Padding(3, 0, 3, 4)
        Me.lblJumlahDiterimaForm.Name = "lblJumlahDiterimaForm"
        Me.lblJumlahDiterimaForm.Size = New System.Drawing.Size(303, 18)
        Me.lblJumlahDiterimaForm.TabIndex = 12
        Me.lblJumlahDiterimaForm.Text = "Jumlah Diterima"
        Me.lblJumlahDiterimaForm.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'nudJumlahDiterimaForm
        '
        Me.nudJumlahDiterimaForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.nudJumlahDiterimaForm.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.nudJumlahDiterimaForm.Location = New System.Drawing.Point(3, 181)
        Me.nudJumlahDiterimaForm.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.nudJumlahDiterimaForm.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.nudJumlahDiterimaForm.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudJumlahDiterimaForm.Name = "nudJumlahDiterimaForm"
        Me.nudJumlahDiterimaForm.Size = New System.Drawing.Size(294, 30)
        Me.nudJumlahDiterimaForm.TabIndex = 13
        Me.nudJumlahDiterimaForm.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.nudJumlahDiterimaForm.ThousandsSeparator = True
        Me.nudJumlahDiterimaForm.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'lblTotalHargaBeliForm
        '
        Me.lblTotalHargaBeliForm.AutoSize = True
        Me.lblTotalHargaBeliForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTotalHargaBeliForm.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblTotalHargaBeliForm.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTotalHargaBeliForm.Location = New System.Drawing.Point(312, 156)
        Me.lblTotalHargaBeliForm.Margin = New System.Windows.Forms.Padding(3, 0, 3, 4)
        Me.lblTotalHargaBeliForm.Name = "lblTotalHargaBeliForm"
        Me.lblTotalHargaBeliForm.Size = New System.Drawing.Size(304, 18)
        Me.lblTotalHargaBeliForm.TabIndex = 14
        Me.lblTotalHargaBeliForm.Text = "Total Harga Beli"
        Me.lblTotalHargaBeliForm.TextAlign = System.Drawing.ContentAlignment.BottomLeft
        '
        'lblTotalHargaBeliValue
        '
        Me.lblTotalHargaBeliValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTotalHargaBeliValue.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalHargaBeliValue.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTotalHargaBeliValue.Location = New System.Drawing.Point(312, 181)
        Me.lblTotalHargaBeliValue.Margin = New System.Windows.Forms.Padding(3, 3, 3, 0)
        Me.lblTotalHargaBeliValue.Name = "lblTotalHargaBeliValue"
        Me.lblTotalHargaBeliValue.Size = New System.Drawing.Size(304, 27)
        Me.lblTotalHargaBeliValue.TabIndex = 15
        Me.lblTotalHargaBeliValue.Text = "Rp —"
        Me.lblTotalHargaBeliValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlButtonsPenerimaan
        '
        Me.tlpFormPenerimaan.SetColumnSpan(Me.pnlButtonsPenerimaan, 2)
        Me.pnlButtonsPenerimaan.Controls.Add(Me.btnBatalPenerimaan)
        Me.pnlButtonsPenerimaan.Controls.Add(Me.btnSimpanPenerimaan)
        Me.pnlButtonsPenerimaan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlButtonsPenerimaan.Location = New System.Drawing.Point(3, 211)
        Me.pnlButtonsPenerimaan.Name = "pnlButtonsPenerimaan"
        Me.pnlButtonsPenerimaan.Size = New System.Drawing.Size(613, 34)
        Me.pnlButtonsPenerimaan.TabIndex = 16
        '
        'btnBatalPenerimaan
        '
        Me.btnBatalPenerimaan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnBatalPenerimaan.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.btnBatalPenerimaan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBatalPenerimaan.FlatAppearance.BorderSize = 0
        Me.btnBatalPenerimaan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(221, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(223, Byte), Integer))
        Me.btnBatalPenerimaan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatalPenerimaan.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.btnBatalPenerimaan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnBatalPenerimaan.Location = New System.Drawing.Point(396, 0)
        Me.btnBatalPenerimaan.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
        Me.btnBatalPenerimaan.Name = "btnBatalPenerimaan"
        Me.btnBatalPenerimaan.Size = New System.Drawing.Size(100, 34)
        Me.btnBatalPenerimaan.TabIndex = 1
        Me.btnBatalPenerimaan.Text = "Batal"
        Me.btnBatalPenerimaan.UseVisualStyleBackColor = False
        '
        'btnSimpanPenerimaan
        '
        Me.btnSimpanPenerimaan.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnSimpanPenerimaan.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnSimpanPenerimaan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSimpanPenerimaan.FlatAppearance.BorderSize = 0
        Me.btnSimpanPenerimaan.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnSimpanPenerimaan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnSimpanPenerimaan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpanPenerimaan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSimpanPenerimaan.ForeColor = System.Drawing.Color.White
        Me.btnSimpanPenerimaan.Location = New System.Drawing.Point(506, 0)
        Me.btnSimpanPenerimaan.Name = "btnSimpanPenerimaan"
        Me.btnSimpanPenerimaan.Size = New System.Drawing.Size(107, 34)
        Me.btnSimpanPenerimaan.TabIndex = 0
        Me.btnSimpanPenerimaan.Text = "Simpan"
        Me.btnSimpanPenerimaan.UseVisualStyleBackColor = False
        '
        'pnlDetailBarangMasuk
        '
        Me.pnlDetailBarangMasuk.BackColor = System.Drawing.Color.White
        Me.pnlDetailBarangMasuk.Controls.Add(Me.dgvDetailBarangMasuk)
        Me.pnlDetailBarangMasuk.Controls.Add(Me.lblJudulDetailMasuk)
        Me.pnlDetailBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDetailBarangMasuk.Location = New System.Drawing.Point(0, 450)
        Me.pnlDetailBarangMasuk.Margin = New System.Windows.Forms.Padding(0, 0, 0, 14)
        Me.pnlDetailBarangMasuk.Name = "pnlDetailBarangMasuk"
        Me.pnlDetailBarangMasuk.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlDetailBarangMasuk.Size = New System.Drawing.Size(643, 216)
        Me.pnlDetailBarangMasuk.TabIndex = 3
        '
        'dgvDetailBarangMasuk
        '
        Me.dgvDetailBarangMasuk.AllowUserToAddRows = False
        Me.dgvDetailBarangMasuk.AllowUserToDeleteRows = False
        Me.dgvDetailBarangMasuk.AllowUserToResizeRows = False
        DataGridViewCellStyle18.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.dgvDetailBarangMasuk.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle18
        Me.dgvDetailBarangMasuk.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDetailBarangMasuk.BackgroundColor = System.Drawing.Color.White
        Me.dgvDetailBarangMasuk.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvDetailBarangMasuk.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvDetailBarangMasuk.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle19.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle19.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle19.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle19.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle19.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvDetailBarangMasuk.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle19
        Me.dgvDetailBarangMasuk.ColumnHeadersHeight = 52
        Me.dgvDetailBarangMasuk.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDetailBarangMasuk.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colMasukKode, Me.colMasukNama, Me.colMasukJumlah, Me.colMasukHarga, Me.colMasukSubtotal, Me.colMasukHapus})
        DataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle23.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle23.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle23.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle23.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle23.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle23.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDetailBarangMasuk.DefaultCellStyle = DataGridViewCellStyle23
        Me.dgvDetailBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvDetailBarangMasuk.EnableHeadersVisualStyles = False
        Me.dgvDetailBarangMasuk.GridColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvDetailBarangMasuk.Location = New System.Drawing.Point(16, 54)
        Me.dgvDetailBarangMasuk.MultiSelect = False
        Me.dgvDetailBarangMasuk.Name = "dgvDetailBarangMasuk"
        Me.dgvDetailBarangMasuk.ReadOnly = True
        Me.dgvDetailBarangMasuk.RowHeadersVisible = False
        Me.dgvDetailBarangMasuk.RowHeadersWidth = 51
        Me.dgvDetailBarangMasuk.RowTemplate.Height = 36
        Me.dgvDetailBarangMasuk.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDetailBarangMasuk.Size = New System.Drawing.Size(611, 146)
        Me.dgvDetailBarangMasuk.TabIndex = 5
        '
        'colMasukKode
        '
        Me.colMasukKode.FillWeight = 90.0!
        Me.colMasukKode.HeaderText = "Kode Barang"
        Me.colMasukKode.MinimumWidth = 80
        Me.colMasukKode.Name = "colMasukKode"
        Me.colMasukKode.ReadOnly = True
        '
        'colMasukNama
        '
        Me.colMasukNama.FillWeight = 220.0!
        Me.colMasukNama.HeaderText = "Nama Barang"
        Me.colMasukNama.MinimumWidth = 150
        Me.colMasukNama.Name = "colMasukNama"
        Me.colMasukNama.ReadOnly = True
        '
        'colMasukJumlah
        '
        DataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colMasukJumlah.DefaultCellStyle = DataGridViewCellStyle20
        Me.colMasukJumlah.FillWeight = 120.0!
        Me.colMasukJumlah.HeaderText = "Jumlah Diterima"
        Me.colMasukJumlah.MinimumWidth = 80
        Me.colMasukJumlah.Name = "colMasukJumlah"
        Me.colMasukJumlah.ReadOnly = True
        '
        'colMasukHarga
        '
        DataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colMasukHarga.DefaultCellStyle = DataGridViewCellStyle21
        Me.colMasukHarga.FillWeight = 140.0!
        Me.colMasukHarga.HeaderText = "Harga Beli (Rp)"
        Me.colMasukHarga.MinimumWidth = 100
        Me.colMasukHarga.Name = "colMasukHarga"
        Me.colMasukHarga.ReadOnly = True
        '
        'colMasukSubtotal
        '
        DataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colMasukSubtotal.DefaultCellStyle = DataGridViewCellStyle22
        Me.colMasukSubtotal.FillWeight = 150.0!
        Me.colMasukSubtotal.HeaderText = "Subtotal (Rp)"
        Me.colMasukSubtotal.MinimumWidth = 110
        Me.colMasukSubtotal.Name = "colMasukSubtotal"
        Me.colMasukSubtotal.ReadOnly = True
        '
        'colMasukHapus
        '
        Me.colMasukHapus.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.colMasukHapus.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.colMasukHapus.HeaderText = "Aksi"
        Me.colMasukHapus.MinimumWidth = 90
        Me.colMasukHapus.Name = "colMasukHapus"
        Me.colMasukHapus.ReadOnly = True
        Me.colMasukHapus.Text = "Keluarkan"
        Me.colMasukHapus.UseColumnTextForButtonValue = True
        Me.colMasukHapus.Width = 90
        '
        'lblJudulDetailMasuk
        '
        Me.lblJudulDetailMasuk.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudulDetailMasuk.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulDetailMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJudulDetailMasuk.Location = New System.Drawing.Point(16, 16)
        Me.lblJudulDetailMasuk.Name = "lblJudulDetailMasuk"
        Me.lblJudulDetailMasuk.Size = New System.Drawing.Size(611, 38)
        Me.lblJudulDetailMasuk.TabIndex = 6
        Me.lblJudulDetailMasuk.Text = "Daftar Barang dalam Penerimaan Ini"
        '
        'pnlFooterBarangMasuk
        '
        Me.pnlFooterBarangMasuk.BackColor = System.Drawing.Color.White
        Me.pnlFooterBarangMasuk.Controls.Add(Me.lblNominalBarangMasuk)
        Me.pnlFooterBarangMasuk.Controls.Add(Me.lblTotalBarangMasuk)
        Me.pnlFooterBarangMasuk.Controls.Add(Me.btnBatalMasuk)
        Me.pnlFooterBarangMasuk.Controls.Add(Me.pnlJarakTombolMasuk)
        Me.pnlFooterBarangMasuk.Controls.Add(Me.btnSimpanMasuk)
        Me.pnlFooterBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlFooterBarangMasuk.Location = New System.Drawing.Point(0, 680)
        Me.pnlFooterBarangMasuk.Margin = New System.Windows.Forms.Padding(0, 0, 0, 14)
        Me.pnlFooterBarangMasuk.Name = "pnlFooterBarangMasuk"
        Me.pnlFooterBarangMasuk.Padding = New System.Windows.Forms.Padding(16, 12, 16, 12)
        Me.pnlFooterBarangMasuk.Size = New System.Drawing.Size(643, 68)
        Me.pnlFooterBarangMasuk.TabIndex = 4
        '
        'lblNominalBarangMasuk
        '
        Me.lblNominalBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNominalBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblNominalBarangMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblNominalBarangMasuk.Location = New System.Drawing.Point(206, 12)
        Me.lblNominalBarangMasuk.Name = "lblNominalBarangMasuk"
        Me.lblNominalBarangMasuk.Size = New System.Drawing.Size(146, 44)
        Me.lblNominalBarangMasuk.TabIndex = 0
        Me.lblNominalBarangMasuk.Text = "Rp —"
        Me.lblNominalBarangMasuk.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblTotalBarangMasuk
        '
        Me.lblTotalBarangMasuk.Dock = System.Windows.Forms.DockStyle.Left
        Me.lblTotalBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalBarangMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTotalBarangMasuk.Location = New System.Drawing.Point(16, 12)
        Me.lblTotalBarangMasuk.Name = "lblTotalBarangMasuk"
        Me.lblTotalBarangMasuk.Size = New System.Drawing.Size(190, 44)
        Me.lblTotalBarangMasuk.TabIndex = 1
        Me.lblTotalBarangMasuk.Text = "Total Nilai Penerimaan"
        Me.lblTotalBarangMasuk.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnBatalMasuk
        '
        Me.btnBatalMasuk.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.btnBatalMasuk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBatalMasuk.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnBatalMasuk.FlatAppearance.BorderSize = 0
        Me.btnBatalMasuk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(221, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(223, Byte), Integer))
        Me.btnBatalMasuk.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatalMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnBatalMasuk.Location = New System.Drawing.Point(352, 12)
        Me.btnBatalMasuk.Name = "btnBatalMasuk"
        Me.btnBatalMasuk.Size = New System.Drawing.Size(100, 44)
        Me.btnBatalMasuk.TabIndex = 6
        Me.btnBatalMasuk.Text = "Batal"
        Me.btnBatalMasuk.UseVisualStyleBackColor = False
        '
        'pnlJarakTombolMasuk
        '
        Me.pnlJarakTombolMasuk.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlJarakTombolMasuk.Location = New System.Drawing.Point(452, 12)
        Me.pnlJarakTombolMasuk.Name = "pnlJarakTombolMasuk"
        Me.pnlJarakTombolMasuk.Size = New System.Drawing.Size(10, 44)
        Me.pnlJarakTombolMasuk.TabIndex = 7
        '
        'btnSimpanMasuk
        '
        Me.btnSimpanMasuk.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnSimpanMasuk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSimpanMasuk.Dock = System.Windows.Forms.DockStyle.Right
        Me.btnSimpanMasuk.FlatAppearance.BorderSize = 0
        Me.btnSimpanMasuk.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnSimpanMasuk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnSimpanMasuk.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpanMasuk.ForeColor = System.Drawing.Color.White
        Me.btnSimpanMasuk.Location = New System.Drawing.Point(462, 12)
        Me.btnSimpanMasuk.Name = "btnSimpanMasuk"
        Me.btnSimpanMasuk.Size = New System.Drawing.Size(165, 44)
        Me.btnSimpanMasuk.TabIndex = 7
        Me.btnSimpanMasuk.Text = "Simpan Penerimaan"
        Me.btnSimpanMasuk.UseVisualStyleBackColor = False
        '
        'pnlFormDaftarBarangMasuk
        '
        Me.pnlFormDaftarBarangMasuk.BackColor = System.Drawing.Color.White
        Me.pnlFormDaftarBarangMasuk.Controls.Add(Me.tlpFormDaftarBarangMasuk)
        Me.pnlFormDaftarBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlFormDaftarBarangMasuk.Location = New System.Drawing.Point(651, 0)
        Me.pnlFormDaftarBarangMasuk.Margin = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.pnlFormDaftarBarangMasuk.MinimumSize = New System.Drawing.Size(372, 0)
        Me.pnlFormDaftarBarangMasuk.Name = "pnlFormDaftarBarangMasuk"
        Me.pnlFormDaftarBarangMasuk.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlFormDaftarBarangMasuk.Size = New System.Drawing.Size(380, 928)
        Me.pnlFormDaftarBarangMasuk.TabIndex = 1
        Me.pnlFormDaftarBarangMasuk.Visible = False
        '
        'tlpFormDaftarBarangMasuk
        '
        Me.tlpFormDaftarBarangMasuk.ColumnCount = 1
        Me.tlpFormDaftarBarangMasuk.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpFormDaftarBarangMasuk.Controls.Add(Me.lblJudulFormBarangMasuk, 0, 0)
        Me.tlpFormDaftarBarangMasuk.Controls.Add(Me.lblKodeBarangMasuk, 0, 1)
        Me.tlpFormDaftarBarangMasuk.Controls.Add(Me.txtKodeBarangMasuk, 0, 2)
        Me.tlpFormDaftarBarangMasuk.Controls.Add(Me.lblNamaBarangMasuk, 0, 3)
        Me.tlpFormDaftarBarangMasuk.Controls.Add(Me.txtNamaBarangMasuk, 0, 4)
        Me.tlpFormDaftarBarangMasuk.Controls.Add(Me.lblKategoriBarangMasuk, 0, 5)
        Me.tlpFormDaftarBarangMasuk.Controls.Add(Me.cmbKategoriBarangMasuk, 0, 6)
        Me.tlpFormDaftarBarangMasuk.Controls.Add(Me.lblSatuanBarangMasuk, 0, 7)
        Me.tlpFormDaftarBarangMasuk.Controls.Add(Me.txtSatuanBarangMasuk, 0, 8)
        Me.tlpFormDaftarBarangMasuk.Controls.Add(Me.lblHargaBeliBarangMasuk, 0, 9)
        Me.tlpFormDaftarBarangMasuk.Controls.Add(Me.txtHargaBeliBarangMasuk, 0, 10)
        Me.tlpFormDaftarBarangMasuk.Controls.Add(Me.lblHargaJualBarangMasuk, 0, 11)
        Me.tlpFormDaftarBarangMasuk.Controls.Add(Me.txtHargaJualBarangMasuk, 0, 12)
        Me.tlpFormDaftarBarangMasuk.Controls.Add(Me.lblStatusBarangMasuk, 0, 13)
        Me.tlpFormDaftarBarangMasuk.Controls.Add(Me.cmbStatusBarangMasuk, 0, 14)
        Me.tlpFormDaftarBarangMasuk.Controls.Add(Me.tlpTombolDaftarBarangMasuk, 0, 15)
        Me.tlpFormDaftarBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpFormDaftarBarangMasuk.Location = New System.Drawing.Point(16, 16)
        Me.tlpFormDaftarBarangMasuk.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpFormDaftarBarangMasuk.Name = "tlpFormDaftarBarangMasuk"
        Me.tlpFormDaftarBarangMasuk.RowCount = 17
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36.0!))
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92.0!))
        Me.tlpFormDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpFormDaftarBarangMasuk.Size = New System.Drawing.Size(348, 896)
        Me.tlpFormDaftarBarangMasuk.TabIndex = 0
        '
        'lblJudulFormBarangMasuk
        '
        Me.lblJudulFormBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJudulFormBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulFormBarangMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJudulFormBarangMasuk.Location = New System.Drawing.Point(3, 0)
        Me.lblJudulFormBarangMasuk.Name = "lblJudulFormBarangMasuk"
        Me.lblJudulFormBarangMasuk.Size = New System.Drawing.Size(342, 36)
        Me.lblJudulFormBarangMasuk.TabIndex = 0
        Me.lblJudulFormBarangMasuk.Text = "Daftarkan Barang Baru"
        '
        'lblKodeBarangMasuk
        '
        Me.lblKodeBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKodeBarangMasuk.Location = New System.Drawing.Point(3, 36)
        Me.lblKodeBarangMasuk.Name = "lblKodeBarangMasuk"
        Me.lblKodeBarangMasuk.Size = New System.Drawing.Size(342, 24)
        Me.lblKodeBarangMasuk.TabIndex = 1
        Me.lblKodeBarangMasuk.Text = "Kode Barang"
        '
        'txtKodeBarangMasuk
        '
        Me.txtKodeBarangMasuk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtKodeBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtKodeBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtKodeBarangMasuk.Location = New System.Drawing.Point(3, 63)
        Me.txtKodeBarangMasuk.Name = "txtKodeBarangMasuk"
        Me.txtKodeBarangMasuk.Size = New System.Drawing.Size(342, 30)
        Me.txtKodeBarangMasuk.TabIndex = 0
        '
        'lblNamaBarangMasuk
        '
        Me.lblNamaBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNamaBarangMasuk.Location = New System.Drawing.Point(3, 94)
        Me.lblNamaBarangMasuk.Name = "lblNamaBarangMasuk"
        Me.lblNamaBarangMasuk.Size = New System.Drawing.Size(342, 24)
        Me.lblNamaBarangMasuk.TabIndex = 2
        Me.lblNamaBarangMasuk.Text = "Nama Barang"
        '
        'txtNamaBarangMasuk
        '
        Me.txtNamaBarangMasuk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNamaBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtNamaBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtNamaBarangMasuk.Location = New System.Drawing.Point(3, 121)
        Me.txtNamaBarangMasuk.Name = "txtNamaBarangMasuk"
        Me.txtNamaBarangMasuk.Size = New System.Drawing.Size(342, 30)
        Me.txtNamaBarangMasuk.TabIndex = 1
        '
        'lblKategoriBarangMasuk
        '
        Me.lblKategoriBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKategoriBarangMasuk.Location = New System.Drawing.Point(3, 152)
        Me.lblKategoriBarangMasuk.Name = "lblKategoriBarangMasuk"
        Me.lblKategoriBarangMasuk.Size = New System.Drawing.Size(342, 24)
        Me.lblKategoriBarangMasuk.TabIndex = 3
        Me.lblKategoriBarangMasuk.Text = "Kategori Barang"
        '
        'cmbKategoriBarangMasuk
        '
        Me.cmbKategoriBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbKategoriBarangMasuk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKategoriBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbKategoriBarangMasuk.Location = New System.Drawing.Point(3, 179)
        Me.cmbKategoriBarangMasuk.Name = "cmbKategoriBarangMasuk"
        Me.cmbKategoriBarangMasuk.Size = New System.Drawing.Size(342, 31)
        Me.cmbKategoriBarangMasuk.TabIndex = 2
        '
        'lblSatuanBarangMasuk
        '
        Me.lblSatuanBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblSatuanBarangMasuk.Location = New System.Drawing.Point(3, 210)
        Me.lblSatuanBarangMasuk.Name = "lblSatuanBarangMasuk"
        Me.lblSatuanBarangMasuk.Size = New System.Drawing.Size(342, 24)
        Me.lblSatuanBarangMasuk.TabIndex = 4
        Me.lblSatuanBarangMasuk.Text = "Satuan Penjualan"
        '
        'txtSatuanBarangMasuk
        '
        Me.txtSatuanBarangMasuk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSatuanBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtSatuanBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSatuanBarangMasuk.Location = New System.Drawing.Point(3, 237)
        Me.txtSatuanBarangMasuk.Name = "txtSatuanBarangMasuk"
        Me.txtSatuanBarangMasuk.Size = New System.Drawing.Size(342, 30)
        Me.txtSatuanBarangMasuk.TabIndex = 3
        '
        'lblHargaBeliBarangMasuk
        '
        Me.lblHargaBeliBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHargaBeliBarangMasuk.Location = New System.Drawing.Point(3, 268)
        Me.lblHargaBeliBarangMasuk.Name = "lblHargaBeliBarangMasuk"
        Me.lblHargaBeliBarangMasuk.Size = New System.Drawing.Size(342, 24)
        Me.lblHargaBeliBarangMasuk.TabIndex = 5
        Me.lblHargaBeliBarangMasuk.Text = "Harga Beli per Unit (Rp)"
        '
        'txtHargaBeliBarangMasuk
        '
        Me.txtHargaBeliBarangMasuk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtHargaBeliBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtHargaBeliBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtHargaBeliBarangMasuk.Location = New System.Drawing.Point(3, 295)
        Me.txtHargaBeliBarangMasuk.Name = "txtHargaBeliBarangMasuk"
        Me.txtHargaBeliBarangMasuk.Size = New System.Drawing.Size(342, 30)
        Me.txtHargaBeliBarangMasuk.TabIndex = 4
        Me.txtHargaBeliBarangMasuk.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblHargaJualBarangMasuk
        '
        Me.lblHargaJualBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHargaJualBarangMasuk.Location = New System.Drawing.Point(3, 326)
        Me.lblHargaJualBarangMasuk.Name = "lblHargaJualBarangMasuk"
        Me.lblHargaJualBarangMasuk.Size = New System.Drawing.Size(342, 24)
        Me.lblHargaJualBarangMasuk.TabIndex = 6
        Me.lblHargaJualBarangMasuk.Text = "Harga Jual per Unit (Rp)"
        '
        'txtHargaJualBarangMasuk
        '
        Me.txtHargaJualBarangMasuk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtHargaJualBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtHargaJualBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtHargaJualBarangMasuk.Location = New System.Drawing.Point(3, 353)
        Me.txtHargaJualBarangMasuk.Name = "txtHargaJualBarangMasuk"
        Me.txtHargaJualBarangMasuk.Size = New System.Drawing.Size(342, 30)
        Me.txtHargaJualBarangMasuk.TabIndex = 5
        Me.txtHargaJualBarangMasuk.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblStatusBarangMasuk
        '
        Me.lblStatusBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblStatusBarangMasuk.Location = New System.Drawing.Point(3, 384)
        Me.lblStatusBarangMasuk.Name = "lblStatusBarangMasuk"
        Me.lblStatusBarangMasuk.Size = New System.Drawing.Size(342, 24)
        Me.lblStatusBarangMasuk.TabIndex = 7
        Me.lblStatusBarangMasuk.Text = "Status Barang"
        '
        'cmbStatusBarangMasuk
        '
        Me.cmbStatusBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbStatusBarangMasuk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatusBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbStatusBarangMasuk.Items.AddRange(New Object() {"Aktif", "Nonaktif"})
        Me.cmbStatusBarangMasuk.Location = New System.Drawing.Point(3, 411)
        Me.cmbStatusBarangMasuk.Name = "cmbStatusBarangMasuk"
        Me.cmbStatusBarangMasuk.Size = New System.Drawing.Size(342, 31)
        Me.cmbStatusBarangMasuk.TabIndex = 6
        '
        'tlpTombolDaftarBarangMasuk
        '
        Me.tlpTombolDaftarBarangMasuk.ColumnCount = 2
        Me.tlpTombolDaftarBarangMasuk.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpTombolDaftarBarangMasuk.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpTombolDaftarBarangMasuk.Controls.Add(Me.btnBatalDaftarBarangMasuk, 0, 0)
        Me.tlpTombolDaftarBarangMasuk.Controls.Add(Me.btnSimpanDaftarBarangMasuk, 1, 0)
        Me.tlpTombolDaftarBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpTombolDaftarBarangMasuk.Location = New System.Drawing.Point(3, 445)
        Me.tlpTombolDaftarBarangMasuk.Name = "tlpTombolDaftarBarangMasuk"
        Me.tlpTombolDaftarBarangMasuk.RowCount = 1
        Me.tlpTombolDaftarBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpTombolDaftarBarangMasuk.Size = New System.Drawing.Size(342, 86)
        Me.tlpTombolDaftarBarangMasuk.TabIndex = 7
        '
        'btnBatalDaftarBarangMasuk
        '
        Me.btnBatalDaftarBarangMasuk.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.btnBatalDaftarBarangMasuk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBatalDaftarBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnBatalDaftarBarangMasuk.FlatAppearance.BorderSize = 0
        Me.btnBatalDaftarBarangMasuk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(221, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(223, Byte), Integer))
        Me.btnBatalDaftarBarangMasuk.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatalDaftarBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnBatalDaftarBarangMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnBatalDaftarBarangMasuk.Location = New System.Drawing.Point(3, 3)
        Me.btnBatalDaftarBarangMasuk.Name = "btnBatalDaftarBarangMasuk"
        Me.btnBatalDaftarBarangMasuk.Size = New System.Drawing.Size(165, 80)
        Me.btnBatalDaftarBarangMasuk.TabIndex = 0
        Me.btnBatalDaftarBarangMasuk.Text = "Batal"
        Me.btnBatalDaftarBarangMasuk.UseVisualStyleBackColor = False
        '
        'btnSimpanDaftarBarangMasuk
        '
        Me.btnSimpanDaftarBarangMasuk.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnSimpanDaftarBarangMasuk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSimpanDaftarBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnSimpanDaftarBarangMasuk.FlatAppearance.BorderSize = 0
        Me.btnSimpanDaftarBarangMasuk.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnSimpanDaftarBarangMasuk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnSimpanDaftarBarangMasuk.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpanDaftarBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnSimpanDaftarBarangMasuk.ForeColor = System.Drawing.Color.White
        Me.btnSimpanDaftarBarangMasuk.Location = New System.Drawing.Point(174, 3)
        Me.btnSimpanDaftarBarangMasuk.Name = "btnSimpanDaftarBarangMasuk"
        Me.btnSimpanDaftarBarangMasuk.Size = New System.Drawing.Size(165, 80)
        Me.btnSimpanDaftarBarangMasuk.TabIndex = 1
        Me.btnSimpanDaftarBarangMasuk.Text = "Simpan"
        Me.btnSimpanDaftarBarangMasuk.UseVisualStyleBackColor = False
        '
        'pnlBerandaStok
        '
        Me.pnlBerandaStok.Controls.Add(Me.tlpDataStok)
        Me.pnlBerandaStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlBerandaStok.Location = New System.Drawing.Point(24, 18)
        Me.pnlBerandaStok.Name = "pnlBerandaStok"
        Me.pnlBerandaStok.Size = New System.Drawing.Size(1052, 696)
        Me.pnlBerandaStok.TabIndex = 0
        Me.pnlBerandaStok.Visible = False
        '
        'tlpDataStok
        '
        Me.tlpDataStok.ColumnCount = 1
        Me.tlpDataStok.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpDataStok.Controls.Add(Me.pnlJudulDataStok, 0, 0)
        Me.tlpDataStok.Controls.Add(Me.tlpRingkasanDataStok, 0, 1)
        Me.tlpDataStok.Controls.Add(Me.tlpFilterDataStok, 0, 2)
        Me.tlpDataStok.Controls.Add(Me.pnlTabelDataStok, 0, 3)
        Me.tlpDataStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpDataStok.Location = New System.Drawing.Point(0, 0)
        Me.tlpDataStok.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpDataStok.Name = "tlpDataStok"
        Me.tlpDataStok.RowCount = 4
        Me.tlpDataStok.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84.0!))
        Me.tlpDataStok.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68.0!))
        Me.tlpDataStok.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80.0!))
        Me.tlpDataStok.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpDataStok.Size = New System.Drawing.Size(1052, 696)
        Me.tlpDataStok.TabIndex = 0
        '
        'pnlJudulDataStok
        '
        Me.pnlJudulDataStok.Controls.Add(Me.lblDeskripsiDataStok)
        Me.pnlJudulDataStok.Controls.Add(Me.lblJudulDataStok)
        Me.pnlJudulDataStok.Controls.Add(Me.pnlAksiJudulStok)
        Me.pnlJudulDataStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlJudulDataStok.Location = New System.Drawing.Point(0, 0)
        Me.pnlJudulDataStok.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlJudulDataStok.Name = "pnlJudulDataStok"
        Me.pnlJudulDataStok.Size = New System.Drawing.Size(1052, 84)
        Me.pnlJudulDataStok.TabIndex = 0
        '
        'lblDeskripsiDataStok
        '
        Me.lblDeskripsiDataStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblDeskripsiDataStok.Location = New System.Drawing.Point(0, 44)
        Me.lblDeskripsiDataStok.Name = "lblDeskripsiDataStok"
        Me.lblDeskripsiDataStok.Size = New System.Drawing.Size(852, 40)
        Me.lblDeskripsiDataStok.TabIndex = 0
        Me.lblDeskripsiDataStok.Text = "Pantau persediaan, periksa kondisi stok, dan catat penerimaan barang."
        '
        'lblJudulDataStok
        '
        Me.lblJudulDataStok.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudulDataStok.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulDataStok.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJudulDataStok.Location = New System.Drawing.Point(0, 0)
        Me.lblJudulDataStok.Name = "lblJudulDataStok"
        Me.lblJudulDataStok.Size = New System.Drawing.Size(852, 44)
        Me.lblJudulDataStok.TabIndex = 1
        Me.lblJudulDataStok.Text = "Data Stok"
        Me.lblJudulDataStok.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlAksiJudulStok
        '
        Me.pnlAksiJudulStok.Controls.Add(Me.btnCatatBarangMasuk)
        Me.pnlAksiJudulStok.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlAksiJudulStok.Location = New System.Drawing.Point(852, 0)
        Me.pnlAksiJudulStok.Name = "pnlAksiJudulStok"
        Me.pnlAksiJudulStok.Padding = New System.Windows.Forms.Padding(10, 8, 0, 0)
        Me.pnlAksiJudulStok.Size = New System.Drawing.Size(200, 84)
        Me.pnlAksiJudulStok.TabIndex = 2
        '
        'btnCatatBarangMasuk
        '
        Me.btnCatatBarangMasuk.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnCatatBarangMasuk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnCatatBarangMasuk.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnCatatBarangMasuk.FlatAppearance.BorderSize = 0
        Me.btnCatatBarangMasuk.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnCatatBarangMasuk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnCatatBarangMasuk.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnCatatBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnCatatBarangMasuk.ForeColor = System.Drawing.Color.White
        Me.btnCatatBarangMasuk.Location = New System.Drawing.Point(10, 8)
        Me.btnCatatBarangMasuk.Name = "btnCatatBarangMasuk"
        Me.btnCatatBarangMasuk.Size = New System.Drawing.Size(190, 40)
        Me.btnCatatBarangMasuk.TabIndex = 0
        Me.btnCatatBarangMasuk.Text = "+ Catat Barang Masuk"
        Me.btnCatatBarangMasuk.UseVisualStyleBackColor = False
        '
        'tlpRingkasanDataStok
        '
        Me.tlpRingkasanDataStok.ColumnCount = 3
        Me.tlpRingkasanDataStok.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlpRingkasanDataStok.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333!))
        Me.tlpRingkasanDataStok.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33334!))
        Me.tlpRingkasanDataStok.Controls.Add(Me.lblStokTersedia, 0, 0)
        Me.tlpRingkasanDataStok.Controls.Add(Me.lblStokMenipisRingkasan, 1, 0)
        Me.tlpRingkasanDataStok.Controls.Add(Me.lblStokHabis, 2, 0)
        Me.tlpRingkasanDataStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpRingkasanDataStok.Location = New System.Drawing.Point(0, 84)
        Me.tlpRingkasanDataStok.Margin = New System.Windows.Forms.Padding(0, 0, 0, 10)
        Me.tlpRingkasanDataStok.Name = "tlpRingkasanDataStok"
        Me.tlpRingkasanDataStok.RowCount = 1
        Me.tlpRingkasanDataStok.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpRingkasanDataStok.Size = New System.Drawing.Size(1052, 58)
        Me.tlpRingkasanDataStok.TabIndex = 1
        '
        'lblStokTersedia
        '
        Me.lblStokTersedia.BackColor = System.Drawing.Color.White
        Me.lblStokTersedia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblStokTersedia.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblStokTersedia.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblStokTersedia.Location = New System.Drawing.Point(0, 0)
        Me.lblStokTersedia.Margin = New System.Windows.Forms.Padding(0, 0, 6, 0)
        Me.lblStokTersedia.Name = "lblStokTersedia"
        Me.lblStokTersedia.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
        Me.lblStokTersedia.Size = New System.Drawing.Size(344, 58)
        Me.lblStokTersedia.TabIndex = 0
        Me.lblStokTersedia.Text = "Barang Tersedia: —"
        Me.lblStokTersedia.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblStokMenipisRingkasan
        '
        Me.lblStokMenipisRingkasan.BackColor = System.Drawing.Color.White
        Me.lblStokMenipisRingkasan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblStokMenipisRingkasan.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblStokMenipisRingkasan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(176, Byte), Integer), CType(CType(122, Byte), Integer), CType(CType(40, Byte), Integer))
        Me.lblStokMenipisRingkasan.Location = New System.Drawing.Point(356, 0)
        Me.lblStokMenipisRingkasan.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.lblStokMenipisRingkasan.Name = "lblStokMenipisRingkasan"
        Me.lblStokMenipisRingkasan.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
        Me.lblStokMenipisRingkasan.Size = New System.Drawing.Size(338, 58)
        Me.lblStokMenipisRingkasan.TabIndex = 1
        Me.lblStokMenipisRingkasan.Text = "Barang Menipis: —"
        Me.lblStokMenipisRingkasan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblStokHabis
        '
        Me.lblStokHabis.BackColor = System.Drawing.Color.White
        Me.lblStokHabis.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblStokHabis.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblStokHabis.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.lblStokHabis.Location = New System.Drawing.Point(706, 0)
        Me.lblStokHabis.Margin = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.lblStokHabis.Name = "lblStokHabis"
        Me.lblStokHabis.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
        Me.lblStokHabis.Size = New System.Drawing.Size(346, 58)
        Me.lblStokHabis.TabIndex = 2
        Me.lblStokHabis.Text = "Barang Habis: —"
        Me.lblStokHabis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'tlpFilterDataStok
        '
        Me.tlpFilterDataStok.ColumnCount = 2
        Me.tlpFilterDataStok.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60.0!))
        Me.tlpFilterDataStok.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40.0!))
        Me.tlpFilterDataStok.Controls.Add(Me.lblCariDataStok, 0, 0)
        Me.tlpFilterDataStok.Controls.Add(Me.lblFilterKondisiStok, 1, 0)
        Me.tlpFilterDataStok.Controls.Add(Me.txtCariDataStok, 0, 1)
        Me.tlpFilterDataStok.Controls.Add(Me.cmbKondisiStok, 1, 1)
        Me.tlpFilterDataStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpFilterDataStok.Location = New System.Drawing.Point(0, 152)
        Me.tlpFilterDataStok.Margin = New System.Windows.Forms.Padding(0, 0, 0, 12)
        Me.tlpFilterDataStok.Name = "tlpFilterDataStok"
        Me.tlpFilterDataStok.RowCount = 2
        Me.tlpFilterDataStok.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFilterDataStok.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpFilterDataStok.Size = New System.Drawing.Size(1052, 68)
        Me.tlpFilterDataStok.TabIndex = 2
        '
        'lblCariDataStok
        '
        Me.lblCariDataStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblCariDataStok.Location = New System.Drawing.Point(3, 0)
        Me.lblCariDataStok.Name = "lblCariDataStok"
        Me.lblCariDataStok.Size = New System.Drawing.Size(625, 24)
        Me.lblCariDataStok.TabIndex = 0
        Me.lblCariDataStok.Text = "Cari kode atau nama barang"
        '
        'lblFilterKondisiStok
        '
        Me.lblFilterKondisiStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblFilterKondisiStok.Location = New System.Drawing.Point(634, 0)
        Me.lblFilterKondisiStok.Name = "lblFilterKondisiStok"
        Me.lblFilterKondisiStok.Size = New System.Drawing.Size(415, 24)
        Me.lblFilterKondisiStok.TabIndex = 1
        Me.lblFilterKondisiStok.Text = "Kondisi Stok"
        '
        'txtCariDataStok
        '
        Me.txtCariDataStok.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtCariDataStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtCariDataStok.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtCariDataStok.Location = New System.Drawing.Point(3, 27)
        Me.txtCariDataStok.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.txtCariDataStok.Name = "txtCariDataStok"
        Me.txtCariDataStok.Size = New System.Drawing.Size(616, 30)
        Me.txtCariDataStok.TabIndex = 0
        '
        'cmbKondisiStok
        '
        Me.cmbKondisiStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbKondisiStok.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKondisiStok.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbKondisiStok.Items.AddRange(New Object() {"Semua kondisi", "Tersedia (lebih dari 10)", "Menipis (1–10)", "Habis (0)"})
        Me.cmbKondisiStok.Location = New System.Drawing.Point(634, 27)
        Me.cmbKondisiStok.Name = "cmbKondisiStok"
        Me.cmbKondisiStok.Size = New System.Drawing.Size(415, 31)
        Me.cmbKondisiStok.TabIndex = 1
        '
        'pnlTabelDataStok
        '
        Me.pnlTabelDataStok.BackColor = System.Drawing.Color.White
        Me.pnlTabelDataStok.Controls.Add(Me.dgvDataStok)
        Me.pnlTabelDataStok.Controls.Add(Me.lblJudulTabelStok)
        Me.pnlTabelDataStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTabelDataStok.Location = New System.Drawing.Point(0, 232)
        Me.pnlTabelDataStok.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlTabelDataStok.Name = "pnlTabelDataStok"
        Me.pnlTabelDataStok.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlTabelDataStok.Size = New System.Drawing.Size(1052, 464)
        Me.pnlTabelDataStok.TabIndex = 3
        '
        'dgvDataStok
        '
        Me.dgvDataStok.AllowUserToAddRows = False
        Me.dgvDataStok.AllowUserToDeleteRows = False
        Me.dgvDataStok.AllowUserToResizeRows = False
        DataGridViewCellStyle24.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.dgvDataStok.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle24
        Me.dgvDataStok.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDataStok.BackgroundColor = System.Drawing.Color.White
        Me.dgvDataStok.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvDataStok.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvDataStok.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle25.BackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(229, Byte), Integer))
        DataGridViewCellStyle25.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle25.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle25.Padding = New System.Windows.Forms.Padding(4, 0, 4, 0)
        DataGridViewCellStyle25.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(229, Byte), Integer))
        DataGridViewCellStyle25.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle25.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDataStok.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle25
        Me.dgvDataStok.ColumnHeadersHeight = 42
        Me.dgvDataStok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDataStok.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colStokKode, Me.colStokNama, Me.colStokSatuan, Me.colStokJumlah, Me.colStokKondisi, Me.colStokRiwayat})
        DataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle28.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle28.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle28.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle28.Padding = New System.Windows.Forms.Padding(6, 0, 6, 0)
        DataGridViewCellStyle28.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(207, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(214, Byte), Integer))
        DataGridViewCellStyle28.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle28.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDataStok.DefaultCellStyle = DataGridViewCellStyle28
        Me.dgvDataStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvDataStok.EnableHeadersVisualStyles = False
        Me.dgvDataStok.GridColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvDataStok.Location = New System.Drawing.Point(16, 54)
        Me.dgvDataStok.MultiSelect = False
        Me.dgvDataStok.Name = "dgvDataStok"
        Me.dgvDataStok.ReadOnly = True
        Me.dgvDataStok.RowHeadersVisible = False
        Me.dgvDataStok.RowHeadersWidth = 51
        Me.dgvDataStok.RowTemplate.Height = 40
        Me.dgvDataStok.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDataStok.Size = New System.Drawing.Size(1020, 394)
        Me.dgvDataStok.TabIndex = 2
        '
        'colStokKode
        '
        Me.colStokKode.FillWeight = 85.0!
        Me.colStokKode.HeaderText = "Kode Barang"
        Me.colStokKode.MinimumWidth = 6
        Me.colStokKode.Name = "colStokKode"
        Me.colStokKode.ReadOnly = True
        '
        'colStokNama
        '
        Me.colStokNama.FillWeight = 180.0!
        Me.colStokNama.HeaderText = "Nama Barang"
        Me.colStokNama.MinimumWidth = 6
        Me.colStokNama.Name = "colStokNama"
        Me.colStokNama.ReadOnly = True
        '
        'colStokSatuan
        '
        Me.colStokSatuan.FillWeight = 75.0!
        Me.colStokSatuan.HeaderText = "Satuan"
        Me.colStokSatuan.MinimumWidth = 6
        Me.colStokSatuan.Name = "colStokSatuan"
        Me.colStokSatuan.ReadOnly = True
        '
        'colStokJumlah
        '
        DataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle26.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle26.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle26.Format = "N0"
        Me.colStokJumlah.DefaultCellStyle = DataGridViewCellStyle26
        Me.colStokJumlah.FillWeight = 90.0!
        Me.colStokJumlah.HeaderText = "Stok Saat Ini"
        Me.colStokJumlah.MinimumWidth = 6
        Me.colStokJumlah.Name = "colStokJumlah"
        Me.colStokJumlah.ReadOnly = True
        '
        'colStokKondisi
        '
        Me.colStokKondisi.FillWeight = 110.0!
        Me.colStokKondisi.HeaderText = "Kondisi Stok"
        Me.colStokKondisi.MinimumWidth = 6
        Me.colStokKondisi.Name = "colStokKondisi"
        Me.colStokKondisi.ReadOnly = True
        '
        'colStokRiwayat
        '
        DataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle27.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle27.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle27.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle27.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(220, Byte), Integer))
        DataGridViewCellStyle27.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.colStokRiwayat.DefaultCellStyle = DataGridViewCellStyle27
        Me.colStokRiwayat.FillWeight = 110.0!
        Me.colStokRiwayat.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.colStokRiwayat.HeaderText = "Aksi"
        Me.colStokRiwayat.MinimumWidth = 110
        Me.colStokRiwayat.Name = "colStokRiwayat"
        Me.colStokRiwayat.ReadOnly = True
        Me.colStokRiwayat.Text = "Lihat Riwayat"
        Me.colStokRiwayat.UseColumnTextForButtonValue = True
        '
        'lblJudulTabelStok
        '
        Me.lblJudulTabelStok.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudulTabelStok.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulTabelStok.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJudulTabelStok.Location = New System.Drawing.Point(16, 16)
        Me.lblJudulTabelStok.Name = "lblJudulTabelStok"
        Me.lblJudulTabelStok.Size = New System.Drawing.Size(1020, 38)
        Me.lblJudulTabelStok.TabIndex = 3
        Me.lblJudulTabelStok.Text = "Persediaan Barang"
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.White
        Me.pnlHeader.Controls.Add(Me.lblJudulHalaman)
        Me.pnlHeader.Controls.Add(Me.lblNamaPengguna)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Padding = New System.Windows.Forms.Padding(26, 0, 26, 0)
        Me.pnlHeader.Size = New System.Drawing.Size(1100, 68)
        Me.pnlHeader.TabIndex = 1
        '
        'lblJudulHalaman
        '
        Me.lblJudulHalaman.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJudulHalaman.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulHalaman.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJudulHalaman.Location = New System.Drawing.Point(26, 0)
        Me.lblJudulHalaman.Name = "lblJudulHalaman"
        Me.lblJudulHalaman.Size = New System.Drawing.Size(818, 68)
        Me.lblJudulHalaman.TabIndex = 0
        Me.lblJudulHalaman.Text = "Dashboard"
        Me.lblJudulHalaman.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblNamaPengguna
        '
        Me.lblNamaPengguna.Dock = System.Windows.Forms.DockStyle.Right
        Me.lblNamaPengguna.Location = New System.Drawing.Point(844, 0)
        Me.lblNamaPengguna.Name = "lblNamaPengguna"
        Me.lblNamaPengguna.Size = New System.Drawing.Size(230, 68)
        Me.lblNamaPengguna.TabIndex = 1
        Me.lblNamaPengguna.Text = "Administrator"
        Me.lblNamaPengguna.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'grpTambahBarangMasuk
        '
        Me.grpTambahBarangMasuk.Location = New System.Drawing.Point(0, 0)
        Me.grpTambahBarangMasuk.Name = "grpTambahBarangMasuk"
        Me.grpTambahBarangMasuk.Size = New System.Drawing.Size(200, 100)
        Me.grpTambahBarangMasuk.TabIndex = 0
        Me.grpTambahBarangMasuk.TabStop = False
        '
        'tlpTambahBarangMasuk
        '
        Me.tlpTambahBarangMasuk.Location = New System.Drawing.Point(0, 0)
        Me.tlpTambahBarangMasuk.Name = "tlpTambahBarangMasuk"
        Me.tlpTambahBarangMasuk.Size = New System.Drawing.Size(200, 100)
        Me.tlpTambahBarangMasuk.TabIndex = 0
        '
        'txtCariBarangMasuk
        '
        Me.txtCariBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtCariBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtCariBarangMasuk.Location = New System.Drawing.Point(3, 3)
        Me.txtCariBarangMasuk.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.txtCariBarangMasuk.Name = "txtCariBarangMasuk"
        Me.txtCariBarangMasuk.Size = New System.Drawing.Size(497, 30)
        Me.txtCariBarangMasuk.TabIndex = 0
        '
        'lblInfoBarangDiterima
        '
        Me.lblInfoBarangDiterima.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblInfoBarangDiterima.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblInfoBarangDiterima.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblInfoBarangDiterima.Location = New System.Drawing.Point(3, 106)
        Me.lblInfoBarangDiterima.Margin = New System.Windows.Forms.Padding(3, 4, 3, 0)
        Me.lblInfoBarangDiterima.Name = "lblInfoBarangDiterima"
        Me.lblInfoBarangDiterima.Size = New System.Drawing.Size(613, 24)
        Me.lblInfoBarangDiterima.TabIndex = 9
        Me.lblInfoBarangDiterima.Text = "Satuan: —     |     Stok saat ini: —     |     Harga Beli Terakhir: —"
        Me.lblInfoBarangDiterima.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnDaftarBarangBaruMasuk
        '
        Me.btnDaftarBarangBaruMasuk.BackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnDaftarBarangBaruMasuk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnDaftarBarangBaruMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnDaftarBarangBaruMasuk.FlatAppearance.BorderSize = 0
        Me.btnDaftarBarangBaruMasuk.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(36, Byte), Integer), CType(CType(95, Byte), Integer), CType(CType(56, Byte), Integer))
        Me.btnDaftarBarangBaruMasuk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnDaftarBarangBaruMasuk.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnDaftarBarangBaruMasuk.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnDaftarBarangBaruMasuk.ForeColor = System.Drawing.Color.White
        Me.btnDaftarBarangBaruMasuk.Location = New System.Drawing.Point(515, 3)
        Me.btnDaftarBarangBaruMasuk.Name = "btnDaftarBarangBaruMasuk"
        Me.btnDaftarBarangBaruMasuk.Size = New System.Drawing.Size(101, 30)
        Me.btnDaftarBarangBaruMasuk.TabIndex = 1
        Me.btnDaftarBarangBaruMasuk.Text = "+ Daftarkan Barang Baru"
        Me.btnDaftarBarangBaruMasuk.UseVisualStyleBackColor = False
        '
        'lblPilihBarangMasuk
        '
        Me.lblPilihBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblPilihBarangMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblPilihBarangMasuk.Location = New System.Drawing.Point(3, 36)
        Me.lblPilihBarangMasuk.Name = "lblPilihBarangMasuk"
        Me.lblPilihBarangMasuk.Size = New System.Drawing.Size(253, 24)
        Me.lblPilihBarangMasuk.TabIndex = 2
        Me.lblPilihBarangMasuk.Text = "Pilih Barang Terdaftar (Aktif)"
        '
        'lblJumlahBarangMasuk
        '
        Me.lblJumlahBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJumlahBarangMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblJumlahBarangMasuk.Location = New System.Drawing.Point(262, 36)
        Me.lblJumlahBarangMasuk.Name = "lblJumlahBarangMasuk"
        Me.lblJumlahBarangMasuk.Size = New System.Drawing.Size(93, 24)
        Me.lblJumlahBarangMasuk.TabIndex = 4
        Me.lblJumlahBarangMasuk.Text = "Jumlah Diterima"
        '
        'lblHargaBeliMasuk
        '
        Me.lblHargaBeliMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHargaBeliMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblHargaBeliMasuk.Location = New System.Drawing.Point(361, 36)
        Me.lblHargaBeliMasuk.Name = "lblHargaBeliMasuk"
        Me.lblHargaBeliMasuk.Size = New System.Drawing.Size(148, 24)
        Me.lblHargaBeliMasuk.TabIndex = 6
        Me.lblHargaBeliMasuk.Text = "Harga Beli per Unit (Rp)"
        '
        'cmbBarangMasuk
        '
        Me.cmbBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbBarangMasuk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbBarangMasuk.Location = New System.Drawing.Point(3, 63)
        Me.cmbBarangMasuk.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.cmbBarangMasuk.Name = "cmbBarangMasuk"
        Me.cmbBarangMasuk.Size = New System.Drawing.Size(244, 31)
        Me.cmbBarangMasuk.TabIndex = 3
        '
        'nudJumlahMasuk
        '
        Me.nudJumlahMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.nudJumlahMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.nudJumlahMasuk.Location = New System.Drawing.Point(262, 63)
        Me.nudJumlahMasuk.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.nudJumlahMasuk.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.nudJumlahMasuk.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
        Me.nudJumlahMasuk.Name = "nudJumlahMasuk"
        Me.nudJumlahMasuk.Size = New System.Drawing.Size(84, 30)
        Me.nudJumlahMasuk.TabIndex = 5
        Me.nudJumlahMasuk.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.nudJumlahMasuk.ThousandsSeparator = True
        Me.nudJumlahMasuk.Value = New Decimal(New Integer() {1, 0, 0, 0})
        '
        'txtHargaBeliMasuk
        '
        Me.txtHargaBeliMasuk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtHargaBeliMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtHargaBeliMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtHargaBeliMasuk.Location = New System.Drawing.Point(361, 63)
        Me.txtHargaBeliMasuk.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.txtHargaBeliMasuk.Name = "txtHargaBeliMasuk"
        Me.txtHargaBeliMasuk.Size = New System.Drawing.Size(139, 30)
        Me.txtHargaBeliMasuk.TabIndex = 7
        Me.txtHargaBeliMasuk.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'btnTambahBarangMasuk
        '
        Me.btnTambahBarangMasuk.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnTambahBarangMasuk.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTambahBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnTambahBarangMasuk.FlatAppearance.BorderSize = 0
        Me.btnTambahBarangMasuk.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnTambahBarangMasuk.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnTambahBarangMasuk.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTambahBarangMasuk.ForeColor = System.Drawing.Color.White
        Me.btnTambahBarangMasuk.Location = New System.Drawing.Point(515, 63)
        Me.btnTambahBarangMasuk.Name = "btnTambahBarangMasuk"
        Me.btnTambahBarangMasuk.Size = New System.Drawing.Size(101, 36)
        Me.btnTambahBarangMasuk.TabIndex = 8
        Me.btnTambahBarangMasuk.Text = "+ Tambahkan"
        Me.btnTambahBarangMasuk.UseVisualStyleBackColor = False
        '
        'pnlRiwayatBarangMasuk
        '
        Me.pnlRiwayatBarangMasuk.BackColor = System.Drawing.Color.White
        Me.pnlRiwayatBarangMasuk.Controls.Add(Me.dgvRiwayatBarangMasuk)
        Me.pnlRiwayatBarangMasuk.Controls.Add(Me.lblJudulRiwayatMasuk)
        Me.pnlRiwayatBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRiwayatBarangMasuk.Location = New System.Drawing.Point(0, 688)
        Me.pnlRiwayatBarangMasuk.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlRiwayatBarangMasuk.Name = "pnlRiwayatBarangMasuk"
        Me.pnlRiwayatBarangMasuk.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlRiwayatBarangMasuk.Size = New System.Drawing.Size(643, 240)
        Me.pnlRiwayatBarangMasuk.TabIndex = 5
        '
        'dgvRiwayatBarangMasuk
        '
        Me.dgvRiwayatBarangMasuk.AllowUserToAddRows = False
        Me.dgvRiwayatBarangMasuk.AllowUserToDeleteRows = False
        Me.dgvRiwayatBarangMasuk.AllowUserToResizeRows = False
        DataGridViewCellStyle29.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.dgvRiwayatBarangMasuk.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle29
        Me.dgvRiwayatBarangMasuk.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRiwayatBarangMasuk.BackgroundColor = System.Drawing.Color.White
        Me.dgvRiwayatBarangMasuk.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvRiwayatBarangMasuk.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvRiwayatBarangMasuk.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle30.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle30.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle30.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle30.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle30.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle30.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle30.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvRiwayatBarangMasuk.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle30
        Me.dgvRiwayatBarangMasuk.ColumnHeadersHeight = 52
        Me.dgvRiwayatBarangMasuk.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvRiwayatBarangMasuk.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colRiwayatMasukNomor, Me.colRiwayatMasukTanggal, Me.colRiwayatMasukPetugas, Me.colRiwayatMasukTotal})
        DataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle32.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle32.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle32.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle32.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle32.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle32.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvRiwayatBarangMasuk.DefaultCellStyle = DataGridViewCellStyle32
        Me.dgvRiwayatBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvRiwayatBarangMasuk.EnableHeadersVisualStyles = False
        Me.dgvRiwayatBarangMasuk.GridColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvRiwayatBarangMasuk.Location = New System.Drawing.Point(16, 54)
        Me.dgvRiwayatBarangMasuk.MultiSelect = False
        Me.dgvRiwayatBarangMasuk.Name = "dgvRiwayatBarangMasuk"
        Me.dgvRiwayatBarangMasuk.ReadOnly = True
        Me.dgvRiwayatBarangMasuk.RowHeadersVisible = False
        Me.dgvRiwayatBarangMasuk.RowHeadersWidth = 51
        Me.dgvRiwayatBarangMasuk.RowTemplate.Height = 36
        Me.dgvRiwayatBarangMasuk.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRiwayatBarangMasuk.Size = New System.Drawing.Size(611, 170)
        Me.dgvRiwayatBarangMasuk.TabIndex = 8
        '
        'colRiwayatMasukNomor
        '
        Me.colRiwayatMasukNomor.FillWeight = 180.0!
        Me.colRiwayatMasukNomor.HeaderText = "Nomor Penerimaan"
        Me.colRiwayatMasukNomor.MinimumWidth = 120
        Me.colRiwayatMasukNomor.Name = "colRiwayatMasukNomor"
        Me.colRiwayatMasukNomor.ReadOnly = True
        '
        'colRiwayatMasukTanggal
        '
        Me.colRiwayatMasukTanggal.FillWeight = 160.0!
        Me.colRiwayatMasukTanggal.HeaderText = "Tanggal Penerimaan"
        Me.colRiwayatMasukTanggal.MinimumWidth = 120
        Me.colRiwayatMasukTanggal.Name = "colRiwayatMasukTanggal"
        Me.colRiwayatMasukTanggal.ReadOnly = True
        '
        'colRiwayatMasukPetugas
        '
        Me.colRiwayatMasukPetugas.FillWeight = 220.0!
        Me.colRiwayatMasukPetugas.HeaderText = "Petugas Penerima"
        Me.colRiwayatMasukPetugas.MinimumWidth = 150
        Me.colRiwayatMasukPetugas.Name = "colRiwayatMasukPetugas"
        Me.colRiwayatMasukPetugas.ReadOnly = True
        '
        'colRiwayatMasukTotal
        '
        DataGridViewCellStyle31.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colRiwayatMasukTotal.DefaultCellStyle = DataGridViewCellStyle31
        Me.colRiwayatMasukTotal.FillWeight = 200.0!
        Me.colRiwayatMasukTotal.HeaderText = "Nilai Penerimaan (Rp)"
        Me.colRiwayatMasukTotal.MinimumWidth = 140
        Me.colRiwayatMasukTotal.Name = "colRiwayatMasukTotal"
        Me.colRiwayatMasukTotal.ReadOnly = True
        '
        'lblJudulRiwayatMasuk
        '
        Me.lblJudulRiwayatMasuk.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudulRiwayatMasuk.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulRiwayatMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJudulRiwayatMasuk.Location = New System.Drawing.Point(16, 16)
        Me.lblJudulRiwayatMasuk.Name = "lblJudulRiwayatMasuk"
        Me.lblJudulRiwayatMasuk.Size = New System.Drawing.Size(611, 38)
        Me.lblJudulRiwayatMasuk.TabIndex = 9
        Me.lblJudulRiwayatMasuk.Text = "Riwayat Penerimaan Stok"
        '
        'pnlAksiJudulDataBarang
        '
        Me.pnlAksiJudulDataBarang.Location = New System.Drawing.Point(0, 0)
        Me.pnlAksiJudulDataBarang.Name = "pnlAksiJudulDataBarang"
        Me.pnlAksiJudulDataBarang.Size = New System.Drawing.Size(200, 100)
        Me.pnlAksiJudulDataBarang.TabIndex = 0
        '
        'pnlFilterStatusBarang
        '
        Me.pnlFilterStatusBarang.Location = New System.Drawing.Point(0, 0)
        Me.pnlFilterStatusBarang.Name = "pnlFilterStatusBarang"
        Me.pnlFilterStatusBarang.Size = New System.Drawing.Size(200, 100)
        Me.pnlFilterStatusBarang.TabIndex = 0
        '
        'tlpFilterStatusBarang
        '
        Me.tlpFilterStatusBarang.Location = New System.Drawing.Point(0, 0)
        Me.tlpFilterStatusBarang.Name = "tlpFilterStatusBarang"
        Me.tlpFilterStatusBarang.Size = New System.Drawing.Size(200, 100)
        Me.tlpFilterStatusBarang.TabIndex = 0
        '
        'lblGrupStatusDataBarang
        '
        Me.lblGrupStatusDataBarang.Location = New System.Drawing.Point(0, 0)
        Me.lblGrupStatusDataBarang.Name = "lblGrupStatusDataBarang"
        Me.lblGrupStatusDataBarang.Size = New System.Drawing.Size(100, 23)
        Me.lblGrupStatusDataBarang.TabIndex = 0
        '
        'btnFilterSemua
        '
        Me.btnFilterSemua.Location = New System.Drawing.Point(0, 0)
        Me.btnFilterSemua.Name = "btnFilterSemua"
        Me.btnFilterSemua.Size = New System.Drawing.Size(75, 23)
        Me.btnFilterSemua.TabIndex = 0
        '
        'btnFilterAktif
        '
        Me.btnFilterAktif.Location = New System.Drawing.Point(0, 0)
        Me.btnFilterAktif.Name = "btnFilterAktif"
        Me.btnFilterAktif.Size = New System.Drawing.Size(75, 23)
        Me.btnFilterAktif.TabIndex = 0
        '
        'btnFilterNonaktif
        '
        Me.btnFilterNonaktif.Location = New System.Drawing.Point(0, 0)
        Me.btnFilterNonaktif.Name = "btnFilterNonaktif"
        Me.btnFilterNonaktif.Size = New System.Drawing.Size(75, 23)
        Me.btnFilterNonaktif.TabIndex = 0
        '
        'tlpFilterDataBarang
        '
        Me.tlpFilterDataBarang.Location = New System.Drawing.Point(0, 0)
        Me.tlpFilterDataBarang.Name = "tlpFilterDataBarang"
        Me.tlpFilterDataBarang.Size = New System.Drawing.Size(200, 100)
        Me.tlpFilterDataBarang.TabIndex = 0
        '
        'pnlFilterKondisiStok
        '
        Me.pnlFilterKondisiStok.Location = New System.Drawing.Point(0, 0)
        Me.pnlFilterKondisiStok.Name = "pnlFilterKondisiStok"
        Me.pnlFilterKondisiStok.Size = New System.Drawing.Size(200, 100)
        Me.pnlFilterKondisiStok.TabIndex = 0
        '
        'tlpFilterKondisiStok
        '
        Me.tlpFilterKondisiStok.Location = New System.Drawing.Point(0, 0)
        Me.tlpFilterKondisiStok.Name = "tlpFilterKondisiStok"
        Me.tlpFilterKondisiStok.Size = New System.Drawing.Size(200, 100)
        Me.tlpFilterKondisiStok.TabIndex = 0
        '
        'lblGrupKondisiDataBarang
        '
        Me.lblGrupKondisiDataBarang.Location = New System.Drawing.Point(0, 0)
        Me.lblGrupKondisiDataBarang.Name = "lblGrupKondisiDataBarang"
        Me.lblGrupKondisiDataBarang.Size = New System.Drawing.Size(100, 23)
        Me.lblGrupKondisiDataBarang.TabIndex = 0
        '
        'btnFilterStokSemua
        '
        Me.btnFilterStokSemua.Location = New System.Drawing.Point(0, 0)
        Me.btnFilterStokSemua.Name = "btnFilterStokSemua"
        Me.btnFilterStokSemua.Size = New System.Drawing.Size(75, 23)
        Me.btnFilterStokSemua.TabIndex = 0
        '
        'btnFilterTersedia
        '
        Me.btnFilterTersedia.Location = New System.Drawing.Point(0, 0)
        Me.btnFilterTersedia.Name = "btnFilterTersedia"
        Me.btnFilterTersedia.Size = New System.Drawing.Size(75, 23)
        Me.btnFilterTersedia.TabIndex = 0
        '
        'btnFilterMenipis
        '
        Me.btnFilterMenipis.Location = New System.Drawing.Point(0, 0)
        Me.btnFilterMenipis.Name = "btnFilterMenipis"
        Me.btnFilterMenipis.Size = New System.Drawing.Size(75, 23)
        Me.btnFilterMenipis.TabIndex = 0
        '
        'btnFilterHabis
        '
        Me.btnFilterHabis.Location = New System.Drawing.Point(0, 0)
        Me.btnFilterHabis.Name = "btnFilterHabis"
        Me.btnFilterHabis.Size = New System.Drawing.Size(75, 23)
        Me.btnFilterHabis.TabIndex = 0
        '
        'colBarangKondisiStok
        '
        Me.colBarangKondisiStok.MinimumWidth = 6
        Me.colBarangKondisiStok.Name = "colBarangKondisiStok"
        Me.colBarangKondisiStok.Width = 125
        '
        'colBarangHargaBeliTerakhir
        '
        Me.colBarangHargaBeliTerakhir.MinimumWidth = 6
        Me.colBarangHargaBeliTerakhir.Name = "colBarangHargaBeliTerakhir"
        Me.colBarangHargaBeliTerakhir.Width = 125
        '
        'colBarangUbah
        '
        Me.colBarangUbah.MinimumWidth = 6
        Me.colBarangUbah.Name = "colBarangUbah"
        Me.colBarangUbah.Width = 125
        '
        'pnlFormDataBarang
        '
        Me.pnlFormDataBarang.Location = New System.Drawing.Point(0, 0)
        Me.pnlFormDataBarang.Name = "pnlFormDataBarang"
        Me.pnlFormDataBarang.Size = New System.Drawing.Size(200, 100)
        Me.pnlFormDataBarang.TabIndex = 0
        '
        'tlpFormDataBarang
        '
        Me.tlpFormDataBarang.Location = New System.Drawing.Point(0, 0)
        Me.tlpFormDataBarang.Name = "tlpFormDataBarang"
        Me.tlpFormDataBarang.Size = New System.Drawing.Size(200, 100)
        Me.tlpFormDataBarang.TabIndex = 0
        '
        'lblJudulFormBarang
        '
        Me.lblJudulFormBarang.Location = New System.Drawing.Point(0, 0)
        Me.lblJudulFormBarang.Name = "lblJudulFormBarang"
        Me.lblJudulFormBarang.Size = New System.Drawing.Size(100, 23)
        Me.lblJudulFormBarang.TabIndex = 0
        '
        'nudStokBarang
        '
        Me.nudStokBarang.Location = New System.Drawing.Point(0, 0)
        Me.nudStokBarang.Name = "nudStokBarang"
        Me.nudStokBarang.Size = New System.Drawing.Size(120, 22)
        Me.nudStokBarang.TabIndex = 0
        '
        'tlpTombolDataBarang
        '
        Me.tlpTombolDataBarang.Location = New System.Drawing.Point(0, 0)
        Me.tlpTombolDataBarang.Name = "tlpTombolDataBarang"
        Me.tlpTombolDataBarang.Size = New System.Drawing.Size(200, 100)
        Me.tlpTombolDataBarang.TabIndex = 0
        '
        'btnUbahBarang
        '
        Me.btnUbahBarang.Location = New System.Drawing.Point(0, 0)
        Me.btnUbahBarang.Name = "btnUbahBarang"
        Me.btnUbahBarang.Size = New System.Drawing.Size(75, 23)
        Me.btnUbahBarang.TabIndex = 0
        '
        'btnHapusBarang
        '
        Me.btnHapusBarang.Location = New System.Drawing.Point(0, 0)
        Me.btnHapusBarang.Name = "btnHapusBarang"
        Me.btnHapusBarang.Size = New System.Drawing.Size(75, 23)
        Me.btnHapusBarang.TabIndex = 0
        '
        'DataGridViewImageColumn1
        '
        Me.DataGridViewImageColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        DataGridViewCellStyle33.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle33.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle33.NullValue = Nothing
        DataGridViewCellStyle33.Padding = New System.Windows.Forms.Padding(4)
        DataGridViewCellStyle33.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(207, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(214, Byte), Integer))
        DataGridViewCellStyle33.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.DataGridViewImageColumn1.DefaultCellStyle = DataGridViewCellStyle33
        Me.DataGridViewImageColumn1.Description = "Ubah data barang"
        Me.DataGridViewImageColumn1.HeaderText = "Ubah Data"
        Me.DataGridViewImageColumn1.Image = Global.AgriMartv2.My.Resources.Resources.ic_edit_barang
        Me.DataGridViewImageColumn1.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom
        Me.DataGridViewImageColumn1.MinimumWidth = 95
        Me.DataGridViewImageColumn1.Name = "DataGridViewImageColumn1"
        Me.DataGridViewImageColumn1.ReadOnly = True
        Me.DataGridViewImageColumn1.Width = 95
        '
        'formUtamaAdmin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1320, 800)
        Me.Controls.Add(Me.pnlUtama)
        Me.Controls.Add(Me.pnlSidebar)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(1200, 720)
        Me.Name = "formUtamaAdmin"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AgriMart - Administrator"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlSidebar.ResumeLayout(False)
        CType(Me.picLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlKeluar.ResumeLayout(False)
        Me.pnlUtama.ResumeLayout(False)
        Me.pnlKonten.ResumeLayout(False)
        Me.pnlDashboard.ResumeLayout(False)
        Me.tlpDashboard.ResumeLayout(False)
        Me.pnlDashboardHeader.ResumeLayout(False)
        Me.tlpChartsGrid.ResumeLayout(False)
        Me.pnlChartTopLeft.ResumeLayout(False)
        CType(Me.chartKondisiStok, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlChartTopRight.ResumeLayout(False)
        CType(Me.chartTopProduk, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTopProdukHeader.ResumeLayout(False)
        Me.pnlChartBottom.ResumeLayout(False)
        CType(Me.chartTrenTransaksi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTrenHeader.ResumeLayout(False)
        Me.pnlRiwayatPenerimaan.ResumeLayout(False)
        Me.tlpRiwayatPenerimaan.ResumeLayout(False)
        Me.pnlRiwayatHeader.ResumeLayout(False)
        Me.pnlRiwayatHeader.PerformLayout()
        Me.pnlRiwayatFilter.ResumeLayout(False)
        Me.pnlRiwayatFilter.PerformLayout()
        Me.tlpRiwayatFilter.ResumeLayout(False)
        Me.tlpRiwayatFilter.PerformLayout()
        CType(Me.dgvRiwayatPenerimaan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlRiwayatDetail.ResumeLayout(False)
        Me.pnlRiwayatDetail.PerformLayout()
        CType(Me.dgvRiwayatDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDataBarang.ResumeLayout(False)
        Me.tlpDataBarang.ResumeLayout(False)
        Me.pnlJudulDataBarang.ResumeLayout(False)
        Me.pnlFormEditBarang.ResumeLayout(False)
        Me.tlpFormEditBarang.ResumeLayout(False)
        Me.tlpFormEditBarang.PerformLayout()
        Me.tlpTombolEditBarang.ResumeLayout(False)
        Me.pnlDaftarBarang.ResumeLayout(False)
        Me.tlpDaftarBarang.ResumeLayout(False)
        Me.pnlSearchFilter.ResumeLayout(False)
        Me.tlpSearchFilter.ResumeLayout(False)
        Me.tlpSearchFilter.PerformLayout()
        CType(Me.picSearchBarang, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.dgvDataBarang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlBarangMasuk.ResumeLayout(False)
        Me.pnlFormPenerimaanStok.ResumeLayout(False)
        Me.pnlFormPenerimaanStok.PerformLayout()
        Me.tlpBarangMasukContainer.ResumeLayout(False)
        Me.tlpBarangMasukContainer.PerformLayout()
        Me.tlpBarangMasuk.ResumeLayout(False)
        Me.pnlJudulBarangMasuk.ResumeLayout(False)
        Me.grpInformasiMasuk.ResumeLayout(False)
        Me.tlpInformasiMasuk.ResumeLayout(False)
        Me.tlpInformasiMasuk.PerformLayout()
        Me.grpFormPenerimaan.ResumeLayout(False)
        Me.tlpFormPenerimaan.ResumeLayout(False)
        Me.tlpFormPenerimaan.PerformLayout()
        CType(Me.nudJumlahDiterimaForm, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlButtonsPenerimaan.ResumeLayout(False)
        Me.pnlDetailBarangMasuk.ResumeLayout(False)
        CType(Me.dgvDetailBarangMasuk, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlFooterBarangMasuk.ResumeLayout(False)
        Me.pnlFormDaftarBarangMasuk.ResumeLayout(False)
        Me.tlpFormDaftarBarangMasuk.ResumeLayout(False)
        Me.tlpFormDaftarBarangMasuk.PerformLayout()
        Me.tlpTombolDaftarBarangMasuk.ResumeLayout(False)
        Me.pnlBerandaStok.ResumeLayout(False)
        Me.tlpDataStok.ResumeLayout(False)
        Me.pnlJudulDataStok.ResumeLayout(False)
        Me.pnlAksiJudulStok.ResumeLayout(False)
        Me.tlpRingkasanDataStok.ResumeLayout(False)
        Me.tlpFilterDataStok.ResumeLayout(False)
        Me.tlpFilterDataStok.PerformLayout()
        Me.pnlTabelDataStok.ResumeLayout(False)
        CType(Me.dgvDataStok, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHeader.ResumeLayout(False)
        CType(Me.nudJumlahMasuk, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlRiwayatBarangMasuk.ResumeLayout(False)
        CType(Me.dgvRiwayatBarangMasuk, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.nudStokBarang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    ' SIDEBAR DAN AREA UTAMA
    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents picLogo As PictureBox
    Friend WithEvents lblBrand As Label
    Friend WithEvents lblKeterangan As Label
    Friend WithEvents lblMenu As Label
    Friend WithEvents btnDashboard As Button
    Friend WithEvents btnDataBarang As Button
    Friend WithEvents btnBarangMasuk As Button
    Friend WithEvents btnRiwayatPenerimaan As Button
    Friend WithEvents pnlKeluar As Panel
    Friend WithEvents btnLogout As Button
    Friend WithEvents pnlUtama As Panel
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblJudulHalaman As Label
    Friend WithEvents lblNamaPengguna As Label
    Friend WithEvents pnlKonten As Panel
    Friend WithEvents pnlDashboard As Panel
    Friend WithEvents pnlDataBarang As Panel
    Friend WithEvents pnlBarangMasuk As Panel

    ' DASHBOARD
    Friend WithEvents tlpDashboard As TableLayoutPanel
    Friend WithEvents pnlDashboardHeader As Panel
    Friend WithEvents lblDashboardTitle As Label
    Friend WithEvents btnCetakDashboard As Button
    Friend WithEvents tlpChartsGrid As TableLayoutPanel
    Friend WithEvents pnlChartTopLeft As Panel
    Friend WithEvents chartKondisiStok As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents pnlChartTopRight As Panel
    Friend WithEvents pnlTopProdukHeader As Panel
    Friend WithEvents cmbTopProdukPeriod As ComboBox
    Friend WithEvents chartTopProduk As System.Windows.Forms.DataVisualization.Charting.Chart
    Friend WithEvents pnlChartBottom As Panel
    Friend WithEvents pnlTrenHeader As Panel
    Friend WithEvents cmbTrenTransaksiYear As ComboBox
    Friend WithEvents chartTrenTransaksi As System.Windows.Forms.DataVisualization.Charting.Chart

    ' DATA BARANG
    Friend WithEvents tlpDataBarang As TableLayoutPanel
    Friend WithEvents pnlJudulDataBarang As Panel
    Friend WithEvents lblPersiapanData As Label
    Friend WithEvents lblDeskripsiDataBarang As Label
    Friend WithEvents pnlAksiJudulDataBarang As Panel
    Friend WithEvents pnlFilterStatusBarang As Panel
    Friend WithEvents tlpFilterStatusBarang As TableLayoutPanel
    Friend WithEvents lblGrupStatusDataBarang As Label
    Friend WithEvents btnFilterSemua As Button
    Friend WithEvents btnFilterAktif As Button
    Friend WithEvents btnFilterNonaktif As Button
    Friend WithEvents pnlSearchFilter As Panel
    Friend WithEvents tlpSearchFilter As TableLayoutPanel
    Friend WithEvents cmbFilterStatusBarang As ComboBox
    Friend WithEvents pnlDaftarBarang As Panel
    Friend WithEvents tlpDaftarBarang As TableLayoutPanel
    Friend WithEvents lblJudulDaftarBarang As Label
    Friend WithEvents tlpFilterDataBarang As TableLayoutPanel
    Friend WithEvents picSearchBarang As PictureBox
    Friend WithEvents txtCariDataBarang As TextBox
    Friend WithEvents btnClearSearchBarang As Button
    Friend WithEvents cmbFilterKategoriBarang As ComboBox
    Friend WithEvents btnRefreshBarang As Button
    Friend WithEvents pnlFilterKondisiStok As Panel
    Friend WithEvents tlpFilterKondisiStok As TableLayoutPanel
    Friend WithEvents lblGrupKondisiDataBarang As Label
    Friend WithEvents btnFilterStokSemua As Button
    Friend WithEvents btnFilterTersedia As Button
    Friend WithEvents btnFilterMenipis As Button
    Friend WithEvents btnFilterHabis As Button
    Friend WithEvents pnlFormEditBarang As Panel
    Friend WithEvents tlpFormEditBarang As TableLayoutPanel
    Friend WithEvents lblFormEditTitle As Label
    Friend WithEvents tlpTombolEditBarang As TableLayoutPanel
    Friend WithEvents dgvDataBarang As DataGridView
    Friend WithEvents colBarangKode As DataGridViewTextBoxColumn
    Friend WithEvents colBarangNama As DataGridViewTextBoxColumn
    Friend WithEvents colBarangKategori As DataGridViewTextBoxColumn
    Friend WithEvents colBarangSatuan As DataGridViewTextBoxColumn
    Friend WithEvents colBarangHargaBeli As DataGridViewTextBoxColumn
    Friend WithEvents colBarangHargaJual As DataGridViewTextBoxColumn
    Friend WithEvents colBarangStok As DataGridViewTextBoxColumn
    Friend WithEvents colBarangStatus As DataGridViewTextBoxColumn
    Friend WithEvents colBarangKondisiStok As DataGridViewTextBoxColumn
    Friend WithEvents colBarangHargaBeliTerakhir As DataGridViewTextBoxColumn
    Friend WithEvents colBarangUbah As DataGridViewImageColumn
    Friend WithEvents pnlFormDataBarang As Panel
    Friend WithEvents tlpFormDataBarang As TableLayoutPanel
    Friend WithEvents lblJudulFormBarang As Label
    Friend WithEvents lblKodeBarang As Label
    Friend WithEvents txtKodeBarang As TextBox
    Friend WithEvents lblNamaBarang As Label
    Friend WithEvents txtNamaBarang As TextBox
    Friend WithEvents lblKategoriBarang As Label
    Friend WithEvents cmbKategoriBarang As ComboBox
    Friend WithEvents lblSatuanBarang As Label
    Friend WithEvents txtSatuanBarang As TextBox
    Friend WithEvents lblStokBarang As Label
    Friend WithEvents nudStokBarang As NumericUpDown
    Friend WithEvents txtStokBarang As TextBox
    Friend WithEvents lblHargaBeliBarang As Label
    Friend WithEvents txtHargaBeliBarang As TextBox
    Friend WithEvents lblHargaJualBarang As Label
    Friend WithEvents txtHargaJualBarang As TextBox
    Friend WithEvents lblStatusBarang As Label
    Friend WithEvents cmbStatusBarang As ComboBox
    Friend WithEvents tlpTombolDataBarang As TableLayoutPanel
    Friend WithEvents btnUbahBarang As Button
    Friend WithEvents btnHapusBarang As Button
    Friend WithEvents btnBatalBarang As Button
    Friend WithEvents btnSimpanBarang As Button

    ' BERANDA DATA STOK
    Friend WithEvents pnlBerandaStok As Panel
    Friend WithEvents tlpDataStok As TableLayoutPanel
    Friend WithEvents pnlJudulDataStok As Panel
    Friend WithEvents lblJudulDataStok As Label
    Friend WithEvents lblDeskripsiDataStok As Label
    Friend WithEvents pnlAksiJudulStok As Panel
    Friend WithEvents btnCatatBarangMasuk As Button
    Friend WithEvents tlpRingkasanDataStok As TableLayoutPanel
    Friend WithEvents lblStokTersedia As Label
    Friend WithEvents lblStokMenipisRingkasan As Label
    Friend WithEvents lblStokHabis As Label
    Friend WithEvents tlpFilterDataStok As TableLayoutPanel
    Friend WithEvents lblCariDataStok As Label
    Friend WithEvents lblFilterKondisiStok As Label
    Friend WithEvents txtCariDataStok As TextBox
    Friend WithEvents cmbKondisiStok As ComboBox
    Friend WithEvents pnlTabelDataStok As Panel
    Friend WithEvents lblJudulTabelStok As Label
    Friend WithEvents dgvDataStok As DataGridView
    Friend WithEvents colStokKode As DataGridViewTextBoxColumn
    Friend WithEvents colStokNama As DataGridViewTextBoxColumn
    Friend WithEvents colStokSatuan As DataGridViewTextBoxColumn
    Friend WithEvents colStokJumlah As DataGridViewTextBoxColumn
    Friend WithEvents colStokKondisi As DataGridViewTextBoxColumn
    Friend WithEvents colStokRiwayat As DataGridViewButtonColumn

    ' PENERIMAAN STOK
    Friend WithEvents pnlFormPenerimaanStok As Panel
    Friend WithEvents tlpBarangMasukContainer As TableLayoutPanel
    Friend WithEvents tlpBarangMasuk As TableLayoutPanel
    Friend WithEvents pnlFormDaftarBarangMasuk As Panel
    Friend WithEvents tlpFormDaftarBarangMasuk As TableLayoutPanel
    Friend WithEvents lblJudulFormBarangMasuk As Label
    Friend WithEvents lblKodeBarangMasuk As Label
    Friend WithEvents txtKodeBarangMasuk As TextBox
    Friend WithEvents lblNamaBarangMasuk As Label
    Friend WithEvents txtNamaBarangMasuk As TextBox
    Friend WithEvents lblKategoriBarangMasuk As Label
    Friend WithEvents cmbKategoriBarangMasuk As ComboBox
    Friend WithEvents lblSatuanBarangMasuk As Label
    Friend WithEvents txtSatuanBarangMasuk As TextBox
    Friend WithEvents lblHargaBeliBarangMasuk As Label
    Friend WithEvents txtHargaBeliBarangMasuk As TextBox
    Friend WithEvents lblHargaJualBarangMasuk As Label
    Friend WithEvents txtHargaJualBarangMasuk As TextBox
    Friend WithEvents lblStatusBarangMasuk As Label
    Friend WithEvents cmbStatusBarangMasuk As ComboBox
    Friend WithEvents tlpTombolDaftarBarangMasuk As TableLayoutPanel
    Friend WithEvents btnSimpanDaftarBarangMasuk As Button
    Friend WithEvents btnBatalDaftarBarangMasuk As Button
    Friend WithEvents pnlJudulBarangMasuk As Panel
    Friend WithEvents lblPersiapanMasuk As Label
    Friend WithEvents lblDeskripsiBarangMasuk As Label
    Friend WithEvents lnkKembaliDataStok As LinkLabel
    Friend WithEvents grpInformasiMasuk As GroupBox
    Friend WithEvents tlpInformasiMasuk As TableLayoutPanel
    Friend WithEvents lblNomorMasuk As Label
    Friend WithEvents txtNomorMasuk As TextBox
    Friend WithEvents lblTanggalMasuk As Label
    Friend WithEvents dtpTanggalMasuk As DateTimePicker
    Friend WithEvents lblPetugasMasuk As Label
    Friend WithEvents txtPetugasMasuk As TextBox
    Friend WithEvents grpFormPenerimaan As GroupBox
    Friend WithEvents tlpFormPenerimaan As TableLayoutPanel
    Friend WithEvents lblKategoriMasuk As Label
    Friend WithEvents cmbKategoriMasuk As ComboBox
    Friend WithEvents lblKodeBarangMasukForm As Label
    Friend WithEvents txtKodeBarangMasukForm As TextBox
    Friend WithEvents lblNamaBarangMasukForm As Label
    Friend WithEvents txtNamaBarangMasukForm As TextBox
    Friend WithEvents lblSatuanMasukForm As Label
    Friend WithEvents txtSatuanMasukForm As TextBox
    Friend WithEvents lblHargaBeliMasukForm As Label
    Friend WithEvents txtHargaBeliMasukForm As TextBox
    Friend WithEvents lblHargaJualMasukForm As Label
    Friend WithEvents txtHargaJualMasukForm As TextBox
    Friend WithEvents lblJumlahDiterimaForm As Label
    Friend WithEvents nudJumlahDiterimaForm As NumericUpDown
    Friend WithEvents lblTotalHargaBeliForm As Label
    Friend WithEvents lblTotalHargaBeliValue As Label
    Friend WithEvents pnlButtonsPenerimaan As Panel
    Friend WithEvents btnBatalPenerimaan As Button
    Friend WithEvents btnSimpanPenerimaan As Button
    Friend WithEvents grpTambahBarangMasuk As GroupBox
    Friend WithEvents tlpTambahBarangMasuk As TableLayoutPanel
    Friend WithEvents lblPilihBarangMasuk As Label
    Friend WithEvents txtCariBarangMasuk As TextBox
    Friend WithEvents cmbBarangMasuk As ComboBox
    Friend WithEvents btnDaftarBarangBaruMasuk As Button
    Friend WithEvents lblJumlahBarangMasuk As Label
    Friend WithEvents nudJumlahMasuk As NumericUpDown
    Friend WithEvents lblHargaBeliMasuk As Label
    Friend WithEvents txtHargaBeliMasuk As TextBox
    Friend WithEvents btnTambahBarangMasuk As Button
    Friend WithEvents lblInfoBarangDiterima As Label
    Friend WithEvents pnlDetailBarangMasuk As Panel
    Friend WithEvents lblJudulDetailMasuk As Label
    Friend WithEvents dgvDetailBarangMasuk As DataGridView
    Friend WithEvents colMasukKode As DataGridViewTextBoxColumn
    Friend WithEvents colMasukNama As DataGridViewTextBoxColumn
    Friend WithEvents colMasukJumlah As DataGridViewTextBoxColumn
    Friend WithEvents colMasukHarga As DataGridViewTextBoxColumn
    Friend WithEvents colMasukSubtotal As DataGridViewTextBoxColumn
    Friend WithEvents colMasukHapus As DataGridViewButtonColumn
    Friend WithEvents pnlFooterBarangMasuk As Panel
    Friend WithEvents lblTotalBarangMasuk As Label
    Friend WithEvents lblNominalBarangMasuk As Label
    Friend WithEvents btnBatalMasuk As Button
    Friend WithEvents pnlJarakTombolMasuk As Panel
    Friend WithEvents btnSimpanMasuk As Button
    Friend WithEvents pnlRiwayatBarangMasuk As Panel
    Friend WithEvents lblJudulRiwayatMasuk As Label
    Friend WithEvents dgvRiwayatBarangMasuk As DataGridView
    Friend WithEvents colRiwayatMasukNomor As DataGridViewTextBoxColumn
    Friend WithEvents colRiwayatMasukTanggal As DataGridViewTextBoxColumn
    Friend WithEvents colRiwayatMasukPetugas As DataGridViewTextBoxColumn
    Friend WithEvents colRiwayatMasukTotal As DataGridViewTextBoxColumn
    Friend WithEvents DataGridViewImageColumn1 As DataGridViewImageColumn

    ' NEW: Separate Riwayat panel
    Friend WithEvents pnlRiwayatPenerimaan As Panel
    Friend WithEvents tlpRiwayatPenerimaan As TableLayoutPanel
    Friend WithEvents pnlRiwayatHeader As Panel
    Friend WithEvents lblJudulRiwayatPenerimaan As Label
    Friend WithEvents lblDeskripsiRiwayatPenerimaan As Label
    Friend WithEvents btnCetakRiwayat As Button
    Friend WithEvents pnlRiwayatFilter As Panel
    Friend WithEvents tlpRiwayatFilter As TableLayoutPanel
    Friend WithEvents lblCariNomor As Label
    Friend WithEvents txtCariNomor As TextBox
    Friend WithEvents lblDariTanggal As Label
    Friend WithEvents dtpDariTanggal As DateTimePicker
    Friend WithEvents lblSampaiTanggal As Label
    Friend WithEvents dtpSampaiTanggal As DateTimePicker
    Friend WithEvents btnTerapkanFilter As Button
    Friend WithEvents btnResetFilter As Button
    Friend WithEvents dgvRiwayatPenerimaan As DataGridView
    Friend WithEvents colRiwayatNomor As DataGridViewTextBoxColumn
    Friend WithEvents colRiwayatTanggal As DataGridViewTextBoxColumn
    Friend WithEvents colRiwayatPetugas As DataGridViewTextBoxColumn
    Friend WithEvents colRiwayatJenisBarang As DataGridViewTextBoxColumn
    Friend WithEvents colRiwayatTotal As DataGridViewTextBoxColumn
    Friend WithEvents pnlRiwayatDetail As Panel
    Friend WithEvents lblDetailJudul As Label
    Friend WithEvents lblDetailNomor As Label
    Friend WithEvents lblDetailNomorValue As Label
    Friend WithEvents lblDetailTanggal As Label
    Friend WithEvents lblDetailTanggalValue As Label
    Friend WithEvents dgvRiwayatDetail As DataGridView
    Friend WithEvents colDetailKode As DataGridViewTextBoxColumn
    Friend WithEvents colDetailNama As DataGridViewTextBoxColumn
    Friend WithEvents colDetailJumlah As DataGridViewTextBoxColumn
    Friend WithEvents colDetailSatuan As DataGridViewTextBoxColumn
    Friend WithEvents colDetailHargaBeli As DataGridViewTextBoxColumn
    Friend WithEvents colDetailSubtotal As DataGridViewTextBoxColumn
End Class