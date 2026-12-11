Imports System.Drawing
Imports System.Windows.Forms

Namespace AgriMartv2
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FrmRiwayatPenjualan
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
            pnlFilter = New TableLayoutPanel()
            pnlTanggal = New TableLayoutPanel()
            lblDari = New Label()
            lblSampai = New Label()
            dtpDari = New DateTimePicker()
            dtpSampai = New DateTimePicker()
            pnlCariNota = New TableLayoutPanel()
            txtCariNota = New TextBox()
            cmbMetode = New ComboBox()
            btnTampilkan = New Button()
            tlpMain = New TableLayoutPanel()
            tlpDaftar = New TableLayoutPanel()
            tlpDaftarTitle = New Label()
            lblJumlahTransaksi = New Label()
            dgvTransaksi = New DataGridView()
            pnlTransaksiTerpilih = New TableLayoutPanel()
            lblTerpilih = New Label()
            pnlKasirTerpilih = New TableLayoutPanel()
            lblKasirCaption = New Label()
            lblKasirValue = New Label()
            pnlNominal = New TableLayoutPanel()
            lblDibayarCaption = New Label()
            lblDibayarValue = New Label()
            lblKembaliCaption = New Label()
            lblKembaliValue = New Label()
            btnKembali = New Button()
            tlpPreview = New TableLayoutPanel()
            tlpPreviewTitle = New Label()
            rtbNota = New RichTextBox()
            tlpRoot.SuspendLayout()
            pnlAppHeader.SuspendLayout()
            pnlTitle.SuspendLayout()
            pnlStatus.SuspendLayout()
            pnlFilter.SuspendLayout()
            pnlTanggal.SuspendLayout()
            pnlCariNota.SuspendLayout()
            tlpMain.SuspendLayout()
            tlpDaftar.SuspendLayout()
            CType(dgvTransaksi, System.ComponentModel.ISupportInitialize).BeginInit()
            pnlTransaksiTerpilih.SuspendLayout()
            pnlKasirTerpilih.SuspendLayout()
            pnlNominal.SuspendLayout()
            tlpPreview.SuspendLayout()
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
            tlpRoot.Controls.Add(pnlFilter, 0, 2)
            tlpRoot.Controls.Add(tlpMain, 0, 3)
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
            lblBrand.Dock = DockStyle.Fill
            lblBrand.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
            lblBrand.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblBrand.Location = New Point(63, 6)
            lblBrand.Margin = New Padding(6)
            lblBrand.Name = "lblBrand"
            lblBrand.Padding = New Padding(0, 3, 0, 3)
            lblBrand.Size = New Size(1112, 47)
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
            lblUser.Location = New Point(1187, 6)
            lblUser.Margin = New Padding(6)
            lblUser.Name = "lblUser"
            lblUser.Padding = New Padding(0, 3, 0, 3)
            lblUser.Size = New Size(87, 47)
            lblUser.TabIndex = 2
            lblUser.Text = "kasir | Kasir"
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
            lblTitle.Text = "Riwayat Penjualan"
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
            lblSubtitle.Text = "Lihat riwayat transaksi dan rincian penjualan"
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
            lblNamaForm.Text = "FrmRiwayatPenjualan"
            lblNamaForm.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' pnlFilter
            ' 
            pnlFilter.AutoSize = True
            pnlFilter.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlFilter.BackColor = Color.White
            pnlFilter.ColumnCount = 1
            pnlFilter.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            pnlFilter.Controls.Add(pnlTanggal, 0, 0)
            pnlFilter.Controls.Add(pnlCariNota, 0, 1)
            pnlFilter.Dock = DockStyle.Fill
            pnlFilter.Location = New Point(0, 151)
            pnlFilter.Margin = New Padding(0)
            pnlFilter.Name = "pnlFilter"
            pnlFilter.RowCount = 2
            pnlFilter.RowStyles.Add(New RowStyle())
            pnlFilter.RowStyles.Add(New RowStyle())
            pnlFilter.Size = New Size(1280, 96)
            pnlFilter.TabIndex = 3
            ' 
            ' pnlTanggal
            ' 
            pnlTanggal.AutoSize = True
            pnlTanggal.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlTanggal.BackColor = Color.White
            pnlTanggal.ColumnCount = 5
            pnlTanggal.ColumnStyles.Add(New ColumnStyle())
            pnlTanggal.ColumnStyles.Add(New ColumnStyle())
            pnlTanggal.ColumnStyles.Add(New ColumnStyle())
            pnlTanggal.ColumnStyles.Add(New ColumnStyle())
            pnlTanggal.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            pnlTanggal.Controls.Add(lblDari, 0, 0)
            pnlTanggal.Controls.Add(lblSampai, 2, 0)
            pnlTanggal.Controls.Add(dtpDari, 1, 0)
            pnlTanggal.Controls.Add(dtpSampai, 3, 0)
            pnlTanggal.Dock = DockStyle.Fill
            pnlTanggal.Location = New Point(0, 0)
            pnlTanggal.Margin = New Padding(0)
            pnlTanggal.Name = "pnlTanggal"
            pnlTanggal.RowCount = 1
            pnlTanggal.RowStyles.Add(New RowStyle())
            pnlTanggal.Size = New Size(1280, 41)
            pnlTanggal.TabIndex = 0
            ' 
            ' lblDari
            ' 
            lblDari.AutoSize = True
            lblDari.Dock = DockStyle.Fill
            lblDari.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            lblDari.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblDari.Location = New Point(6, 6)
            lblDari.Margin = New Padding(6)
            lblDari.Name = "lblDari"
            lblDari.Padding = New Padding(0, 3, 0, 3)
            lblDari.Size = New Size(30, 29)
            lblDari.TabIndex = 0
            lblDari.Text = "Dari"
            lblDari.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblSampai
            ' 
            lblSampai.AutoSize = True
            lblSampai.Dock = DockStyle.Fill
            lblSampai.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            lblSampai.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblSampai.Location = New Point(260, 6)
            lblSampai.Margin = New Padding(6)
            lblSampai.Name = "lblSampai"
            lblSampai.Padding = New Padding(0, 3, 0, 3)
            lblSampai.Size = New Size(47, 29)
            lblSampai.TabIndex = 1
            lblSampai.Text = "Sampai"
            lblSampai.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' dtpDari
            ' 
            dtpDari.CustomFormat = "dd/MM/yyyy"
            dtpDari.Dock = DockStyle.Fill
            dtpDari.Font = New Font("Segoe UI", 10.0F)
            dtpDari.Format = DateTimePickerFormat.Custom
            dtpDari.Location = New Point(48, 8)
            dtpDari.Margin = New Padding(6, 8, 6, 8)
            dtpDari.MinimumSize = New Size(150, 0)
            dtpDari.Name = "dtpDari"
            dtpDari.Size = New Size(200, 25)
            dtpDari.TabIndex = 2
            dtpDari.Value = New Date(2026, 11, 8, 0, 0, 0, 0)
            ' 
            ' dtpSampai
            ' 
            dtpSampai.CustomFormat = "dd/MM/yyyy"
            dtpSampai.Dock = DockStyle.Fill
            dtpSampai.Font = New Font("Segoe UI", 10.0F)
            dtpSampai.Format = DateTimePickerFormat.Custom
            dtpSampai.Location = New Point(319, 8)
            dtpSampai.Margin = New Padding(6, 8, 6, 8)
            dtpSampai.MinimumSize = New Size(150, 0)
            dtpSampai.Name = "dtpSampai"
            dtpSampai.Size = New Size(200, 25)
            dtpSampai.TabIndex = 3
            dtpSampai.Value = New Date(2026, 11, 8, 0, 0, 0, 0)
            ' 
            ' pnlCariNota
            ' 
            pnlCariNota.AutoSize = True
            pnlCariNota.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlCariNota.BackColor = Color.White
            pnlCariNota.ColumnCount = 3
            pnlCariNota.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 65.0F))
            pnlCariNota.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 20.0F))
            pnlCariNota.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 15.0F))
            pnlCariNota.Controls.Add(txtCariNota, 0, 0)
            pnlCariNota.Controls.Add(cmbMetode, 1, 0)
            pnlCariNota.Controls.Add(btnTampilkan, 2, 0)
            pnlCariNota.Dock = DockStyle.Fill
            pnlCariNota.Location = New Point(0, 41)
            pnlCariNota.Margin = New Padding(0)
            pnlCariNota.Name = "pnlCariNota"
            pnlCariNota.RowCount = 1
            pnlCariNota.RowStyles.Add(New RowStyle())
            pnlCariNota.Size = New Size(1280, 55)
            pnlCariNota.TabIndex = 1
            ' 
            ' txtCariNota
            ' 
            txtCariNota.Dock = DockStyle.Fill
            txtCariNota.Font = New Font("Segoe UI", 10.0F)
            txtCariNota.Location = New Point(6, 8)
            txtCariNota.Margin = New Padding(6, 8, 6, 8)
            txtCariNota.Name = "txtCariNota"
            txtCariNota.Size = New Size(820, 25)
            txtCariNota.TabIndex = 0
            ' 
            ' cmbMetode
            ' 
            cmbMetode.Dock = DockStyle.Fill
            cmbMetode.DropDownStyle = ComboBoxStyle.DropDownList
            cmbMetode.Font = New Font("Segoe UI", 10.0F)
            cmbMetode.Location = New Point(838, 8)
            cmbMetode.Margin = New Padding(6, 8, 6, 8)
            cmbMetode.Name = "cmbMetode"
            cmbMetode.Size = New Size(244, 25)
            cmbMetode.TabIndex = 1
            ' 
            ' btnTampilkan
            ' 
            btnTampilkan.AutoSize = True
            btnTampilkan.AutoSizeMode = AutoSizeMode.GrowAndShrink
            btnTampilkan.BackColor = Color.FromArgb(CByte(0), CByte(137), CByte(69))
            btnTampilkan.Dock = DockStyle.Fill
            btnTampilkan.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            btnTampilkan.FlatStyle = FlatStyle.Flat
            btnTampilkan.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            btnTampilkan.ForeColor = Color.White
            btnTampilkan.Location = New Point(1094, 6)
            btnTampilkan.Margin = New Padding(6)
            btnTampilkan.MinimumSize = New Size(0, 36)
            btnTampilkan.Name = "btnTampilkan"
            btnTampilkan.Padding = New Padding(8, 6, 8, 6)
            btnTampilkan.Size = New Size(180, 43)
            btnTampilkan.TabIndex = 2
            btnTampilkan.Text = "Tampilkan"
            btnTampilkan.UseMnemonic = False
            btnTampilkan.UseVisualStyleBackColor = False
            ' 
            ' tlpMain
            ' 
            tlpMain.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpMain.BackColor = Color.FromArgb(CByte(241), CByte(247), CByte(245))
            tlpMain.ColumnCount = 2
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 58.0F))
            tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 42.0F))
            tlpMain.Controls.Add(tlpDaftar, 0, 0)
            tlpMain.Controls.Add(tlpPreview, 1, 0)
            tlpMain.Dock = DockStyle.Fill
            tlpMain.Location = New Point(0, 247)
            tlpMain.Margin = New Padding(0)
            tlpMain.Name = "tlpMain"
            tlpMain.RowCount = 1
            tlpMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpMain.Size = New Size(1280, 482)
            tlpMain.TabIndex = 4
            ' 
            ' tlpDaftar
            ' 
            tlpDaftar.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpDaftar.BackColor = Color.White
            tlpDaftar.ColumnCount = 1
            tlpDaftar.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpDaftar.Controls.Add(tlpDaftarTitle, 0, 0)
            tlpDaftar.Controls.Add(lblJumlahTransaksi, 0, 1)
            tlpDaftar.Controls.Add(dgvTransaksi, 0, 2)
            tlpDaftar.Controls.Add(pnlTransaksiTerpilih, 0, 3)
            tlpDaftar.Controls.Add(btnKembali, 0, 4)
            tlpDaftar.Dock = DockStyle.Fill
            tlpDaftar.Location = New Point(0, 0)
            tlpDaftar.Margin = New Padding(0)
            tlpDaftar.Name = "tlpDaftar"
            tlpDaftar.RowCount = 5
            tlpDaftar.RowStyles.Add(New RowStyle())
            tlpDaftar.RowStyles.Add(New RowStyle())
            tlpDaftar.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpDaftar.RowStyles.Add(New RowStyle())
            tlpDaftar.RowStyles.Add(New RowStyle())
            tlpDaftar.Size = New Size(742, 482)
            tlpDaftar.TabIndex = 0
            ' 
            ' tlpDaftarTitle
            ' 
            tlpDaftarTitle.AutoSize = True
            tlpDaftarTitle.BackColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            tlpDaftarTitle.Dock = DockStyle.Fill
            tlpDaftarTitle.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
            tlpDaftarTitle.ForeColor = Color.White
            tlpDaftarTitle.Location = New Point(6, 6)
            tlpDaftarTitle.Margin = New Padding(6)
            tlpDaftarTitle.Name = "tlpDaftarTitle"
            tlpDaftarTitle.Padding = New Padding(0, 3, 0, 3)
            tlpDaftarTitle.Size = New Size(730, 31)
            tlpDaftarTitle.TabIndex = 0
            tlpDaftarTitle.Text = "Daftar Transaksi"
            tlpDaftarTitle.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblJumlahTransaksi
            ' 
            lblJumlahTransaksi.AutoSize = True
            lblJumlahTransaksi.Dock = DockStyle.Fill
            lblJumlahTransaksi.Font = New Font("Segoe UI", 9.0F)
            lblJumlahTransaksi.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblJumlahTransaksi.Location = New Point(6, 49)
            lblJumlahTransaksi.Margin = New Padding(6)
            lblJumlahTransaksi.Name = "lblJumlahTransaksi"
            lblJumlahTransaksi.Padding = New Padding(0, 3, 0, 3)
            lblJumlahTransaksi.Size = New Size(730, 21)
            lblJumlahTransaksi.TabIndex = 1
            lblJumlahTransaksi.Text = "3 transaksi"
            lblJumlahTransaksi.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' dgvTransaksi
            ' 
            dgvTransaksi.AllowUserToAddRows = False
            dgvTransaksi.AllowUserToDeleteRows = False
            dgvTransaksi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            dgvTransaksi.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
            dgvTransaksi.BackgroundColor = Color.White
            dgvTransaksi.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
            dgvTransaksi.Dock = DockStyle.Fill
            dgvTransaksi.Font = New Font("Segoe UI", 9.0F)
            dgvTransaksi.Location = New Point(6, 82)
            dgvTransaksi.Margin = New Padding(6)
            dgvTransaksi.MultiSelect = False
            dgvTransaksi.Name = "dgvTransaksi"
            dgvTransaksi.ReadOnly = True
            dgvTransaksi.RowHeadersVisible = False
            dgvTransaksi.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            dgvTransaksi.Size = New Size(730, 232)
            dgvTransaksi.TabIndex = 2
            ' 
            ' pnlTransaksiTerpilih
            ' 
            pnlTransaksiTerpilih.AutoSize = True
            pnlTransaksiTerpilih.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlTransaksiTerpilih.BackColor = Color.FromArgb(CByte(241), CByte(247), CByte(245))
            pnlTransaksiTerpilih.ColumnCount = 1
            pnlTransaksiTerpilih.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            pnlTransaksiTerpilih.Controls.Add(lblTerpilih, 0, 0)
            pnlTransaksiTerpilih.Controls.Add(pnlKasirTerpilih, 0, 1)
            pnlTransaksiTerpilih.Controls.Add(pnlNominal, 0, 2)
            pnlTransaksiTerpilih.Dock = DockStyle.Fill
            pnlTransaksiTerpilih.Location = New Point(0, 320)
            pnlTransaksiTerpilih.Margin = New Padding(0)
            pnlTransaksiTerpilih.Name = "pnlTransaksiTerpilih"
            pnlTransaksiTerpilih.RowCount = 3
            pnlTransaksiTerpilih.RowStyles.Add(New RowStyle())
            pnlTransaksiTerpilih.RowStyles.Add(New RowStyle())
            pnlTransaksiTerpilih.RowStyles.Add(New RowStyle())
            pnlTransaksiTerpilih.Size = New Size(742, 107)
            pnlTransaksiTerpilih.TabIndex = 3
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
            lblTerpilih.Size = New Size(730, 25)
            lblTerpilih.TabIndex = 0
            lblTerpilih.Text = "Transaksi Terpilih"
            lblTerpilih.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' pnlKasirTerpilih
            ' 
            pnlKasirTerpilih.AutoSize = True
            pnlKasirTerpilih.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlKasirTerpilih.BackColor = Color.White
            pnlKasirTerpilih.ColumnCount = 2
            pnlKasirTerpilih.ColumnStyles.Add(New ColumnStyle())
            pnlKasirTerpilih.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            pnlKasirTerpilih.Controls.Add(lblKasirCaption, 0, 0)
            pnlKasirTerpilih.Controls.Add(lblKasirValue, 1, 0)
            pnlKasirTerpilih.Dock = DockStyle.Fill
            pnlKasirTerpilih.Location = New Point(0, 37)
            pnlKasirTerpilih.Margin = New Padding(0)
            pnlKasirTerpilih.Name = "pnlKasirTerpilih"
            pnlKasirTerpilih.RowCount = 1
            pnlKasirTerpilih.RowStyles.Add(New RowStyle())
            pnlKasirTerpilih.Size = New Size(742, 37)
            pnlKasirTerpilih.TabIndex = 1
            ' 
            ' lblKasirCaption
            ' 
            lblKasirCaption.AutoSize = True
            lblKasirCaption.Dock = DockStyle.Fill
            lblKasirCaption.Font = New Font("Segoe UI", 10.0F)
            lblKasirCaption.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblKasirCaption.Location = New Point(6, 6)
            lblKasirCaption.Margin = New Padding(6)
            lblKasirCaption.Name = "lblKasirCaption"
            lblKasirCaption.Padding = New Padding(0, 3, 0, 3)
            lblKasirCaption.Size = New Size(41, 25)
            lblKasirCaption.TabIndex = 0
            lblKasirCaption.Text = "Kasir:"
            lblKasirCaption.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblKasirValue
            ' 
            lblKasirValue.AutoSize = True
            lblKasirValue.Dock = DockStyle.Fill
            lblKasirValue.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            lblKasirValue.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblKasirValue.Location = New Point(59, 6)
            lblKasirValue.Margin = New Padding(6)
            lblKasirValue.Name = "lblKasirValue"
            lblKasirValue.Padding = New Padding(0, 3, 0, 3)
            lblKasirValue.Size = New Size(677, 25)
            lblKasirValue.TabIndex = 1
            lblKasirValue.Text = "kasir"
            lblKasirValue.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' pnlNominal
            ' 
            pnlNominal.AutoSize = True
            pnlNominal.AutoSizeMode = AutoSizeMode.GrowAndShrink
            pnlNominal.BackColor = Color.White
            pnlNominal.ColumnCount = 4
            pnlNominal.ColumnStyles.Add(New ColumnStyle())
            pnlNominal.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
            pnlNominal.ColumnStyles.Add(New ColumnStyle())
            pnlNominal.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0F))
            pnlNominal.Controls.Add(lblDibayarCaption, 0, 0)
            pnlNominal.Controls.Add(lblDibayarValue, 1, 0)
            pnlNominal.Controls.Add(lblKembaliCaption, 2, 0)
            pnlNominal.Controls.Add(lblKembaliValue, 3, 0)
            pnlNominal.Dock = DockStyle.Fill
            pnlNominal.Location = New Point(0, 74)
            pnlNominal.Margin = New Padding(0)
            pnlNominal.Name = "pnlNominal"
            pnlNominal.RowCount = 1
            pnlNominal.RowStyles.Add(New RowStyle())
            pnlNominal.Size = New Size(742, 33)
            pnlNominal.TabIndex = 2
            ' 
            ' lblDibayarCaption
            ' 
            lblDibayarCaption.AutoSize = True
            lblDibayarCaption.Dock = DockStyle.Fill
            lblDibayarCaption.Font = New Font("Segoe UI", 9.0F)
            lblDibayarCaption.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblDibayarCaption.Location = New Point(6, 6)
            lblDibayarCaption.Margin = New Padding(6)
            lblDibayarCaption.Name = "lblDibayarCaption"
            lblDibayarCaption.Padding = New Padding(0, 3, 0, 3)
            lblDibayarCaption.Size = New Size(50, 21)
            lblDibayarCaption.TabIndex = 0
            lblDibayarCaption.Text = "Dibayar:"
            lblDibayarCaption.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblDibayarValue
            ' 
            lblDibayarValue.AutoSize = True
            lblDibayarValue.Dock = DockStyle.Fill
            lblDibayarValue.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            lblDibayarValue.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblDibayarValue.Location = New Point(68, 6)
            lblDibayarValue.Margin = New Padding(6)
            lblDibayarValue.Name = "lblDibayarValue"
            lblDibayarValue.Padding = New Padding(0, 3, 0, 3)
            lblDibayarValue.Size = New Size(289, 21)
            lblDibayarValue.TabIndex = 1
            lblDibayarValue.Text = "Rp800.000"
            lblDibayarValue.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblKembaliCaption
            ' 
            lblKembaliCaption.AutoSize = True
            lblKembaliCaption.Dock = DockStyle.Fill
            lblKembaliCaption.Font = New Font("Segoe UI", 9.0F)
            lblKembaliCaption.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblKembaliCaption.Location = New Point(369, 6)
            lblKembaliCaption.Margin = New Padding(6)
            lblKembaliCaption.Name = "lblKembaliCaption"
            lblKembaliCaption.Padding = New Padding(0, 3, 0, 3)
            lblKembaliCaption.Size = New Size(66, 21)
            lblKembaliCaption.TabIndex = 2
            lblKembaliCaption.Text = "Kembalian:"
            lblKembaliCaption.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' lblKembaliValue
            ' 
            lblKembaliValue.AutoSize = True
            lblKembaliValue.Dock = DockStyle.Fill
            lblKembaliValue.Font = New Font("Segoe UI", 9.0F, FontStyle.Bold)
            lblKembaliValue.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            lblKembaliValue.Location = New Point(447, 6)
            lblKembaliValue.Margin = New Padding(6)
            lblKembaliValue.Name = "lblKembaliValue"
            lblKembaliValue.Padding = New Padding(0, 3, 0, 3)
            lblKembaliValue.Size = New Size(289, 21)
            lblKembaliValue.TabIndex = 3
            lblKembaliValue.Text = "Rp45.000"
            lblKembaliValue.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' btnKembali
            ' 
            btnKembali.AutoSize = True
            btnKembali.AutoSizeMode = AutoSizeMode.GrowAndShrink
            btnKembali.BackColor = Color.White
            btnKembali.Dock = DockStyle.Fill
            btnKembali.FlatAppearance.BorderColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            btnKembali.FlatStyle = FlatStyle.Flat
            btnKembali.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
            btnKembali.ForeColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            btnKembali.Location = New Point(6, 433)
            btnKembali.Margin = New Padding(6)
            btnKembali.MinimumSize = New Size(0, 36)
            btnKembali.Name = "btnKembali"
            btnKembali.Padding = New Padding(8, 6, 8, 6)
            btnKembali.Size = New Size(730, 43)
            btnKembali.TabIndex = 4
            btnKembali.Text = "Kembali ke Utama Kasir"
            btnKembali.UseMnemonic = False
            btnKembali.UseVisualStyleBackColor = False
            ' 
            ' tlpPreview
            ' 
            tlpPreview.AutoSizeMode = AutoSizeMode.GrowAndShrink
            tlpPreview.BackColor = Color.White
            tlpPreview.ColumnCount = 1
            tlpPreview.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            tlpPreview.Controls.Add(tlpPreviewTitle, 0, 0)
            tlpPreview.Controls.Add(rtbNota, 0, 1)
            tlpPreview.Dock = DockStyle.Fill
            tlpPreview.Location = New Point(742, 0)
            tlpPreview.Margin = New Padding(0)
            tlpPreview.Name = "tlpPreview"
            tlpPreview.RowCount = 2
            tlpPreview.RowStyles.Add(New RowStyle())
            tlpPreview.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            tlpPreview.Size = New Size(538, 482)
            tlpPreview.TabIndex = 1
            ' 
            ' tlpPreviewTitle
            ' 
            tlpPreviewTitle.AutoSize = True
            tlpPreviewTitle.BackColor = Color.FromArgb(CByte(0), CByte(77), CByte(54))
            tlpPreviewTitle.Dock = DockStyle.Fill
            tlpPreviewTitle.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
            tlpPreviewTitle.ForeColor = Color.White
            tlpPreviewTitle.Location = New Point(6, 6)
            tlpPreviewTitle.Margin = New Padding(6)
            tlpPreviewTitle.Name = "tlpPreviewTitle"
            tlpPreviewTitle.Padding = New Padding(0, 3, 0, 3)
            tlpPreviewTitle.Size = New Size(526, 31)
            tlpPreviewTitle.TabIndex = 0
            tlpPreviewTitle.Text = "Pratinjau Nota"
            tlpPreviewTitle.TextAlign = ContentAlignment.MiddleLeft
            ' 
            ' rtbNota
            ' 
            rtbNota.BackColor = Color.White
            rtbNota.BorderStyle = BorderStyle.None
            rtbNota.Dock = DockStyle.Fill
            rtbNota.Font = New Font("Consolas", 10.0F)
            rtbNota.Location = New Point(10, 53)
            rtbNota.Margin = New Padding(10)
            rtbNota.Name = "rtbNota"
            rtbNota.ReadOnly = True
            rtbNota.Size = New Size(518, 419)
            rtbNota.TabIndex = 1
            rtbNota.Text = ""
            rtbNota.WordWrap = False
            ' 
            ' FrmRiwayatPenjualan
            ' 
            AutoScaleDimensions = New SizeF(96.0F, 96.0F)
            AutoScaleMode = AutoScaleMode.Dpi
            ClientSize = New Size(1280, 760)
            Controls.Add(tlpRoot)
            Font = New Font("Segoe UI", 9.0F)
            MinimumSize = New Size(800, 500)
            Name = "FrmRiwayatPenjualan"
            StartPosition = FormStartPosition.CenterScreen
            Text = "Riwayat Penjualan - Toko Pertanian"
            WindowState = FormWindowState.Maximized
            tlpRoot.ResumeLayout(False)
            tlpRoot.PerformLayout()
            pnlAppHeader.ResumeLayout(False)
            pnlAppHeader.PerformLayout()
            pnlTitle.ResumeLayout(False)
            pnlTitle.PerformLayout()
            pnlStatus.ResumeLayout(False)
            pnlStatus.PerformLayout()
            pnlFilter.ResumeLayout(False)
            pnlFilter.PerformLayout()
            pnlTanggal.ResumeLayout(False)
            pnlTanggal.PerformLayout()
            pnlCariNota.ResumeLayout(False)
            pnlCariNota.PerformLayout()
            tlpMain.ResumeLayout(False)
            tlpDaftar.ResumeLayout(False)
            tlpDaftar.PerformLayout()
            CType(dgvTransaksi, System.ComponentModel.ISupportInitialize).EndInit()
            pnlTransaksiTerpilih.ResumeLayout(False)
            pnlTransaksiTerpilih.PerformLayout()
            pnlKasirTerpilih.ResumeLayout(False)
            pnlKasirTerpilih.PerformLayout()
            pnlNominal.ResumeLayout(False)
            pnlNominal.PerformLayout()
            tlpPreview.ResumeLayout(False)
            tlpPreview.PerformLayout()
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
        Friend WithEvents pnlFilter As TableLayoutPanel
        Friend WithEvents pnlTanggal As TableLayoutPanel
        Friend WithEvents lblDari As Label
        Friend WithEvents lblSampai As Label
        Friend WithEvents dtpDari As DateTimePicker
        Friend WithEvents dtpSampai As DateTimePicker
        Friend WithEvents pnlCariNota As TableLayoutPanel
        Friend WithEvents txtCariNota As TextBox
        Friend WithEvents cmbMetode As ComboBox
        Friend WithEvents btnTampilkan As Button
        Friend WithEvents tlpMain As TableLayoutPanel
        Friend WithEvents tlpDaftar As TableLayoutPanel
        Friend WithEvents tlpDaftarTitle As Label
        Friend WithEvents lblJumlahTransaksi As Label
        Friend WithEvents dgvTransaksi As DataGridView
        Friend WithEvents colNota As DataGridViewTextBoxColumn
        Friend WithEvents colTanggalJam As DataGridViewTextBoxColumn
        Friend WithEvents colMetode As DataGridViewTextBoxColumn
        Friend WithEvents colTotal As DataGridViewTextBoxColumn
        Friend WithEvents pnlTransaksiTerpilih As TableLayoutPanel
        Friend WithEvents lblTerpilih As Label
        Friend WithEvents pnlKasirTerpilih As TableLayoutPanel
        Friend WithEvents lblKasirCaption As Label
        Friend WithEvents lblKasirValue As Label
        Friend WithEvents pnlNominal As TableLayoutPanel
        Friend WithEvents lblDibayarCaption As Label
        Friend WithEvents lblDibayarValue As Label
        Friend WithEvents lblKembaliCaption As Label
        Friend WithEvents lblKembaliValue As Label
        Friend WithEvents btnKembali As Button
        Friend WithEvents tlpPreview As TableLayoutPanel
        Friend WithEvents tlpPreviewTitle As Label
        Friend WithEvents rtbNota As RichTextBox
    End Class
End Namespace