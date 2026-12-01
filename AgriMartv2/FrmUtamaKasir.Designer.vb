Imports System.Drawing
Imports System.Windows.Forms

Namespace AgriMartv2
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmUtamaKasir
        Inherits Form
        Private components As System.ComponentModel.IContainer

        Protected Overrides Sub Dispose(disposing As Boolean)
            Try
                If disposing AndAlso components IsNot Nothing Then components.Dispose()
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            tlpRoot = New TableLayoutPanel()
            pnlAppHeader = New TableLayoutPanel()
            lblLogo = New Label()
            lblBrand = New Label()
            lblUser = New Label()
            pnlTitle = New TableLayoutPanel()
            lblTitle = New Label()
            lblSubtitle = New Label()
            pnlStatus = New TableLayoutPanel()
            lblStatus = New Label()
            lblNamaForm = New Label()
            pnlInfo = New TableLayoutPanel()
            lblNoNota = New Label()
            txtNoNota = New TextBox()
            lblTanggal = New Label()
            txtTanggal = New TextBox()
            lblKasir = New Label()
            txtKasir = New TextBox()
            tlpArea = New TableLayoutPanel()
            tlpMain = New TableLayoutPanel()
            tlpProduk = New TableLayoutPanel()
            tlpProdukTitle = New Label()
            pnlCari = New TableLayoutPanel()
            txtCariBarang = New TextBox()
            cmbKategori = New ComboBox()
            dgvBarang = New DataGridView()
            pnlProdukFooter = New TableLayoutPanel()
            lblTerpilih = New Label()
            pnlTambah = New TableLayoutPanel()
            lblJumlah = New Label()
            numJumlah = New NumericUpDown()
            btnTambahKeranjang = New Button()
            lblHintStok = New Label()
            tlpKeranjang = New TableLayoutPanel()
            tlpKeranjangTitle = New Label()
            lblJenisBarang = New Label()
            dgvKeranjang = New DataGridView()
            pnlAksiKeranjang = New TableLayoutPanel()
            btnUbahJumlah = New Button()
            btnHapusItem = New Button()
            pnlUnit = New TableLayoutPanel()
            lblTotalBarangCaption = New Label()
            lblTotalBarang = New Label()
            pnlTotal = New TableLayoutPanel()
            pnlTotalCaption = New Label()
            lblTotalBelanja = New Label()
            pnlFooterKeranjang = New TableLayoutPanel()
            btnKosongkan = New Button()
            btnCheckout = New Button()
            pnlSidebar = New Panel()
            btnKeluar = New Button()
            btnMenuRiwayat = New Button()
            tlpRoot.SuspendLayout()
            pnlAppHeader.SuspendLayout()
            pnlTitle.SuspendLayout()
            pnlStatus.SuspendLayout()
            pnlInfo.SuspendLayout()
            tlpArea.SuspendLayout()
            tlpMain.SuspendLayout()
            tlpProduk.SuspendLayout()
            pnlCari.SuspendLayout()
            CType(dgvBarang, System.ComponentModel.ISupportInitialize).BeginInit()
            pnlProdukFooter.SuspendLayout()
            pnlTambah.SuspendLayout()
            CType(numJumlah, System.ComponentModel.ISupportInitialize).BeginInit()
            tlpKeranjang.SuspendLayout()
            CType(dgvKeranjang, System.ComponentModel.ISupportInitialize).BeginInit()
            pnlAksiKeranjang.SuspendLayout()
            pnlUnit.SuspendLayout()
            pnlTotal.SuspendLayout()
            pnlFooterKeranjang.SuspendLayout()
            pnlSidebar.SuspendLayout()
            SuspendLayout()
            ' 
            ' tlpRoot
            ' 
            tlpRoot.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpRoot.BackColor = Color.FromArgb(CByte(241), CByte(247), CByte(245))
            tlpRoot.ColumnCount = 1
            tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpRoot.Controls.Add(pnlAppHeader, 0, 0)
            tlpRoot.Controls.Add(pnlTitle, 0, 1)
            tlpRoot.Controls.Add(pnlStatus, 0, 4)
            tlpRoot.Controls.Add(pnlInfo, 0, 2)
            tlpRoot.Controls.Add(tlpArea, 0, 3)
            tlpRoot.Dock = DockStyle.Fill
            tlpRoot.Location = New Point(0, 0)
            tlpRoot.Margin = New Padding(0)
            tlpRoot.Name = "tlpRoot"
            tlpRoot.RowCount = 5
            tlpRoot.RowStyles.Add(New RowStyle())
            tlpRoot.RowStyles.Add(New RowStyle())
            tlpRoot.RowStyles.Add(New RowStyle())
            tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpRoot.RowStyles.Add(New RowStyle())
            tlpRoot.Size = New Size(1280, 760)
            tlpRoot.TabIndex = 0
            ' 
            ' pnlAppHeader
            ' 
            pnlAppHeader.AutoSize = True
            pnlAppHeader.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlAppHeader.BackColor = Color.White
            pnlAppHeader.ColumnCount = 3
            pnlAppHeader.ColumnStyles.Add(New ColumnStyle())
            pnlAppHeader.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            pnlAppHeader.ColumnStyles.Add(New ColumnStyle())
            pnlAppHeader.Controls.Add(lblLogo, 0, 0)
            pnlAppHeader.Controls.Add(lblBrand, 1, 0)
            pnlAppHeader.Controls.Add(lblUser, 2, 0)
            pnlAppHeader.Dock = DockStyle.Fill
            pnlAppHeader.Location = New Point(0, 0)
            pnlAppHeader.Margin = New Padding(0)
            pnlAppHeader.Name = "pnlAppHeader"
            pnlAppHeader.RowCount = 1
            pnlAppHeader.RowStyles.Add(New RowStyle())
            pnlAppHeader.RowStyles.Add(New RowStyle(SizeType.Absolute, 20.0F))
            pnlAppHeader.Size = New Size(1280, 59)
            pnlAppHeader.TabIndex = 0
            ' 
            ' lblLogo
            ' 
            lblLogo.AutoSize = True
            lblLogo.Dock = DockStyle.Fill
            lblLogo.Font = New Font("Segoe UI", 22.0F)
            lblLogo.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblLogo.Location = New Point(6, 6)
            lblLogo.Margin = New Padding(6)
            lblLogo.Name = "lblLogo"
            lblLogo.Padding = New Padding(0, 3, 0, 3)
            lblLogo.Size = New Size(45, 47)
            lblLogo.TabIndex = 0
            lblLogo.Text = "❧"
            lblLogo.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblBrand
            ' 
            lblBrand.AutoSize = True
            lblBrand.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
            lblBrand.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblBrand.Location = New Point(63, 6)
            lblBrand.Margin = New Padding(6)
            lblBrand.Name = "lblBrand"
            lblBrand.Padding = New Padding(0, 3, 0, 3)
            lblBrand.Size = New Size(221, 38)
            lblBrand.TabIndex = 1
            lblBrand.Text = "TOKO PERTANIAN"
            lblBrand.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblUser
            ' 
            lblUser.AutoSize = True
            lblUser.Dock = DockStyle.Fill
            lblUser.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            lblUser.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblUser.Location = New Point(1175, 6)
            lblUser.Margin = New Padding(6)
            lblUser.Name = "lblUser"
            lblUser.Padding = New Padding(0, 3, 0, 3)
            lblUser.Size = New Size(99, 47)
            lblUser.TabIndex = 2
            lblUser.Text = "Kasir: Rasyad"
            lblUser.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' pnlTitle
            ' 
            pnlTitle.AutoSize = True
            pnlTitle.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlTitle.BackColor = Color.FromArgb(CByte(241), CByte(247), CByte(245))
            pnlTitle.ColumnCount = 1
            pnlTitle.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            pnlTitle.Controls.Add(lblTitle, 0, 0)
            pnlTitle.Controls.Add(lblSubtitle, 0, 1)
            pnlTitle.Dock = DockStyle.Fill
            pnlTitle.Location = New Point(0, 59)
            pnlTitle.Margin = New Padding(0)
            pnlTitle.Name = "pnlTitle"
            pnlTitle.RowCount = 2
            pnlTitle.RowStyles.Add(New RowStyle())
            pnlTitle.RowStyles.Add(New RowStyle())
            pnlTitle.RowStyles.Add(New RowStyle(SizeType.Absolute, 20.0F))
            pnlTitle.Size = New Size(1280, 92)
            pnlTitle.TabIndex = 1
            ' 
            ' lblTitle
            ' 
            lblTitle.AutoSize = True
            lblTitle.Dock = DockStyle.Fill
            lblTitle.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
            lblTitle.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblTitle.Location = New Point(6, 6)
            lblTitle.Margin = New Padding(6)
            lblTitle.Name = "lblTitle"
            lblTitle.Padding = New Padding(0, 3, 0, 3)
            lblTitle.Size = New Size(1268, 43)
            lblTitle.TabIndex = 0
            lblTitle.Text = "Form Utama Kasir"
            lblTitle.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblSubtitle
            ' 
            lblSubtitle.AutoSize = True
            lblSubtitle.Dock = DockStyle.Fill
            lblSubtitle.Font = New Font("Segoe UI", 10.0F)
            lblSubtitle.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblSubtitle.Location = New Point(6, 61)
            lblSubtitle.Margin = New Padding(6)
            lblSubtitle.Name = "lblSubtitle"
            lblSubtitle.Padding = New Padding(0, 3, 0, 3)
            lblSubtitle.Size = New Size(1268, 25)
            lblSubtitle.TabIndex = 1
            lblSubtitle.Text = "Pilih barang dan susun keranjang penjualan"
            lblSubtitle.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' pnlStatus
            ' 
            pnlStatus.AutoSize = True
            pnlStatus.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlStatus.BackColor = Color.White
            pnlStatus.ColumnCount = 2
            pnlStatus.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 75.0F))
            pnlStatus.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
            pnlStatus.Controls.Add(lblStatus, 0, 0)
            pnlStatus.Controls.Add(lblNamaForm, 1, 0)
            pnlStatus.Dock = DockStyle.Fill
            pnlStatus.Location = New Point(0, 729)
            pnlStatus.Margin = New Padding(0)
            pnlStatus.Name = "pnlStatus"
            pnlStatus.RowCount = 1
            pnlStatus.RowStyles.Add(New RowStyle())
            pnlStatus.Size = New Size(1280, 31)
            pnlStatus.TabIndex = 2
            ' 
            ' lblStatus
            ' 
            lblStatus.AutoSize = True
            lblStatus.Dock = DockStyle.Fill
            lblStatus.Font = New Font("Segoe UI", 8.0F)
            lblStatus.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblStatus.Location = New Point(6, 6)
            lblStatus.Margin = New Padding(6)
            lblStatus.Name = "lblStatus"
            lblStatus.Padding = New Padding(0, 3, 0, 3)
            lblStatus.Size = New Size(948, 19)
            lblStatus.TabIndex = 0
            lblStatus.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblNamaForm
            ' 
            lblNamaForm.AutoSize = True
            lblNamaForm.Dock = DockStyle.Fill
            lblNamaForm.Font = New Font("Segoe UI", 8.0F)
            lblNamaForm.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblNamaForm.Location = New Point(966, 6)
            lblNamaForm.Margin = New Padding(6)
            lblNamaForm.Name = "lblNamaForm"
            lblNamaForm.Padding = New Padding(0, 3, 0, 3)
            lblNamaForm.Size = New Size(308, 19)
            lblNamaForm.TabIndex = 1
            lblNamaForm.Text = "FrmUtamaKasir"
            lblNamaForm.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' pnlInfo
            ' 
            pnlInfo.AutoSize = True
            pnlInfo.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlInfo.BackColor = Color.White
            pnlInfo.ColumnCount = 6
            pnlInfo.ColumnStyles.Add(New ColumnStyle())
            pnlInfo.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 34.0F))
            pnlInfo.ColumnStyles.Add(New ColumnStyle())
            pnlInfo.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.0F))
            pnlInfo.ColumnStyles.Add(New ColumnStyle())
            pnlInfo.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.0F))
            pnlInfo.Controls.Add(lblNoNota, 0, 0)
            pnlInfo.Controls.Add(txtNoNota, 1, 0)
            pnlInfo.Controls.Add(lblTanggal, 2, 0)
            pnlInfo.Controls.Add(txtTanggal, 3, 0)
            pnlInfo.Controls.Add(lblKasir, 4, 0)
            pnlInfo.Controls.Add(txtKasir, 5, 0)
            pnlInfo.Dock = DockStyle.Fill
            pnlInfo.Location = New Point(0, 151)
            pnlInfo.Margin = New Padding(0)
            pnlInfo.Name = "pnlInfo"
            pnlInfo.RowCount = 1
            pnlInfo.RowStyles.Add(New RowStyle())
            pnlInfo.Size = New Size(1280, 39)
            pnlInfo.TabIndex = 3
            ' 
            ' lblNoNota
            ' 
            lblNoNota.AutoSize = True
            lblNoNota.Dock = DockStyle.Fill
            lblNoNota.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            lblNoNota.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblNoNota.Location = New Point(6, 6)
            lblNoNota.Margin = New Padding(6)
            lblNoNota.Name = "lblNoNota"
            lblNoNota.Padding = New Padding(0, 3, 0, 3)
            lblNoNota.Size = New Size(56, 27)
            lblNoNota.TabIndex = 0
            lblNoNota.Text = "No. Nota"
            lblNoNota.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' txtNoNota
            ' 
            txtNoNota.Dock = DockStyle.Fill
            txtNoNota.Font = New Font("Segoe UI", 9.0F)
            txtNoNota.Location = New Point(74, 8)
            txtNoNota.Margin = New Padding(6, 8, 6, 8)
            txtNoNota.Name = "txtNoNota"
            txtNoNota.ReadOnly = True
            txtNoNota.Size = New Size(363, 23)
            txtNoNota.TabIndex = 1
            txtNoNota.Text = "TRX-20261108-003"
            ' 
            ' lblTanggal
            ' 
            lblTanggal.AutoSize = True
            lblTanggal.Dock = DockStyle.Fill
            lblTanggal.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            lblTanggal.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblTanggal.Location = New Point(449, 6)
            lblTanggal.Margin = New Padding(6)
            lblTanggal.Name = "lblTanggal"
            lblTanggal.Padding = New Padding(0, 3, 0, 3)
            lblTanggal.Size = New Size(49, 27)
            lblTanggal.TabIndex = 2
            lblTanggal.Text = "Tanggal"
            lblTanggal.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' txtTanggal
            ' 
            txtTanggal.Dock = DockStyle.Fill
            txtTanggal.Font = New Font("Segoe UI", 9.0F)
            txtTanggal.Location = New Point(510, 8)
            txtTanggal.Margin = New Padding(6, 8, 6, 8)
            txtTanggal.Name = "txtTanggal"
            txtTanggal.ReadOnly = True
            txtTanggal.Size = New Size(352, 23)
            txtTanggal.TabIndex = 3
            txtTanggal.Text = "08 November 2026"
            ' 
            ' lblKasir
            ' 
            lblKasir.AutoSize = True
            lblKasir.Dock = DockStyle.Fill
            lblKasir.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            lblKasir.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblKasir.Location = New Point(874, 6)
            lblKasir.Margin = New Padding(6)
            lblKasir.Name = "lblKasir"
            lblKasir.Padding = New Padding(0, 3, 0, 3)
            lblKasir.Size = New Size(34, 27)
            lblKasir.TabIndex = 4
            lblKasir.Text = "Kasir"
            lblKasir.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' txtKasir
            ' 
            txtKasir.Dock = DockStyle.Fill
            txtKasir.Font = New Font("Segoe UI", 9.0F)
            txtKasir.Location = New Point(920, 8)
            txtKasir.Margin = New Padding(6, 8, 6, 8)
            txtKasir.Name = "txtKasir"
            txtKasir.ReadOnly = True
            txtKasir.Size = New Size(354, 23)
            txtKasir.TabIndex = 5
            txtKasir.Text = "kasir"
            ' 
            ' tlpArea
            ' 
            tlpArea.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpArea.BackColor = Color.FromArgb(CByte(241), CByte(247), CByte(245))
            tlpArea.ColumnCount = 2
            tlpArea.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 17.8125F))
            tlpArea.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 82.1875F))
            tlpArea.Controls.Add(tlpMain, 1, 0)
            tlpArea.Controls.Add(pnlSidebar, 0, 0)
            tlpArea.Dock = DockStyle.Fill
            tlpArea.Location = New Point(0, 190)
            tlpArea.Margin = New Padding(0)
            tlpArea.Name = "tlpArea"
            tlpArea.RowCount = 1
            tlpArea.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpArea.Size = New Size(1280, 539)
            tlpArea.TabIndex = 4
            ' 
            ' tlpMain
            ' 
            tlpMain.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpMain.BackColor = Color.FromArgb(CByte(241), CByte(247), CByte(245))
            tlpMain.ColumnCount = 2
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 55.0F))
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 45.0F))
            tlpMain.Controls.Add(tlpProduk, 0, 0)
            tlpMain.Controls.Add(tlpKeranjang, 1, 0)
            tlpMain.Dock = DockStyle.Fill
            tlpMain.Location = New Point(228, 0)
            tlpMain.Margin = New Padding(0)
            tlpMain.Name = "tlpMain"
            tlpMain.RowCount = 1
            tlpMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpMain.Size = New Size(1052, 539)
            tlpMain.TabIndex = 1
            ' 
            ' tlpProduk
            ' 
            tlpProduk.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpProduk.BackColor = Color.White
            tlpProduk.ColumnCount = 1
            tlpProduk.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpProduk.Controls.Add(tlpProdukTitle, 0, 0)
            tlpProduk.Controls.Add(pnlCari, 0, 1)
            tlpProduk.Controls.Add(dgvBarang, 0, 2)
            tlpProduk.Controls.Add(pnlProdukFooter, 0, 3)
            tlpProduk.Dock = DockStyle.Fill
            tlpProduk.Location = New Point(0, 0)
            tlpProduk.Margin = New Padding(0)
            tlpProduk.Name = "tlpProduk"
            tlpProduk.RowCount = 4
            tlpProduk.RowStyles.Add(New RowStyle())
            tlpProduk.RowStyles.Add(New RowStyle())
            tlpProduk.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpProduk.RowStyles.Add(New RowStyle())
            tlpProduk.Size = New Size(578, 539)
            tlpProduk.TabIndex = 0
            ' 
            ' tlpProdukTitle
            ' 
            tlpProdukTitle.AutoSize = True
            tlpProdukTitle.BackColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            tlpProdukTitle.Dock = DockStyle.Fill
            tlpProdukTitle.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
            tlpProdukTitle.ForeColor = Color.White
            tlpProdukTitle.Location = New Point(6, 6)
            tlpProdukTitle.Margin = New Padding(6)
            tlpProdukTitle.Name = "tlpProdukTitle"
            tlpProdukTitle.Padding = New Padding(0, 3, 0, 3)
            tlpProdukTitle.Size = New Size(566, 31)
            tlpProdukTitle.TabIndex = 0
            tlpProdukTitle.Text = "Daftar Barang"
            tlpProdukTitle.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' pnlCari
            ' 
            pnlCari.AutoSize = True
            pnlCari.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlCari.BackColor = Color.White
            pnlCari.ColumnCount = 2
            pnlCari.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 65.0F))
            pnlCari.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 35.0F))
            pnlCari.Controls.Add(txtCariBarang, 0, 0)
            pnlCari.Controls.Add(cmbKategori, 1, 0)
            pnlCari.Dock = DockStyle.Fill
            pnlCari.Location = New Point(0, 43)
            pnlCari.Margin = New Padding(0)
            pnlCari.Name = "pnlCari"
            pnlCari.RowCount = 1
            pnlCari.RowStyles.Add(New RowStyle())
            pnlCari.Size = New Size(578, 41)
            pnlCari.TabIndex = 1
            ' 
            ' txtCariBarang
            ' 
            txtCariBarang.Dock = DockStyle.Fill
            txtCariBarang.Font = New Font("Segoe UI", 10.0F)
            txtCariBarang.Location = New Point(6, 8)
            txtCariBarang.Margin = New Padding(6, 8, 6, 8)
            txtCariBarang.Name = "txtCariBarang"
            txtCariBarang.Size = New Size(363, 25)
            txtCariBarang.TabIndex = 0
            ' 
            ' cmbKategori
            ' 
            cmbKategori.Dock = DockStyle.Fill
            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList
            cmbKategori.Font = New Font("Segoe UI", 9.0F)
            cmbKategori.Location = New Point(381, 8)
            cmbKategori.Margin = New Padding(6, 8, 6, 8)
            cmbKategori.Name = "cmbKategori"
            cmbKategori.Size = New Size(191, 23)
            cmbKategori.TabIndex = 1
            ' 
            ' dgvBarang
            ' 
            dgvBarang.AllowUserToAddRows = False
            dgvBarang.AllowUserToDeleteRows = False
            dgvBarang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvBarang.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
            dgvBarang.BackgroundColor = Color.White
            dgvBarang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
            dgvBarang.Dock = DockStyle.Fill
            dgvBarang.Font = New Font("Segoe UI", 9.0F)
            dgvBarang.Location = New Point(6, 90)
            dgvBarang.Margin = New Padding(6)
            dgvBarang.MultiSelect = False
            dgvBarang.Name = "dgvBarang"
            dgvBarang.ReadOnly = True
            dgvBarang.RowHeadersVisible = False
            dgvBarang.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvBarang.Size = New Size(566, 320)
            dgvBarang.TabIndex = 2
            ' 
            ' pnlProdukFooter
            ' 
            pnlProdukFooter.AutoSize = True
            pnlProdukFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlProdukFooter.BackColor = Color.White
            pnlProdukFooter.ColumnCount = 1
            pnlProdukFooter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            pnlProdukFooter.Controls.Add(lblTerpilih, 0, 0)
            pnlProdukFooter.Controls.Add(pnlTambah, 0, 1)
            pnlProdukFooter.Controls.Add(lblHintStok, 0, 2)
            pnlProdukFooter.Dock = DockStyle.Fill
            pnlProdukFooter.Location = New Point(0, 416)
            pnlProdukFooter.Margin = New Padding(0)
            pnlProdukFooter.Name = "pnlProdukFooter"
            pnlProdukFooter.RowCount = 3
            pnlProdukFooter.RowStyles.Add(New RowStyle())
            pnlProdukFooter.RowStyles.Add(New RowStyle())
            pnlProdukFooter.RowStyles.Add(New RowStyle())
            pnlProdukFooter.Size = New Size(578, 123)
            pnlProdukFooter.TabIndex = 3
            ' 
            ' lblTerpilih
            ' 
            lblTerpilih.AutoSize = True
            lblTerpilih.Dock = DockStyle.Fill
            lblTerpilih.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            lblTerpilih.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblTerpilih.Location = New Point(6, 6)
            lblTerpilih.Margin = New Padding(6)
            lblTerpilih.Name = "lblTerpilih"
            lblTerpilih.Padding = New Padding(0, 3, 0, 3)
            lblTerpilih.Size = New Size(566, 25)
            lblTerpilih.TabIndex = 0
            lblTerpilih.Text = "Terpilih: Pupuk Urea 50 kg"
            lblTerpilih.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' pnlTambah
            ' 
            pnlTambah.AutoSize = True
            pnlTambah.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlTambah.BackColor = Color.White
            pnlTambah.ColumnCount = 3
            pnlTambah.ColumnStyles.Add(New ColumnStyle())
            pnlTambah.ColumnStyles.Add(New ColumnStyle())
            pnlTambah.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            pnlTambah.Controls.Add(lblJumlah, 0, 0)
            pnlTambah.Controls.Add(numJumlah, 1, 0)
            pnlTambah.Controls.Add(btnTambahKeranjang, 2, 0)
            pnlTambah.Dock = DockStyle.Fill
            pnlTambah.Location = New Point(0, 37)
            pnlTambah.Margin = New Padding(0)
            pnlTambah.Name = "pnlTambah"
            pnlTambah.RowCount = 1
            pnlTambah.RowStyles.Add(New RowStyle())
            pnlTambah.Size = New Size(578, 55)
            pnlTambah.TabIndex = 1
            ' 
            ' lblJumlah
            ' 
            lblJumlah.AutoSize = True
            lblJumlah.Dock = DockStyle.Fill
            lblJumlah.Font = New Font("Segoe UI", 10.0F)
            lblJumlah.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblJumlah.Location = New Point(6, 6)
            lblJumlah.Margin = New Padding(6)
            lblJumlah.Name = "lblJumlah"
            lblJumlah.Padding = New Padding(0, 3, 0, 3)
            lblJumlah.Size = New Size(52, 43)
            lblJumlah.TabIndex = 0
            lblJumlah.Text = "Jumlah"
            lblJumlah.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' numJumlah
            ' 
            numJumlah.Dock = DockStyle.Fill
            numJumlah.Font = New Font("Segoe UI", 10.0F)
            numJumlah.Location = New Point(70, 8)
            numJumlah.Margin = New Padding(6, 8, 6, 8)
            numJumlah.Maximum = New Decimal(New Integer() {99999, 0, 0, 0})
            numJumlah.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            numJumlah.MinimumSize = New Size(64, 0)
            numJumlah.Name = "numJumlah"
            numJumlah.Size = New Size(120, 25)
            numJumlah.TabIndex = 1
            numJumlah.Value = New Decimal(New Integer() {2, 0, 0, 0})
            ' 
            ' btnTambahKeranjang
            ' 
            btnTambahKeranjang.AutoSize = True
            btnTambahKeranjang.AutoSizeMode = AutoSizeMode.GrowAndShrink
            btnTambahKeranjang.BackColor = Color.FromArgb(CByte(0), CByte(137), CByte(69))
            btnTambahKeranjang.Dock = DockStyle.Fill
            btnTambahKeranjang.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            btnTambahKeranjang.FlatStyle = FlatStyle.Flat
            btnTambahKeranjang.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            btnTambahKeranjang.ForeColor = Color.White
            btnTambahKeranjang.Location = New Point(202, 6)
            btnTambahKeranjang.Margin = New Padding(6)
            btnTambahKeranjang.MinimumSize = New Size(0, 36)
            btnTambahKeranjang.Name = "btnTambahKeranjang"
            btnTambahKeranjang.Padding = New Padding(8, 6, 8, 6)
            btnTambahKeranjang.Size = New Size(370, 43)
            btnTambahKeranjang.TabIndex = 2
            btnTambahKeranjang.Text = "Tambah ke Keranjang"
            btnTambahKeranjang.UseMnemonic = False
            btnTambahKeranjang.UseVisualStyleBackColor = False
            ' 
            ' lblHintStok
            ' 
            lblHintStok.AutoSize = True
            lblHintStok.Dock = DockStyle.Fill
            lblHintStok.Font = New Font("Segoe UI", 8.0F)
            lblHintStok.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblHintStok.Location = New Point(6, 98)
            lblHintStok.Margin = New Padding(6)
            lblHintStok.Name = "lblHintStok"
            lblHintStok.Padding = New Padding(0, 3, 0, 3)
            lblHintStok.Size = New Size(566, 19)
            lblHintStok.TabIndex = 2
            lblHintStok.Text = "Jumlah pembelian tidak boleh melebihi stok."
            lblHintStok.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' tlpKeranjang
            ' 
            tlpKeranjang.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpKeranjang.BackColor = Color.White
            tlpKeranjang.ColumnCount = 1
            tlpKeranjang.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpKeranjang.Controls.Add(tlpKeranjangTitle, 0, 0)
            tlpKeranjang.Controls.Add(lblJenisBarang, 0, 1)
            tlpKeranjang.Controls.Add(dgvKeranjang, 0, 2)
            tlpKeranjang.Controls.Add(pnlAksiKeranjang, 0, 3)
            tlpKeranjang.Controls.Add(pnlUnit, 0, 4)
            tlpKeranjang.Controls.Add(pnlTotal, 0, 5)
            tlpKeranjang.Controls.Add(pnlFooterKeranjang, 0, 6)
            tlpKeranjang.Dock = DockStyle.Fill
            tlpKeranjang.Location = New Point(578, 0)
            tlpKeranjang.Margin = New Padding(0)
            tlpKeranjang.Name = "tlpKeranjang"
            tlpKeranjang.RowCount = 7
            tlpKeranjang.RowStyles.Add(New RowStyle())
            tlpKeranjang.RowStyles.Add(New RowStyle())
            tlpKeranjang.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpKeranjang.RowStyles.Add(New RowStyle())
            tlpKeranjang.RowStyles.Add(New RowStyle())
            tlpKeranjang.RowStyles.Add(New RowStyle())
            tlpKeranjang.RowStyles.Add(New RowStyle())
            tlpKeranjang.Size = New Size(474, 539)
            tlpKeranjang.TabIndex = 1
            ' 
            ' tlpKeranjangTitle
            ' 
            tlpKeranjangTitle.AutoSize = True
            tlpKeranjangTitle.BackColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            tlpKeranjangTitle.Dock = DockStyle.Fill
            tlpKeranjangTitle.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
            tlpKeranjangTitle.ForeColor = Color.White
            tlpKeranjangTitle.Location = New Point(6, 6)
            tlpKeranjangTitle.Margin = New Padding(6)
            tlpKeranjangTitle.Name = "tlpKeranjangTitle"
            tlpKeranjangTitle.Padding = New Padding(0, 3, 0, 3)
            tlpKeranjangTitle.Size = New Size(462, 31)
            tlpKeranjangTitle.TabIndex = 0
            tlpKeranjangTitle.Text = "Keranjang"
            tlpKeranjangTitle.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblJenisBarang
            ' 
            lblJenisBarang.AutoSize = True
            lblJenisBarang.Dock = DockStyle.Fill
            lblJenisBarang.Font = New Font("Segoe UI", 9.0F)
            lblJenisBarang.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblJenisBarang.Location = New Point(6, 49)
            lblJenisBarang.Margin = New Padding(6)
            lblJenisBarang.Name = "lblJenisBarang"
            lblJenisBarang.Padding = New Padding(0, 3, 0, 3)
            lblJenisBarang.Size = New Size(462, 21)
            lblJenisBarang.TabIndex = 1
            lblJenisBarang.Text = "3 jenis barang"
            lblJenisBarang.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' dgvKeranjang
            ' 
            dgvKeranjang.AllowUserToAddRows = False
            dgvKeranjang.AllowUserToDeleteRows = False
            dgvKeranjang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvKeranjang.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
            dgvKeranjang.BackgroundColor = Color.White
            dgvKeranjang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
            dgvKeranjang.Dock = DockStyle.Fill
            dgvKeranjang.Font = New Font("Segoe UI", 9.0F)
            dgvKeranjang.Location = New Point(6, 82)
            dgvKeranjang.Margin = New Padding(6)
            dgvKeranjang.MultiSelect = False
            dgvKeranjang.Name = "dgvKeranjang"
            dgvKeranjang.ReadOnly = True
            dgvKeranjang.RowHeadersVisible = False
            dgvKeranjang.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvKeranjang.Size = New Size(462, 249)
            dgvKeranjang.TabIndex = 2
            ' 
            ' pnlAksiKeranjang
            ' 
            pnlAksiKeranjang.AutoSize = True
            pnlAksiKeranjang.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlAksiKeranjang.BackColor = Color.White
            pnlAksiKeranjang.ColumnCount = 2
            pnlAksiKeranjang.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
            pnlAksiKeranjang.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
            pnlAksiKeranjang.Controls.Add(btnUbahJumlah, 0, 0)
            pnlAksiKeranjang.Controls.Add(btnHapusItem, 1, 0)
            pnlAksiKeranjang.Dock = DockStyle.Fill
            pnlAksiKeranjang.Location = New Point(0, 337)
            pnlAksiKeranjang.Margin = New Padding(0)
            pnlAksiKeranjang.Name = "pnlAksiKeranjang"
            pnlAksiKeranjang.RowCount = 1
            pnlAksiKeranjang.RowStyles.Add(New RowStyle())
            pnlAksiKeranjang.Size = New Size(474, 55)
            pnlAksiKeranjang.TabIndex = 3
            ' 
            ' btnUbahJumlah
            ' 
            btnUbahJumlah.AutoSize = True
            btnUbahJumlah.AutoSizeMode = AutoSizeMode.GrowAndShrink
            btnUbahJumlah.BackColor = Color.White
            btnUbahJumlah.Dock = DockStyle.Fill
            btnUbahJumlah.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            btnUbahJumlah.FlatStyle = FlatStyle.Flat
            btnUbahJumlah.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            btnUbahJumlah.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            btnUbahJumlah.Location = New Point(6, 6)
            btnUbahJumlah.Margin = New Padding(6)
            btnUbahJumlah.MinimumSize = New Size(0, 36)
            btnUbahJumlah.Name = "btnUbahJumlah"
            btnUbahJumlah.Padding = New Padding(8, 6, 8, 6)
            btnUbahJumlah.Size = New Size(225, 43)
            btnUbahJumlah.TabIndex = 0
            btnUbahJumlah.Text = "Ubah Jumlah"
            btnUbahJumlah.UseMnemonic = False
            btnUbahJumlah.UseVisualStyleBackColor = False
            ' 
            ' btnHapusItem
            ' 
            btnHapusItem.AutoSize = True
            btnHapusItem.AutoSizeMode = AutoSizeMode.GrowAndShrink
            btnHapusItem.BackColor = Color.White
            btnHapusItem.Dock = DockStyle.Fill
            btnHapusItem.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            btnHapusItem.FlatStyle = FlatStyle.Flat
            btnHapusItem.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            btnHapusItem.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            btnHapusItem.Location = New Point(243, 6)
            btnHapusItem.Margin = New Padding(6)
            btnHapusItem.MinimumSize = New Size(0, 36)
            btnHapusItem.Name = "btnHapusItem"
            btnHapusItem.Padding = New Padding(8, 6, 8, 6)
            btnHapusItem.Size = New Size(225, 43)
            btnHapusItem.TabIndex = 1
            btnHapusItem.Text = "Hapus Item"
            btnHapusItem.UseMnemonic = False
            btnHapusItem.UseVisualStyleBackColor = False
            ' 
            ' pnlUnit
            ' 
            pnlUnit.AutoSize = True
            pnlUnit.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlUnit.BackColor = Color.White
            pnlUnit.ColumnCount = 2
            pnlUnit.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 75.0F))
            pnlUnit.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 25.0F))
            pnlUnit.Controls.Add(lblTotalBarangCaption, 0, 0)
            pnlUnit.Controls.Add(lblTotalBarang, 1, 0)
            pnlUnit.Dock = DockStyle.Fill
            pnlUnit.Location = New Point(0, 392)
            pnlUnit.Margin = New Padding(0)
            pnlUnit.Name = "pnlUnit"
            pnlUnit.RowCount = 1
            pnlUnit.RowStyles.Add(New RowStyle())
            pnlUnit.Size = New Size(474, 37)
            pnlUnit.TabIndex = 4
            ' 
            ' lblTotalBarangCaption
            ' 
            lblTotalBarangCaption.AutoSize = True
            lblTotalBarangCaption.Dock = DockStyle.Fill
            lblTotalBarangCaption.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            lblTotalBarangCaption.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblTotalBarangCaption.Location = New Point(6, 6)
            lblTotalBarangCaption.Margin = New Padding(6)
            lblTotalBarangCaption.Name = "lblTotalBarangCaption"
            lblTotalBarangCaption.Padding = New Padding(0, 3, 0, 3)
            lblTotalBarangCaption.Size = New Size(343, 25)
            lblTotalBarangCaption.TabIndex = 0
            lblTotalBarangCaption.Text = "Total Barang"
            lblTotalBarangCaption.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblTotalBarang
            ' 
            lblTotalBarang.AutoSize = True
            lblTotalBarang.Dock = DockStyle.Fill
            lblTotalBarang.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            lblTotalBarang.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblTotalBarang.Location = New Point(361, 6)
            lblTotalBarang.Margin = New Padding(6)
            lblTotalBarang.Name = "lblTotalBarang"
            lblTotalBarang.Padding = New Padding(0, 3, 0, 3)
            lblTotalBarang.Size = New Size(107, 25)
            lblTotalBarang.TabIndex = 1
            lblTotalBarang.Text = "4"
            lblTotalBarang.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' pnlTotal
            ' 
            pnlTotal.AutoSize = True
            pnlTotal.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlTotal.BackColor = Color.FromArgb(CByte(241), CByte(247), CByte(245))
            pnlTotal.ColumnCount = 2
            pnlTotal.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 40.0F))
            pnlTotal.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 60.0F))
            pnlTotal.Controls.Add(pnlTotalCaption, 0, 0)
            pnlTotal.Controls.Add(lblTotalBelanja, 1, 0)
            pnlTotal.Dock = DockStyle.Fill
            pnlTotal.Location = New Point(0, 429)
            pnlTotal.Margin = New Padding(0)
            pnlTotal.Name = "pnlTotal"
            pnlTotal.RowCount = 1
            pnlTotal.RowStyles.Add(New RowStyle())
            pnlTotal.Size = New Size(474, 55)
            pnlTotal.TabIndex = 5
            ' 
            ' pnlTotalCaption
            ' 
            pnlTotalCaption.AutoSize = True
            pnlTotalCaption.Dock = DockStyle.Fill
            pnlTotalCaption.Font = New Font("Segoe UI", 12.0F, FontStyle.Bold)
            pnlTotalCaption.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            pnlTotalCaption.Location = New Point(6, 6)
            pnlTotalCaption.Margin = New Padding(6)
            pnlTotalCaption.Name = "pnlTotalCaption"
            pnlTotalCaption.Padding = New Padding(0, 3, 0, 3)
            pnlTotalCaption.Size = New Size(177, 43)
            pnlTotalCaption.TabIndex = 0
            pnlTotalCaption.Text = "Total Belanja"
            pnlTotalCaption.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblTotalBelanja
            ' 
            lblTotalBelanja.AutoSize = True
            lblTotalBelanja.Dock = DockStyle.Fill
            lblTotalBelanja.Font = New Font("Segoe UI", 20.0F, FontStyle.Bold)
            lblTotalBelanja.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblTotalBelanja.Location = New Point(195, 6)
            lblTotalBelanja.Margin = New Padding(6)
            lblTotalBelanja.Name = "lblTotalBelanja"
            lblTotalBelanja.Padding = New Padding(0, 3, 0, 3)
            lblTotalBelanja.Size = New Size(273, 43)
            lblTotalBelanja.TabIndex = 1
            lblTotalBelanja.Text = "Rp755.000"
            lblTotalBelanja.TextAlign = ContentAlignment.MiddleRight
            ' 
            ' pnlFooterKeranjang
            ' 
            pnlFooterKeranjang.AutoSize = True
            pnlFooterKeranjang.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlFooterKeranjang.BackColor = Color.White
            pnlFooterKeranjang.ColumnCount = 2
            pnlFooterKeranjang.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 30.0F))
            pnlFooterKeranjang.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 70.0F))
            pnlFooterKeranjang.Controls.Add(btnKosongkan, 0, 0)
            pnlFooterKeranjang.Controls.Add(btnCheckout, 1, 0)
            pnlFooterKeranjang.Dock = DockStyle.Fill
            pnlFooterKeranjang.Location = New Point(0, 484)
            pnlFooterKeranjang.Margin = New Padding(0)
            pnlFooterKeranjang.Name = "pnlFooterKeranjang"
            pnlFooterKeranjang.RowCount = 1
            pnlFooterKeranjang.RowStyles.Add(New RowStyle())
            pnlFooterKeranjang.Size = New Size(474, 55)
            pnlFooterKeranjang.TabIndex = 6
            ' 
            ' btnKosongkan
            ' 
            btnKosongkan.AutoSize = True
            btnKosongkan.AutoSizeMode = AutoSizeMode.GrowAndShrink
            btnKosongkan.BackColor = Color.White
            btnKosongkan.Dock = DockStyle.Fill
            btnKosongkan.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            btnKosongkan.FlatStyle = FlatStyle.Flat
            btnKosongkan.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            btnKosongkan.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            btnKosongkan.Location = New Point(6, 6)
            btnKosongkan.Margin = New Padding(6)
            btnKosongkan.MinimumSize = New Size(0, 36)
            btnKosongkan.Name = "btnKosongkan"
            btnKosongkan.Padding = New Padding(8, 6, 8, 6)
            btnKosongkan.Size = New Size(130, 43)
            btnKosongkan.TabIndex = 0
            btnKosongkan.Text = "Kosongkan"
            btnKosongkan.UseMnemonic = False
            btnKosongkan.UseVisualStyleBackColor = False
            ' 
            ' btnCheckout
            ' 
            btnCheckout.AutoSize = True
            btnCheckout.AutoSizeMode = AutoSizeMode.GrowAndShrink
            btnCheckout.BackColor = Color.FromArgb(CByte(0), CByte(137), CByte(69))
            btnCheckout.Dock = DockStyle.Fill
            btnCheckout.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            btnCheckout.FlatStyle = FlatStyle.Flat
            btnCheckout.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            btnCheckout.ForeColor = Color.White
            btnCheckout.Location = New Point(148, 6)
            btnCheckout.Margin = New Padding(6)
            btnCheckout.MinimumSize = New Size(0, 36)
            btnCheckout.Name = "btnCheckout"
            btnCheckout.Padding = New Padding(8, 6, 8, 6)
            btnCheckout.Size = New Size(320, 43)
            btnCheckout.TabIndex = 1
            btnCheckout.Text = "Lanjut Pembayaran"
            btnCheckout.UseMnemonic = False
            btnCheckout.UseVisualStyleBackColor = False
            ' 
            ' pnlSidebar
            ' 
            pnlSidebar.Controls.Add(btnKeluar)
            pnlSidebar.Controls.Add(btnMenuRiwayat)
            pnlSidebar.Location = New Point(3, 3)
            pnlSidebar.Name = "pnlSidebar"
            pnlSidebar.Size = New Size(222, 533)
            pnlSidebar.TabIndex = 2
            ' 
            ' btnKeluar
            ' 
            btnKeluar.BackColor = Color.Red
            btnKeluar.Dock = DockStyle.Bottom
            btnKeluar.Font = New Font("Segoe UI", 10.0F)
            btnKeluar.ForeColor = Color.White
            btnKeluar.Location = New Point(0, 481)
            btnKeluar.Name = "btnKeluar"
            btnKeluar.Size = New Size(222, 52)
            btnKeluar.TabIndex = 1
            btnKeluar.Text = "Keluar"
            btnKeluar.UseVisualStyleBackColor = False
            ' 
            ' btnMenuRiwayat
            ' 
            btnMenuRiwayat.BackColor = Color.FromArgb(CByte(0), CByte(137), CByte(69))
            btnMenuRiwayat.Dock = DockStyle.Top
            btnMenuRiwayat.Font = New Font("Segoe UI", 10.0F)
            btnMenuRiwayat.ForeColor = Color.White
            btnMenuRiwayat.Location = New Point(0, 0)
            btnMenuRiwayat.Name = "btnMenuRiwayat"
            btnMenuRiwayat.Size = New Size(222, 54)
            btnMenuRiwayat.TabIndex = 0
            btnMenuRiwayat.Text = vbTab & "Riwayat Penjualan"
            btnMenuRiwayat.UseVisualStyleBackColor = False
            ' 
            ' FrmUtamaKasir
            ' 
            AutoScaleDimensions = New SizeF(96.0F, 96.0F)
            AutoScaleMode = AutoScaleMode.Dpi
            ClientSize = New Size(1280, 760)
            Controls.Add(tlpRoot)
            Font = New Font("Segoe UI", 9.0F)
            MinimumSize = New Size(800, 500)
            Name = "FrmUtamaKasir"
            StartPosition = FormStartPosition.CenterScreen
            Text = "Form Utama Kasir - Toko Pertanian"
            WindowState = FormWindowState.Maximized
            tlpRoot.ResumeLayout(False)
            tlpRoot.PerformLayout()
            pnlAppHeader.ResumeLayout(False)
            pnlAppHeader.PerformLayout()
            pnlTitle.ResumeLayout(False)
            pnlTitle.PerformLayout()
            pnlStatus.ResumeLayout(False)
            pnlStatus.PerformLayout()
            pnlInfo.ResumeLayout(False)
            pnlInfo.PerformLayout()
            tlpArea.ResumeLayout(False)
            tlpMain.ResumeLayout(False)
            tlpProduk.ResumeLayout(False)
            tlpProduk.PerformLayout()
            pnlCari.ResumeLayout(False)
            pnlCari.PerformLayout()
            CType(dgvBarang, System.ComponentModel.ISupportInitialize).EndInit()
            pnlProdukFooter.ResumeLayout(False)
            pnlProdukFooter.PerformLayout()
            pnlTambah.ResumeLayout(False)
            pnlTambah.PerformLayout()
            CType(numJumlah, System.ComponentModel.ISupportInitialize).EndInit()
            tlpKeranjang.ResumeLayout(False)
            tlpKeranjang.PerformLayout()
            CType(dgvKeranjang, System.ComponentModel.ISupportInitialize).EndInit()
            pnlAksiKeranjang.ResumeLayout(False)
            pnlAksiKeranjang.PerformLayout()
            pnlUnit.ResumeLayout(False)
            pnlUnit.PerformLayout()
            pnlTotal.ResumeLayout(False)
            pnlTotal.PerformLayout()
            pnlFooterKeranjang.ResumeLayout(False)
            pnlFooterKeranjang.PerformLayout()
            pnlSidebar.ResumeLayout(False)
            ResumeLayout(False)
        End Sub

        Friend WithEvents tlpRoot As TableLayoutPanel
        Friend WithEvents pnlAppHeader As TableLayoutPanel
        Friend WithEvents lblLogo As Label
        Friend WithEvents lblBrand As Label
        Friend WithEvents lblUser As Label
        Friend WithEvents pnlTitle As TableLayoutPanel
        Friend WithEvents lblTitle As Label
        Friend WithEvents lblSubtitle As Label
        Friend WithEvents pnlStatus As TableLayoutPanel
        Friend WithEvents lblStatus As Label
        Friend WithEvents lblNamaForm As Label
        Friend WithEvents pnlInfo As TableLayoutPanel
        Friend WithEvents lblNoNota As Label
        Friend WithEvents txtNoNota As TextBox
        Friend WithEvents lblTanggal As Label
        Friend WithEvents txtTanggal As TextBox
        Friend WithEvents lblKasir As Label
        Friend WithEvents txtKasir As TextBox
        Friend WithEvents tlpArea As TableLayoutPanel
        Friend WithEvents tlpMain As TableLayoutPanel
        Friend WithEvents tlpProduk As TableLayoutPanel
        Friend WithEvents tlpProdukTitle As Label
        Friend WithEvents pnlCari As TableLayoutPanel
        Friend WithEvents txtCariBarang As TextBox
        Friend WithEvents cmbKategori As ComboBox
        Friend WithEvents dgvBarang As DataGridView
        Friend WithEvents colKode As DataGridViewTextBoxColumn
        Friend WithEvents colNama As DataGridViewTextBoxColumn
        Friend WithEvents colSatuan As DataGridViewTextBoxColumn
        Friend WithEvents colHarga As DataGridViewTextBoxColumn
        Friend WithEvents colStok As DataGridViewTextBoxColumn
        Friend WithEvents pnlProdukFooter As TableLayoutPanel
        Friend WithEvents lblTerpilih As Label
        Friend WithEvents pnlTambah As TableLayoutPanel
        Friend WithEvents lblJumlah As Label
        Friend WithEvents numJumlah As NumericUpDown
        Friend WithEvents btnTambahKeranjang As Button
        Friend WithEvents lblHintStok As Label
        Friend WithEvents tlpKeranjang As TableLayoutPanel
        Friend WithEvents tlpKeranjangTitle As Label
        Friend WithEvents lblJenisBarang As Label
        Friend WithEvents dgvKeranjang As DataGridView
        Friend WithEvents colCartBarang As DataGridViewTextBoxColumn
        Friend WithEvents colCartJumlah As DataGridViewTextBoxColumn
        Friend WithEvents colCartHarga As DataGridViewTextBoxColumn
        Friend WithEvents colCartSubtotal As DataGridViewTextBoxColumn
        Friend WithEvents pnlAksiKeranjang As TableLayoutPanel
        Friend WithEvents btnUbahJumlah As Button
        Friend WithEvents btnHapusItem As Button
        Friend WithEvents pnlUnit As TableLayoutPanel
        Friend WithEvents lblTotalBarangCaption As Label
        Friend WithEvents lblTotalBarang As Label
        Friend WithEvents pnlTotal As TableLayoutPanel
        Friend WithEvents pnlTotalCaption As Label
        Friend WithEvents lblTotalBelanja As Label
        Friend WithEvents pnlFooterKeranjang As TableLayoutPanel
        Friend WithEvents btnKosongkan As Button
        Friend WithEvents btnCheckout As Button
        Friend WithEvents pnlSidebar As Panel
        Friend WithEvents btnMenuRiwayat As Button
        Friend WithEvents btnKeluar As Button
    End Class
End Namespace