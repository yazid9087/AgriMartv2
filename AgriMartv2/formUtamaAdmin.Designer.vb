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
        Dim DataGridViewCellStyle8 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle6 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle7 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle14 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle13 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle15 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle16 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle19 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle17 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle18 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle20 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle21 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle25 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle22 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle23 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle24 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle26 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle27 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle29 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle28 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle30 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle31 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle34 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle32 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle33 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle35 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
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
        Me.colBarangStok = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangKondisiStok = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangHargaBeliTerakhir = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangHargaJual = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colBarangStatus = New System.Windows.Forms.DataGridViewTextBoxColumn()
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
        Me.lblHargaJualBarang = New System.Windows.Forms.Label()
        Me.txtHargaJualBarang = New System.Windows.Forms.TextBox()
        Me.lblStatusBarang = New System.Windows.Forms.Label()
        Me.cmbStatusBarang = New System.Windows.Forms.ComboBox()
        Me.tlpTombolDataBarang = New System.Windows.Forms.TableLayoutPanel()
        Me.btnUbahBarang = New System.Windows.Forms.Button()
        Me.btnHapusBarang = New System.Windows.Forms.Button()
        Me.btnBatalBarang = New System.Windows.Forms.Button()
        Me.pnlDashboard = New System.Windows.Forms.Panel()
        Me.tlpDashboard = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.lblDeskripsiDashboard = New System.Windows.Forms.Label()
        Me.lblTotalBarang = New System.Windows.Forms.Label()
        Me.lblTanggal = New System.Windows.Forms.Label()
        Me.pnlKartu = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlRingkasanBarang = New System.Windows.Forms.Panel()
        Me.picIkonBarang = New System.Windows.Forms.PictureBox()
        Me.lblJudulTotalBarang = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblCatatanBarang = New System.Windows.Forms.Label()
        Me.pnlRingkasanMenipis = New System.Windows.Forms.Panel()
        Me.picIkonMenipis = New System.Windows.Forms.PictureBox()
        Me.lblJudulStokMenipis = New System.Windows.Forms.Label()
        Me.lblStokMenipis = New System.Windows.Forms.Label()
        Me.lblCatatanMenipis = New System.Windows.Forms.Label()
        Me.pnlRingkasanHabis = New System.Windows.Forms.Panel()
        Me.picIkonHabisDashboard = New System.Windows.Forms.PictureBox()
        Me.lblJudulHabisDashboard = New System.Windows.Forms.Label()
        Me.lblStokHabisDashboard = New System.Windows.Forms.Label()
        Me.lblCatatanHabisDashboard = New System.Windows.Forms.Label()
        Me.pnlRingkasanNonaktif = New System.Windows.Forms.Panel()
        Me.picIkonNonaktifDashboard = New System.Windows.Forms.PictureBox()
        Me.lblJudulNonaktifDashboard = New System.Windows.Forms.Label()
        Me.lblBarangNonaktifDashboard = New System.Windows.Forms.Label()
        Me.lblCatatanNonaktifDashboard = New System.Windows.Forms.Label()
        Me.pnlPemantauanDashboard = New System.Windows.Forms.Panel()
        Me.tabPemantauanDashboard = New System.Windows.Forms.TabControl()
        Me.tabPerluRestok = New System.Windows.Forms.TabPage()
        Me.dgvRestokDashboard = New System.Windows.Forms.DataGridView()
        Me.colRestokKode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRestokNama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRestokSatuan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRestokJumlah = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRestokKondisi = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colRestokAksi = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.lblKeteranganRestokDashboard = New System.Windows.Forms.Label()
        Me.tabBarangNonaktif = New System.Windows.Forms.TabPage()
        Me.dgvNonaktifDashboard = New System.Windows.Forms.DataGridView()
        Me.colNonaktifKode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNonaktifNama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNonaktifKategori = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNonaktifStok = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNonaktifSatuan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNonaktifAksi = New System.Windows.Forms.DataGridViewButtonColumn()
        Me.lblKeteranganNonaktifDashboard = New System.Windows.Forms.Label()
        Me.pnlRiwayat = New System.Windows.Forms.Panel()
        Me.dgvRiwayatMasuk = New System.Windows.Forms.DataGridView()
        Me.colNomorMasuk = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTanggalMasuk = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colPetugas = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colJumlahBarang = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colTotalPembelian = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lblRiwayat = New System.Windows.Forms.Label()
        Me.pnlRingkasanStok = New System.Windows.Forms.Panel()
        Me.picIkonStok = New System.Windows.Forms.PictureBox()
        Me.lblJudulTotalStok = New System.Windows.Forms.Label()
        Me.lblTotalStok = New System.Windows.Forms.Label()
        Me.lblCatatanStok = New System.Windows.Forms.Label()
        Me.tlpInformasi = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlInfoStok = New System.Windows.Forms.Panel()
        Me.lblIsiInfoStok = New System.Windows.Forms.Label()
        Me.lblJudulInfoStok = New System.Windows.Forms.Label()
        Me.picInfoStok = New System.Windows.Forms.PictureBox()
        Me.pnlInfoPengelolaan = New System.Windows.Forms.Panel()
        Me.lblIsiInfoPengelolaan = New System.Windows.Forms.Label()
        Me.lblJudulInfoPengelolaan = New System.Windows.Forms.Label()
        Me.picInfoPengelolaan = New System.Windows.Forms.PictureBox()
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
        Me.pnlDashboard.SuspendLayout()
        Me.tlpDashboard.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.pnlKartu.SuspendLayout()
        Me.pnlRingkasanBarang.SuspendLayout()
        CType(Me.picIkonBarang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlRingkasanMenipis.SuspendLayout()
        CType(Me.picIkonMenipis, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlRingkasanHabis.SuspendLayout()
        CType(Me.picIkonHabisDashboard, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlRingkasanNonaktif.SuspendLayout()
        CType(Me.picIkonNonaktifDashboard, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlPemantauanDashboard.SuspendLayout()
        Me.tabPemantauanDashboard.SuspendLayout()
        Me.tabPerluRestok.SuspendLayout()
        CType(Me.dgvRestokDashboard, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tabBarangNonaktif.SuspendLayout()
        CType(Me.dgvNonaktifDashboard, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlRiwayat.SuspendLayout()
        CType(Me.dgvRiwayatMasuk, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlRingkasanStok.SuspendLayout()
        CType(Me.picIkonStok, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.tlpInformasi.SuspendLayout()
        Me.pnlInfoStok.SuspendLayout()
        CType(Me.picInfoStok, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlInfoPengelolaan.SuspendLayout()
        CType(Me.picInfoPengelolaan, System.ComponentModel.ISupportInitialize).BeginInit()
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
        Me.pnlKonten.Controls.Add(Me.pnlDataBarang)
        Me.pnlKonten.Controls.Add(Me.pnlDashboard)
        Me.pnlKonten.Controls.Add(Me.pnlBarangMasuk)
        Me.pnlKonten.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKonten.Location = New System.Drawing.Point(0, 68)
        Me.pnlKonten.Name = "pnlKonten"
        Me.pnlKonten.Size = New System.Drawing.Size(1100, 732)
        Me.pnlKonten.TabIndex = 0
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
        Me.tlpDataBarang.AutoSize = True
        Me.tlpDataBarang.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.tlpDataBarang.ColumnCount = 1
        Me.tlpDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpDataBarang.Controls.Add(Me.pnlJudulDataBarang, 0, 0)
        Me.tlpDataBarang.Controls.Add(Me.pnlFilterStatusBarang, 0, 1)
        Me.tlpDataBarang.Controls.Add(Me.tlpFilterDataBarang, 0, 2)
        Me.tlpDataBarang.Controls.Add(Me.tlpIsiDataBarang, 0, 3)
        Me.tlpDataBarang.Dock = System.Windows.Forms.DockStyle.Top
        Me.tlpDataBarang.Location = New System.Drawing.Point(24, 18)
        Me.tlpDataBarang.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpDataBarang.Name = "tlpDataBarang"
        Me.tlpDataBarang.RowCount = 4
        Me.tlpDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 84.0!))
        Me.tlpDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48.0!))
        Me.tlpDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 108.0!))
        Me.tlpDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 640.0!))
        Me.tlpDataBarang.Size = New System.Drawing.Size(1031, 880)
        Me.tlpDataBarang.TabIndex = 0
        '
        'pnlJudulDataBarang
        '
        Me.pnlJudulDataBarang.Controls.Add(Me.lblDeskripsiDataBarang)
        Me.pnlJudulDataBarang.Controls.Add(Me.lblPersiapanData)
        Me.pnlJudulDataBarang.Controls.Add(Me.pnlAksiJudulDataBarang)
        Me.pnlJudulDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlJudulDataBarang.Location = New System.Drawing.Point(0, 0)
        Me.pnlJudulDataBarang.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlJudulDataBarang.Name = "pnlJudulDataBarang"
        Me.pnlJudulDataBarang.Size = New System.Drawing.Size(1031, 84)
        Me.pnlJudulDataBarang.TabIndex = 0
        '
        'lblDeskripsiDataBarang
        '
        Me.lblDeskripsiDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblDeskripsiDataBarang.Location = New System.Drawing.Point(0, 44)
        Me.lblDeskripsiDataBarang.Name = "lblDeskripsiDataBarang"
        Me.lblDeskripsiDataBarang.Size = New System.Drawing.Size(841, 40)
        Me.lblDeskripsiDataBarang.TabIndex = 0
        Me.lblDeskripsiDataBarang.Text = "Kelola produk, harga, dan pantau persediaan barang."
        '
        'lblPersiapanData
        '
        Me.lblPersiapanData.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblPersiapanData.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblPersiapanData.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblPersiapanData.Location = New System.Drawing.Point(0, 0)
        Me.lblPersiapanData.Name = "lblPersiapanData"
        Me.lblPersiapanData.Size = New System.Drawing.Size(841, 44)
        Me.lblPersiapanData.TabIndex = 1
        Me.lblPersiapanData.Text = "Data Barang"
        Me.lblPersiapanData.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlAksiJudulDataBarang
        '
        Me.pnlAksiJudulDataBarang.Dock = System.Windows.Forms.DockStyle.Right
        Me.pnlAksiJudulDataBarang.Location = New System.Drawing.Point(841, 0)
        Me.pnlAksiJudulDataBarang.Name = "pnlAksiJudulDataBarang"
        Me.pnlAksiJudulDataBarang.Padding = New System.Windows.Forms.Padding(10, 8, 0, 0)
        Me.pnlAksiJudulDataBarang.Size = New System.Drawing.Size(190, 84)
        Me.pnlAksiJudulDataBarang.TabIndex = 2
        '
        'pnlFilterStatusBarang
        '
        Me.pnlFilterStatusBarang.BackColor = System.Drawing.Color.White
        Me.pnlFilterStatusBarang.Controls.Add(Me.tlpFilterStatusBarang)
        Me.pnlFilterStatusBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlFilterStatusBarang.Location = New System.Drawing.Point(0, 84)
        Me.pnlFilterStatusBarang.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.pnlFilterStatusBarang.Name = "pnlFilterStatusBarang"
        Me.pnlFilterStatusBarang.Padding = New System.Windows.Forms.Padding(16, 4, 16, 4)
        Me.pnlFilterStatusBarang.Size = New System.Drawing.Size(1031, 40)
        Me.pnlFilterStatusBarang.TabIndex = 1
        '
        'tlpFilterStatusBarang
        '
        Me.tlpFilterStatusBarang.ColumnCount = 5
        Me.tlpFilterStatusBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 112.0!))
        Me.tlpFilterStatusBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100.0!))
        Me.tlpFilterStatusBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100.0!))
        Me.tlpFilterStatusBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100.0!))
        Me.tlpFilterStatusBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpFilterStatusBarang.Controls.Add(Me.lblGrupStatusDataBarang, 0, 0)
        Me.tlpFilterStatusBarang.Controls.Add(Me.btnFilterSemua, 1, 0)
        Me.tlpFilterStatusBarang.Controls.Add(Me.btnFilterAktif, 2, 0)
        Me.tlpFilterStatusBarang.Controls.Add(Me.btnFilterNonaktif, 3, 0)
        Me.tlpFilterStatusBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpFilterStatusBarang.Location = New System.Drawing.Point(16, 4)
        Me.tlpFilterStatusBarang.Name = "tlpFilterStatusBarang"
        Me.tlpFilterStatusBarang.RowCount = 1
        Me.tlpFilterStatusBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpFilterStatusBarang.Size = New System.Drawing.Size(999, 32)
        Me.tlpFilterStatusBarang.TabIndex = 0
        '
        'lblGrupStatusDataBarang
        '
        Me.lblGrupStatusDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblGrupStatusDataBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblGrupStatusDataBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblGrupStatusDataBarang.Location = New System.Drawing.Point(3, 0)
        Me.lblGrupStatusDataBarang.Name = "lblGrupStatusDataBarang"
        Me.lblGrupStatusDataBarang.Size = New System.Drawing.Size(106, 32)
        Me.lblGrupStatusDataBarang.TabIndex = 0
        Me.lblGrupStatusDataBarang.Text = "Status Barang"
        Me.lblGrupStatusDataBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnFilterSemua
        '
        Me.btnFilterSemua.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnFilterSemua.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFilterSemua.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnFilterSemua.FlatAppearance.BorderSize = 0
        Me.btnFilterSemua.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnFilterSemua.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnFilterSemua.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFilterSemua.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.btnFilterSemua.ForeColor = System.Drawing.Color.White
        Me.btnFilterSemua.Location = New System.Drawing.Point(115, 3)
        Me.btnFilterSemua.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnFilterSemua.Name = "btnFilterSemua"
        Me.btnFilterSemua.Size = New System.Drawing.Size(89, 26)
        Me.btnFilterSemua.TabIndex = 0
        Me.btnFilterSemua.Text = "Semua"
        Me.btnFilterSemua.UseVisualStyleBackColor = False
        '
        'btnFilterAktif
        '
        Me.btnFilterAktif.BackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.btnFilterAktif.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFilterAktif.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnFilterAktif.FlatAppearance.BorderSize = 0
        Me.btnFilterAktif.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(218, Byte), Integer))
        Me.btnFilterAktif.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFilterAktif.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnFilterAktif.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnFilterAktif.Location = New System.Drawing.Point(215, 3)
        Me.btnFilterAktif.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnFilterAktif.Name = "btnFilterAktif"
        Me.btnFilterAktif.Size = New System.Drawing.Size(89, 26)
        Me.btnFilterAktif.TabIndex = 1
        Me.btnFilterAktif.Text = "Aktif"
        Me.btnFilterAktif.UseVisualStyleBackColor = False
        '
        'btnFilterNonaktif
        '
        Me.btnFilterNonaktif.BackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.btnFilterNonaktif.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFilterNonaktif.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnFilterNonaktif.FlatAppearance.BorderSize = 0
        Me.btnFilterNonaktif.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(218, Byte), Integer))
        Me.btnFilterNonaktif.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFilterNonaktif.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.btnFilterNonaktif.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnFilterNonaktif.Location = New System.Drawing.Point(315, 3)
        Me.btnFilterNonaktif.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnFilterNonaktif.Name = "btnFilterNonaktif"
        Me.btnFilterNonaktif.Size = New System.Drawing.Size(89, 26)
        Me.btnFilterNonaktif.TabIndex = 2
        Me.btnFilterNonaktif.Text = "Nonaktif"
        Me.btnFilterNonaktif.UseVisualStyleBackColor = False
        '
        'tlpFilterDataBarang
        '
        Me.tlpFilterDataBarang.BackColor = System.Drawing.Color.White
        Me.tlpFilterDataBarang.ColumnCount = 5
        Me.tlpFilterDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.tlpFilterDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpFilterDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 36.0!))
        Me.tlpFilterDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 160.0!))
        Me.tlpFilterDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120.0!))
        Me.tlpFilterDataBarang.Controls.Add(Me.picSearchBarang, 0, 0)
        Me.tlpFilterDataBarang.Controls.Add(Me.txtCariDataBarang, 1, 0)
        Me.tlpFilterDataBarang.Controls.Add(Me.btnClearSearchBarang, 2, 0)
        Me.tlpFilterDataBarang.Controls.Add(Me.cmbFilterKategoriBarang, 3, 0)
        Me.tlpFilterDataBarang.Controls.Add(Me.btnRefreshBarang, 4, 0)
        Me.tlpFilterDataBarang.Controls.Add(Me.pnlFilterKondisiStok, 0, 1)
        Me.tlpFilterDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpFilterDataBarang.Location = New System.Drawing.Point(0, 132)
        Me.tlpFilterDataBarang.Margin = New System.Windows.Forms.Padding(0, 0, 0, 8)
        Me.tlpFilterDataBarang.Name = "tlpFilterDataBarang"
        Me.tlpFilterDataBarang.Padding = New System.Windows.Forms.Padding(12, 8, 12, 8)
        Me.tlpFilterDataBarang.RowCount = 2
        Me.tlpFilterDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40.0!))
        Me.tlpFilterDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44.0!))
        Me.tlpFilterDataBarang.Size = New System.Drawing.Size(1031, 100)
        Me.tlpFilterDataBarang.TabIndex = 2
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
        'pnlFilterKondisiStok
        '
        Me.pnlFilterKondisiStok.BackColor = System.Drawing.Color.White
        Me.tlpFilterDataBarang.SetColumnSpan(Me.pnlFilterKondisiStok, 5)
        Me.pnlFilterKondisiStok.Controls.Add(Me.tlpFilterKondisiStok)
        Me.pnlFilterKondisiStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlFilterKondisiStok.Location = New System.Drawing.Point(15, 51)
        Me.pnlFilterKondisiStok.Margin = New System.Windows.Forms.Padding(3, 3, 3, 0)
        Me.pnlFilterKondisiStok.Name = "pnlFilterKondisiStok"
        Me.pnlFilterKondisiStok.Padding = New System.Windows.Forms.Padding(12, 4, 12, 4)
        Me.pnlFilterKondisiStok.Size = New System.Drawing.Size(1001, 41)
        Me.pnlFilterKondisiStok.TabIndex = 5
        '
        'tlpFilterKondisiStok
        '
        Me.tlpFilterKondisiStok.BackColor = System.Drawing.Color.Transparent
        Me.tlpFilterKondisiStok.ColumnCount = 6
        Me.tlpFilterKondisiStok.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 112.0!))
        Me.tlpFilterKondisiStok.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100.0!))
        Me.tlpFilterKondisiStok.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100.0!))
        Me.tlpFilterKondisiStok.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100.0!))
        Me.tlpFilterKondisiStok.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100.0!))
        Me.tlpFilterKondisiStok.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpFilterKondisiStok.Controls.Add(Me.lblGrupKondisiDataBarang, 0, 0)
        Me.tlpFilterKondisiStok.Controls.Add(Me.btnFilterStokSemua, 1, 0)
        Me.tlpFilterKondisiStok.Controls.Add(Me.btnFilterTersedia, 2, 0)
        Me.tlpFilterKondisiStok.Controls.Add(Me.btnFilterMenipis, 3, 0)
        Me.tlpFilterKondisiStok.Controls.Add(Me.btnFilterHabis, 4, 0)
        Me.tlpFilterKondisiStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpFilterKondisiStok.Location = New System.Drawing.Point(12, 4)
        Me.tlpFilterKondisiStok.Name = "tlpFilterKondisiStok"
        Me.tlpFilterKondisiStok.RowCount = 1
        Me.tlpFilterKondisiStok.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpFilterKondisiStok.Size = New System.Drawing.Size(977, 33)
        Me.tlpFilterKondisiStok.TabIndex = 0
        '
        'lblGrupKondisiDataBarang
        '
        Me.lblGrupKondisiDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblGrupKondisiDataBarang.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblGrupKondisiDataBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblGrupKondisiDataBarang.Location = New System.Drawing.Point(3, 0)
        Me.lblGrupKondisiDataBarang.Name = "lblGrupKondisiDataBarang"
        Me.lblGrupKondisiDataBarang.Size = New System.Drawing.Size(106, 33)
        Me.lblGrupKondisiDataBarang.TabIndex = 0
        Me.lblGrupKondisiDataBarang.Text = "Kondisi Stok"
        Me.lblGrupKondisiDataBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnFilterStokSemua
        '
        Me.btnFilterStokSemua.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnFilterStokSemua.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFilterStokSemua.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnFilterStokSemua.FlatAppearance.BorderSize = 0
        Me.btnFilterStokSemua.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnFilterStokSemua.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnFilterStokSemua.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFilterStokSemua.Font = New System.Drawing.Font("Segoe UI", 8.0!, System.Drawing.FontStyle.Bold)
        Me.btnFilterStokSemua.ForeColor = System.Drawing.Color.White
        Me.btnFilterStokSemua.Location = New System.Drawing.Point(115, 3)
        Me.btnFilterStokSemua.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnFilterStokSemua.Name = "btnFilterStokSemua"
        Me.btnFilterStokSemua.Size = New System.Drawing.Size(89, 27)
        Me.btnFilterStokSemua.TabIndex = 0
        Me.btnFilterStokSemua.Text = "Semua"
        Me.btnFilterStokSemua.UseVisualStyleBackColor = False
        '
        'btnFilterTersedia
        '
        Me.btnFilterTersedia.BackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.btnFilterTersedia.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFilterTersedia.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnFilterTersedia.FlatAppearance.BorderSize = 0
        Me.btnFilterTersedia.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(218, Byte), Integer))
        Me.btnFilterTersedia.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFilterTersedia.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnFilterTersedia.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnFilterTersedia.Location = New System.Drawing.Point(215, 3)
        Me.btnFilterTersedia.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnFilterTersedia.Name = "btnFilterTersedia"
        Me.btnFilterTersedia.Size = New System.Drawing.Size(89, 27)
        Me.btnFilterTersedia.TabIndex = 1
        Me.btnFilterTersedia.Text = "Tersedia"
        Me.btnFilterTersedia.UseVisualStyleBackColor = False
        '
        'btnFilterMenipis
        '
        Me.btnFilterMenipis.BackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.btnFilterMenipis.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFilterMenipis.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnFilterMenipis.FlatAppearance.BorderSize = 0
        Me.btnFilterMenipis.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(218, Byte), Integer))
        Me.btnFilterMenipis.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFilterMenipis.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnFilterMenipis.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnFilterMenipis.Location = New System.Drawing.Point(315, 3)
        Me.btnFilterMenipis.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnFilterMenipis.Name = "btnFilterMenipis"
        Me.btnFilterMenipis.Size = New System.Drawing.Size(89, 27)
        Me.btnFilterMenipis.TabIndex = 2
        Me.btnFilterMenipis.Text = "Menipis"
        Me.btnFilterMenipis.UseVisualStyleBackColor = False
        '
        'btnFilterHabis
        '
        Me.btnFilterHabis.BackColor = System.Drawing.Color.FromArgb(CType(CType(231, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(233, Byte), Integer))
        Me.btnFilterHabis.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnFilterHabis.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnFilterHabis.FlatAppearance.BorderSize = 0
        Me.btnFilterHabis.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(214, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(218, Byte), Integer))
        Me.btnFilterHabis.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnFilterHabis.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.btnFilterHabis.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnFilterHabis.Location = New System.Drawing.Point(415, 3)
        Me.btnFilterHabis.Margin = New System.Windows.Forms.Padding(3, 3, 8, 3)
        Me.btnFilterHabis.Name = "btnFilterHabis"
        Me.btnFilterHabis.Size = New System.Drawing.Size(89, 27)
        Me.btnFilterHabis.TabIndex = 3
        Me.btnFilterHabis.Text = "Habis"
        Me.btnFilterHabis.UseVisualStyleBackColor = False
        '
        'tlpIsiDataBarang
        '
        Me.tlpIsiDataBarang.ColumnCount = 2
        Me.tlpIsiDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpIsiDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 380.0!))
        Me.tlpIsiDataBarang.Controls.Add(Me.pnlDaftarBarang, 0, 0)
        Me.tlpIsiDataBarang.Controls.Add(Me.pnlFormDataBarang, 1, 0)
        Me.tlpIsiDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpIsiDataBarang.Location = New System.Drawing.Point(0, 240)
        Me.tlpIsiDataBarang.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpIsiDataBarang.Name = "tlpIsiDataBarang"
        Me.tlpIsiDataBarang.RowCount = 1
        Me.tlpIsiDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpIsiDataBarang.Size = New System.Drawing.Size(1031, 640)
        Me.tlpIsiDataBarang.TabIndex = 3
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
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.dgvDataBarang.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvDataBarang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDataBarang.BackgroundColor = System.Drawing.Color.White
        Me.dgvDataBarang.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvDataBarang.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvDataBarang.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvDataBarang.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle2
        Me.dgvDataBarang.ColumnHeadersHeight = 52
        Me.dgvDataBarang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDataBarang.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colBarangKode, Me.colBarangNama, Me.colBarangKategori, Me.colBarangSatuan, Me.colBarangStok, Me.colBarangKondisiStok, Me.colBarangHargaBeliTerakhir, Me.colBarangHargaJual, Me.colBarangStatus, Me.colBarangUbah})
        DataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(250, Byte), Integer))
        DataGridViewCellStyle8.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle8.Padding = New System.Windows.Forms.Padding(6, 3, 6, 3)
        DataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDataBarang.DefaultCellStyle = DataGridViewCellStyle8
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
        Me.dgvDataBarang.Size = New System.Drawing.Size(619, 570)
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
        'colBarangStok
        '
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle3.Format = "N0"
        DataGridViewCellStyle3.FormatProvider = New System.Globalization.CultureInfo("id-ID")
        DataGridViewCellStyle3.NullValue = Nothing
        DataGridViewCellStyle3.Padding = New System.Windows.Forms.Padding(4, 0, 4, 0)
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.colBarangStok.DefaultCellStyle = DataGridViewCellStyle3
        Me.colBarangStok.FillWeight = 55.0!
        Me.colBarangStok.HeaderText = "Stok"
        Me.colBarangStok.MinimumWidth = 52
        Me.colBarangStok.Name = "colBarangStok"
        Me.colBarangStok.ReadOnly = True
        '
        'colBarangKondisiStok
        '
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(250, Byte), Integer))
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle4.Padding = New System.Windows.Forms.Padding(6, 3, 6, 3)
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.colBarangKondisiStok.DefaultCellStyle = DataGridViewCellStyle4
        Me.colBarangKondisiStok.FillWeight = 102.0!
        Me.colBarangKondisiStok.HeaderText = "Kondisi Stok"
        Me.colBarangKondisiStok.MinimumWidth = 90
        Me.colBarangKondisiStok.Name = "colBarangKondisiStok"
        Me.colBarangKondisiStok.ReadOnly = True
        Me.colBarangKondisiStok.Resizable = System.Windows.Forms.DataGridViewTriState.[True]
        '
        'colBarangHargaBeliTerakhir
        '
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle5.Format = "N0"
        DataGridViewCellStyle5.FormatProvider = New System.Globalization.CultureInfo("id-ID")
        DataGridViewCellStyle5.NullValue = "—"
        Me.colBarangHargaBeliTerakhir.DefaultCellStyle = DataGridViewCellStyle5
        Me.colBarangHargaBeliTerakhir.FillWeight = 107.0!
        Me.colBarangHargaBeliTerakhir.HeaderText = "Harga Beli (Rp)"
        Me.colBarangHargaBeliTerakhir.MinimumWidth = 96
        Me.colBarangHargaBeliTerakhir.Name = "colBarangHargaBeliTerakhir"
        Me.colBarangHargaBeliTerakhir.ReadOnly = True
        '
        'colBarangHargaJual
        '
        DataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle6.Format = "N0"
        DataGridViewCellStyle6.FormatProvider = New System.Globalization.CultureInfo("id-ID")
        DataGridViewCellStyle6.NullValue = "—"
        Me.colBarangHargaJual.DefaultCellStyle = DataGridViewCellStyle6
        Me.colBarangHargaJual.FillWeight = 107.0!
        Me.colBarangHargaJual.HeaderText = "Harga Jual (Rp)"
        Me.colBarangHargaJual.MinimumWidth = 96
        Me.colBarangHargaJual.Name = "colBarangHargaJual"
        Me.colBarangHargaJual.ReadOnly = True
        '
        'colBarangStatus
        '
        Me.colBarangStatus.FillWeight = 78.0!
        Me.colBarangStatus.HeaderText = "Status"
        Me.colBarangStatus.MinimumWidth = 74
        Me.colBarangStatus.Name = "colBarangStatus"
        Me.colBarangStatus.ReadOnly = True
        '
        'colBarangUbah
        '
        Me.colBarangUbah.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        DataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle7.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle7.NullValue = Nothing
        DataGridViewCellStyle7.Padding = New System.Windows.Forms.Padding(8, 4, 8, 4)
        DataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.colBarangUbah.DefaultCellStyle = DataGridViewCellStyle7
        Me.colBarangUbah.Description = "Ubah data barang"
        Me.colBarangUbah.HeaderText = "Ubah"
        Me.colBarangUbah.Image = Global.AgriMartv2.My.Resources.Resources.ic_edit_barang
        Me.colBarangUbah.ImageLayout = System.Windows.Forms.DataGridViewImageCellLayout.Zoom
        Me.colBarangUbah.MinimumWidth = 70
        Me.colBarangUbah.Name = "colBarangUbah"
        Me.colBarangUbah.ReadOnly = True
        Me.colBarangUbah.ToolTipText = "Ubah data barang"
        Me.colBarangUbah.Width = 70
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
        Me.pnlFormDataBarang.Location = New System.Drawing.Point(659, 0)
        Me.pnlFormDataBarang.Margin = New System.Windows.Forms.Padding(8, 0, 0, 0)
        Me.pnlFormDataBarang.Name = "pnlFormDataBarang"
        Me.pnlFormDataBarang.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlFormDataBarang.Size = New System.Drawing.Size(372, 640)
        Me.pnlFormDataBarang.TabIndex = 1
        Me.pnlFormDataBarang.Visible = False
        '
        'tlpFormDataBarang
        '
        Me.tlpFormDataBarang.ColumnCount = 1
        Me.tlpFormDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpFormDataBarang.Controls.Add(Me.lblJudulFormBarang, 0, 0)
        Me.tlpFormDataBarang.Controls.Add(Me.lblKodeBarang, 0, 1)
        Me.tlpFormDataBarang.Controls.Add(Me.txtKodeBarang, 0, 2)
        Me.tlpFormDataBarang.Controls.Add(Me.lblNamaBarang, 0, 3)
        Me.tlpFormDataBarang.Controls.Add(Me.txtNamaBarang, 0, 4)
        Me.tlpFormDataBarang.Controls.Add(Me.lblKategoriBarang, 0, 5)
        Me.tlpFormDataBarang.Controls.Add(Me.cmbKategoriBarang, 0, 6)
        Me.tlpFormDataBarang.Controls.Add(Me.lblSatuanBarang, 0, 7)
        Me.tlpFormDataBarang.Controls.Add(Me.txtSatuanBarang, 0, 8)
        Me.tlpFormDataBarang.Controls.Add(Me.lblStokBarang, 0, 9)
        Me.tlpFormDataBarang.Controls.Add(Me.nudStokBarang, 0, 10)
        Me.tlpFormDataBarang.Controls.Add(Me.lblHargaJualBarang, 0, 11)
        Me.tlpFormDataBarang.Controls.Add(Me.txtHargaJualBarang, 0, 12)
        Me.tlpFormDataBarang.Controls.Add(Me.lblStatusBarang, 0, 13)
        Me.tlpFormDataBarang.Controls.Add(Me.cmbStatusBarang, 0, 14)
        Me.tlpFormDataBarang.Controls.Add(Me.tlpTombolDataBarang, 0, 15)
        Me.tlpFormDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpFormDataBarang.Location = New System.Drawing.Point(16, 16)
        Me.tlpFormDataBarang.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpFormDataBarang.Name = "tlpFormDataBarang"
        Me.tlpFormDataBarang.RowCount = 17
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 92.0!))
        Me.tlpFormDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpFormDataBarang.Size = New System.Drawing.Size(340, 608)
        Me.tlpFormDataBarang.TabIndex = 0
        '
        'lblJudulFormBarang
        '
        Me.lblJudulFormBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJudulFormBarang.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulFormBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJudulFormBarang.Location = New System.Drawing.Point(3, 0)
        Me.lblJudulFormBarang.Name = "lblJudulFormBarang"
        Me.lblJudulFormBarang.Size = New System.Drawing.Size(334, 36)
        Me.lblJudulFormBarang.TabIndex = 0
        Me.lblJudulFormBarang.Text = "Identitas dan Harga Jual"
        '
        'lblKodeBarang
        '
        Me.lblKodeBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKodeBarang.Location = New System.Drawing.Point(3, 36)
        Me.lblKodeBarang.Name = "lblKodeBarang"
        Me.lblKodeBarang.Size = New System.Drawing.Size(334, 24)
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
        Me.txtKodeBarang.Size = New System.Drawing.Size(334, 30)
        Me.txtKodeBarang.TabIndex = 0
        '
        'lblNamaBarang
        '
        Me.lblNamaBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNamaBarang.Location = New System.Drawing.Point(3, 94)
        Me.lblNamaBarang.Name = "lblNamaBarang"
        Me.lblNamaBarang.Size = New System.Drawing.Size(334, 24)
        Me.lblNamaBarang.TabIndex = 2
        Me.lblNamaBarang.Text = "Nama Barang"
        '
        'txtNamaBarang
        '
        Me.txtNamaBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtNamaBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtNamaBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtNamaBarang.Location = New System.Drawing.Point(3, 121)
        Me.txtNamaBarang.Name = "txtNamaBarang"
        Me.txtNamaBarang.Size = New System.Drawing.Size(334, 30)
        Me.txtNamaBarang.TabIndex = 1
        '
        'lblKategoriBarang
        '
        Me.lblKategoriBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKategoriBarang.Location = New System.Drawing.Point(3, 152)
        Me.lblKategoriBarang.Name = "lblKategoriBarang"
        Me.lblKategoriBarang.Size = New System.Drawing.Size(334, 24)
        Me.lblKategoriBarang.TabIndex = 3
        Me.lblKategoriBarang.Text = "Kategori Barang"
        '
        'cmbKategoriBarang
        '
        Me.cmbKategoriBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbKategoriBarang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbKategoriBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbKategoriBarang.Location = New System.Drawing.Point(3, 179)
        Me.cmbKategoriBarang.Name = "cmbKategoriBarang"
        Me.cmbKategoriBarang.Size = New System.Drawing.Size(334, 31)
        Me.cmbKategoriBarang.TabIndex = 2
        '
        'lblSatuanBarang
        '
        Me.lblSatuanBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblSatuanBarang.Location = New System.Drawing.Point(3, 210)
        Me.lblSatuanBarang.Name = "lblSatuanBarang"
        Me.lblSatuanBarang.Size = New System.Drawing.Size(334, 24)
        Me.lblSatuanBarang.TabIndex = 4
        Me.lblSatuanBarang.Text = "Satuan Penjualan"
        '
        'txtSatuanBarang
        '
        Me.txtSatuanBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtSatuanBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtSatuanBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtSatuanBarang.Location = New System.Drawing.Point(3, 237)
        Me.txtSatuanBarang.Name = "txtSatuanBarang"
        Me.txtSatuanBarang.Size = New System.Drawing.Size(334, 30)
        Me.txtSatuanBarang.TabIndex = 3
        '
        'lblStokBarang
        '
        Me.lblStokBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblStokBarang.Location = New System.Drawing.Point(3, 268)
        Me.lblStokBarang.Name = "lblStokBarang"
        Me.lblStokBarang.Size = New System.Drawing.Size(334, 24)
        Me.lblStokBarang.TabIndex = 5
        Me.lblStokBarang.Text = "Stok Awal (pendaftaran barang)"
        '
        'nudStokBarang
        '
        Me.nudStokBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.nudStokBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.nudStokBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.nudStokBarang.Location = New System.Drawing.Point(3, 295)
        Me.nudStokBarang.Maximum = New Decimal(New Integer() {1000000, 0, 0, 0})
        Me.nudStokBarang.Name = "nudStokBarang"
        Me.nudStokBarang.Size = New System.Drawing.Size(334, 30)
        Me.nudStokBarang.TabIndex = 4
        Me.nudStokBarang.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.nudStokBarang.ThousandsSeparator = True
        '
        'lblHargaJualBarang
        '
        Me.lblHargaJualBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblHargaJualBarang.Location = New System.Drawing.Point(3, 326)
        Me.lblHargaJualBarang.Name = "lblHargaJualBarang"
        Me.lblHargaJualBarang.Size = New System.Drawing.Size(334, 24)
        Me.lblHargaJualBarang.TabIndex = 5
        Me.lblHargaJualBarang.Text = "Harga Jual per Unit (Rp)"
        '
        'txtHargaJualBarang
        '
        Me.txtHargaJualBarang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.txtHargaJualBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtHargaJualBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtHargaJualBarang.Location = New System.Drawing.Point(3, 353)
        Me.txtHargaJualBarang.Name = "txtHargaJualBarang"
        Me.txtHargaJualBarang.Size = New System.Drawing.Size(334, 30)
        Me.txtHargaJualBarang.TabIndex = 6
        Me.txtHargaJualBarang.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblStatusBarang
        '
        Me.lblStatusBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblStatusBarang.Location = New System.Drawing.Point(3, 384)
        Me.lblStatusBarang.Name = "lblStatusBarang"
        Me.lblStatusBarang.Size = New System.Drawing.Size(334, 24)
        Me.lblStatusBarang.TabIndex = 7
        Me.lblStatusBarang.Text = "Status Barang"
        '
        'cmbStatusBarang
        '
        Me.cmbStatusBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbStatusBarang.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbStatusBarang.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbStatusBarang.Items.AddRange(New Object() {"Aktif", "Nonaktif"})
        Me.cmbStatusBarang.Location = New System.Drawing.Point(3, 411)
        Me.cmbStatusBarang.Name = "cmbStatusBarang"
        Me.cmbStatusBarang.Size = New System.Drawing.Size(334, 31)
        Me.cmbStatusBarang.TabIndex = 7
        '
        'tlpTombolDataBarang
        '
        Me.tlpTombolDataBarang.ColumnCount = 2
        Me.tlpTombolDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpTombolDataBarang.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpTombolDataBarang.Controls.Add(Me.btnUbahBarang, 0, 0)
        Me.tlpTombolDataBarang.Controls.Add(Me.btnHapusBarang, 0, 1)
        Me.tlpTombolDataBarang.Controls.Add(Me.btnBatalBarang, 1, 1)
        Me.tlpTombolDataBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpTombolDataBarang.Location = New System.Drawing.Point(0, 452)
        Me.tlpTombolDataBarang.Margin = New System.Windows.Forms.Padding(0, 10, 0, 0)
        Me.tlpTombolDataBarang.Name = "tlpTombolDataBarang"
        Me.tlpTombolDataBarang.RowCount = 2
        Me.tlpTombolDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpTombolDataBarang.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpTombolDataBarang.Size = New System.Drawing.Size(340, 82)
        Me.tlpTombolDataBarang.TabIndex = 7
        '
        'btnUbahBarang
        '
        Me.btnUbahBarang.BackColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.btnUbahBarang.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnUbahBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnUbahBarang.FlatAppearance.BorderSize = 0
        Me.btnUbahBarang.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(CType(CType(53, Byte), Integer), CType(CType(120, Byte), Integer), CType(CType(75, Byte), Integer))
        Me.btnUbahBarang.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(43, Byte), Integer), CType(CType(106, Byte), Integer), CType(CType(64, Byte), Integer))
        Me.btnUbahBarang.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnUbahBarang.ForeColor = System.Drawing.Color.White
        Me.btnUbahBarang.Location = New System.Drawing.Point(3, 3)
        Me.btnUbahBarang.Name = "btnUbahBarang"
        Me.btnUbahBarang.Size = New System.Drawing.Size(164, 35)
        Me.btnUbahBarang.TabIndex = 1
        Me.btnUbahBarang.Text = "Simpan Perubahan"
        Me.btnUbahBarang.UseVisualStyleBackColor = False
        '
        'btnHapusBarang
        '
        Me.btnHapusBarang.BackColor = System.Drawing.Color.FromArgb(CType(CType(251, Byte), Integer), CType(CType(238, Byte), Integer), CType(CType(235, Byte), Integer))
        Me.btnHapusBarang.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHapusBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnHapusBarang.FlatAppearance.BorderSize = 0
        Me.btnHapusBarang.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(220, Byte), Integer), CType(CType(214, Byte), Integer))
        Me.btnHapusBarang.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnHapusBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(170, Byte), Integer), CType(CType(66, Byte), Integer), CType(CType(49, Byte), Integer))
        Me.btnHapusBarang.Location = New System.Drawing.Point(3, 44)
        Me.btnHapusBarang.Name = "btnHapusBarang"
        Me.btnHapusBarang.Size = New System.Drawing.Size(164, 35)
        Me.btnHapusBarang.TabIndex = 2
        Me.btnHapusBarang.Text = "Hapus Barang"
        Me.btnHapusBarang.UseVisualStyleBackColor = False
        '
        'btnBatalBarang
        '
        Me.btnBatalBarang.BackColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.btnBatalBarang.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBatalBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnBatalBarang.FlatAppearance.BorderSize = 0
        Me.btnBatalBarang.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(221, Byte), Integer), CType(CType(232, Byte), Integer), CType(CType(223, Byte), Integer))
        Me.btnBatalBarang.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBatalBarang.Location = New System.Drawing.Point(173, 44)
        Me.btnBatalBarang.Name = "btnBatalBarang"
        Me.btnBatalBarang.Size = New System.Drawing.Size(164, 35)
        Me.btnBatalBarang.TabIndex = 3
        Me.btnBatalBarang.Text = "Batal"
        Me.btnBatalBarang.UseVisualStyleBackColor = False
        '
        'pnlDashboard
        '
        Me.pnlDashboard.AutoScroll = True
        Me.pnlDashboard.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.pnlDashboard.Controls.Add(Me.tlpDashboard)
        Me.pnlDashboard.Controls.Add(Me.pnlRingkasanStok)
        Me.pnlDashboard.Controls.Add(Me.tlpInformasi)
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
        Me.tlpDashboard.Controls.Add(Me.Panel2, 0, 0)
        Me.tlpDashboard.Controls.Add(Me.pnlKartu, 0, 1)
        Me.tlpDashboard.Controls.Add(Me.pnlPemantauanDashboard, 0, 2)
        Me.tlpDashboard.Controls.Add(Me.pnlRiwayat, 0, 3)
        Me.tlpDashboard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpDashboard.Location = New System.Drawing.Point(24, 18)
        Me.tlpDashboard.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpDashboard.MinimumSize = New System.Drawing.Size(0, 660)
        Me.tlpDashboard.Name = "tlpDashboard"
        Me.tlpDashboard.RowCount = 4
        Me.tlpDashboard.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 72.0!))
        Me.tlpDashboard.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 116.0!))
        Me.tlpDashboard.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 60.0!))
        Me.tlpDashboard.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 40.0!))
        Me.tlpDashboard.Size = New System.Drawing.Size(1052, 696)
        Me.tlpDashboard.TabIndex = 0
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.Transparent
        Me.Panel2.Controls.Add(Me.lblDeskripsiDashboard)
        Me.Panel2.Controls.Add(Me.lblTotalBarang)
        Me.Panel2.Controls.Add(Me.lblTanggal)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Padding = New System.Windows.Forms.Padding(24, 12, 24, 8)
        Me.Panel2.Size = New System.Drawing.Size(1052, 72)
        Me.Panel2.TabIndex = 0
        '
        'lblDeskripsiDashboard
        '
        Me.lblDeskripsiDashboard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblDeskripsiDashboard.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDeskripsiDashboard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblDeskripsiDashboard.Location = New System.Drawing.Point(24, 44)
        Me.lblDeskripsiDashboard.Name = "lblDeskripsiDashboard"
        Me.lblDeskripsiDashboard.Size = New System.Drawing.Size(1004, 20)
        Me.lblDeskripsiDashboard.TabIndex = 1
        Me.lblDeskripsiDashboard.Text = "Overview stok dan status barang anggaran minggu ini."
        '
        'lblTotalBarang
        '
        Me.lblTotalBarang.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblTotalBarang.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblTotalBarang.Location = New System.Drawing.Point(24, 12)
        Me.lblTotalBarang.Name = "lblTotalBarang"
        Me.lblTotalBarang.Size = New System.Drawing.Size(1004, 32)
        Me.lblTotalBarang.TabIndex = 0
        Me.lblTotalBarang.Text = "Ringkasan"
        '
        'lblTanggal
        '
        Me.lblTanggal.Location = New System.Drawing.Point(0, 0)
        Me.lblTanggal.Name = "lblTanggal"
        Me.lblTanggal.Size = New System.Drawing.Size(100, 23)
        Me.lblTanggal.TabIndex = 0
        Me.lblTanggal.Visible = False
        '
        'pnlKartu
        '
        Me.pnlKartu.ColumnCount = 4
        Me.pnlKartu.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 22.0!))
        Me.pnlKartu.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26.0!))
        Me.pnlKartu.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26.0!))
        Me.pnlKartu.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 26.0!))
        Me.pnlKartu.Controls.Add(Me.pnlRingkasanBarang, 0, 0)
        Me.pnlKartu.Controls.Add(Me.pnlRingkasanMenipis, 1, 0)
        Me.pnlKartu.Controls.Add(Me.pnlRingkasanHabis, 2, 0)
        Me.pnlKartu.Controls.Add(Me.pnlRingkasanNonaktif, 3, 0)
        Me.pnlKartu.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKartu.Location = New System.Drawing.Point(0, 72)
        Me.pnlKartu.Margin = New System.Windows.Forms.Padding(0, 0, 0, 12)
        Me.pnlKartu.Name = "pnlKartu"
        Me.pnlKartu.RowCount = 1
        Me.pnlKartu.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlKartu.Size = New System.Drawing.Size(1052, 104)
        Me.pnlKartu.TabIndex = 1
        '
        'pnlRingkasanBarang
        '
        Me.pnlRingkasanBarang.BackColor = System.Drawing.Color.White
        Me.pnlRingkasanBarang.Controls.Add(Me.picIkonBarang)
        Me.pnlRingkasanBarang.Controls.Add(Me.lblJudulTotalBarang)
        Me.pnlRingkasanBarang.Controls.Add(Me.Label1)
        Me.pnlRingkasanBarang.Controls.Add(Me.lblCatatanBarang)
        Me.pnlRingkasanBarang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRingkasanBarang.Location = New System.Drawing.Point(0, 0)
        Me.pnlRingkasanBarang.Margin = New System.Windows.Forms.Padding(0, 0, 6, 0)
        Me.pnlRingkasanBarang.Name = "pnlRingkasanBarang"
        Me.pnlRingkasanBarang.Size = New System.Drawing.Size(225, 104)
        Me.pnlRingkasanBarang.TabIndex = 0
        '
        'picIkonBarang
        '
        Me.picIkonBarang.BackColor = System.Drawing.Color.Transparent
        Me.picIkonBarang.Image = Global.AgriMartv2.My.Resources.Resources.ic_barang_aktif
        Me.picIkonBarang.Location = New System.Drawing.Point(14, 10)
        Me.picIkonBarang.Name = "picIkonBarang"
        Me.picIkonBarang.Size = New System.Drawing.Size(36, 36)
        Me.picIkonBarang.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picIkonBarang.TabIndex = 0
        Me.picIkonBarang.TabStop = False
        '
        'lblJudulTotalBarang
        '
        Me.lblJudulTotalBarang.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblJudulTotalBarang.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblJudulTotalBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJudulTotalBarang.Location = New System.Drawing.Point(58, 10)
        Me.lblJudulTotalBarang.Name = "lblJudulTotalBarang"
        Me.lblJudulTotalBarang.Size = New System.Drawing.Size(178, 24)
        Me.lblJudulTotalBarang.TabIndex = 1
        Me.lblJudulTotalBarang.Text = "Barang Aktif"
        Me.lblJudulTotalBarang.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'Label1
        '
        Me.Label1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label1.Font = New System.Drawing.Font("Segoe UI", 26.0!, System.Drawing.FontStyle.Bold)
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(58, 34)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(178, 44)
        Me.Label1.TabIndex = 2
        Me.Label1.Text = "—"
        Me.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblCatatanBarang
        '
        Me.lblCatatanBarang.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCatatanBarang.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblCatatanBarang.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblCatatanBarang.Location = New System.Drawing.Point(58, 84)
        Me.lblCatatanBarang.Name = "lblCatatanBarang"
        Me.lblCatatanBarang.Size = New System.Drawing.Size(178, 20)
        Me.lblCatatanBarang.TabIndex = 3
        Me.lblCatatanBarang.Text = "Jenis barang berstatus aktif"
        '
        'pnlRingkasanMenipis
        '
        Me.pnlRingkasanMenipis.BackColor = System.Drawing.Color.White
        Me.pnlRingkasanMenipis.Controls.Add(Me.picIkonMenipis)
        Me.pnlRingkasanMenipis.Controls.Add(Me.lblJudulStokMenipis)
        Me.pnlRingkasanMenipis.Controls.Add(Me.lblStokMenipis)
        Me.pnlRingkasanMenipis.Controls.Add(Me.lblCatatanMenipis)
        Me.pnlRingkasanMenipis.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRingkasanMenipis.Location = New System.Drawing.Point(237, 0)
        Me.pnlRingkasanMenipis.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.pnlRingkasanMenipis.Name = "pnlRingkasanMenipis"
        Me.pnlRingkasanMenipis.Size = New System.Drawing.Size(261, 104)
        Me.pnlRingkasanMenipis.TabIndex = 1
        '
        'picIkonMenipis
        '
        Me.picIkonMenipis.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.picIkonMenipis.BackColor = System.Drawing.Color.Transparent
        Me.picIkonMenipis.Image = Global.AgriMartv2.My.Resources.Resources.ic_stok_menipis
        Me.picIkonMenipis.Location = New System.Drawing.Point(274, 10)
        Me.picIkonMenipis.Name = "picIkonMenipis"
        Me.picIkonMenipis.Size = New System.Drawing.Size(32, 32)
        Me.picIkonMenipis.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picIkonMenipis.TabIndex = 0
        Me.picIkonMenipis.TabStop = False
        '
        'lblJudulStokMenipis
        '
        Me.lblJudulStokMenipis.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblJudulStokMenipis.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblJudulStokMenipis.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJudulStokMenipis.Location = New System.Drawing.Point(14, 10)
        Me.lblJudulStokMenipis.Name = "lblJudulStokMenipis"
        Me.lblJudulStokMenipis.Size = New System.Drawing.Size(254, 24)
        Me.lblJudulStokMenipis.TabIndex = 1
        Me.lblJudulStokMenipis.Text = "Stok Menipis"
        Me.lblJudulStokMenipis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblStokMenipis
        '
        Me.lblStokMenipis.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblStokMenipis.Font = New System.Drawing.Font("Segoe UI", 26.0!, System.Drawing.FontStyle.Bold)
        Me.lblStokMenipis.ForeColor = System.Drawing.Color.FromArgb(CType(CType(176, Byte), Integer), CType(CType(112, Byte), Integer), CType(CType(24, Byte), Integer))
        Me.lblStokMenipis.Location = New System.Drawing.Point(14, 34)
        Me.lblStokMenipis.Name = "lblStokMenipis"
        Me.lblStokMenipis.Size = New System.Drawing.Size(294, 44)
        Me.lblStokMenipis.TabIndex = 2
        Me.lblStokMenipis.Text = "—"
        '
        'lblCatatanMenipis
        '
        Me.lblCatatanMenipis.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCatatanMenipis.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblCatatanMenipis.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblCatatanMenipis.Location = New System.Drawing.Point(14, 84)
        Me.lblCatatanMenipis.Name = "lblCatatanMenipis"
        Me.lblCatatanMenipis.Size = New System.Drawing.Size(294, 20)
        Me.lblCatatanMenipis.TabIndex = 3
        Me.lblCatatanMenipis.Text = "Barang aktif, stok 1–10"
        '
        'pnlRingkasanHabis
        '
        Me.pnlRingkasanHabis.BackColor = System.Drawing.Color.White
        Me.pnlRingkasanHabis.Controls.Add(Me.picIkonHabisDashboard)
        Me.pnlRingkasanHabis.Controls.Add(Me.lblJudulHabisDashboard)
        Me.pnlRingkasanHabis.Controls.Add(Me.lblStokHabisDashboard)
        Me.pnlRingkasanHabis.Controls.Add(Me.lblCatatanHabisDashboard)
        Me.pnlRingkasanHabis.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRingkasanHabis.Location = New System.Drawing.Point(510, 0)
        Me.pnlRingkasanHabis.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.pnlRingkasanHabis.Name = "pnlRingkasanHabis"
        Me.pnlRingkasanHabis.Size = New System.Drawing.Size(261, 104)
        Me.pnlRingkasanHabis.TabIndex = 2
        '
        'picIkonHabisDashboard
        '
        Me.picIkonHabisDashboard.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.picIkonHabisDashboard.BackColor = System.Drawing.Color.Transparent
        Me.picIkonHabisDashboard.Image = Global.AgriMartv2.My.Resources.Resources.ic_total_stok
        Me.picIkonHabisDashboard.Location = New System.Drawing.Point(274, 10)
        Me.picIkonHabisDashboard.Name = "picIkonHabisDashboard"
        Me.picIkonHabisDashboard.Size = New System.Drawing.Size(32, 32)
        Me.picIkonHabisDashboard.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picIkonHabisDashboard.TabIndex = 0
        Me.picIkonHabisDashboard.TabStop = False
        '
        'lblJudulHabisDashboard
        '
        Me.lblJudulHabisDashboard.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblJudulHabisDashboard.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblJudulHabisDashboard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJudulHabisDashboard.Location = New System.Drawing.Point(14, 10)
        Me.lblJudulHabisDashboard.Name = "lblJudulHabisDashboard"
        Me.lblJudulHabisDashboard.Size = New System.Drawing.Size(254, 24)
        Me.lblJudulHabisDashboard.TabIndex = 1
        Me.lblJudulHabisDashboard.Text = "Stok Habis"
        Me.lblJudulHabisDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblStokHabisDashboard
        '
        Me.lblStokHabisDashboard.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblStokHabisDashboard.Font = New System.Drawing.Font("Segoe UI", 26.0!, System.Drawing.FontStyle.Bold)
        Me.lblStokHabisDashboard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(56, Byte), Integer), CType(CType(45, Byte), Integer))
        Me.lblStokHabisDashboard.Location = New System.Drawing.Point(14, 34)
        Me.lblStokHabisDashboard.Name = "lblStokHabisDashboard"
        Me.lblStokHabisDashboard.Size = New System.Drawing.Size(294, 44)
        Me.lblStokHabisDashboard.TabIndex = 2
        Me.lblStokHabisDashboard.Text = "—"
        '
        'lblCatatanHabisDashboard
        '
        Me.lblCatatanHabisDashboard.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCatatanHabisDashboard.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblCatatanHabisDashboard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblCatatanHabisDashboard.Location = New System.Drawing.Point(14, 84)
        Me.lblCatatanHabisDashboard.Name = "lblCatatanHabisDashboard"
        Me.lblCatatanHabisDashboard.Size = New System.Drawing.Size(294, 20)
        Me.lblCatatanHabisDashboard.TabIndex = 3
        Me.lblCatatanHabisDashboard.Text = "Barang aktif, stok 0"
        '
        'pnlRingkasanNonaktif
        '
        Me.pnlRingkasanNonaktif.BackColor = System.Drawing.Color.White
        Me.pnlRingkasanNonaktif.Controls.Add(Me.picIkonNonaktifDashboard)
        Me.pnlRingkasanNonaktif.Controls.Add(Me.lblJudulNonaktifDashboard)
        Me.pnlRingkasanNonaktif.Controls.Add(Me.lblBarangNonaktifDashboard)
        Me.pnlRingkasanNonaktif.Controls.Add(Me.lblCatatanNonaktifDashboard)
        Me.pnlRingkasanNonaktif.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRingkasanNonaktif.Location = New System.Drawing.Point(783, 0)
        Me.pnlRingkasanNonaktif.Margin = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.pnlRingkasanNonaktif.Name = "pnlRingkasanNonaktif"
        Me.pnlRingkasanNonaktif.Size = New System.Drawing.Size(269, 104)
        Me.pnlRingkasanNonaktif.TabIndex = 3
        '
        'picIkonNonaktifDashboard
        '
        Me.picIkonNonaktifDashboard.BackColor = System.Drawing.Color.Transparent
        Me.picIkonNonaktifDashboard.Image = Global.AgriMartv2.My.Resources.Resources.ic_barang_aktif
        Me.picIkonNonaktifDashboard.Location = New System.Drawing.Point(14, 10)
        Me.picIkonNonaktifDashboard.Name = "picIkonNonaktifDashboard"
        Me.picIkonNonaktifDashboard.Size = New System.Drawing.Size(36, 36)
        Me.picIkonNonaktifDashboard.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picIkonNonaktifDashboard.TabIndex = 0
        Me.picIkonNonaktifDashboard.TabStop = False
        '
        'lblJudulNonaktifDashboard
        '
        Me.lblJudulNonaktifDashboard.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblJudulNonaktifDashboard.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblJudulNonaktifDashboard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblJudulNonaktifDashboard.Location = New System.Drawing.Point(58, 10)
        Me.lblJudulNonaktifDashboard.Name = "lblJudulNonaktifDashboard"
        Me.lblJudulNonaktifDashboard.Size = New System.Drawing.Size(264, 24)
        Me.lblJudulNonaktifDashboard.TabIndex = 1
        Me.lblJudulNonaktifDashboard.Text = "Barang Nonaktif"
        Me.lblJudulNonaktifDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblBarangNonaktifDashboard
        '
        Me.lblBarangNonaktifDashboard.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblBarangNonaktifDashboard.Font = New System.Drawing.Font("Segoe UI", 26.0!, System.Drawing.FontStyle.Bold)
        Me.lblBarangNonaktifDashboard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblBarangNonaktifDashboard.Location = New System.Drawing.Point(58, 34)
        Me.lblBarangNonaktifDashboard.Name = "lblBarangNonaktifDashboard"
        Me.lblBarangNonaktifDashboard.Size = New System.Drawing.Size(264, 44)
        Me.lblBarangNonaktifDashboard.TabIndex = 2
        Me.lblBarangNonaktifDashboard.Text = "—"
        Me.lblBarangNonaktifDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblCatatanNonaktifDashboard
        '
        Me.lblCatatanNonaktifDashboard.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblCatatanNonaktifDashboard.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblCatatanNonaktifDashboard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblCatatanNonaktifDashboard.Location = New System.Drawing.Point(58, 84)
        Me.lblCatatanNonaktifDashboard.Name = "lblCatatanNonaktifDashboard"
        Me.lblCatatanNonaktifDashboard.Size = New System.Drawing.Size(264, 20)
        Me.lblCatatanNonaktifDashboard.TabIndex = 3
        Me.lblCatatanNonaktifDashboard.Text = "Jenis barang berstatus nonaktif"
        '
        'pnlPemantauanDashboard
        '
        Me.pnlPemantauanDashboard.BackColor = System.Drawing.Color.White
        Me.pnlPemantauanDashboard.Controls.Add(Me.tabPemantauanDashboard)
        Me.pnlPemantauanDashboard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlPemantauanDashboard.Location = New System.Drawing.Point(0, 188)
        Me.pnlPemantauanDashboard.Margin = New System.Windows.Forms.Padding(0, 0, 0, 12)
        Me.pnlPemantauanDashboard.Name = "pnlPemantauanDashboard"
        Me.pnlPemantauanDashboard.Size = New System.Drawing.Size(1052, 292)
        Me.pnlPemantauanDashboard.TabIndex = 2
        '
        'tabPemantauanDashboard
        '
        Me.tabPemantauanDashboard.Controls.Add(Me.tabPerluRestok)
        Me.tabPemantauanDashboard.Controls.Add(Me.tabBarangNonaktif)
        Me.tabPemantauanDashboard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tabPemantauanDashboard.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.tabPemantauanDashboard.Location = New System.Drawing.Point(0, 0)
        Me.tabPemantauanDashboard.Name = "tabPemantauanDashboard"
        Me.tabPemantauanDashboard.SelectedIndex = 0
        Me.tabPemantauanDashboard.Size = New System.Drawing.Size(1052, 292)
        Me.tabPemantauanDashboard.TabIndex = 0
        '
        'tabPerluRestok
        '
        Me.tabPerluRestok.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.tabPerluRestok.Controls.Add(Me.dgvRestokDashboard)
        Me.tabPerluRestok.Controls.Add(Me.lblKeteranganRestokDashboard)
        Me.tabPerluRestok.Location = New System.Drawing.Point(4, 29)
        Me.tabPerluRestok.Name = "tabPerluRestok"
        Me.tabPerluRestok.Padding = New System.Windows.Forms.Padding(8)
        Me.tabPerluRestok.Size = New System.Drawing.Size(1044, 259)
        Me.tabPerluRestok.TabIndex = 0
        Me.tabPerluRestok.Text = "Perlu Restok"
        '
        'dgvRestokDashboard
        '
        Me.dgvRestokDashboard.AllowUserToAddRows = False
        Me.dgvRestokDashboard.AllowUserToDeleteRows = False
        Me.dgvRestokDashboard.AllowUserToResizeRows = False
        Me.dgvRestokDashboard.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRestokDashboard.BackgroundColor = System.Drawing.Color.White
        Me.dgvRestokDashboard.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvRestokDashboard.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvRestokDashboard.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle9.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvRestokDashboard.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle9
        Me.dgvRestokDashboard.ColumnHeadersHeight = 38
        Me.dgvRestokDashboard.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvRestokDashboard.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colRestokKode, Me.colRestokNama, Me.colRestokSatuan, Me.colRestokJumlah, Me.colRestokKondisi, Me.colRestokAksi})
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle11.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle11.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle11.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle11.NullValue = "—"
        DataGridViewCellStyle11.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle11.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvRestokDashboard.DefaultCellStyle = DataGridViewCellStyle11
        Me.dgvRestokDashboard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvRestokDashboard.EnableHeadersVisualStyles = False
        Me.dgvRestokDashboard.GridColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvRestokDashboard.Location = New System.Drawing.Point(8, 42)
        Me.dgvRestokDashboard.MultiSelect = False
        Me.dgvRestokDashboard.Name = "dgvRestokDashboard"
        Me.dgvRestokDashboard.ReadOnly = True
        Me.dgvRestokDashboard.RowHeadersVisible = False
        Me.dgvRestokDashboard.RowHeadersWidth = 51
        Me.dgvRestokDashboard.RowTemplate.Height = 36
        Me.dgvRestokDashboard.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRestokDashboard.Size = New System.Drawing.Size(1028, 209)
        Me.dgvRestokDashboard.TabIndex = 0
        '
        'colRestokKode
        '
        Me.colRestokKode.FillWeight = 85.0!
        Me.colRestokKode.HeaderText = "Kode Barang"
        Me.colRestokKode.MinimumWidth = 80
        Me.colRestokKode.Name = "colRestokKode"
        Me.colRestokKode.ReadOnly = True
        '
        'colRestokNama
        '
        Me.colRestokNama.FillWeight = 180.0!
        Me.colRestokNama.HeaderText = "Nama Barang"
        Me.colRestokNama.MinimumWidth = 160
        Me.colRestokNama.Name = "colRestokNama"
        Me.colRestokNama.ReadOnly = True
        '
        'colRestokSatuan
        '
        Me.colRestokSatuan.FillWeight = 65.0!
        Me.colRestokSatuan.HeaderText = "Satuan"
        Me.colRestokSatuan.MinimumWidth = 65
        Me.colRestokSatuan.Name = "colRestokSatuan"
        Me.colRestokSatuan.ReadOnly = True
        '
        'colRestokJumlah
        '
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle10.Format = "N0"
        Me.colRestokJumlah.DefaultCellStyle = DataGridViewCellStyle10
        Me.colRestokJumlah.FillWeight = 80.0!
        Me.colRestokJumlah.HeaderText = "Stok Saat Ini"
        Me.colRestokJumlah.MinimumWidth = 85
        Me.colRestokJumlah.Name = "colRestokJumlah"
        Me.colRestokJumlah.ReadOnly = True
        '
        'colRestokKondisi
        '
        Me.colRestokKondisi.FillWeight = 95.0!
        Me.colRestokKondisi.HeaderText = "Kondisi"
        Me.colRestokKondisi.MinimumWidth = 85
        Me.colRestokKondisi.Name = "colRestokKondisi"
        Me.colRestokKondisi.ReadOnly = True
        '
        'colRestokAksi
        '
        Me.colRestokAksi.FillWeight = 125.0!
        Me.colRestokAksi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.colRestokAksi.HeaderText = "Aksi"
        Me.colRestokAksi.MinimumWidth = 145
        Me.colRestokAksi.Name = "colRestokAksi"
        Me.colRestokAksi.ReadOnly = True
        Me.colRestokAksi.Text = "Lihat di Data Stok"
        Me.colRestokAksi.UseColumnTextForButtonValue = True
        '
        'lblKeteranganRestokDashboard
        '
        Me.lblKeteranganRestokDashboard.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblKeteranganRestokDashboard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblKeteranganRestokDashboard.Location = New System.Drawing.Point(8, 8)
        Me.lblKeteranganRestokDashboard.Name = "lblKeteranganRestokDashboard"
        Me.lblKeteranganRestokDashboard.Size = New System.Drawing.Size(1028, 34)
        Me.lblKeteranganRestokDashboard.TabIndex = 1
        Me.lblKeteranganRestokDashboard.Text = "Barang aktif saja • Urutkan stok habis, lalu stok menipis terendah."
        '
        'tabBarangNonaktif
        '
        Me.tabBarangNonaktif.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.tabBarangNonaktif.Controls.Add(Me.dgvNonaktifDashboard)
        Me.tabBarangNonaktif.Controls.Add(Me.lblKeteranganNonaktifDashboard)
        Me.tabBarangNonaktif.Location = New System.Drawing.Point(4, 29)
        Me.tabBarangNonaktif.Name = "tabBarangNonaktif"
        Me.tabBarangNonaktif.Padding = New System.Windows.Forms.Padding(8)
        Me.tabBarangNonaktif.Size = New System.Drawing.Size(1044, 259)
        Me.tabBarangNonaktif.TabIndex = 1
        Me.tabBarangNonaktif.Text = "Barang Nonaktif"
        '
        'dgvNonaktifDashboard
        '
        Me.dgvNonaktifDashboard.AllowUserToAddRows = False
        Me.dgvNonaktifDashboard.AllowUserToDeleteRows = False
        Me.dgvNonaktifDashboard.AllowUserToResizeRows = False
        Me.dgvNonaktifDashboard.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvNonaktifDashboard.BackgroundColor = System.Drawing.Color.White
        Me.dgvNonaktifDashboard.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvNonaktifDashboard.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvNonaktifDashboard.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvNonaktifDashboard.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle12
        Me.dgvNonaktifDashboard.ColumnHeadersHeight = 38
        Me.dgvNonaktifDashboard.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvNonaktifDashboard.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colNonaktifKode, Me.colNonaktifNama, Me.colNonaktifKategori, Me.colNonaktifStok, Me.colNonaktifSatuan, Me.colNonaktifAksi})
        DataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle14.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle14.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle14.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle14.NullValue = "—"
        DataGridViewCellStyle14.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle14.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvNonaktifDashboard.DefaultCellStyle = DataGridViewCellStyle14
        Me.dgvNonaktifDashboard.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvNonaktifDashboard.EnableHeadersVisualStyles = False
        Me.dgvNonaktifDashboard.GridColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvNonaktifDashboard.Location = New System.Drawing.Point(8, 42)
        Me.dgvNonaktifDashboard.MultiSelect = False
        Me.dgvNonaktifDashboard.Name = "dgvNonaktifDashboard"
        Me.dgvNonaktifDashboard.ReadOnly = True
        Me.dgvNonaktifDashboard.RowHeadersVisible = False
        Me.dgvNonaktifDashboard.RowHeadersWidth = 51
        Me.dgvNonaktifDashboard.RowTemplate.Height = 36
        Me.dgvNonaktifDashboard.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvNonaktifDashboard.Size = New System.Drawing.Size(1028, 209)
        Me.dgvNonaktifDashboard.TabIndex = 0
        '
        'colNonaktifKode
        '
        Me.colNonaktifKode.FillWeight = 85.0!
        Me.colNonaktifKode.HeaderText = "Kode Barang"
        Me.colNonaktifKode.MinimumWidth = 80
        Me.colNonaktifKode.Name = "colNonaktifKode"
        Me.colNonaktifKode.ReadOnly = True
        '
        'colNonaktifNama
        '
        Me.colNonaktifNama.FillWeight = 165.0!
        Me.colNonaktifNama.HeaderText = "Nama Barang"
        Me.colNonaktifNama.MinimumWidth = 150
        Me.colNonaktifNama.Name = "colNonaktifNama"
        Me.colNonaktifNama.ReadOnly = True
        '
        'colNonaktifKategori
        '
        Me.colNonaktifKategori.FillWeight = 90.0!
        Me.colNonaktifKategori.HeaderText = "Kategori"
        Me.colNonaktifKategori.MinimumWidth = 85
        Me.colNonaktifKategori.Name = "colNonaktifKategori"
        Me.colNonaktifKategori.ReadOnly = True
        '
        'colNonaktifStok
        '
        DataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle13.Format = "N0"
        Me.colNonaktifStok.DefaultCellStyle = DataGridViewCellStyle13
        Me.colNonaktifStok.FillWeight = 75.0!
        Me.colNonaktifStok.HeaderText = "Sisa Stok"
        Me.colNonaktifStok.MinimumWidth = 75
        Me.colNonaktifStok.Name = "colNonaktifStok"
        Me.colNonaktifStok.ReadOnly = True
        '
        'colNonaktifSatuan
        '
        Me.colNonaktifSatuan.FillWeight = 65.0!
        Me.colNonaktifSatuan.HeaderText = "Satuan"
        Me.colNonaktifSatuan.MinimumWidth = 65
        Me.colNonaktifSatuan.Name = "colNonaktifSatuan"
        Me.colNonaktifSatuan.ReadOnly = True
        '
        'colNonaktifAksi
        '
        Me.colNonaktifAksi.FillWeight = 135.0!
        Me.colNonaktifAksi.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.colNonaktifAksi.HeaderText = "Aksi"
        Me.colNonaktifAksi.MinimumWidth = 150
        Me.colNonaktifAksi.Name = "colNonaktifAksi"
        Me.colNonaktifAksi.ReadOnly = True
        Me.colNonaktifAksi.Text = "Lihat di Data Barang"
        Me.colNonaktifAksi.UseColumnTextForButtonValue = True
        '
        'lblKeteranganNonaktifDashboard
        '
        Me.lblKeteranganNonaktifDashboard.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblKeteranganNonaktifDashboard.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        Me.lblKeteranganNonaktifDashboard.Location = New System.Drawing.Point(8, 8)
        Me.lblKeteranganNonaktifDashboard.Name = "lblKeteranganNonaktifDashboard"
        Me.lblKeteranganNonaktifDashboard.Size = New System.Drawing.Size(1028, 34)
        Me.lblKeteranganNonaktifDashboard.TabIndex = 1
        Me.lblKeteranganNonaktifDashboard.Text = "Periksa barang nonaktif yang masih memiliki sisa stok terlebih dahulu."
        '
        'pnlRiwayat
        '
        Me.pnlRiwayat.BackColor = System.Drawing.Color.FromArgb(CType(CType(247, Byte), Integer), CType(CType(250, Byte), Integer), CType(CType(247, Byte), Integer))
        Me.pnlRiwayat.Controls.Add(Me.dgvRiwayatMasuk)
        Me.pnlRiwayat.Controls.Add(Me.lblRiwayat)
        Me.pnlRiwayat.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlRiwayat.Location = New System.Drawing.Point(0, 500)
        Me.pnlRiwayat.Margin = New System.Windows.Forms.Padding(0, 8, 0, 0)
        Me.pnlRiwayat.Name = "pnlRiwayat"
        Me.pnlRiwayat.Size = New System.Drawing.Size(1052, 196)
        Me.pnlRiwayat.TabIndex = 2
        '
        'dgvRiwayatMasuk
        '
        Me.dgvRiwayatMasuk.AllowUserToAddRows = False
        Me.dgvRiwayatMasuk.AllowUserToDeleteRows = False
        Me.dgvRiwayatMasuk.AllowUserToResizeRows = False
        DataGridViewCellStyle15.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.dgvRiwayatMasuk.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle15
        Me.dgvRiwayatMasuk.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRiwayatMasuk.BackgroundColor = System.Drawing.Color.White
        Me.dgvRiwayatMasuk.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvRiwayatMasuk.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvRiwayatMasuk.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle16.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle16.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle16.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle16.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle16.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle16.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle16.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvRiwayatMasuk.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle16
        Me.dgvRiwayatMasuk.ColumnHeadersHeight = 42
        Me.dgvRiwayatMasuk.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvRiwayatMasuk.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colNomorMasuk, Me.colTanggalMasuk, Me.colPetugas, Me.colJumlahBarang, Me.colTotalPembelian})
        DataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle19.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle19.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle19.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle19.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle19.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvRiwayatMasuk.DefaultCellStyle = DataGridViewCellStyle19
        Me.dgvRiwayatMasuk.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvRiwayatMasuk.EnableHeadersVisualStyles = False
        Me.dgvRiwayatMasuk.GridColor = System.Drawing.Color.FromArgb(CType(CType(237, Byte), Integer), CType(CType(242, Byte), Integer), CType(CType(238, Byte), Integer))
        Me.dgvRiwayatMasuk.Location = New System.Drawing.Point(0, 38)
        Me.dgvRiwayatMasuk.MultiSelect = False
        Me.dgvRiwayatMasuk.Name = "dgvRiwayatMasuk"
        Me.dgvRiwayatMasuk.ReadOnly = True
        Me.dgvRiwayatMasuk.RowHeadersVisible = False
        Me.dgvRiwayatMasuk.RowHeadersWidth = 51
        Me.dgvRiwayatMasuk.RowTemplate.Height = 36
        Me.dgvRiwayatMasuk.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvRiwayatMasuk.Size = New System.Drawing.Size(1052, 158)
        Me.dgvRiwayatMasuk.TabIndex = 0
        '
        'colNomorMasuk
        '
        Me.colNomorMasuk.FillWeight = 110.0!
        Me.colNomorMasuk.HeaderText = "Nomor Penerimaan"
        Me.colNomorMasuk.MinimumWidth = 6
        Me.colNomorMasuk.Name = "colNomorMasuk"
        Me.colNomorMasuk.ReadOnly = True
        '
        'colTanggalMasuk
        '
        Me.colTanggalMasuk.FillWeight = 95.0!
        Me.colTanggalMasuk.HeaderText = "Tanggal"
        Me.colTanggalMasuk.MinimumWidth = 6
        Me.colTanggalMasuk.Name = "colTanggalMasuk"
        Me.colTanggalMasuk.ReadOnly = True
        '
        'colPetugas
        '
        Me.colPetugas.FillWeight = 110.0!
        Me.colPetugas.HeaderText = "Petugas"
        Me.colPetugas.MinimumWidth = 6
        Me.colPetugas.Name = "colPetugas"
        Me.colPetugas.ReadOnly = True
        '
        'colJumlahBarang
        '
        DataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colJumlahBarang.DefaultCellStyle = DataGridViewCellStyle17
        Me.colJumlahBarang.FillWeight = 85.0!
        Me.colJumlahBarang.HeaderText = "Jumlah Unit"
        Me.colJumlahBarang.MinimumWidth = 6
        Me.colJumlahBarang.Name = "colJumlahBarang"
        Me.colJumlahBarang.ReadOnly = True
        '
        'colTotalPembelian
        '
        DataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colTotalPembelian.DefaultCellStyle = DataGridViewCellStyle18
        Me.colTotalPembelian.FillWeight = 120.0!
        Me.colTotalPembelian.HeaderText = "Nilai Penerimaan (Rp)"
        Me.colTotalPembelian.MinimumWidth = 6
        Me.colTotalPembelian.Name = "colTotalPembelian"
        Me.colTotalPembelian.ReadOnly = True
        '
        'lblRiwayat
        '
        Me.lblRiwayat.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblRiwayat.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblRiwayat.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblRiwayat.Location = New System.Drawing.Point(0, 0)
        Me.lblRiwayat.Name = "lblRiwayat"
        Me.lblRiwayat.Size = New System.Drawing.Size(1052, 38)
        Me.lblRiwayat.TabIndex = 1
        Me.lblRiwayat.Text = "Riwayat Barang Masuk Terbaru"
        Me.lblRiwayat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlRingkasanStok
        '
        Me.pnlRingkasanStok.Controls.Add(Me.picIkonStok)
        Me.pnlRingkasanStok.Controls.Add(Me.lblJudulTotalStok)
        Me.pnlRingkasanStok.Controls.Add(Me.lblTotalStok)
        Me.pnlRingkasanStok.Controls.Add(Me.lblCatatanStok)
        Me.pnlRingkasanStok.Location = New System.Drawing.Point(0, 0)
        Me.pnlRingkasanStok.Name = "pnlRingkasanStok"
        Me.pnlRingkasanStok.Size = New System.Drawing.Size(200, 100)
        Me.pnlRingkasanStok.TabIndex = 0
        Me.pnlRingkasanStok.Visible = False
        '
        'picIkonStok
        '
        Me.picIkonStok.Location = New System.Drawing.Point(0, 0)
        Me.picIkonStok.Name = "picIkonStok"
        Me.picIkonStok.Size = New System.Drawing.Size(100, 50)
        Me.picIkonStok.TabIndex = 0
        Me.picIkonStok.TabStop = False
        '
        'lblJudulTotalStok
        '
        Me.lblJudulTotalStok.Location = New System.Drawing.Point(0, 0)
        Me.lblJudulTotalStok.Name = "lblJudulTotalStok"
        Me.lblJudulTotalStok.Size = New System.Drawing.Size(100, 23)
        Me.lblJudulTotalStok.TabIndex = 0
        '
        'lblTotalStok
        '
        Me.lblTotalStok.Location = New System.Drawing.Point(0, 0)
        Me.lblTotalStok.Name = "lblTotalStok"
        Me.lblTotalStok.Size = New System.Drawing.Size(100, 23)
        Me.lblTotalStok.TabIndex = 0
        '
        'lblCatatanStok
        '
        Me.lblCatatanStok.Location = New System.Drawing.Point(0, 0)
        Me.lblCatatanStok.Name = "lblCatatanStok"
        Me.lblCatatanStok.Size = New System.Drawing.Size(100, 23)
        Me.lblCatatanStok.TabIndex = 0
        '
        'tlpInformasi
        '
        Me.tlpInformasi.ColumnCount = 2
        Me.tlpInformasi.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpInformasi.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.tlpInformasi.Controls.Add(Me.pnlInfoStok, 0, 0)
        Me.tlpInformasi.Controls.Add(Me.pnlInfoPengelolaan, 1, 0)
        Me.tlpInformasi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpInformasi.Location = New System.Drawing.Point(24, 18)
        Me.tlpInformasi.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpInformasi.Name = "tlpInformasi"
        Me.tlpInformasi.RowCount = 1
        Me.tlpInformasi.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpInformasi.Size = New System.Drawing.Size(1052, 696)
        Me.tlpInformasi.TabIndex = 3
        Me.tlpInformasi.Visible = False
        '
        'pnlInfoStok
        '
        Me.pnlInfoStok.BackColor = System.Drawing.Color.White
        Me.pnlInfoStok.Controls.Add(Me.lblIsiInfoStok)
        Me.pnlInfoStok.Controls.Add(Me.lblJudulInfoStok)
        Me.pnlInfoStok.Controls.Add(Me.picInfoStok)
        Me.pnlInfoStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlInfoStok.Location = New System.Drawing.Point(0, 0)
        Me.pnlInfoStok.Margin = New System.Windows.Forms.Padding(0, 0, 6, 0)
        Me.pnlInfoStok.Name = "pnlInfoStok"
        Me.pnlInfoStok.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlInfoStok.Size = New System.Drawing.Size(520, 696)
        Me.pnlInfoStok.TabIndex = 0
        '
        'lblIsiInfoStok
        '
        Me.lblIsiInfoStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblIsiInfoStok.Location = New System.Drawing.Point(58, 46)
        Me.lblIsiInfoStok.Name = "lblIsiInfoStok"
        Me.lblIsiInfoStok.Size = New System.Drawing.Size(446, 634)
        Me.lblIsiInfoStok.TabIndex = 0
        Me.lblIsiInfoStok.Text = "Periksa barang menipis dan habis melalui menu Data Stok."
        '
        'lblJudulInfoStok
        '
        Me.lblJudulInfoStok.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudulInfoStok.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulInfoStok.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJudulInfoStok.Location = New System.Drawing.Point(58, 16)
        Me.lblJudulInfoStok.Name = "lblJudulInfoStok"
        Me.lblJudulInfoStok.Size = New System.Drawing.Size(446, 30)
        Me.lblJudulInfoStok.TabIndex = 1
        Me.lblJudulInfoStok.Text = "Perhatian Stok"
        '
        'picInfoStok
        '
        Me.picInfoStok.Dock = System.Windows.Forms.DockStyle.Left
        Me.picInfoStok.Image = Global.AgriMartv2.My.Resources.Resources.ic_perhatian_stok
        Me.picInfoStok.Location = New System.Drawing.Point(16, 16)
        Me.picInfoStok.Name = "picInfoStok"
        Me.picInfoStok.Padding = New System.Windows.Forms.Padding(0, 0, 10, 0)
        Me.picInfoStok.Size = New System.Drawing.Size(42, 664)
        Me.picInfoStok.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picInfoStok.TabIndex = 2
        Me.picInfoStok.TabStop = False
        '
        'pnlInfoPengelolaan
        '
        Me.pnlInfoPengelolaan.BackColor = System.Drawing.Color.White
        Me.pnlInfoPengelolaan.Controls.Add(Me.lblIsiInfoPengelolaan)
        Me.pnlInfoPengelolaan.Controls.Add(Me.lblJudulInfoPengelolaan)
        Me.pnlInfoPengelolaan.Controls.Add(Me.picInfoPengelolaan)
        Me.pnlInfoPengelolaan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlInfoPengelolaan.Location = New System.Drawing.Point(532, 0)
        Me.pnlInfoPengelolaan.Margin = New System.Windows.Forms.Padding(6, 0, 0, 0)
        Me.pnlInfoPengelolaan.Name = "pnlInfoPengelolaan"
        Me.pnlInfoPengelolaan.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlInfoPengelolaan.Size = New System.Drawing.Size(520, 696)
        Me.pnlInfoPengelolaan.TabIndex = 1
        '
        'lblIsiInfoPengelolaan
        '
        Me.lblIsiInfoPengelolaan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblIsiInfoPengelolaan.Location = New System.Drawing.Point(58, 46)
        Me.lblIsiInfoPengelolaan.Name = "lblIsiInfoPengelolaan"
        Me.lblIsiInfoPengelolaan.Size = New System.Drawing.Size(446, 634)
        Me.lblIsiInfoPengelolaan.TabIndex = 0
        Me.lblIsiInfoPengelolaan.Text = "Data Barang untuk identitas dan harga jual. Data Stok untuk persediaan serta pene" &
    "rimaan."
        '
        'lblJudulInfoPengelolaan
        '
        Me.lblJudulInfoPengelolaan.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudulInfoPengelolaan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulInfoPengelolaan.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.lblJudulInfoPengelolaan.Location = New System.Drawing.Point(58, 16)
        Me.lblJudulInfoPengelolaan.Name = "lblJudulInfoPengelolaan"
        Me.lblJudulInfoPengelolaan.Size = New System.Drawing.Size(446, 30)
        Me.lblJudulInfoPengelolaan.TabIndex = 1
        Me.lblJudulInfoPengelolaan.Text = "Panduan Pengelolaan"
        '
        'picInfoPengelolaan
        '
        Me.picInfoPengelolaan.Dock = System.Windows.Forms.DockStyle.Left
        Me.picInfoPengelolaan.Image = Global.AgriMartv2.My.Resources.Resources.ic_panduan
        Me.picInfoPengelolaan.Location = New System.Drawing.Point(16, 16)
        Me.picInfoPengelolaan.Name = "picInfoPengelolaan"
        Me.picInfoPengelolaan.Padding = New System.Windows.Forms.Padding(0, 0, 10, 0)
        Me.picInfoPengelolaan.Size = New System.Drawing.Size(42, 664)
        Me.picInfoPengelolaan.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.picInfoPengelolaan.TabIndex = 2
        Me.picInfoPengelolaan.TabStop = False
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
        DataGridViewCellStyle20.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.dgvDetailBarangMasuk.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle20
        Me.dgvDetailBarangMasuk.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDetailBarangMasuk.BackgroundColor = System.Drawing.Color.White
        Me.dgvDetailBarangMasuk.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvDetailBarangMasuk.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvDetailBarangMasuk.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle21.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle21.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle21.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle21.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle21.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle21.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvDetailBarangMasuk.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle21
        Me.dgvDetailBarangMasuk.ColumnHeadersHeight = 52
        Me.dgvDetailBarangMasuk.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDetailBarangMasuk.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colMasukKode, Me.colMasukNama, Me.colMasukJumlah, Me.colMasukHarga, Me.colMasukSubtotal, Me.colMasukHapus})
        DataGridViewCellStyle25.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle25.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle25.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle25.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle25.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle25.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle25.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDetailBarangMasuk.DefaultCellStyle = DataGridViewCellStyle25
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
        DataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colMasukJumlah.DefaultCellStyle = DataGridViewCellStyle22
        Me.colMasukJumlah.FillWeight = 120.0!
        Me.colMasukJumlah.HeaderText = "Jumlah Diterima"
        Me.colMasukJumlah.MinimumWidth = 80
        Me.colMasukJumlah.Name = "colMasukJumlah"
        Me.colMasukJumlah.ReadOnly = True
        '
        'colMasukHarga
        '
        DataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colMasukHarga.DefaultCellStyle = DataGridViewCellStyle23
        Me.colMasukHarga.FillWeight = 140.0!
        Me.colMasukHarga.HeaderText = "Harga Beli (Rp)"
        Me.colMasukHarga.MinimumWidth = 100
        Me.colMasukHarga.Name = "colMasukHarga"
        Me.colMasukHarga.ReadOnly = True
        '
        'colMasukSubtotal
        '
        DataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colMasukSubtotal.DefaultCellStyle = DataGridViewCellStyle24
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
        DataGridViewCellStyle26.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.dgvRiwayatBarangMasuk.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle26
        Me.dgvRiwayatBarangMasuk.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRiwayatBarangMasuk.BackgroundColor = System.Drawing.Color.White
        Me.dgvRiwayatBarangMasuk.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvRiwayatBarangMasuk.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvRiwayatBarangMasuk.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle27.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle27.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle27.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle27.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle27.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle27.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle27.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvRiwayatBarangMasuk.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle27
        Me.dgvRiwayatBarangMasuk.ColumnHeadersHeight = 52
        Me.dgvRiwayatBarangMasuk.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvRiwayatBarangMasuk.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colRiwayatMasukNomor, Me.colRiwayatMasukTanggal, Me.colRiwayatMasukPetugas, Me.colRiwayatMasukTotal})
        DataGridViewCellStyle29.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle29.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle29.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle29.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle29.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle29.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle29.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvRiwayatBarangMasuk.DefaultCellStyle = DataGridViewCellStyle29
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
        DataGridViewCellStyle28.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        Me.colRiwayatMasukTotal.DefaultCellStyle = DataGridViewCellStyle28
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
        DataGridViewCellStyle30.BackColor = System.Drawing.Color.FromArgb(CType(CType(250, Byte), Integer), CType(CType(252, Byte), Integer), CType(CType(250, Byte), Integer))
        Me.dgvDataStok.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle30
        Me.dgvDataStok.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvDataStok.BackgroundColor = System.Drawing.Color.White
        Me.dgvDataStok.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvDataStok.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        Me.dgvDataStok.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None
        DataGridViewCellStyle31.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle31.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle31.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle31.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle31.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle31.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle31.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvDataStok.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle31
        Me.dgvDataStok.ColumnHeadersHeight = 42
        Me.dgvDataStok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvDataStok.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colStokKode, Me.colStokNama, Me.colStokSatuan, Me.colStokJumlah, Me.colStokKondisi, Me.colStokRiwayat})
        DataGridViewCellStyle34.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle34.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle34.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle34.ForeColor = System.Drawing.Color.FromArgb(CType(CType(105, Byte), Integer), CType(CType(124, Byte), Integer), CType(CType(111, Byte), Integer))
        DataGridViewCellStyle34.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(225, Byte), Integer), CType(CType(239, Byte), Integer), CType(CType(228, Byte), Integer))
        DataGridViewCellStyle34.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        DataGridViewCellStyle34.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvDataStok.DefaultCellStyle = DataGridViewCellStyle34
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
        DataGridViewCellStyle32.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle32.Format = "N0"
        Me.colStokJumlah.DefaultCellStyle = DataGridViewCellStyle32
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
        DataGridViewCellStyle33.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle33.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(237, Byte), Integer))
        DataGridViewCellStyle33.ForeColor = System.Drawing.Color.FromArgb(CType(CType(23, Byte), Integer), CType(CType(82, Byte), Integer), CType(CType(44, Byte), Integer))
        Me.colStokRiwayat.DefaultCellStyle = DataGridViewCellStyle33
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
        DataGridViewCellStyle35.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter
        DataGridViewCellStyle35.BackColor = System.Drawing.Color.FromArgb(CType(CType(242, Byte), Integer), CType(CType(248, Byte), Integer), CType(CType(243, Byte), Integer))
        DataGridViewCellStyle35.NullValue = Nothing
        DataGridViewCellStyle35.Padding = New System.Windows.Forms.Padding(8)
        DataGridViewCellStyle35.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(215, Byte), Integer), CType(CType(234, Byte), Integer), CType(CType(220, Byte), Integer))
        Me.DataGridViewImageColumn1.DefaultCellStyle = DataGridViewCellStyle35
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
        Me.pnlDashboard.ResumeLayout(False)
        Me.tlpDashboard.ResumeLayout(False)
        Me.Panel2.ResumeLayout(False)
        Me.pnlKartu.ResumeLayout(False)
        Me.pnlRingkasanBarang.ResumeLayout(False)
        CType(Me.picIkonBarang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlRingkasanMenipis.ResumeLayout(False)
        CType(Me.picIkonMenipis, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlRingkasanHabis.ResumeLayout(False)
        CType(Me.picIkonHabisDashboard, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlRingkasanNonaktif.ResumeLayout(False)
        CType(Me.picIkonNonaktifDashboard, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlPemantauanDashboard.ResumeLayout(False)
        Me.tabPemantauanDashboard.ResumeLayout(False)
        Me.tabPerluRestok.ResumeLayout(False)
        CType(Me.dgvRestokDashboard, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tabBarangNonaktif.ResumeLayout(False)
        CType(Me.dgvNonaktifDashboard, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlRiwayat.ResumeLayout(False)
        CType(Me.dgvRiwayatMasuk, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlRingkasanStok.ResumeLayout(False)
        CType(Me.picIkonStok, System.ComponentModel.ISupportInitialize).EndInit()
        Me.tlpInformasi.ResumeLayout(False)
        Me.pnlInfoStok.ResumeLayout(False)
        CType(Me.picInfoStok, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlInfoPengelolaan.ResumeLayout(False)
        CType(Me.picInfoPengelolaan, System.ComponentModel.ISupportInitialize).EndInit()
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
    Friend WithEvents Panel2 As Panel
    Friend WithEvents lblTotalBarang As Label
    Friend WithEvents lblDeskripsiDashboard As Label
    Friend WithEvents lblTanggal As Label
    Friend WithEvents pnlKartu As TableLayoutPanel
    Friend WithEvents pnlRingkasanBarang As Panel
    Friend WithEvents picIkonBarang As PictureBox
    Friend WithEvents lblJudulTotalBarang As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents lblCatatanBarang As Label
    Friend WithEvents pnlRingkasanStok As Panel
    Friend WithEvents picIkonStok As PictureBox
    Friend WithEvents lblJudulTotalStok As Label
    Friend WithEvents lblTotalStok As Label
    Friend WithEvents lblCatatanStok As Label
    Friend WithEvents pnlRingkasanMenipis As Panel
    Friend WithEvents picIkonMenipis As PictureBox
    Friend WithEvents lblJudulStokMenipis As Label
    Friend WithEvents lblStokMenipis As Label
    Friend WithEvents lblCatatanMenipis As Label
    Friend WithEvents pnlRiwayat As Panel
    Friend WithEvents lblRiwayat As Label
    Friend WithEvents dgvRiwayatMasuk As DataGridView
    Friend WithEvents colNomorMasuk As DataGridViewTextBoxColumn
    Friend WithEvents colTanggalMasuk As DataGridViewTextBoxColumn
    Friend WithEvents colPetugas As DataGridViewTextBoxColumn
    Friend WithEvents colJumlahBarang As DataGridViewTextBoxColumn
    Friend WithEvents colTotalPembelian As DataGridViewTextBoxColumn
    Friend WithEvents tlpInformasi As TableLayoutPanel
    Friend WithEvents pnlInfoStok As Panel
    Friend WithEvents picInfoStok As PictureBox
    Friend WithEvents lblJudulInfoStok As Label
    Friend WithEvents lblIsiInfoStok As Label
    Friend WithEvents pnlInfoPengelolaan As Panel
    Friend WithEvents picInfoPengelolaan As PictureBox
    Friend WithEvents lblJudulInfoPengelolaan As Label
    Friend WithEvents lblIsiInfoPengelolaan As Label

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
    Friend WithEvents lblHargaJualBarang As Label
    Friend WithEvents txtHargaJualBarang As TextBox
    Friend WithEvents lblStatusBarang As Label
    Friend WithEvents cmbStatusBarang As ComboBox
    Friend WithEvents tlpTombolDataBarang As TableLayoutPanel
    Friend WithEvents btnUbahBarang As Button
    Friend WithEvents btnHapusBarang As Button
    Friend WithEvents btnBatalBarang As Button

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
    Friend WithEvents colBarangKode As DataGridViewTextBoxColumn
    Friend WithEvents colBarangNama As DataGridViewTextBoxColumn
    Friend WithEvents colBarangKategori As DataGridViewTextBoxColumn
    Friend WithEvents colBarangSatuan As DataGridViewTextBoxColumn
    Friend WithEvents colBarangHargaBeliTerakhir As DataGridViewTextBoxColumn
    Friend WithEvents colBarangHargaJual As DataGridViewTextBoxColumn
    Friend WithEvents colBarangStok As DataGridViewTextBoxColumn
    Friend WithEvents colBarangStatus As DataGridViewTextBoxColumn
    Friend WithEvents colBarangKondisiStok As DataGridViewTextBoxColumn
    Friend WithEvents colBarangUbah As DataGridViewImageColumn
    Friend WithEvents pnlRingkasanHabis As Panel
    Friend WithEvents picIkonHabisDashboard As PictureBox
    Friend WithEvents lblJudulHabisDashboard As Label
    Friend WithEvents lblStokHabisDashboard As Label
    Friend WithEvents lblCatatanHabisDashboard As Label
    Friend WithEvents pnlRingkasanNonaktif As Panel
    Friend WithEvents picIkonNonaktifDashboard As PictureBox
    Friend WithEvents lblJudulNonaktifDashboard As Label
    Friend WithEvents lblBarangNonaktifDashboard As Label
    Friend WithEvents lblCatatanNonaktifDashboard As Label
    Friend WithEvents pnlPemantauanDashboard As Panel
    Friend WithEvents tabPemantauanDashboard As TabControl
    Friend WithEvents tabPerluRestok As TabPage
    Friend WithEvents tabBarangNonaktif As TabPage
    Friend WithEvents lblKeteranganRestokDashboard As Label
    Friend WithEvents lblKeteranganNonaktifDashboard As Label
    Friend WithEvents dgvRestokDashboard As DataGridView
    Friend WithEvents dgvNonaktifDashboard As DataGridView
    Friend WithEvents colRestokKode As DataGridViewTextBoxColumn
    Friend WithEvents colRestokNama As DataGridViewTextBoxColumn
    Friend WithEvents colRestokSatuan As DataGridViewTextBoxColumn
    Friend WithEvents colRestokJumlah As DataGridViewTextBoxColumn
    Friend WithEvents colRestokKondisi As DataGridViewTextBoxColumn
    Friend WithEvents colRestokAksi As DataGridViewButtonColumn
    Friend WithEvents colNonaktifKode As DataGridViewTextBoxColumn
    Friend WithEvents colNonaktifNama As DataGridViewTextBoxColumn
    Friend WithEvents colNonaktifKategori As DataGridViewTextBoxColumn
    Friend WithEvents colNonaktifStok As DataGridViewTextBoxColumn
    Friend WithEvents colNonaktifSatuan As DataGridViewTextBoxColumn
    Friend WithEvents colNonaktifAksi As DataGridViewButtonColumn
    Friend WithEvents DataGridViewImageColumn1 As DataGridViewImageColumn
End Class