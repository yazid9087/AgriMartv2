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
        Dim DataGridViewCellStyle25 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle26 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle32 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle27 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle28 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle29 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle30 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle31 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle33 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle34 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle38 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle35 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle36 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle37 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle39 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle40 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle42 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle41 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle43 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle44 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle47 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle45 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle46 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle48 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.picLogo = New System.Windows.Forms.PictureBox()
        Me.lblBrand = New System.Windows.Forms.Label()
        Me.lblKeterangan = New System.Windows.Forms.Label()
        Me.lblMenu = New System.Windows.Forms.Label()
        Me.btnDashboard = New System.Windows.Forms.Button()
        Me.btnDataBarang = New System.Windows.Forms.Button()
        Me.btnBarangMasuk = New System.Windows.Forms.Button()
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
        Me.pnlDataBarang = New System.Windows.Forms.Panel()
        Me.tlpDataBarang = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlJudulDataBarang = New System.Windows.Forms.Panel()
        Me.lblDeskripsiDataBarang = New System.Windows.Forms.Label()
        Me.lblPersiapanData = New System.Windows.Forms.Label()
        Me.pnlAksiJudulDataBarang = New System.Windows.Forms.Panel()
        Me.pnlFilterStatusBarang = New System.Windows.Forms.Panel()
        Me.tlpFilterStatusBarang = New System.Windows.Forms.TableLayoutPanel()
        Me.lblGrupStatusDataBarang = New System.Windows.Forms.Label()
        Me.btnFilterSemua = New System.Windows.Forms.Button()
        Me.btnFilterAktif = New System.Windows.Forms.Button()
        Me.btnFilterNonaktif = New System.Windows.Forms.Button()
        Me.tlpFilterDataBarang = New System.Windows.Forms.TableLayoutPanel()
        Me.picSearchBarang = New System.Windows.Forms.PictureBox()
        Me.txtCariDataBarang = New System.Windows.Forms.TextBox()
        Me.btnClearSearchBarang = New System.Windows.Forms.Button()
        Me.cmbFilterKategoriBarang = New System.Windows.Forms.ComboBox()
        Me.btnRefreshBarang = New System.Windows.Forms.Button()
        Me.pnlSearchFilter = New System.Windows.Forms.Panel()
        Me.tlpSearchFilter = New System.Windows.Forms.TableLayoutPanel()
        Me.cmbFilterStatusBarang = New System.Windows.Forms.ComboBox()
        Me.pnlFilterKondisiStok = New System.Windows.Forms.Panel()
        Me.tlpFilterKondisiStok = New System.Windows.Forms.TableLayoutPanel()
        Me.lblGrupKondisiDataBarang = New System.Windows.Forms.Label()
        Me.btnFilterStokSemua = New System.Windows.Forms.Button()
        Me.btnFilterTersedia = New System.Windows.Forms.Button()
        Me.btnFilterMenipis = New System.Windows.Forms.Button()
        Me.btnFilterHabis = New System.Windows.Forms.Button()
        Me.tlpIsiDataBarang = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlDaftarBarang = New System.Windows.Forms.Panel()
        Me.dgvDataBarang = New System.Windows.Forms.DataGridView()
        Me.colBarangKode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangNama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangKategori = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangSatuan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangHargaBeli = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangStok = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangHargaJual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangKondisiStok = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangHargaBeliTerakhir = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangUbah = New System.Windows.Forms.DataGridViewImageColumn()
        Me.lblJudulDaftarBarang = New System.Windows.Forms.Label()
        Me.pnlFormDataBarang = New System.Windows.Forms.Panel()
        Me.tlpFormDataBarang = New System.Windows.Forms.TableLayoutPanel()
        Me.lblJudulFormBarang = New System.Windows.Forms.Label()
        Me.lblKodeBarang = New System.Windows.Forms.Label()
        Me.txtKodeBarang = New System.Windows.Forms.TextBox()
        Me.lblNamaBarang = New System.Windows.Forms.Label()
        Me.txtNamaBarang = New System.Windows.Forms.TextBox()
        Me.lblKategoriBarang = New System.Windows.Forms.Label()
        Me.cmbKategoriBarang = New System.Windows.Forms.ComboBox()
        Me.lblSatuanBarang = New System.Windows.Forms.Label()
        Me.txtSatuanBarang = New System.Windows.Forms.TextBox()
        Me.lblStokBarang = New System.Windows.Forms.Label()
        Me.nudStokBarang = New System.Windows.Forms.NumericUpDown()
        Me.txtStokBarang = New System.Windows.Forms.TextBox()
        Me.lblHargaBeliBarang = New System.Windows.Forms.Label()
        Me.txtHargaBeliBarang = New System.Windows.Forms.TextBox()
        Me.lblHargaJualBarang = New System.Windows.Forms.Label()
        Me.txtHargaJualBarang = New System.Windows.Forms.TextBox()
        Me.lblStatusBarang = New System.Windows.Forms.Label()
        Me.cmbStatusBarang = New System.Windows.Forms.ComboBox()
        Me.tlpTombolDataBarang = New System.Windows.Forms.TableLayoutPanel()
        Me.btnUbahBarang = New System.Windows.Forms.Button()
        Me.btnHapusBarang = New System.Windows.Forms.Button()
        Me.btnBatalBarang = New System.Windows.Forms.Button()
        Me.btnSimpanBarang = New System.Windows.Forms.Button()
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
        Me.grpTambahBarangMasuk = New System.Windows.Forms.GroupBox()
        Me.tlpTambahBarangMasuk = New System.Windows.Forms.TableLayoutPanel()
        Me.txtCariBarangMasuk = New System.Windows.Forms.TextBox()
        Me.btnDaftarBarangBaruMasuk = New System.Windows.Forms.Button()
        Me.lblPilihBarangMasuk = New System.Windows.Forms.Label()
        Me.lblJumlahBarangMasuk = New System.Windows.Forms.Label()
        Me.lblHargaBeliMasuk = New System.Windows.Forms.Label()
        Me.cmbBarangMasuk = New System.Windows.Forms.ComboBox()
        Me.nudJumlahMasuk = New System.Windows.Forms.NumericUpDown()
        Me.txtHargaBeliMasuk = New System.Windows.Forms.TextBox()
        Me.btnTambahBarangMasuk = New System.Windows.Forms.Button()
        Me.lblInfoBarangDiterima = New System.Windows.Forms.Label()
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
        Me.pnlRiwayatBarangMasuk = New System.Windows.Forms.Panel()
        Me.dgvRiwayatBarangMasuk = New System.Windows.Forms.DataGridView()
        Me.colRiwayatMasukNomor = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRiwayatMasukTanggal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRiwayatMasukPetugas = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRiwayatMasukTotal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lblJudulRiwayatMasuk = New System.Windows.Forms.Label()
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
        Me.pnlDataBarang.SuspendLayout()
        Me.tlpDataBarang.SuspendLayout()
        Me.pnlJudulDataBarang.SuspendLayout()
        Me.pnlFilterStatusBarang.SuspendLayout()
        Me.tlpFilterStatusBarang.SuspendLayout()
        Me.tlpFilterDataBarang.SuspendLayout()
        CType(Me.picSearchBarang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlFilterKondisiStok.SuspendLayout()
        Me.tlpFilterKondisiStok.SuspendLayout()
        Me.tlpIsiDataBarang.SuspendLayout()
        Me.pnlDaftarBarang.SuspendLayout()
        CType(Me.dgvDataBarang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlFormDataBarang.SuspendLayout()
        Me.tlpFormDataBarang.SuspendLayout()
        CType(Me.nudStokBarang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tlpTombolDataBarang.SuspendLayout()
        Me.pnlBarangMasuk.SuspendLayout()
        Me.pnlFormPenerimaanStok.SuspendLayout()
        Me.tlpBarangMasukContainer.SuspendLayout()
        Me.tlpBarangMasuk.SuspendLayout()
        Me.pnlJudulBarangMasuk.SuspendLayout()
        Me.grpInformasiMasuk.SuspendLayout()
        Me.tlpInformasiMasuk.SuspendLayout()
        Me.grpTambahBarangMasuk.SuspendLayout()
        Me.tlpTambahBarangMasuk.SuspendLayout()
        CType(Me.nudJumlahMasuk, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlDetailBarangMasuk.SuspendLayout()
        CType(Me.dgvDetailBarangMasuk, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlFooterBarangMasuk.SuspendLayout()
        Me.pnlRiwayatBarangMasuk.SuspendLayout()
        CType(Me.dgvRiwayatBarangMasuk, System.ComponentModel.ISupportInitialize).BeginInit()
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
        'pnlKeluar
        '
        Me.pnlKeluar.BackColor = System.Drawing.Color.FromArgb(CType(CType(18, Byte), Integer), CType(CType(67, Byte), Integer), CType(CType(35, Byte), Integer))
        Me.pnlKeluar.Controls.Add(Me.btnLogout)
        Me.pnlKeluar.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlKeluar.Location = New System.Drawing.Point(14, 738)
        Me.pnlKeluar.Name = "pnlKeluar"
        Me.pnlKeluar.Size = New System.Drawing.Size(192, 48)
        Me.pnlKeluar.TabIndex = 4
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
        'pnlDataBarang
        '
        Me.pnlDataBarang.AutoScroll = True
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
        Me.tlpDataBarang.Controls.Add(Me.pnlSearchFilter, 0, 1)
        Me.tlpDataBarang.Controls.Add(Me.tlpIsiDataBarang, 0, 2)
        Me.tlpDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpDataBarang.Location = New System.Drawing.Point(24, 18)
        Me.tlpDataBarang.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpDataBarang.Name = "tlpDataBarang"
        Me.tlpDataBarang.RowCount = 3
        Me.tlpDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.tlpDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60.0!))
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
        'pnlSearchFilter
        '
        Me.pnlSearchFilter.BackColor = System.Drawing.Color.White
        Me.pnlSearchFilter.Controls.Add(Me.tlpSearchFilter)
        Me.pnlSearchFilter.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlSearchFilter.Location = New System.Drawing.Point(0, 72)
        Me.pnlSearchFilter.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.pnlSearchFilter.Name = "pnlSearchFilter"
        Me.pnlSearchFilter.Padding = New System.Windows.Forms.Padding(16, 10, 16, 10)
        Me.pnlSearchFilter.Size = New System.Drawing.Size(1052, 52)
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
        Me.tlpSearchFilter.Location = New System.Drawing.Point(16, 10)
        Me.tlpSearchFilter.Name = "tlpSearchFilter"
        Me.tlpSearchFilter.RowCount = 1
        Me.tlpSearchFilter.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpSearchFilter.Size = New System.Drawing.Size(1020, 32)
        Me.tlpSearchFilter.TabIndex = 0
        '
        'cmbFilterStatusBarang
        '
        Me.cmbFilterStatusBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbFilterStatusBarang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterStatusBarang.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbFilterStatusBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbFilterStatusBarang.Items.AddRange(New Object() {"Semua status", "Aktif", "Nonaktif"})
        Me.cmbFilterStatusBarang.Location = New System.Drawing.Point(758, 3)
        Me.cmbFilterStatusBarang.Name = "cmbFilterStatusBarang"
        Me.cmbFilterStatusBarang.Size = New System.Drawing.Size(142, 28)
        Me.cmbFilterStatusBarang.TabIndex = 5
        Me.cmbFilterStatusBarang.SelectedIndex = 0
        '
        'picSearchBarang
        '
        Me.picSearchBarang.BackColor = System.Drawing.Color.Transparent
        Me.picSearchBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.picSearchBarang.Image = Global.AgriMartv2.My.Resources.Resources.ic_search
        Me.picSearchBarang.Location = New System.Drawing.Point(15, 11)
        Me.picSearchBarang.Name = "picSearchBarang"
        Me.picSearchBarang.Padding = New System.Windows.Forms.Padding(8, 6, 8, 6)
        Me.picSearchBarang.Size = New System.Drawing.Size(34, 34)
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
        Me.txtCariDataBarang.Location = New System.Drawing.Point(60, 14)
        Me.txtCariDataBarang.Margin = New System.Windows.Forms.Padding(8, 6, 8, 6)
        Me.txtCariDataBarang.Name = "txtCariDataBarang"
        Me.txtCariDataBarang.Size = New System.Drawing.Size(635, 30)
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
        Me.btnClearSearchBarang.Location = New System.Drawing.Point(706, 11)
        Me.btnClearSearchBarang.Name = "btnClearSearchBarang"
        Me.btnClearSearchBarang.Size = New System.Drawing.Size(30, 34)
        Me.btnClearSearchBarang.TabIndex = 2
        Me.btnClearSearchBarang.Text = "✕"
        Me.btnClearSearchBarang.UseVisualStyleBackColor = False
        Me.btnClearSearchBarang.Visible = False
        '
        'cmbFilterKategoriBarang
        '
        Me.cmbFilterKategoriBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbFilterKategoriBarang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbFilterKategoriBarang.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.cmbFilterKategoriBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.cmbFilterKategoriBarang.Items.AddRange(New Object() {"Semua kategori"})
        Me.cmbFilterKategoriBarang.Location = New System.Drawing.Point(742, 11)
        Me.cmbFilterKategoriBarang.Name = "cmbFilterKategoriBarang"
        Me.cmbFilterKategoriBarang.Size = New System.Drawing.Size(154, 28)
        Me.cmbFilterKategoriBarang.TabIndex = 3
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
        Me.btnRefreshBarang.Location = New System.Drawing.Point(902, 11)
        Me.btnRefreshBarang.Name = "btnRefreshBarang"
        Me.btnRefreshBarang.Padding = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.btnRefreshBarang.Size = New System.Drawing.Size(114, 34)
        Me.btnRefreshBarang.TabIndex = 4
        Me.btnRefreshBarang.Text = "  Segarkan"
        Me.btnRefreshBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRefreshBarang.UseVisualStyleBackColor = False
        '
        'tlpIsiDataBarang
        '
        Me.tlpIsiDataBarang.ColumnCount = 2
        Me.tlpIsiDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 30.0!))
        Me.tlpIsiDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 70.0!))
        Me.tlpIsiDataBarang.Controls.Add(Me.pnlFormDataBarang, 0, 0)
        Me.tlpIsiDataBarang.Controls.Add(Me.pnlDaftarBarang, 1, 0)
        Me.tlpIsiDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpIsiDataBarang.Location = New System.Drawing.Point(0, 132)
        Me.tlpIsiDataBarang.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpIsiDataBarang.Name = "tlpIsiDataBarang"
        Me.tlpIsiDataBarang.RowCount = 1
        Me.tlpIsiDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpIsiDataBarang.Size = New System.Drawing.Size(1052, 564)
        Me.tlpIsiDataBarang.TabIndex = 2
        '
        'pnlDaftarBarang
        '
        Me.pnlDaftarBarang.BackColor = System.Drawing.Color.White
        Me.pnlDaftarBarang.Controls.Add(Me.dgvDataBarang)
        Me.pnlDaftarBarang.Controls.Add(Me.lblJudulDaftarBarang)
        Me.pnlDaftarBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDaftarBarang.Location = New System.Drawing.Point(0, 0)
        Me.pnlDaftarBarang.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlDaftarBarang.Name = "pnlDaftarBarang"
        Me.pnlDaftarBarang.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlDaftarBarang.Size = New System.Drawing.Size(651, 640)
        Me.pnlDaftarBarang.TabIndex = 0
        '
        'dgvDataBarang
        '
        Me.dgvDataBarang.AllowUserToAddRows = False
        Me.dgvDataBarang.AllowUserToDeleteRows = False
        Me.dgvDataBarang.AllowUserToResizeRows = False
        DataGridViewCellStyle25.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.dgvDataBarang.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle25
        Me.dgvDataBarang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDataBarang.BackgroundColor = System.Drawing.Color.White
        Me.dgvDataBarang.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvDataBarang.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvDataBarang.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle26.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle26.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle26.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle26.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle26.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle26.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle26.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvDataBarang.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle26
        Me.dgvDataBarang.ColumnHeadersHeight = 52
        Me.dgvDataBarang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDataBarang.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colBarangKode, Me.colBarangNama, Me.colBarangKategori, Me.colBarangSatuan, Me.colBarangHargaBeli, Me.colBarangHargaJual, Me.colBarangStok, Me.colBarangStatus})
        DataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle32.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(250, Byte), Integer))
        DataGridViewCellStyle32.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle32.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle32.Padding = New System.Windows.Forms.Padding(6, 3, 6, 3)
        DataGridViewCellStyle32.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle32.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle32.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDataBarang.DefaultCellStyle = DataGridViewCellStyle32
        Me.dgvDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvDataBarang.EnableHeadersVisualStyles = False
        Me.dgvDataBarang.GridColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvDataBarang.Location = New System.Drawing.Point(16, 54)
        Me.dgvDataBarang.MinimumSize = New System.Drawing.Size(130, 0)
        Me.dgvDataBarang.MultiSelect = False
        Me.dgvDataBarang.Name = "dgvDataBarang"
        Me.dgvDataBarang.ReadOnly = True
        Me.dgvDataBarang.RowHeadersVisible = False
        Me.dgvDataBarang.RowHeadersWidth = 51
        Me.dgvDataBarang.RowTemplate.Height = 40
        Me.dgvDataBarang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvDataBarang.Size = New System.Drawing.Size(723, 508)
        Me.dgvDataBarang.TabIndex = 2
        '
        'colBarangKode
        '
        Me.colBarangKode.FillWeight = 82.0!
        Me.colBarangKode.HeaderText = "Kode Barang"
        Me.colBarangKode.MinimumWidth = 84
        Me.colBarangKode.Name = "colBarangKode"
        Me.colBarangKode.ReadOnly = True
        '
        'colBarangNama
        '
        Me.colBarangNama.FillWeight = 170.0!
        Me.colBarangNama.HeaderText = "Nama Barang"
        Me.colBarangNama.MinimumWidth = 146
        Me.colBarangNama.Name = "colBarangNama"
        Me.colBarangNama.ReadOnly = True
        '
        'colBarangKategori
        '
        Me.colBarangKategori.FillWeight = 90.0!
        Me.colBarangKategori.HeaderText = "Kategori"
        Me.colBarangKategori.MinimumWidth = 75
        Me.colBarangKategori.Name = "colBarangKategori"
        Me.colBarangKategori.ReadOnly = True
        '
        'colBarangSatuan
        '
        Me.colBarangSatuan.FillWeight = 65.0!
        Me.colBarangSatuan.HeaderText = "Satuan"
        Me.colBarangSatuan.MinimumWidth = 62
        Me.colBarangSatuan.Name = "colBarangSatuan"
        Me.colBarangSatuan.ReadOnly = True
        '
        'colBarangHargaBeli
        '
        DataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle27.Format = "N0"
        DataGridViewCellStyle27.FormatProvider = New System.Globalization.CultureInfo("id-ID")
        DataGridViewCellStyle27.NullValue = "—"
        Me.colBarangHargaBeli.DefaultCellStyle = DataGridViewCellStyle27
        Me.colBarangHargaBeli.FillWeight = 107.0!
        Me.colBarangHargaBeli.HeaderText = "Harga Beli (Rp)"
        Me.colBarangHargaBeli.MinimumWidth = 96
        Me.colBarangHargaBeli.Name = "colBarangHargaBeli"
        Me.colBarangHargaBeli.ReadOnly = True
        '
        'colBarangHargaJual
        '
        DataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle28.Format = "N0"
        DataGridViewCellStyle28.FormatProvider = New System.Globalization.CultureInfo("id-ID")
        DataGridViewCellStyle28.NullValue = "—"
        Me.colBarangHargaJual.DefaultCellStyle = DataGridViewCellStyle28
        Me.colBarangHargaJual.FillWeight = 107.0!
        Me.colBarangHargaJual.HeaderText = "Harga Jual (Rp)"
        Me.colBarangHargaJual.MinimumWidth = 96
        Me.colBarangHargaJual.Name = "colBarangHargaJual"
        Me.colBarangHargaJual.ReadOnly = True
        '
        'colBarangStok
        '
        DataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle29.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle29.Format = "N0"
        DataGridViewCellStyle29.FormatProvider = New System.Globalization.CultureInfo("id-ID")
        DataGridViewCellStyle29.NullValue = Nothing
        DataGridViewCellStyle29.Padding = New System.Windows.Forms.Padding(4, 0, 4, 0)
        DataGridViewCellStyle29.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.colBarangStok.DefaultCellStyle = DataGridViewCellStyle29
        Me.colBarangStok.FillWeight = 55.0!
        Me.colBarangStok.HeaderText = "Stok"
        Me.colBarangStok.MinimumWidth = 52
        Me.colBarangStok.Name = "colBarangStok"
        Me.colBarangStok.ReadOnly = True
        '
        'colBarangStatus
        '
        Me.colBarangStatus.FillWeight = 78.0!
        Me.colBarangStatus.HeaderText = "Status"
        Me.colBarangStatus.MinimumWidth = 74
        Me.colBarangStatus.Name = "colBarangStatus"
        Me.colBarangStatus.ReadOnly = True
        '
        'lblJudulDaftarBarang
        '
        Me.lblJudulDaftarBarang.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudulDaftarBarang.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulDaftarBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJudulDaftarBarang.Location = New System.Drawing.Point(16, 16)
        Me.lblJudulDaftarBarang.Name = "lblJudulDaftarBarang"
        Me.lblJudulDaftarBarang.Size = New System.Drawing.Size(619, 38)
        Me.lblJudulDaftarBarang.TabIndex = 4
        Me.lblJudulDaftarBarang.Text = "Daftar Barang Terdaftar"
        '
        'pnlFormDataBarang
        '
        Me.pnlFormDataBarang.BackColor = System.Drawing.Color.White
        Me.pnlFormDataBarang.Controls.Add(Me.tlpFormDataBarang)
        Me.pnlFormDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlFormDataBarang.Location = New System.Drawing.Point(0, 0)
        Me.pnlFormDataBarang.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlFormDataBarang.Name = "pnlFormDataBarang"
        Me.pnlFormDataBarang.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlFormDataBarang.Size = New System.Drawing.Size(315, 564)
        Me.pnlFormDataBarang.TabIndex = 0
        '
        'tlpFormDataBarang
        '
        Me.tlpFormDataBarang.ColumnCount = 4
        Me.tlpFormDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpFormDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpFormDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpFormDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpFormDataBarang.Controls.Add(Me.lblJudulFormBarang, 0, 0)
        Me.tlpFormDataBarang.Controls.Add(Me.lblKodeBarang, 0, 1)
        Me.tlpFormDataBarang.Controls.Add(Me.txtKodeBarang, 0, 2)
        Me.tlpFormDataBarang.Controls.Add(Me.lblNamaBarang, 1, 1)
        Me.tlpFormDataBarang.Controls.Add(Me.txtNamaBarang, 1, 2)
        Me.tlpFormDataBarang.Controls.Add(Me.lblKategoriBarang, 2, 1)
        Me.tlpFormDataBarang.Controls.Add(Me.cmbKategoriBarang, 2, 2)
        Me.tlpFormDataBarang.Controls.Add(Me.lblSatuanBarang, 3, 1)
        Me.tlpFormDataBarang.Controls.Add(Me.txtSatuanBarang, 3, 2)
        Me.tlpFormDataBarang.Controls.Add(Me.lblStokBarang, 0, 3)
        Me.tlpFormDataBarang.Controls.Add(Me.txtStokBarang, 0, 4)
        Me.tlpFormDataBarang.Controls.Add(Me.lblHargaBeliBarang, 1, 3)
        Me.tlpFormDataBarang.Controls.Add(Me.txtHargaBeliBarang, 1, 4)
        Me.tlpFormDataBarang.Controls.Add(Me.lblHargaJualBarang, 2, 3)
        Me.tlpFormDataBarang.Controls.Add(Me.txtHargaJualBarang, 2, 4)
        Me.tlpFormDataBarang.Controls.Add(Me.lblStatusBarang, 3, 3)
        Me.tlpFormDataBarang.Controls.Add(Me.cmbStatusBarang, 3, 4)
        Me.tlpFormDataBarang.Controls.Add(Me.tlpTombolDataBarang, 3, 5)
        Me.tlpFormDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpFormDataBarang.Location = New System.Drawing.Point(16, 16)
        Me.tlpFormDataBarang.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpFormDataBarang.Name = "tlpFormDataBarang"
        Me.tlpFormDataBarang.RowCount = 6
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpFormDataBarang.Size = New System.Drawing.Size(283, 532)
        Me.tlpFormDataBarang.TabIndex = 0
        '
        'lblJudulFormBarang
        '
        Me.tlpFormDataBarang.SetColumnSpan(Me.lblJudulFormBarang, 4)
        Me.lblJudulFormBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJudulFormBarang.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulFormBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJudulFormBarang.Location = New System.Drawing.Point(3, 0)
        Me.lblJudulFormBarang.Name = "lblJudulFormBarang"
        Me.lblJudulFormBarang.Size = New System.Drawing.Size(277, 36)
        Me.lblJudulFormBarang.TabIndex = 0
        Me.lblJudulFormBarang.Text = "Identitas Barang"
        '
        'lblKodeBarang
        '
        Me.lblKodeBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKodeBarang.Location = New System.Drawing.Point(3, 36)
        Me.lblKodeBarang.Name = "lblKodeBarang"
        Me.lblKodeBarang.Size = New System.Drawing.Size(64, 24)
        Me.lblKodeBarang.TabIndex = 1
        Me.lblKodeBarang.Text = "Kode Barang"
        '
        'txtKodeBarang
        '
        Me.txtKodeBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtKodeBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtKodeBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtKodeBarang.Location = New System.Drawing.Point(3, 63)
        Me.txtKodeBarang.Name = "txtKodeBarang"
        Me.txtKodeBarang.ReadOnly = True
        Me.txtKodeBarang.Size = New System.Drawing.Size(64, 30)
        Me.txtKodeBarang.TabIndex = 0
        Me.txtKodeBarang.TabStop = False
        Me.txtKodeBarang.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(245, Byte), Integer))
        '
        'lblNamaBarang
        '
        Me.lblNamaBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNamaBarang.Location = New System.Drawing.Point(73, 36)
        Me.lblNamaBarang.Name = "lblNamaBarang"
        Me.lblNamaBarang.Size = New System.Drawing.Size(64, 24)
        Me.lblNamaBarang.TabIndex = 2
        Me.lblNamaBarang.Text = "Nama Barang"
        '
        'txtNamaBarang
        '
        Me.txtNamaBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNamaBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtNamaBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtNamaBarang.Location = New System.Drawing.Point(73, 63)
        Me.txtNamaBarang.Name = "txtNamaBarang"
        Me.txtNamaBarang.Size = New System.Drawing.Size(64, 30)
        Me.txtNamaBarang.TabIndex = 1
        '
        'lblKategoriBarang
        '
        Me.lblKategoriBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKategoriBarang.Location = New System.Drawing.Point(143, 36)
        Me.lblKategoriBarang.Name = "lblKategoriBarang"
        Me.lblKategoriBarang.Size = New System.Drawing.Size(64, 24)
        Me.lblKategoriBarang.TabIndex = 3
        Me.lblKategoriBarang.Text = "Kategori"
        '
        'cmbKategoriBarang
        '
        Me.cmbKategoriBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbKategoriBarang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKategoriBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbKategoriBarang.Location = New System.Drawing.Point(143, 63)
        Me.cmbKategoriBarang.Name = "cmbKategoriBarang"
        Me.cmbKategoriBarang.Size = New System.Drawing.Size(64, 31)
        Me.cmbKategoriBarang.TabIndex = 2
        '
        'lblSatuanBarang
        '
        Me.lblSatuanBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblSatuanBarang.Location = New System.Drawing.Point(213, 36)
        Me.lblSatuanBarang.Name = "lblSatuanBarang"
        Me.lblSatuanBarang.Size = New System.Drawing.Size(67, 24)
        Me.lblSatuanBarang.TabIndex = 4
        Me.lblSatuanBarang.Text = "Satuan"
        '
        'txtSatuanBarang
        '
        Me.txtSatuanBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSatuanBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtSatuanBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSatuanBarang.Location = New System.Drawing.Point(213, 63)
        Me.txtSatuanBarang.Name = "txtSatuanBarang"
        Me.txtSatuanBarang.Size = New System.Drawing.Size(67, 30)
        Me.txtSatuanBarang.TabIndex = 3
        '
        'lblStokBarang
        '
        Me.lblStokBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblStokBarang.Location = New System.Drawing.Point(3, 94)
        Me.lblStokBarang.Name = "lblStokBarang"
        Me.lblStokBarang.Size = New System.Drawing.Size(64, 24)
        Me.lblStokBarang.TabIndex = 5
        Me.lblStokBarang.Text = "Stok"
        '
        'txtStokBarang
        '
        Me.txtStokBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtStokBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtStokBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtStokBarang.Location = New System.Drawing.Point(3, 121)
        Me.txtStokBarang.Name = "txtStokBarang"
        Me.txtStokBarang.ReadOnly = True
        Me.txtStokBarang.Size = New System.Drawing.Size(64, 30)
        Me.txtStokBarang.TabIndex = 4
        Me.txtStokBarang.TabStop = False
        Me.txtStokBarang.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtStokBarang.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(245, Byte), Integer))
        '
        'lblHargaBeliBarang
        '
        Me.lblHargaBeliBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHargaBeliBarang.Location = New System.Drawing.Point(73, 94)
        Me.lblHargaBeliBarang.Name = "lblHargaBeliBarang"
        Me.lblHargaBeliBarang.Size = New System.Drawing.Size(64, 24)
        Me.lblHargaBeliBarang.TabIndex = 6
        Me.lblHargaBeliBarang.Text = "Harga Beli (Rp)"
        '
        'txtHargaBeliBarang
        '
        Me.txtHargaBeliBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtHargaBeliBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtHargaBeliBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtHargaBeliBarang.Location = New System.Drawing.Point(73, 121)
        Me.txtHargaBeliBarang.Name = "txtHargaBeliBarang"
        Me.txtHargaBeliBarang.ReadOnly = True
        Me.txtHargaBeliBarang.Size = New System.Drawing.Size(64, 30)
        Me.txtHargaBeliBarang.TabIndex = 5
        Me.txtHargaBeliBarang.TabStop = False
        Me.txtHargaBeliBarang.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.txtHargaBeliBarang.BackColor = System.Drawing.Color.FromArgb(CType(CType(245, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(245, Byte), Integer))
        '
        'lblHargaJualBarang
        '
        Me.lblHargaJualBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHargaJualBarang.Location = New System.Drawing.Point(143, 94)
        Me.lblHargaJualBarang.Name = "lblHargaJualBarang"
        Me.lblHargaJualBarang.Size = New System.Drawing.Size(64, 24)
        Me.lblHargaJualBarang.TabIndex = 7
        Me.lblHargaJualBarang.Text = "Harga Jual (Rp)"
        '
        'txtHargaJualBarang
        '
        Me.txtHargaJualBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtHargaJualBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtHargaJualBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtHargaJualBarang.Location = New System.Drawing.Point(143, 121)
        Me.txtHargaJualBarang.Name = "txtHargaJualBarang"
        Me.txtHargaJualBarang.Size = New System.Drawing.Size(64, 30)
        Me.txtHargaJualBarang.TabIndex = 6
        Me.txtHargaJualBarang.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblStatusBarang
        '
        Me.lblStatusBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblStatusBarang.Location = New System.Drawing.Point(213, 94)
        Me.lblStatusBarang.Name = "lblStatusBarang"
        Me.lblStatusBarang.Size = New System.Drawing.Size(67, 24)
        Me.lblStatusBarang.TabIndex = 8
        Me.lblStatusBarang.Text = "Status"
        '
        'cmbStatusBarang
        '
        Me.cmbStatusBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbStatusBarang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatusBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbStatusBarang.Items.AddRange(New Object() {"Aktif", "Nonaktif"})
        Me.cmbStatusBarang.Location = New System.Drawing.Point(213, 121)
        Me.cmbStatusBarang.Name = "cmbStatusBarang"
        Me.cmbStatusBarang.Size = New System.Drawing.Size(67, 31)
        Me.cmbStatusBarang.TabIndex = 7
        '
        'tlpTombolDataBarang
        '
        Me.tlpFormDataBarang.SetColumnSpan(Me.tlpTombolDataBarang, 4)
        Me.tlpTombolDataBarang.ColumnCount = 2
        Me.tlpTombolDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpTombolDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpTombolDataBarang.Controls.Add(Me.btnBatalBarang, 0, 0)
        Me.tlpTombolDataBarang.Controls.Add(Me.btnSimpanBarang, 1, 0)
        Me.tlpTombolDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpTombolDataBarang.Location = New System.Drawing.Point(0, 162)
        Me.tlpTombolDataBarang.Margin = New System.Windows.Forms.Padding(0, 10, 0, 0)
        Me.tlpTombolDataBarang.Name = "tlpTombolDataBarang"
        Me.tlpTombolDataBarang.RowCount = 1
        Me.tlpTombolDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.tlpTombolDataBarang.Size = New System.Drawing.Size(283, 40)
        Me.tlpTombolDataBarang.TabIndex = 9
        '
        'btnBatalBarang
        '
        Me.btnBatalBarang.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.btnBatalBarang.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBatalBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnBatalBarang.FlatAppearance.BorderSize = 0
        Me.btnBatalBarang.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(221, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(223, Byte), Integer))
        Me.btnBatalBarang.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatalBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnBatalBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.btnBatalBarang.Location = New System.Drawing.Point(3, 3)
        Me.btnBatalBarang.Name = "btnBatalBarang"
        Me.btnBatalBarang.Size = New System.Drawing.Size(135, 34)
        Me.btnBatalBarang.TabIndex = 0
        Me.btnBatalBarang.Text = "Batal"
        Me.btnBatalBarang.UseVisualStyleBackColor = False
        '
        'btnSimpanBarang
        '
        Me.btnSimpanBarang.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnSimpanBarang.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnSimpanBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnSimpanBarang.FlatAppearance.BorderSize = 0
        Me.btnSimpanBarang.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnSimpanBarang.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnSimpanBarang.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnSimpanBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnSimpanBarang.ForeColor = System.Drawing.Color.White
        Me.btnSimpanBarang.Location = New System.Drawing.Point(144, 3)
        Me.btnSimpanBarang.Name = "btnSimpanBarang"
        Me.btnSimpanBarang.Size = New System.Drawing.Size(136, 34)
        Me.btnSimpanBarang.TabIndex = 1
        Me.btnSimpanBarang.Text = "Simpan Perubahan"
        Me.btnSimpanBarang.UseVisualStyleBackColor = False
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
        Me.tlpBarangMasuk.Controls.Add(Me.grpTambahBarangMasuk, 0, 2)
        Me.tlpBarangMasuk.Controls.Add(Me.pnlDetailBarangMasuk, 0, 3)
        Me.tlpBarangMasuk.Controls.Add(Me.pnlFooterBarangMasuk, 0, 4)
        Me.tlpBarangMasuk.Controls.Add(Me.pnlRiwayatBarangMasuk, 0, 5)
        Me.tlpBarangMasuk.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpBarangMasuk.Location = New System.Drawing.Point(0, 0)
        Me.tlpBarangMasuk.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpBarangMasuk.Name = "tlpBarangMasuk"
        Me.tlpBarangMasuk.RowCount = 6
        Me.tlpBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84.0!))
        Me.tlpBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112.0!))
        Me.tlpBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 180.0!))
        Me.tlpBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 230.0!))
        Me.tlpBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 82.0!))
        Me.tlpBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 240.0!))
        Me.tlpBarangMasuk.Size = New System.Drawing.Size(643, 928)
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
        'grpTambahBarangMasuk
        '
        Me.grpTambahBarangMasuk.BackColor = System.Drawing.Color.White
        Me.grpTambahBarangMasuk.Controls.Add(Me.tlpTambahBarangMasuk)
        Me.grpTambahBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.grpTambahBarangMasuk.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.grpTambahBarangMasuk.Location = New System.Drawing.Point(0, 196)
        Me.grpTambahBarangMasuk.Margin = New System.Windows.Forms.Padding(0, 0, 0, 14)
        Me.grpTambahBarangMasuk.Name = "grpTambahBarangMasuk"
        Me.grpTambahBarangMasuk.Padding = New System.Windows.Forms.Padding(12, 6, 12, 10)
        Me.grpTambahBarangMasuk.Size = New System.Drawing.Size(643, 166)
        Me.grpTambahBarangMasuk.TabIndex = 2
        Me.grpTambahBarangMasuk.TabStop = False
        Me.grpTambahBarangMasuk.Text = "Barang yang Diterima"
        '
        'tlpTambahBarangMasuk
        '
        Me.tlpTambahBarangMasuk.ColumnCount = 4
        Me.tlpTambahBarangMasuk.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42.0!))
        Me.tlpTambahBarangMasuk.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.0!))
        Me.tlpTambahBarangMasuk.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpTambahBarangMasuk.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 17.0!))
        Me.tlpTambahBarangMasuk.Controls.Add(Me.txtCariBarangMasuk, 0, 0)
        Me.tlpTambahBarangMasuk.Controls.Add(Me.btnDaftarBarangBaruMasuk, 3, 0)
        Me.tlpTambahBarangMasuk.Controls.Add(Me.lblPilihBarangMasuk, 0, 1)
        Me.tlpTambahBarangMasuk.Controls.Add(Me.lblJumlahBarangMasuk, 1, 1)
        Me.tlpTambahBarangMasuk.Controls.Add(Me.lblHargaBeliMasuk, 2, 1)
        Me.tlpTambahBarangMasuk.Controls.Add(Me.cmbBarangMasuk, 0, 2)
        Me.tlpTambahBarangMasuk.Controls.Add(Me.nudJumlahMasuk, 1, 2)
        Me.tlpTambahBarangMasuk.Controls.Add(Me.txtHargaBeliMasuk, 2, 2)
        Me.tlpTambahBarangMasuk.Controls.Add(Me.btnTambahBarangMasuk, 3, 2)
        Me.tlpTambahBarangMasuk.Controls.Add(Me.lblInfoBarangDiterima, 0, 3)
        Me.tlpTambahBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpTambahBarangMasuk.Location = New System.Drawing.Point(12, 26)
        Me.tlpTambahBarangMasuk.Name = "tlpTambahBarangMasuk"
        Me.tlpTambahBarangMasuk.RowCount = 4
        Me.tlpTambahBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36.0!))
        Me.tlpTambahBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpTambahBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpTambahBarangMasuk.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28.0!))
        Me.tlpTambahBarangMasuk.Size = New System.Drawing.Size(619, 130)
        Me.tlpTambahBarangMasuk.TabIndex = 0
        '
        'txtCariBarangMasuk
        '
        Me.tlpTambahBarangMasuk.SetColumnSpan(Me.txtCariBarangMasuk, 3)
        Me.txtCariBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtCariBarangMasuk.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtCariBarangMasuk.Location = New System.Drawing.Point(3, 3)
        Me.txtCariBarangMasuk.Margin = New System.Windows.Forms.Padding(3, 3, 12, 3)
        Me.txtCariBarangMasuk.Name = "txtCariBarangMasuk"
        Me.txtCariBarangMasuk.Size = New System.Drawing.Size(497, 30)
        Me.txtCariBarangMasuk.TabIndex = 0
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
        'lblInfoBarangDiterima
        '
        Me.tlpTambahBarangMasuk.SetColumnSpan(Me.lblInfoBarangDiterima, 4)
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
        'pnlDetailBarangMasuk
        '
        Me.pnlDetailBarangMasuk.BackColor = System.Drawing.Color.White
        Me.pnlDetailBarangMasuk.Controls.Add(Me.dgvDetailBarangMasuk)
        Me.pnlDetailBarangMasuk.Controls.Add(Me.lblJudulDetailMasuk)
        Me.pnlDetailBarangMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlDetailBarangMasuk.Location = New System.Drawing.Point(0, 376)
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
        DataGridViewCellStyle33.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.dgvDetailBarangMasuk.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle33
        Me.dgvDetailBarangMasuk.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDetailBarangMasuk.BackgroundColor = System.Drawing.Color.White
        Me.dgvDetailBarangMasuk.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvDetailBarangMasuk.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvDetailBarangMasuk.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle34.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle34.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle34.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle34.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle34.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle34.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle34.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvDetailBarangMasuk.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle34
        Me.dgvDetailBarangMasuk.ColumnHeadersHeight = 52
        Me.dgvDetailBarangMasuk.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDetailBarangMasuk.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colMasukKode, Me.colMasukNama, Me.colMasukJumlah, Me.colMasukHarga, Me.colMasukSubtotal, Me.colMasukHapus})
        DataGridViewCellStyle38.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle38.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle38.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle38.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle38.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle38.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle38.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDetailBarangMasuk.DefaultCellStyle = DataGridViewCellStyle38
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
        DataGridViewCellStyle35.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colMasukJumlah.DefaultCellStyle = DataGridViewCellStyle35
        Me.colMasukJumlah.FillWeight = 120.0!
        Me.colMasukJumlah.HeaderText = "Jumlah Diterima"
        Me.colMasukJumlah.MinimumWidth = 80
        Me.colMasukJumlah.Name = "colMasukJumlah"
        Me.colMasukJumlah.ReadOnly = True
        '
        'colMasukHarga
        '
        DataGridViewCellStyle36.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colMasukHarga.DefaultCellStyle = DataGridViewCellStyle36
        Me.colMasukHarga.FillWeight = 140.0!
        Me.colMasukHarga.HeaderText = "Harga Beli (Rp)"
        Me.colMasukHarga.MinimumWidth = 100
        Me.colMasukHarga.Name = "colMasukHarga"
        Me.colMasukHarga.ReadOnly = True
        '
        'colMasukSubtotal
        '
        DataGridViewCellStyle37.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colMasukSubtotal.DefaultCellStyle = DataGridViewCellStyle37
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
        Me.pnlFooterBarangMasuk.Location = New System.Drawing.Point(0, 606)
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
        DataGridViewCellStyle39.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.dgvRiwayatBarangMasuk.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle39
        Me.dgvRiwayatBarangMasuk.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRiwayatBarangMasuk.BackgroundColor = System.Drawing.Color.White
        Me.dgvRiwayatBarangMasuk.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvRiwayatBarangMasuk.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvRiwayatBarangMasuk.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle40.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle40.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle40.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle40.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle40.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle40.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle40.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvRiwayatBarangMasuk.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle40
        Me.dgvRiwayatBarangMasuk.ColumnHeadersHeight = 52
        Me.dgvRiwayatBarangMasuk.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvRiwayatBarangMasuk.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colRiwayatMasukNomor, Me.colRiwayatMasukTanggal, Me.colRiwayatMasukPetugas, Me.colRiwayatMasukTotal})
        DataGridViewCellStyle42.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle42.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle42.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle42.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle42.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle42.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle42.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvRiwayatBarangMasuk.DefaultCellStyle = DataGridViewCellStyle42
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
        DataGridViewCellStyle41.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colRiwayatMasukTotal.DefaultCellStyle = DataGridViewCellStyle41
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
        DataGridViewCellStyle43.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.dgvDataStok.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle43
        Me.dgvDataStok.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDataStok.BackgroundColor = System.Drawing.Color.White
        Me.dgvDataStok.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvDataStok.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvDataStok.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle44.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle44.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle44.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle44.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle44.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle44.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle44.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvDataStok.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle44
        Me.dgvDataStok.ColumnHeadersHeight = 42
        Me.dgvDataStok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDataStok.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colStokKode, Me.colStokNama, Me.colStokSatuan, Me.colStokJumlah, Me.colStokKondisi, Me.colStokRiwayat})
        DataGridViewCellStyle47.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle47.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle47.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle47.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle47.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle47.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle47.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDataStok.DefaultCellStyle = DataGridViewCellStyle47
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
        DataGridViewCellStyle45.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle45.Format = "N0"
        Me.colStokJumlah.DefaultCellStyle = DataGridViewCellStyle45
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
        DataGridViewCellStyle46.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle46.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle46.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.colStokRiwayat.DefaultCellStyle = DataGridViewCellStyle46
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
        'DataGridViewImageColumn1
        '
        Me.DataGridViewImageColumn1.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        DataGridViewCellStyle48.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle48.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle48.NullValue = Nothing
        DataGridViewCellStyle48.Padding = New System.Windows.Forms.Padding(8)
        DataGridViewCellStyle48.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.DataGridViewImageColumn1.DefaultCellStyle = DataGridViewCellStyle48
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
        Me.pnlDataBarang.ResumeLayout(False)
        Me.pnlDataBarang.PerformLayout()
        Me.tlpDataBarang.ResumeLayout(False)
        Me.pnlJudulDataBarang.ResumeLayout(False)
        Me.pnlFilterStatusBarang.ResumeLayout(False)
        Me.tlpFilterStatusBarang.ResumeLayout(False)
        Me.tlpFilterDataBarang.ResumeLayout(False)
        Me.tlpFilterDataBarang.PerformLayout()
        CType(Me.picSearchBarang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlFilterKondisiStok.ResumeLayout(False)
        Me.tlpFilterKondisiStok.ResumeLayout(False)
        Me.tlpIsiDataBarang.ResumeLayout(False)
        Me.pnlDaftarBarang.ResumeLayout(False)
        CType(Me.dgvDataBarang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlFormDataBarang.ResumeLayout(False)
        Me.tlpFormDataBarang.ResumeLayout(False)
        Me.tlpFormDataBarang.PerformLayout()
        CType(Me.nudStokBarang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tlpTombolDataBarang.ResumeLayout(False)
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
        Me.grpTambahBarangMasuk.ResumeLayout(False)
        Me.tlpTambahBarangMasuk.ResumeLayout(False)
        Me.tlpTambahBarangMasuk.PerformLayout()
        CType(Me.nudJumlahMasuk, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlDetailBarangMasuk.ResumeLayout(False)
        CType(Me.dgvDetailBarangMasuk, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlFooterBarangMasuk.ResumeLayout(False)
        Me.pnlRiwayatBarangMasuk.ResumeLayout(False)
        CType(Me.dgvRiwayatBarangMasuk, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents tlpIsiDataBarang As TableLayoutPanel
    Friend WithEvents pnlDaftarBarang As Panel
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
End Class