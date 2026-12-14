Imports System.Drawing
Imports System.Windows.Forms

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPembayaran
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
        Dim DataGridViewCellStyle5 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmPembayaran))
        Me.tlpRoot = New System.Windows.Forms.TableLayoutPanel()
        Me.lblBrand = New System.Windows.Forms.Label()
        Me.pnlInfo = New System.Windows.Forms.TableLayoutPanel()
        Me.lblNoNota = New System.Windows.Forms.Label()
        Me.lblTanggal = New System.Windows.Forms.Label()
        Me.lblKasir = New System.Windows.Forms.Label()
        Me.tlpMain = New System.Windows.Forms.TableLayoutPanel()
        Me.tlpSummary = New System.Windows.Forms.TableLayoutPanel()
        Me.lblRingkasan = New System.Windows.Forms.Label()
        Me.dgvRingkasan = New System.Windows.Forms.DataGridView()
        Me.lblJumlahJenis = New System.Windows.Forms.Label()
        Me.pnlTotal = New System.Windows.Forms.TableLayoutPanel()
        Me.lblTagihan = New System.Windows.Forms.Label()
        Me.lblTotalTagihan = New System.Windows.Forms.Label()
        Me.tlpPayment = New System.Windows.Forms.TableLayoutPanel()
        Me.lblDetail = New System.Windows.Forms.Label()
        Me.lblMetode = New System.Windows.Forms.Label()
        Me.pnlMetode = New System.Windows.Forms.TableLayoutPanel()
        Me.rdoTunai = New System.Windows.Forms.RadioButton()
        Me.rdoQRIS = New System.Windows.Forms.RadioButton()
        Me.lblJumlahBayar = New System.Windows.Forms.Label()
        Me.txtJumlahBayar = New System.Windows.Forms.TextBox()
        Me.lblPetunjukBayar = New System.Windows.Forms.Label()
        Me.pnlKembalian = New System.Windows.Forms.TableLayoutPanel()
        Me.lblKembali = New System.Windows.Forms.Label()
        Me.lblKembalianValue = New System.Windows.Forms.Label()
        Me.lblStatusBayar = New System.Windows.Forms.Label()
        Me.chkCetakNota = New System.Windows.Forms.CheckBox()
        Me.pnlAksi = New System.Windows.Forms.TableLayoutPanel()
        Me.btnKembali = New System.Windows.Forms.Button()
        Me.btnSimpanCetak = New System.Windows.Forms.Button()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.tlpRoot.SuspendLayout()
        Me.pnlInfo.SuspendLayout()
        Me.tlpMain.SuspendLayout()
        Me.tlpSummary.SuspendLayout()
        CType(Me.dgvRingkasan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlTotal.SuspendLayout()
        Me.tlpPayment.SuspendLayout()
        Me.pnlMetode.SuspendLayout()
        Me.pnlKembalian.SuspendLayout()
        Me.pnlAksi.SuspendLayout()
        Me.SuspendLayout()
        '
        'tlpRoot
        '
        Me.tlpRoot.ColumnCount = 1
        Me.tlpRoot.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpRoot.Controls.Add(Me.lblBrand, 0, 0)
        Me.tlpRoot.Controls.Add(Me.pnlInfo, 0, 1)
        Me.tlpRoot.Controls.Add(Me.tlpMain, 0, 2)
        Me.tlpRoot.Controls.Add(Me.lblStatus, 0, 3)
        Me.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpRoot.Location = New System.Drawing.Point(0, 0)
        Me.tlpRoot.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpRoot.Name = "tlpRoot"
        Me.tlpRoot.RowCount = 4
        Me.tlpRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54.0!))
        Me.tlpRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70.0!))
        Me.tlpRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 53.0!))
        Me.tlpRoot.Size = New System.Drawing.Size(1442, 791)
        Me.tlpRoot.TabIndex = 0
        '
        'lblBrand
        '
        Me.lblBrand.AutoEllipsis = True
        Me.lblBrand.BackColor = System.Drawing.SystemColors.Control
        Me.lblBrand.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblBrand.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(77, Byte), Integer), CType(CType(54, Byte), Integer))
        Me.lblBrand.Location = New System.Drawing.Point(0, 0)
        Me.lblBrand.Margin = New System.Windows.Forms.Padding(0)
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Padding = New System.Windows.Forms.Padding(14, 0, 14, 0)
        Me.lblBrand.Size = New System.Drawing.Size(1442, 54)
        Me.lblBrand.TabIndex = 0
        Me.lblBrand.Text = "AgriMart   /   Pembayaran"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblBrand.UseMnemonic = False
        '
        'pnlInfo
        '
        Me.pnlInfo.ColumnCount = 3
        Me.pnlInfo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.0!))
        Me.pnlInfo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 28.0!))
        Me.pnlInfo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 27.0!))
        Me.pnlInfo.Controls.Add(Me.lblNoNota, 0, 0)
        Me.pnlInfo.Controls.Add(Me.lblTanggal, 1, 0)
        Me.pnlInfo.Controls.Add(Me.lblKasir, 2, 0)
        Me.pnlInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlInfo.Location = New System.Drawing.Point(0, 54)
        Me.pnlInfo.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlInfo.Name = "pnlInfo"
        Me.pnlInfo.RowCount = 1
        Me.pnlInfo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlInfo.Size = New System.Drawing.Size(1442, 70)
        Me.pnlInfo.TabIndex = 1
        '
        'lblNoNota
        '
        Me.lblNoNota.AutoEllipsis = True
        Me.lblNoNota.BackColor = System.Drawing.SystemColors.Control
        Me.lblNoNota.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNoNota.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblNoNota.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblNoNota.Location = New System.Drawing.Point(0, 0)
        Me.lblNoNota.Margin = New System.Windows.Forms.Padding(0)
        Me.lblNoNota.Name = "lblNoNota"
        Me.lblNoNota.Padding = New System.Windows.Forms.Padding(14, 0, 14, 0)
        Me.lblNoNota.Size = New System.Drawing.Size(648, 70)
        Me.lblNoNota.TabIndex = 0
        Me.lblNoNota.Text = "No. Nota"
        Me.lblNoNota.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblNoNota.UseMnemonic = False
        '
        'lblTanggal
        '
        Me.lblTanggal.AutoEllipsis = True
        Me.lblTanggal.BackColor = System.Drawing.SystemColors.Control
        Me.lblTanggal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTanggal.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblTanggal.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTanggal.Location = New System.Drawing.Point(648, 0)
        Me.lblTanggal.Margin = New System.Windows.Forms.Padding(0)
        Me.lblTanggal.Name = "lblTanggal"
        Me.lblTanggal.Padding = New System.Windows.Forms.Padding(14, 0, 14, 0)
        Me.lblTanggal.Size = New System.Drawing.Size(403, 70)
        Me.lblTanggal.TabIndex = 1
        Me.lblTanggal.Text = "Tanggal"
        Me.lblTanggal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblTanggal.UseMnemonic = False
        '
        'lblKasir
        '
        Me.lblKasir.AutoEllipsis = True
        Me.lblKasir.BackColor = System.Drawing.SystemColors.Control
        Me.lblKasir.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKasir.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblKasir.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblKasir.Location = New System.Drawing.Point(1051, 0)
        Me.lblKasir.Margin = New System.Windows.Forms.Padding(0)
        Me.lblKasir.Name = "lblKasir"
        Me.lblKasir.Padding = New System.Windows.Forms.Padding(14, 0, 14, 0)
        Me.lblKasir.Size = New System.Drawing.Size(391, 70)
        Me.lblKasir.TabIndex = 2
        Me.lblKasir.Text = "Kasir"
        Me.lblKasir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblKasir.UseMnemonic = False
        '
        'tlpMain
        '
        Me.tlpMain.ColumnCount = 2
        Me.tlpMain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.0!))
        Me.tlpMain.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45.0!))
        Me.tlpMain.Controls.Add(Me.tlpSummary, 0, 0)
        Me.tlpMain.Controls.Add(Me.tlpPayment, 1, 0)
        Me.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpMain.Location = New System.Drawing.Point(0, 124)
        Me.tlpMain.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpMain.Name = "tlpMain"
        Me.tlpMain.RowCount = 1
        Me.tlpMain.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpMain.Size = New System.Drawing.Size(1442, 614)
        Me.tlpMain.TabIndex = 2
        '
        'tlpSummary
        '
        Me.tlpSummary.ColumnCount = 1
        Me.tlpSummary.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpSummary.Controls.Add(Me.lblRingkasan, 0, 0)
        Me.tlpSummary.Controls.Add(Me.dgvRingkasan, 0, 1)
        Me.tlpSummary.Controls.Add(Me.lblJumlahJenis, 0, 2)
        Me.tlpSummary.Controls.Add(Me.pnlTotal, 0, 3)
        Me.tlpSummary.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpSummary.Location = New System.Drawing.Point(0, 0)
        Me.tlpSummary.Margin = New System.Windows.Forms.Padding(0, 0, 10, 0)
        Me.tlpSummary.Name = "tlpSummary"
        Me.tlpSummary.RowCount = 4
        Me.tlpSummary.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54.0!))
        Me.tlpSummary.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpSummary.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65.0!))
        Me.tlpSummary.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 96.0!))
        Me.tlpSummary.Size = New System.Drawing.Size(783, 614)
        Me.tlpSummary.TabIndex = 0
        '
        'lblRingkasan
        '
        Me.lblRingkasan.AutoEllipsis = True
        Me.lblRingkasan.BackColor = System.Drawing.SystemColors.ControlLight
        Me.lblRingkasan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblRingkasan.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblRingkasan.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblRingkasan.Location = New System.Drawing.Point(0, 0)
        Me.lblRingkasan.Margin = New System.Windows.Forms.Padding(0)
        Me.lblRingkasan.Name = "lblRingkasan"
        Me.lblRingkasan.Padding = New System.Windows.Forms.Padding(14, 0, 14, 0)
        Me.lblRingkasan.Size = New System.Drawing.Size(783, 54)
        Me.lblRingkasan.TabIndex = 0
        Me.lblRingkasan.Text = "Ringkasan Belanja"
        Me.lblRingkasan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblRingkasan.UseMnemonic = False
        '
        'dgvRingkasan
        '
        Me.dgvRingkasan.AllowUserToAddRows = False
        Me.dgvRingkasan.AllowUserToDeleteRows = False
        Me.dgvRingkasan.AllowUserToResizeRows = False
        Me.dgvRingkasan.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRingkasan.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvRingkasan.BackgroundColor = System.Drawing.SystemColors.Window
        Me.dgvRingkasan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle5.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        DataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvRingkasan.DefaultCellStyle = DataGridViewCellStyle5
        Me.dgvRingkasan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvRingkasan.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.dgvRingkasan.Location = New System.Drawing.Point(10, 64)
        Me.dgvRingkasan.Margin = New System.Windows.Forms.Padding(10, 10, 10, 10)
        Me.dgvRingkasan.MultiSelect = False
        Me.dgvRingkasan.Name = "dgvRingkasan"
        Me.dgvRingkasan.ReadOnly = True
        Me.dgvRingkasan.RowHeadersVisible = False
        Me.dgvRingkasan.RowHeadersWidth = 82
        Me.dgvRingkasan.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvRingkasan.Size = New System.Drawing.Size(763, 379)
        Me.dgvRingkasan.TabIndex = 1
        Me.dgvRingkasan.TabStop = False
        '
        'lblJumlahJenis
        '
        Me.lblJumlahJenis.AutoEllipsis = True
        Me.lblJumlahJenis.BackColor = System.Drawing.SystemColors.Control
        Me.lblJumlahJenis.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJumlahJenis.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblJumlahJenis.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblJumlahJenis.Location = New System.Drawing.Point(0, 453)
        Me.lblJumlahJenis.Margin = New System.Windows.Forms.Padding(0)
        Me.lblJumlahJenis.Name = "lblJumlahJenis"
        Me.lblJumlahJenis.Padding = New System.Windows.Forms.Padding(14, 0, 14, 0)
        Me.lblJumlahJenis.Size = New System.Drawing.Size(783, 65)
        Me.lblJumlahJenis.TabIndex = 2
        Me.lblJumlahJenis.Text = "0 jenis barang"
        Me.lblJumlahJenis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblJumlahJenis.UseMnemonic = False
        '
        'pnlTotal
        '
        Me.pnlTotal.ColumnCount = 2
        Me.pnlTotal.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 198.0!))
        Me.pnlTotal.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlTotal.Controls.Add(Me.lblTagihan, 0, 0)
        Me.pnlTotal.Controls.Add(Me.lblTotalTagihan, 1, 0)
        Me.pnlTotal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTotal.Location = New System.Drawing.Point(0, 518)
        Me.pnlTotal.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlTotal.Name = "pnlTotal"
        Me.pnlTotal.RowCount = 1
        Me.pnlTotal.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlTotal.Size = New System.Drawing.Size(783, 96)
        Me.pnlTotal.TabIndex = 3
        '
        'lblTagihan
        '
        Me.lblTagihan.AutoEllipsis = True
        Me.lblTagihan.BackColor = System.Drawing.SystemColors.Control
        Me.lblTagihan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTagihan.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblTagihan.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTagihan.Location = New System.Drawing.Point(0, 0)
        Me.lblTagihan.Margin = New System.Windows.Forms.Padding(0)
        Me.lblTagihan.Name = "lblTagihan"
        Me.lblTagihan.Padding = New System.Windows.Forms.Padding(14, 0, 14, 0)
        Me.lblTagihan.Size = New System.Drawing.Size(198, 96)
        Me.lblTagihan.TabIndex = 0
        Me.lblTagihan.Text = "Total Tagihan"
        Me.lblTagihan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblTagihan.UseMnemonic = False
        '
        'lblTotalTagihan
        '
        Me.lblTotalTagihan.AutoEllipsis = True
        Me.lblTotalTagihan.BackColor = System.Drawing.SystemColors.Control
        Me.lblTotalTagihan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTotalTagihan.Font = New System.Drawing.Font("Segoe UI", 21.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalTagihan.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTotalTagihan.Location = New System.Drawing.Point(198, 0)
        Me.lblTotalTagihan.Margin = New System.Windows.Forms.Padding(0)
        Me.lblTotalTagihan.Name = "lblTotalTagihan"
        Me.lblTotalTagihan.Padding = New System.Windows.Forms.Padding(14, 0, 14, 0)
        Me.lblTotalTagihan.Size = New System.Drawing.Size(585, 96)
        Me.lblTotalTagihan.TabIndex = 1
        Me.lblTotalTagihan.Text = "Rp0"
        Me.lblTotalTagihan.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblTotalTagihan.UseMnemonic = False
        '
        'tlpPayment
        '
        Me.tlpPayment.ColumnCount = 1
        Me.tlpPayment.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpPayment.Controls.Add(Me.lblDetail, 0, 0)
        Me.tlpPayment.Controls.Add(Me.lblMetode, 0, 1)
        Me.tlpPayment.Controls.Add(Me.pnlMetode, 0, 2)
        Me.tlpPayment.Controls.Add(Me.lblJumlahBayar, 0, 3)
        Me.tlpPayment.Controls.Add(Me.txtJumlahBayar, 0, 4)
        Me.tlpPayment.Controls.Add(Me.lblPetunjukBayar, 0, 5)
        Me.tlpPayment.Controls.Add(Me.pnlKembalian, 0, 6)
        Me.tlpPayment.Controls.Add(Me.lblStatusBayar, 0, 7)
        Me.tlpPayment.Controls.Add(Me.chkCetakNota, 0, 8)
        Me.tlpPayment.Controls.Add(Me.pnlAksi, 0, 10)
        Me.tlpPayment.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpPayment.Location = New System.Drawing.Point(803, 0)
        Me.tlpPayment.Margin = New System.Windows.Forms.Padding(10, 0, 0, 0)
        Me.tlpPayment.Name = "tlpPayment"
        Me.tlpPayment.RowCount = 11
        Me.tlpPayment.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54.0!))
        Me.tlpPayment.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 53.0!))
        Me.tlpPayment.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 65.0!))
        Me.tlpPayment.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50.0!))
        Me.tlpPayment.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 82.0!))
        Me.tlpPayment.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48.0!))
        Me.tlpPayment.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 94.0!))
        Me.tlpPayment.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 54.0!))
        Me.tlpPayment.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60.0!))
        Me.tlpPayment.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpPayment.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 96.0!))
        Me.tlpPayment.Size = New System.Drawing.Size(639, 614)
        Me.tlpPayment.TabIndex = 1
        '
        'lblDetail
        '
        Me.lblDetail.AutoEllipsis = True
        Me.lblDetail.BackColor = System.Drawing.SystemColors.ControlLight
        Me.lblDetail.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblDetail.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblDetail.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblDetail.Location = New System.Drawing.Point(0, 0)
        Me.lblDetail.Margin = New System.Windows.Forms.Padding(0)
        Me.lblDetail.Name = "lblDetail"
        Me.lblDetail.Padding = New System.Windows.Forms.Padding(14, 0, 14, 0)
        Me.lblDetail.Size = New System.Drawing.Size(639, 54)
        Me.lblDetail.TabIndex = 0
        Me.lblDetail.Text = "Detail Pembayaran"
        Me.lblDetail.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblDetail.UseMnemonic = False
        '
        'lblMetode
        '
        Me.lblMetode.AutoEllipsis = True
        Me.lblMetode.BackColor = System.Drawing.SystemColors.Control
        Me.lblMetode.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblMetode.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblMetode.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblMetode.Location = New System.Drawing.Point(0, 54)
        Me.lblMetode.Margin = New System.Windows.Forms.Padding(0)
        Me.lblMetode.Name = "lblMetode"
        Me.lblMetode.Padding = New System.Windows.Forms.Padding(14, 0, 14, 0)
        Me.lblMetode.Size = New System.Drawing.Size(639, 53)
        Me.lblMetode.TabIndex = 1
        Me.lblMetode.Text = "Metode Pembayaran"
        Me.lblMetode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblMetode.UseMnemonic = False
        '
        'pnlMetode
        '
        Me.pnlMetode.ColumnCount = 2
        Me.pnlMetode.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.pnlMetode.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.pnlMetode.Controls.Add(Me.rdoTunai, 0, 0)
        Me.pnlMetode.Controls.Add(Me.rdoQRIS, 1, 0)
        Me.pnlMetode.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlMetode.Location = New System.Drawing.Point(0, 107)
        Me.pnlMetode.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlMetode.Name = "pnlMetode"
        Me.pnlMetode.RowCount = 1
        Me.pnlMetode.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlMetode.Size = New System.Drawing.Size(639, 65)
        Me.pnlMetode.TabIndex = 2
        '
        'rdoTunai
        '
        Me.rdoTunai.Checked = True
        Me.rdoTunai.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rdoTunai.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.rdoTunai.ForeColor = System.Drawing.SystemColors.ControlText
        Me.rdoTunai.Location = New System.Drawing.Point(0, 0)
        Me.rdoTunai.Margin = New System.Windows.Forms.Padding(0)
        Me.rdoTunai.Name = "rdoTunai"
        Me.rdoTunai.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
        Me.rdoTunai.Size = New System.Drawing.Size(319, 65)
        Me.rdoTunai.TabIndex = 0
        Me.rdoTunai.TabStop = True
        Me.rdoTunai.Text = "Tunai   (F2)"
        '
        'rdoQRIS
        '
        Me.rdoQRIS.Dock = System.Windows.Forms.DockStyle.Fill
        Me.rdoQRIS.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.rdoQRIS.ForeColor = System.Drawing.SystemColors.ControlText
        Me.rdoQRIS.Location = New System.Drawing.Point(319, 0)
        Me.rdoQRIS.Margin = New System.Windows.Forms.Padding(0)
        Me.rdoQRIS.Name = "rdoQRIS"
        Me.rdoQRIS.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
        Me.rdoQRIS.Size = New System.Drawing.Size(320, 65)
        Me.rdoQRIS.TabIndex = 1
        Me.rdoQRIS.Text = "QRIS   (F3)"
        '
        'lblJumlahBayar
        '
        Me.lblJumlahBayar.AutoEllipsis = True
        Me.lblJumlahBayar.BackColor = System.Drawing.SystemColors.Control
        Me.lblJumlahBayar.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblJumlahBayar.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblJumlahBayar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblJumlahBayar.Location = New System.Drawing.Point(0, 172)
        Me.lblJumlahBayar.Margin = New System.Windows.Forms.Padding(0)
        Me.lblJumlahBayar.Name = "lblJumlahBayar"
        Me.lblJumlahBayar.Padding = New System.Windows.Forms.Padding(14, 0, 14, 0)
        Me.lblJumlahBayar.Size = New System.Drawing.Size(639, 50)
        Me.lblJumlahBayar.TabIndex = 3
        Me.lblJumlahBayar.Text = "Uang Bayar (Rp)"
        Me.lblJumlahBayar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblJumlahBayar.UseMnemonic = False
        '
        'txtJumlahBayar
        '
        Me.txtJumlahBayar.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtJumlahBayar.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.txtJumlahBayar.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtJumlahBayar.Location = New System.Drawing.Point(14, 227)
        Me.txtJumlahBayar.Margin = New System.Windows.Forms.Padding(14, 5, 14, 0)
        Me.txtJumlahBayar.MaxLength = 22
        Me.txtJumlahBayar.Name = "txtJumlahBayar"
        Me.txtJumlahBayar.Size = New System.Drawing.Size(611, 61)
        Me.txtJumlahBayar.TabIndex = 0
        Me.txtJumlahBayar.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'lblPetunjukBayar
        '
        Me.lblPetunjukBayar.AutoEllipsis = True
        Me.lblPetunjukBayar.BackColor = System.Drawing.SystemColors.Control
        Me.lblPetunjukBayar.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblPetunjukBayar.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblPetunjukBayar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblPetunjukBayar.Location = New System.Drawing.Point(0, 304)
        Me.lblPetunjukBayar.Margin = New System.Windows.Forms.Padding(0)
        Me.lblPetunjukBayar.Name = "lblPetunjukBayar"
        Me.lblPetunjukBayar.Padding = New System.Windows.Forms.Padding(14, 0, 14, 0)
        Me.lblPetunjukBayar.Size = New System.Drawing.Size(639, 48)
        Me.lblPetunjukBayar.TabIndex = 4
        Me.lblPetunjukBayar.Text = "Contoh nominal 50.000"
        Me.lblPetunjukBayar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblPetunjukBayar.UseMnemonic = False
        '
        'pnlKembalian
        '
        Me.pnlKembalian.ColumnCount = 2
        Me.pnlKembalian.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 190.0!))
        Me.pnlKembalian.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlKembalian.Controls.Add(Me.lblKembali, 0, 0)
        Me.pnlKembalian.Controls.Add(Me.lblKembalianValue, 1, 0)
        Me.pnlKembalian.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKembalian.Location = New System.Drawing.Point(0, 352)
        Me.pnlKembalian.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlKembalian.Name = "pnlKembalian"
        Me.pnlKembalian.RowCount = 1
        Me.pnlKembalian.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlKembalian.Size = New System.Drawing.Size(639, 94)
        Me.pnlKembalian.TabIndex = 5
        '
        'lblKembali
        '
        Me.lblKembali.AutoEllipsis = True
        Me.lblKembali.BackColor = System.Drawing.SystemColors.Control
        Me.lblKembali.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKembali.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblKembali.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblKembali.Location = New System.Drawing.Point(0, 0)
        Me.lblKembali.Margin = New System.Windows.Forms.Padding(0)
        Me.lblKembali.Name = "lblKembali"
        Me.lblKembali.Padding = New System.Windows.Forms.Padding(14, 0, 14, 0)
        Me.lblKembali.Size = New System.Drawing.Size(190, 94)
        Me.lblKembali.TabIndex = 0
        Me.lblKembali.Text = "Kembalian"
        Me.lblKembali.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblKembali.UseMnemonic = False
        '
        'lblKembalianValue
        '
        Me.lblKembalianValue.AutoEllipsis = True
        Me.lblKembalianValue.BackColor = System.Drawing.SystemColors.Control
        Me.lblKembalianValue.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblKembalianValue.Font = New System.Drawing.Font("Segoe UI", 20.0!, System.Drawing.FontStyle.Bold)
        Me.lblKembalianValue.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblKembalianValue.Location = New System.Drawing.Point(190, 0)
        Me.lblKembalianValue.Margin = New System.Windows.Forms.Padding(0)
        Me.lblKembalianValue.Name = "lblKembalianValue"
        Me.lblKembalianValue.Padding = New System.Windows.Forms.Padding(14, 0, 14, 0)
        Me.lblKembalianValue.Size = New System.Drawing.Size(449, 94)
        Me.lblKembalianValue.TabIndex = 1
        Me.lblKembalianValue.Text = "Rp0"
        Me.lblKembalianValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        Me.lblKembalianValue.UseMnemonic = False
        '
        'lblStatusBayar
        '
        Me.lblStatusBayar.AutoEllipsis = True
        Me.lblStatusBayar.BackColor = System.Drawing.SystemColors.Control
        Me.lblStatusBayar.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblStatusBayar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblStatusBayar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblStatusBayar.Location = New System.Drawing.Point(0, 446)
        Me.lblStatusBayar.Margin = New System.Windows.Forms.Padding(0)
        Me.lblStatusBayar.Name = "lblStatusBayar"
        Me.lblStatusBayar.Padding = New System.Windows.Forms.Padding(14, 0, 14, 0)
        Me.lblStatusBayar.Size = New System.Drawing.Size(639, 54)
        Me.lblStatusBayar.TabIndex = 6
        Me.lblStatusBayar.Text = "Masukkan uang yang diterima."
        Me.lblStatusBayar.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblStatusBayar.UseMnemonic = False
        '
        'chkCetakNota
        '
        Me.chkCetakNota.Checked = True
        Me.chkCetakNota.CheckState = System.Windows.Forms.CheckState.Checked
        Me.chkCetakNota.Dock = System.Windows.Forms.DockStyle.Fill
        Me.chkCetakNota.Location = New System.Drawing.Point(0, 500)
        Me.chkCetakNota.Margin = New System.Windows.Forms.Padding(0)
        Me.chkCetakNota.Name = "chkCetakNota"
        Me.chkCetakNota.Padding = New System.Windows.Forms.Padding(14, 0, 0, 0)
        Me.chkCetakNota.Size = New System.Drawing.Size(639, 60)
        Me.chkCetakNota.TabIndex = 2
        Me.chkCetakNota.Text = "Cetak nota setelah disimpan   (F4)"
        '
        'pnlAksi
        '
        Me.pnlAksi.ColumnCount = 2
        Me.pnlAksi.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 210.0!))
        Me.pnlAksi.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlAksi.Controls.Add(Me.btnKembali, 0, 0)
        Me.pnlAksi.Controls.Add(Me.btnSimpanCetak, 1, 0)
        Me.pnlAksi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlAksi.Location = New System.Drawing.Point(0, 518)
        Me.pnlAksi.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlAksi.Name = "pnlAksi"
        Me.pnlAksi.RowCount = 1
        Me.pnlAksi.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlAksi.Size = New System.Drawing.Size(639, 96)
        Me.pnlAksi.TabIndex = 7
        '
        'btnKembali
        '
        Me.btnKembali.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnKembali.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnKembali.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnKembali.Location = New System.Drawing.Point(6, 6)
        Me.btnKembali.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.btnKembali.Name = "btnKembali"
        Me.btnKembali.Size = New System.Drawing.Size(198, 84)
        Me.btnKembali.TabIndex = 1
        Me.btnKembali.Text = "Kembali  (Esc)"
        Me.btnKembali.UseMnemonic = False
        Me.btnKembali.UseVisualStyleBackColor = True
        '
        'btnSimpanCetak
        '
        Me.btnSimpanCetak.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnSimpanCetak.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.btnSimpanCetak.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnSimpanCetak.Location = New System.Drawing.Point(216, 6)
        Me.btnSimpanCetak.Margin = New System.Windows.Forms.Padding(6, 6, 6, 6)
        Me.btnSimpanCetak.Name = "btnSimpanCetak"
        Me.btnSimpanCetak.Size = New System.Drawing.Size(417, 84)
        Me.btnSimpanCetak.TabIndex = 0
        Me.btnSimpanCetak.Text = "Simpan & Cetak  (F12)"
        Me.btnSimpanCetak.UseMnemonic = False
        Me.btnSimpanCetak.UseVisualStyleBackColor = True
        '
        'lblStatus
        '
        Me.lblStatus.AutoEllipsis = True
        Me.lblStatus.BackColor = System.Drawing.SystemColors.Control
        Me.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatus.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblStatus.Location = New System.Drawing.Point(0, 738)
        Me.lblStatus.Margin = New System.Windows.Forms.Padding(0)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Padding = New System.Windows.Forms.Padding(14, 0, 14, 0)
        Me.lblStatus.Size = New System.Drawing.Size(1442, 53)
        Me.lblStatus.TabIndex = 3
        Me.lblStatus.Text = "F2  Tunai     F3  QRIS     F4  Cetak nota     Enter / F12  Simpan     Esc  Kembal" &
    "i"
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblStatus.UseMnemonic = False
        '
        'FrmPembayaran
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(144.0!, 144.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(1442, 791)
        Me.Controls.Add(Me.tlpRoot)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(5, 5, 5, 5)
        Me.MinimumSize = New System.Drawing.Size(1424, 774)
        Me.Name = "FrmPembayaran"
        Me.Text = "AgriMart - Pembayaran"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.tlpRoot.ResumeLayout(False)
        Me.pnlInfo.ResumeLayout(False)
        Me.tlpMain.ResumeLayout(False)
        Me.tlpSummary.ResumeLayout(False)
        CType(Me.dgvRingkasan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlTotal.ResumeLayout(False)
        Me.tlpPayment.ResumeLayout(False)
        Me.tlpPayment.PerformLayout()
        Me.pnlMetode.ResumeLayout(False)
        Me.pnlKembalian.ResumeLayout(False)
        Me.pnlAksi.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents tlpRoot As TableLayoutPanel
    Friend WithEvents lblBrand As Label
    Friend WithEvents pnlInfo As TableLayoutPanel
    Friend WithEvents lblNoNota As Label
    Friend WithEvents lblTanggal As Label
    Friend WithEvents lblKasir As Label
    Friend WithEvents tlpMain As TableLayoutPanel
    Friend WithEvents tlpSummary As TableLayoutPanel
    Friend WithEvents lblRingkasan As Label
    Friend WithEvents dgvRingkasan As DataGridView
    Friend WithEvents lblJumlahJenis As Label
    Friend WithEvents pnlTotal As TableLayoutPanel
    Friend WithEvents lblTagihan As Label
    Friend WithEvents lblTotalTagihan As Label
    Friend WithEvents tlpPayment As TableLayoutPanel
    Friend WithEvents lblDetail As Label
    Friend WithEvents lblMetode As Label
    Friend WithEvents pnlMetode As TableLayoutPanel
    Friend WithEvents rdoTunai As RadioButton
    Friend WithEvents rdoQRIS As RadioButton
    Friend WithEvents lblJumlahBayar As Label
    Friend WithEvents txtJumlahBayar As TextBox
    Friend WithEvents lblPetunjukBayar As Label
    Friend WithEvents pnlKembalian As TableLayoutPanel
    Friend WithEvents lblKembali As Label
    Friend WithEvents lblKembalianValue As Label
    Friend WithEvents lblStatusBayar As Label
    Friend WithEvents chkCetakNota As CheckBox
    Friend WithEvents pnlAksi As TableLayoutPanel
    Friend WithEvents btnKembali As Button
    Friend WithEvents btnSimpanCetak As Button
    Friend WithEvents lblStatus As Label
End Class
