Imports System.Drawing
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient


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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmRiwayatPenjualan))
        Me.tlpRoot = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlAppHeader = New System.Windows.Forms.TableLayoutPanel()
        Me.lblLogo = New System.Windows.Forms.Label()
        Me.lblBrand = New System.Windows.Forms.Label()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.pnlTitle = New System.Windows.Forms.TableLayoutPanel()
        Me.lblTitle = New System.Windows.Forms.Label()
        Me.lblSubtitle = New System.Windows.Forms.Label()
        Me.pnlStatus = New System.Windows.Forms.TableLayoutPanel()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.lblNamaForm = New System.Windows.Forms.Label()
        Me.pnlFilter = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlTanggal = New System.Windows.Forms.TableLayoutPanel()
        Me.lblDari = New System.Windows.Forms.Label()
        Me.lblSampai = New System.Windows.Forms.Label()
        Me.dtpDari = New System.Windows.Forms.DateTimePicker()
        Me.dtpSampai = New System.Windows.Forms.DateTimePicker()
        Me.pnlCariNota = New System.Windows.Forms.TableLayoutPanel()
        Me.txtCariNota = New System.Windows.Forms.TextBox()
        Me.cmbMetode = New System.Windows.Forms.ComboBox()
        Me.btnTampilkan = New System.Windows.Forms.Button()
        Me.tlpMain = New System.Windows.Forms.TableLayoutPanel()
        Me.tlpDaftar = New System.Windows.Forms.TableLayoutPanel()
        Me.tlpDaftarTitle = New System.Windows.Forms.Label()
        Me.lblJumlahTransaksi = New System.Windows.Forms.Label()
        Me.dgvTransaksi = New System.Windows.Forms.DataGridView()
        Me.pnlTransaksiTerpilih = New System.Windows.Forms.TableLayoutPanel()
        Me.lblTerpilih = New System.Windows.Forms.Label()
        Me.pnlKasirTerpilih = New System.Windows.Forms.TableLayoutPanel()
        Me.lblKasirCaption = New System.Windows.Forms.Label()
        Me.lblKasirValue = New System.Windows.Forms.Label()
        Me.pnlNominal = New System.Windows.Forms.TableLayoutPanel()
        Me.lblDibayarCaption = New System.Windows.Forms.Label()
        Me.lblDibayarValue = New System.Windows.Forms.Label()
        Me.lblKembaliCaption = New System.Windows.Forms.Label()
        Me.lblKembaliValue = New System.Windows.Forms.Label()
        Me.btnKembali = New System.Windows.Forms.Button()
        Me.tlpPreview = New System.Windows.Forms.TableLayoutPanel()
        Me.tlpPreviewTitle = New System.Windows.Forms.Label()
        Me.rtbNota = New System.Windows.Forms.RichTextBox()
        Me.tlpRoot.SuspendLayout()
        Me.pnlAppHeader.SuspendLayout()
        Me.pnlTitle.SuspendLayout()
        Me.pnlStatus.SuspendLayout()
        Me.pnlFilter.SuspendLayout()
        Me.pnlTanggal.SuspendLayout()
        Me.pnlCariNota.SuspendLayout()
        Me.tlpMain.SuspendLayout()
        Me.tlpDaftar.SuspendLayout()
        CType(Me.dgvTransaksi, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTransaksiTerpilih.SuspendLayout()
        Me.pnlKasirTerpilih.SuspendLayout()
        Me.pnlNominal.SuspendLayout()
        Me.tlpPreview.SuspendLayout()
        Me.SuspendLayout()
        '
        'tlpRoot
        '
        Me.tlpRoot.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.tlpRoot.BackColor = System.Drawing.SystemColors.Control
        Me.tlpRoot.ColumnCount = 1
        Me.tlpRoot.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpRoot.Controls.Add(Me.pnlAppHeader, 0, 0)
        Me.tlpRoot.Controls.Add(Me.pnlTitle, 0, 1)
        Me.tlpRoot.Controls.Add(Me.pnlStatus, 0, 4)
        Me.tlpRoot.Controls.Add(Me.pnlFilter, 0, 2)
        Me.tlpRoot.Controls.Add(Me.tlpMain, 0, 3)
        Me.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpRoot.Location = New System.Drawing.Point(0, 0)
        Me.tlpRoot.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpRoot.Name = "tlpRoot"
        Me.tlpRoot.RowCount = 5
        Me.tlpRoot.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpRoot.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpRoot.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpRoot.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpRoot.Size = New System.Drawing.Size(1442, 791)
        Me.tlpRoot.TabIndex = 0
        '
        'pnlAppHeader
        '
        Me.pnlAppHeader.AutoSize = True
        Me.pnlAppHeader.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.pnlAppHeader.BackColor = System.Drawing.SystemColors.Control
        Me.pnlAppHeader.ColumnCount = 3
        Me.pnlAppHeader.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.pnlAppHeader.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlAppHeader.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.pnlAppHeader.Controls.Add(Me.lblLogo, 0, 0)
        Me.pnlAppHeader.Controls.Add(Me.lblBrand, 1, 0)
        Me.pnlAppHeader.Controls.Add(Me.lblUser, 2, 0)
        Me.pnlAppHeader.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlAppHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlAppHeader.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlAppHeader.Name = "pnlAppHeader"
        Me.pnlAppHeader.RowCount = 1
        Me.pnlAppHeader.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.pnlAppHeader.Size = New System.Drawing.Size(1442, 90)
        Me.pnlAppHeader.TabIndex = 0
        '
        'lblLogo
        '
        Me.lblLogo.AutoSize = True
        Me.lblLogo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblLogo.Font = New System.Drawing.Font("Segoe UI", 22.0!)
        Me.lblLogo.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblLogo.Location = New System.Drawing.Point(10, 10)
        Me.lblLogo.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblLogo.Name = "lblLogo"
        Me.lblLogo.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblLogo.Size = New System.Drawing.Size(65, 70)
        Me.lblLogo.TabIndex = 0
        Me.lblLogo.Text = "❧"
        Me.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblBrand
        '
        Me.lblBrand.AutoSize = True
        Me.lblBrand.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblBrand.Location = New System.Drawing.Point(95, 10)
        Me.lblBrand.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblBrand.Size = New System.Drawing.Size(1194, 70)
        Me.lblBrand.TabIndex = 1
        Me.lblBrand.Text = "AgriMart"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblUser
        '
        Me.lblUser.AutoSize = True
        Me.lblUser.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblUser.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblUser.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblUser.Location = New System.Drawing.Point(1309, 10)
        Me.lblUser.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblUser.Size = New System.Drawing.Size(123, 70)
        Me.lblUser.TabIndex = 2
        Me.lblUser.Text = "kasir | Kasir"
        Me.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlTitle
        '
        Me.pnlTitle.AutoSize = True
        Me.pnlTitle.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.pnlTitle.BackColor = System.Drawing.SystemColors.Control
        Me.pnlTitle.ColumnCount = 1
        Me.pnlTitle.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlTitle.Controls.Add(Me.lblTitle, 0, 0)
        Me.pnlTitle.Controls.Add(Me.lblSubtitle, 0, 1)
        Me.pnlTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTitle.Location = New System.Drawing.Point(0, 90)
        Me.pnlTitle.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlTitle.Name = "pnlTitle"
        Me.pnlTitle.RowCount = 2
        Me.pnlTitle.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.pnlTitle.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.pnlTitle.Size = New System.Drawing.Size(1442, 142)
        Me.pnlTitle.TabIndex = 1
        '
        'lblTitle
        '
        Me.lblTitle.AutoSize = True
        Me.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTitle.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblTitle.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTitle.Location = New System.Drawing.Point(10, 10)
        Me.lblTitle.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblTitle.Name = "lblTitle"
        Me.lblTitle.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblTitle.Size = New System.Drawing.Size(1422, 64)
        Me.lblTitle.TabIndex = 0
        Me.lblTitle.Text = "Riwayat Penjualan"
        Me.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblSubtitle
        '
        Me.lblSubtitle.AutoSize = True
        Me.lblSubtitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblSubtitle.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblSubtitle.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSubtitle.Location = New System.Drawing.Point(10, 94)
        Me.lblSubtitle.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblSubtitle.Name = "lblSubtitle"
        Me.lblSubtitle.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblSubtitle.Size = New System.Drawing.Size(1422, 38)
        Me.lblSubtitle.TabIndex = 1
        Me.lblSubtitle.Text = "F2  Cari nota     F3  Metode     F4  Dari     F5  Sampai     Enter  Tampilkan    " &
    " F6  Daftar     F12  Cetak"
        Me.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlStatus
        '
        Me.pnlStatus.AutoSize = True
        Me.pnlStatus.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.pnlStatus.BackColor = System.Drawing.SystemColors.Control
        Me.pnlStatus.ColumnCount = 2
        Me.pnlStatus.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 75.0!))
        Me.pnlStatus.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.pnlStatus.Controls.Add(Me.lblStatus, 0, 0)
        Me.pnlStatus.Controls.Add(Me.lblNamaForm, 1, 0)
        Me.pnlStatus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlStatus.Location = New System.Drawing.Point(0, 740)
        Me.pnlStatus.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlStatus.Name = "pnlStatus"
        Me.pnlStatus.RowCount = 1
        Me.pnlStatus.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.pnlStatus.Size = New System.Drawing.Size(1442, 51)
        Me.pnlStatus.TabIndex = 2
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblStatus.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblStatus.Location = New System.Drawing.Point(10, 10)
        Me.lblStatus.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblStatus.Size = New System.Drawing.Size(1061, 31)
        Me.lblStatus.TabIndex = 0
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblNamaForm
        '
        Me.lblNamaForm.AutoSize = True
        Me.lblNamaForm.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNamaForm.Font = New System.Drawing.Font("Segoe UI", 8.0!)
        Me.lblNamaForm.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblNamaForm.Location = New System.Drawing.Point(1091, 10)
        Me.lblNamaForm.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblNamaForm.Name = "lblNamaForm"
        Me.lblNamaForm.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblNamaForm.Size = New System.Drawing.Size(341, 31)
        Me.lblNamaForm.TabIndex = 1
        Me.lblNamaForm.Text = "FrmRiwayatPenjualan"
        Me.lblNamaForm.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlFilter
        '
        Me.pnlFilter.AutoSize = True
        Me.pnlFilter.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.pnlFilter.BackColor = System.Drawing.SystemColors.Control
        Me.pnlFilter.ColumnCount = 1
        Me.pnlFilter.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlFilter.Controls.Add(Me.pnlTanggal, 0, 0)
        Me.pnlFilter.Controls.Add(Me.pnlCariNota, 0, 1)
        Me.pnlFilter.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlFilter.Location = New System.Drawing.Point(0, 232)
        Me.pnlFilter.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlFilter.Name = "pnlFilter"
        Me.pnlFilter.RowCount = 2
        Me.pnlFilter.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.pnlFilter.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.pnlFilter.Size = New System.Drawing.Size(1442, 136)
        Me.pnlFilter.TabIndex = 3
        '
        'pnlTanggal
        '
        Me.pnlTanggal.AutoSize = True
        Me.pnlTanggal.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.pnlTanggal.BackColor = System.Drawing.SystemColors.Control
        Me.pnlTanggal.ColumnCount = 5
        Me.pnlTanggal.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.pnlTanggal.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.pnlTanggal.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.pnlTanggal.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.pnlTanggal.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlTanggal.Controls.Add(Me.lblDari, 0, 0)
        Me.pnlTanggal.Controls.Add(Me.lblSampai, 2, 0)
        Me.pnlTanggal.Controls.Add(Me.dtpDari, 1, 0)
        Me.pnlTanggal.Controls.Add(Me.dtpSampai, 3, 0)
        Me.pnlTanggal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTanggal.Location = New System.Drawing.Point(0, 0)
        Me.pnlTanggal.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlTanggal.Name = "pnlTanggal"
        Me.pnlTanggal.RowCount = 1
        Me.pnlTanggal.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.pnlTanggal.Size = New System.Drawing.Size(1442, 58)
        Me.pnlTanggal.TabIndex = 0
        '
        'lblDari
        '
        Me.lblDari.AutoSize = True
        Me.lblDari.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblDari.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblDari.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblDari.Location = New System.Drawing.Point(10, 10)
        Me.lblDari.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblDari.Name = "lblDari"
        Me.lblDari.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblDari.Size = New System.Drawing.Size(47, 38)
        Me.lblDari.TabIndex = 0
        Me.lblDari.Text = "Dari"
        Me.lblDari.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblSampai
        '
        Me.lblSampai.AutoSize = True
        Me.lblSampai.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblSampai.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblSampai.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblSampai.Location = New System.Drawing.Point(395, 10)
        Me.lblSampai.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblSampai.Name = "lblSampai"
        Me.lblSampai.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblSampai.Size = New System.Drawing.Size(74, 38)
        Me.lblSampai.TabIndex = 1
        Me.lblSampai.Text = "Sampai"
        Me.lblSampai.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dtpDari
        '
        Me.dtpDari.CustomFormat = "dd/MM/yyyy"
        Me.dtpDari.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtpDari.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpDari.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpDari.Location = New System.Drawing.Point(77, 12)
        Me.dtpDari.Margin = New System.Windows.Forms.Padding(10, 12, 10, 12)
        Me.dtpDari.MinimumSize = New System.Drawing.Size(222, 4)
        Me.dtpDari.Name = "dtpDari"
        Me.dtpDari.Size = New System.Drawing.Size(298, 34)
        Me.dtpDari.TabIndex = 2
        Me.dtpDari.Value = New Date(2026, 11, 8, 0, 0, 0, 0)
        '
        'dtpSampai
        '
        Me.dtpSampai.CustomFormat = "dd/MM/yyyy"
        Me.dtpSampai.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dtpSampai.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpSampai.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtpSampai.Location = New System.Drawing.Point(489, 12)
        Me.dtpSampai.Margin = New System.Windows.Forms.Padding(10, 12, 10, 12)
        Me.dtpSampai.MinimumSize = New System.Drawing.Size(222, 4)
        Me.dtpSampai.Name = "dtpSampai"
        Me.dtpSampai.Size = New System.Drawing.Size(298, 34)
        Me.dtpSampai.TabIndex = 3
        Me.dtpSampai.Value = New Date(2026, 11, 8, 0, 0, 0, 0)
        '
        'pnlCariNota
        '
        Me.pnlCariNota.AutoSize = True
        Me.pnlCariNota.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.pnlCariNota.BackColor = System.Drawing.SystemColors.Control
        Me.pnlCariNota.ColumnCount = 3
        Me.pnlCariNota.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65.0!))
        Me.pnlCariNota.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.pnlCariNota.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15.0!))
        Me.pnlCariNota.Controls.Add(Me.txtCariNota, 0, 0)
        Me.pnlCariNota.Controls.Add(Me.cmbMetode, 1, 0)
        Me.pnlCariNota.Controls.Add(Me.btnTampilkan, 2, 0)
        Me.pnlCariNota.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlCariNota.Location = New System.Drawing.Point(0, 58)
        Me.pnlCariNota.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlCariNota.Name = "pnlCariNota"
        Me.pnlCariNota.RowCount = 1
        Me.pnlCariNota.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.pnlCariNota.Size = New System.Drawing.Size(1442, 78)
        Me.pnlCariNota.TabIndex = 1
        '
        'txtCariNota
        '
        Me.txtCariNota.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtCariNota.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtCariNota.Location = New System.Drawing.Point(10, 12)
        Me.txtCariNota.Margin = New System.Windows.Forms.Padding(10, 12, 10, 12)
        Me.txtCariNota.Name = "txtCariNota"
        Me.txtCariNota.Size = New System.Drawing.Size(917, 34)
        Me.txtCariNota.TabIndex = 0
        '
        'cmbMetode
        '
        Me.cmbMetode.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cmbMetode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbMetode.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.cmbMetode.Location = New System.Drawing.Point(947, 12)
        Me.cmbMetode.Margin = New System.Windows.Forms.Padding(10, 12, 10, 12)
        Me.cmbMetode.Name = "cmbMetode"
        Me.cmbMetode.Size = New System.Drawing.Size(268, 36)
        Me.cmbMetode.TabIndex = 1
        '
        'btnTampilkan
        '
        Me.btnTampilkan.AutoSize = True
        Me.btnTampilkan.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnTampilkan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnTampilkan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnTampilkan.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnTampilkan.Location = New System.Drawing.Point(1235, 10)
        Me.btnTampilkan.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.btnTampilkan.MinimumSize = New System.Drawing.Size(0, 54)
        Me.btnTampilkan.Name = "btnTampilkan"
        Me.btnTampilkan.Padding = New System.Windows.Forms.Padding(12, 10, 12, 10)
        Me.btnTampilkan.Size = New System.Drawing.Size(197, 58)
        Me.btnTampilkan.TabIndex = 2
        Me.btnTampilkan.Text = "Tampilkan"
        Me.btnTampilkan.UseMnemonic = False
        Me.btnTampilkan.UseVisualStyleBackColor = True
        '
        'tlpMain
        '
        Me.tlpMain.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.tlpMain.BackColor = System.Drawing.SystemColors.Control
        Me.tlpMain.ColumnCount = 2
        Me.tlpMain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpMain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 444.0!))
        Me.tlpMain.Controls.Add(Me.tlpDaftar, 0, 0)
        Me.tlpMain.Controls.Add(Me.tlpPreview, 1, 0)
        Me.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpMain.Location = New System.Drawing.Point(0, 368)
        Me.tlpMain.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpMain.Name = "tlpMain"
        Me.tlpMain.RowCount = 1
        Me.tlpMain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpMain.Size = New System.Drawing.Size(1442, 372)
        Me.tlpMain.TabIndex = 4
        '
        'tlpDaftar
        '
        Me.tlpDaftar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.tlpDaftar.BackColor = System.Drawing.SystemColors.Control
        Me.tlpDaftar.ColumnCount = 1
        Me.tlpDaftar.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpDaftar.Controls.Add(Me.tlpDaftarTitle, 0, 0)
        Me.tlpDaftar.Controls.Add(Me.lblJumlahTransaksi, 0, 1)
        Me.tlpDaftar.Controls.Add(Me.dgvTransaksi, 0, 2)
        Me.tlpDaftar.Controls.Add(Me.pnlTransaksiTerpilih, 0, 3)
        Me.tlpDaftar.Controls.Add(Me.btnKembali, 0, 4)
        Me.tlpDaftar.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpDaftar.Location = New System.Drawing.Point(0, 0)
        Me.tlpDaftar.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpDaftar.Name = "tlpDaftar"
        Me.tlpDaftar.RowCount = 5
        Me.tlpDaftar.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpDaftar.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpDaftar.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpDaftar.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpDaftar.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpDaftar.Size = New System.Drawing.Size(998, 372)
        Me.tlpDaftar.TabIndex = 0
        '
        'tlpDaftarTitle
        '
        Me.tlpDaftarTitle.AutoSize = True
        Me.tlpDaftarTitle.BackColor = System.Drawing.SystemColors.ControlLight
        Me.tlpDaftarTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpDaftarTitle.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.tlpDaftarTitle.ForeColor = System.Drawing.SystemColors.ControlText
        Me.tlpDaftarTitle.Location = New System.Drawing.Point(10, 10)
        Me.tlpDaftarTitle.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.tlpDaftarTitle.Name = "tlpDaftarTitle"
        Me.tlpDaftarTitle.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.tlpDaftarTitle.Size = New System.Drawing.Size(978, 46)
        Me.tlpDaftarTitle.TabIndex = 0
        Me.tlpDaftarTitle.Text = "Daftar Transaksi"
        Me.tlpDaftarTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblJumlahTransaksi
        '
        Me.lblJumlahTransaksi.AutoSize = True
        Me.lblJumlahTransaksi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJumlahTransaksi.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblJumlahTransaksi.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblJumlahTransaksi.Location = New System.Drawing.Point(10, 76)
        Me.lblJumlahTransaksi.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblJumlahTransaksi.Name = "lblJumlahTransaksi"
        Me.lblJumlahTransaksi.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblJumlahTransaksi.Size = New System.Drawing.Size(978, 35)
        Me.lblJumlahTransaksi.TabIndex = 1
        Me.lblJumlahTransaksi.Text = "3 transaksi"
        Me.lblJumlahTransaksi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'dgvTransaksi
        '
        Me.dgvTransaksi.AllowUserToAddRows = False
        Me.dgvTransaksi.AllowUserToDeleteRows = False
        Me.dgvTransaksi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvTransaksi.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvTransaksi.BackgroundColor = System.Drawing.SystemColors.Window
        Me.dgvTransaksi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvTransaksi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvTransaksi.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dgvTransaksi.Location = New System.Drawing.Point(10, 131)
        Me.dgvTransaksi.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.dgvTransaksi.MultiSelect = False
        Me.dgvTransaksi.Name = "dgvTransaksi"
        Me.dgvTransaksi.ReadOnly = True
        Me.dgvTransaksi.RowHeadersVisible = False
        Me.dgvTransaksi.RowHeadersWidth = 82
        Me.dgvTransaksi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvTransaksi.Size = New System.Drawing.Size(978, 1)
        Me.dgvTransaksi.TabIndex = 2
        '
        'pnlTransaksiTerpilih
        '
        Me.pnlTransaksiTerpilih.AutoSize = True
        Me.pnlTransaksiTerpilih.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.pnlTransaksiTerpilih.BackColor = System.Drawing.SystemColors.ControlLight
        Me.pnlTransaksiTerpilih.ColumnCount = 1
        Me.pnlTransaksiTerpilih.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlTransaksiTerpilih.Controls.Add(Me.lblTerpilih, 0, 0)
        Me.pnlTransaksiTerpilih.Controls.Add(Me.pnlKasirTerpilih, 0, 1)
        Me.pnlTransaksiTerpilih.Controls.Add(Me.pnlNominal, 0, 2)
        Me.pnlTransaksiTerpilih.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTransaksiTerpilih.Location = New System.Drawing.Point(0, 123)
        Me.pnlTransaksiTerpilih.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlTransaksiTerpilih.Name = "pnlTransaksiTerpilih"
        Me.pnlTransaksiTerpilih.RowCount = 3
        Me.pnlTransaksiTerpilih.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.pnlTransaksiTerpilih.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.pnlTransaksiTerpilih.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.pnlTransaksiTerpilih.Size = New System.Drawing.Size(998, 171)
        Me.pnlTransaksiTerpilih.TabIndex = 3
        '
        'lblTerpilih
        '
        Me.lblTerpilih.AutoSize = True
        Me.lblTerpilih.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTerpilih.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblTerpilih.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTerpilih.Location = New System.Drawing.Point(10, 10)
        Me.lblTerpilih.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblTerpilih.Name = "lblTerpilih"
        Me.lblTerpilih.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblTerpilih.Size = New System.Drawing.Size(978, 38)
        Me.lblTerpilih.TabIndex = 0
        Me.lblTerpilih.Text = "Transaksi Terpilih"
        Me.lblTerpilih.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlKasirTerpilih
        '
        Me.pnlKasirTerpilih.AutoSize = True
        Me.pnlKasirTerpilih.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.pnlKasirTerpilih.BackColor = System.Drawing.SystemColors.Control
        Me.pnlKasirTerpilih.ColumnCount = 2
        Me.pnlKasirTerpilih.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.pnlKasirTerpilih.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlKasirTerpilih.Controls.Add(Me.lblKasirCaption, 0, 0)
        Me.pnlKasirTerpilih.Controls.Add(Me.lblKasirValue, 1, 0)
        Me.pnlKasirTerpilih.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKasirTerpilih.Location = New System.Drawing.Point(0, 58)
        Me.pnlKasirTerpilih.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlKasirTerpilih.Name = "pnlKasirTerpilih"
        Me.pnlKasirTerpilih.RowCount = 1
        Me.pnlKasirTerpilih.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.pnlKasirTerpilih.Size = New System.Drawing.Size(998, 58)
        Me.pnlKasirTerpilih.TabIndex = 1
        '
        'lblKasirCaption
        '
        Me.lblKasirCaption.AutoSize = True
        Me.lblKasirCaption.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKasirCaption.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblKasirCaption.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblKasirCaption.Location = New System.Drawing.Point(10, 10)
        Me.lblKasirCaption.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblKasirCaption.Name = "lblKasirCaption"
        Me.lblKasirCaption.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblKasirCaption.Size = New System.Drawing.Size(58, 38)
        Me.lblKasirCaption.TabIndex = 0
        Me.lblKasirCaption.Text = "Kasir:"
        Me.lblKasirCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblKasirValue
        '
        Me.lblKasirValue.AutoSize = True
        Me.lblKasirValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKasirValue.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblKasirValue.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblKasirValue.Location = New System.Drawing.Point(88, 10)
        Me.lblKasirValue.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblKasirValue.Name = "lblKasirValue"
        Me.lblKasirValue.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblKasirValue.Size = New System.Drawing.Size(900, 38)
        Me.lblKasirValue.TabIndex = 1
        Me.lblKasirValue.Text = "kasir"
        Me.lblKasirValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlNominal
        '
        Me.pnlNominal.AutoSize = True
        Me.pnlNominal.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.pnlNominal.BackColor = System.Drawing.SystemColors.Control
        Me.pnlNominal.ColumnCount = 4
        Me.pnlNominal.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.pnlNominal.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.pnlNominal.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.pnlNominal.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.pnlNominal.Controls.Add(Me.lblDibayarCaption, 0, 0)
        Me.pnlNominal.Controls.Add(Me.lblDibayarValue, 1, 0)
        Me.pnlNominal.Controls.Add(Me.lblKembaliCaption, 2, 0)
        Me.pnlNominal.Controls.Add(Me.lblKembaliValue, 3, 0)
        Me.pnlNominal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlNominal.Location = New System.Drawing.Point(0, 116)
        Me.pnlNominal.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlNominal.Name = "pnlNominal"
        Me.pnlNominal.RowCount = 1
        Me.pnlNominal.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.pnlNominal.Size = New System.Drawing.Size(998, 55)
        Me.pnlNominal.TabIndex = 2
        '
        'lblDibayarCaption
        '
        Me.lblDibayarCaption.AutoSize = True
        Me.lblDibayarCaption.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblDibayarCaption.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblDibayarCaption.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblDibayarCaption.Location = New System.Drawing.Point(10, 10)
        Me.lblDibayarCaption.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblDibayarCaption.Name = "lblDibayarCaption"
        Me.lblDibayarCaption.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblDibayarCaption.Size = New System.Drawing.Size(77, 35)
        Me.lblDibayarCaption.TabIndex = 0
        Me.lblDibayarCaption.Text = "Dibayar:"
        Me.lblDibayarCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblDibayarValue
        '
        Me.lblDibayarValue.AutoSize = True
        Me.lblDibayarValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblDibayarValue.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblDibayarValue.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblDibayarValue.Location = New System.Drawing.Point(107, 10)
        Me.lblDibayarValue.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblDibayarValue.Name = "lblDibayarValue"
        Me.lblDibayarValue.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblDibayarValue.Size = New System.Drawing.Size(371, 35)
        Me.lblDibayarValue.TabIndex = 1
        Me.lblDibayarValue.Text = "Rp800.000"
        Me.lblDibayarValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblKembaliCaption
        '
        Me.lblKembaliCaption.AutoSize = True
        Me.lblKembaliCaption.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKembaliCaption.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblKembaliCaption.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblKembaliCaption.Location = New System.Drawing.Point(498, 10)
        Me.lblKembaliCaption.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblKembaliCaption.Name = "lblKembaliCaption"
        Me.lblKembaliCaption.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblKembaliCaption.Size = New System.Drawing.Size(98, 35)
        Me.lblKembaliCaption.TabIndex = 2
        Me.lblKembaliCaption.Text = "Kembalian:"
        Me.lblKembaliCaption.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblKembaliValue
        '
        Me.lblKembaliValue.AutoSize = True
        Me.lblKembaliValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKembaliValue.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblKembaliValue.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblKembaliValue.Location = New System.Drawing.Point(616, 10)
        Me.lblKembaliValue.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.lblKembaliValue.Name = "lblKembaliValue"
        Me.lblKembaliValue.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.lblKembaliValue.Size = New System.Drawing.Size(372, 35)
        Me.lblKembaliValue.TabIndex = 3
        Me.lblKembaliValue.Text = "Rp45.000"
        Me.lblKembaliValue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnKembali
        '
        Me.btnKembali.AutoSize = True
        Me.btnKembali.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.btnKembali.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnKembali.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnKembali.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnKembali.Location = New System.Drawing.Point(10, 304)
        Me.btnKembali.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.btnKembali.MinimumSize = New System.Drawing.Size(0, 54)
        Me.btnKembali.Name = "btnKembali"
        Me.btnKembali.Padding = New System.Windows.Forms.Padding(12, 10, 12, 10)
        Me.btnKembali.Size = New System.Drawing.Size(978, 58)
        Me.btnKembali.TabIndex = 4
        Me.btnKembali.Text = "Kembali ke Utama Kasir   (Esc)"
        Me.btnKembali.UseMnemonic = False
        Me.btnKembali.UseVisualStyleBackColor = True
        '
        'tlpPreview
        '
        Me.tlpPreview.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.tlpPreview.BackColor = System.Drawing.SystemColors.Control
        Me.tlpPreview.ColumnCount = 1
        Me.tlpPreview.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpPreview.Controls.Add(Me.tlpPreviewTitle, 0, 0)
        Me.tlpPreview.Controls.Add(Me.rtbNota, 0, 1)
        Me.tlpPreview.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpPreview.Location = New System.Drawing.Point(998, 0)
        Me.tlpPreview.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpPreview.Name = "tlpPreview"
        Me.tlpPreview.RowCount = 2
        Me.tlpPreview.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.tlpPreview.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpPreview.Size = New System.Drawing.Size(444, 372)
        Me.tlpPreview.TabIndex = 1
        '
        'tlpPreviewTitle
        '
        Me.tlpPreviewTitle.AutoSize = True
        Me.tlpPreviewTitle.BackColor = System.Drawing.SystemColors.ControlLight
        Me.tlpPreviewTitle.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpPreviewTitle.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.tlpPreviewTitle.ForeColor = System.Drawing.SystemColors.ControlText
        Me.tlpPreviewTitle.Location = New System.Drawing.Point(10, 10)
        Me.tlpPreviewTitle.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.tlpPreviewTitle.Name = "tlpPreviewTitle"
        Me.tlpPreviewTitle.Padding = New System.Windows.Forms.Padding(0, 5, 0, 5)
        Me.tlpPreviewTitle.Size = New System.Drawing.Size(424, 46)
        Me.tlpPreviewTitle.TabIndex = 0
        Me.tlpPreviewTitle.Text = "Pratinjau Nota"
        Me.tlpPreviewTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'rtbNota
        '
        Me.rtbNota.BackColor = System.Drawing.SystemColors.Window
        Me.rtbNota.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.rtbNota.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rtbNota.Font = New System.Drawing.Font("Consolas", 10.0!)
        Me.rtbNota.Location = New System.Drawing.Point(14, 80)
        Me.rtbNota.Margin = New System.Windows.Forms.Padding(14, 14, 14, 14)
        Me.rtbNota.Name = "rtbNota"
        Me.rtbNota.ReadOnly = True
        Me.rtbNota.Size = New System.Drawing.Size(416, 278)
        Me.rtbNota.TabIndex = 1
        Me.rtbNota.Text = ""
        Me.rtbNota.WordWrap = False
        '
        'FrmRiwayatPenjualan
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(144.0!, 144.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.ClientSize = New System.Drawing.Size(1442, 791)
        Me.Controls.Add(Me.tlpRoot)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.MinimumSize = New System.Drawing.Size(1184, 706)
        Me.Name = "FrmRiwayatPenjualan"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "AgriMart - Riwayat Penjualan"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.tlpRoot.ResumeLayout(False)
        Me.tlpRoot.PerformLayout()
        Me.pnlAppHeader.ResumeLayout(False)
        Me.pnlAppHeader.PerformLayout()
        Me.pnlTitle.ResumeLayout(False)
        Me.pnlTitle.PerformLayout()
        Me.pnlStatus.ResumeLayout(False)
        Me.pnlStatus.PerformLayout()
        Me.pnlFilter.ResumeLayout(False)
        Me.pnlFilter.PerformLayout()
        Me.pnlTanggal.ResumeLayout(False)
        Me.pnlTanggal.PerformLayout()
        Me.pnlCariNota.ResumeLayout(False)
        Me.pnlCariNota.PerformLayout()
        Me.tlpMain.ResumeLayout(False)
        Me.tlpDaftar.ResumeLayout(False)
        Me.tlpDaftar.PerformLayout()
        CType(Me.dgvTransaksi, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTransaksiTerpilih.ResumeLayout(False)
        Me.pnlTransaksiTerpilih.PerformLayout()
        Me.pnlKasirTerpilih.ResumeLayout(False)
        Me.pnlKasirTerpilih.PerformLayout()
        Me.pnlNominal.ResumeLayout(False)
        Me.pnlNominal.PerformLayout()
        Me.tlpPreview.ResumeLayout(False)
        Me.tlpPreview.PerformLayout()
        Me.ResumeLayout(False)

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

