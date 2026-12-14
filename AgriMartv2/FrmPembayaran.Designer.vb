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
        Dim styleBaris As New DataGridViewCellStyle()
        Me.tlpRoot = New TableLayoutPanel()
        Me.lblBrand = New Label()
        Me.pnlInfo = New TableLayoutPanel()
        Me.lblNoNota = New Label()
        Me.lblTanggal = New Label()
        Me.lblKasir = New Label()
        Me.tlpMain = New TableLayoutPanel()
        Me.tlpSummary = New TableLayoutPanel()
        Me.lblRingkasan = New Label()
        Me.dgvRingkasan = New DataGridView()
        Me.lblJumlahJenis = New Label()
        Me.pnlTotal = New TableLayoutPanel()
        Me.lblTagihan = New Label()
        Me.lblTotalTagihan = New Label()
        Me.tlpPayment = New TableLayoutPanel()
        Me.lblDetail = New Label()
        Me.lblMetode = New Label()
        Me.pnlMetode = New TableLayoutPanel()
        Me.rdoTunai = New RadioButton()
        Me.rdoQRIS = New RadioButton()
        Me.lblJumlahBayar = New Label()
        Me.txtJumlahBayar = New TextBox()
        Me.lblPetunjukBayar = New Label()
        Me.pnlKembalian = New TableLayoutPanel()
        Me.lblKembali = New Label()
        Me.lblKembalianValue = New Label()
        Me.lblStatusBayar = New Label()
        Me.chkCetakNota = New CheckBox()
        Me.pnlAksi = New TableLayoutPanel()
        Me.btnKembali = New Button()
        Me.btnSimpanCetak = New Button()
        Me.lblStatus = New Label()
        Me.tlpRoot.SuspendLayout()
        Me.pnlInfo.SuspendLayout()
        Me.tlpMain.SuspendLayout()
        Me.tlpSummary.SuspendLayout()
        Me.pnlTotal.SuspendLayout()
        Me.tlpPayment.SuspendLayout()
        Me.pnlMetode.SuspendLayout()
        Me.pnlKembalian.SuspendLayout()
        Me.pnlAksi.SuspendLayout()
        CType(Me.dgvRingkasan, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        ' tlpRoot
        Me.tlpRoot.Name = "tlpRoot"
        Me.tlpRoot.Dock = DockStyle.Fill
        Me.tlpRoot.Margin = New Padding(0)
        Me.tlpRoot.ColumnCount = 1
        Me.tlpRoot.RowCount = 4
        Me.tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0!))
        Me.tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 46.0!))
        Me.tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        Me.tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 35.0!))
        Me.tlpRoot.Size = New Size(1280, 720)
        ' lblBrand
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Dock = DockStyle.Fill
        Me.lblBrand.Margin = New Padding(0)
        Me.tlpRoot.Controls.Add(Me.lblBrand, 0, 0)
        Me.lblBrand.Text = "AgriMart   /   Pembayaran"
        Me.lblBrand.Font = New Font("Segoe UI", 13.0!, FontStyle.Bold)
        Me.lblBrand.BackColor = System.Drawing.SystemColors.Control
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(0, 77, 54)
        Me.lblBrand.TextAlign = ContentAlignment.MiddleLeft
        Me.lblBrand.Padding = New Padding(10, 0, 10, 0)
        Me.lblBrand.AutoEllipsis = True
        Me.lblBrand.UseMnemonic = False
        ' pnlInfo
        Me.pnlInfo.Name = "pnlInfo"
        Me.pnlInfo.Dock = DockStyle.Fill
        Me.pnlInfo.Margin = New Padding(0)
        Me.tlpRoot.Controls.Add(Me.pnlInfo, 0, 1)
        Me.pnlInfo.ColumnCount = 3
        Me.pnlInfo.RowCount = 1
        Me.pnlInfo.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 45.0!))
        Me.pnlInfo.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 28.0!))
        Me.pnlInfo.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 27.0!))
        Me.pnlInfo.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        ' lblNoNota
        Me.lblNoNota.Name = "lblNoNota"
        Me.lblNoNota.Dock = DockStyle.Fill
        Me.lblNoNota.Margin = New Padding(0)
        Me.pnlInfo.Controls.Add(Me.lblNoNota, 0, 0)
        Me.lblNoNota.Text = "No. Nota"
        Me.lblNoNota.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.lblNoNota.BackColor = System.Drawing.SystemColors.Control
        Me.lblNoNota.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblNoNota.TextAlign = ContentAlignment.MiddleLeft
        Me.lblNoNota.Padding = New Padding(10, 0, 10, 0)
        Me.lblNoNota.AutoEllipsis = True
        Me.lblNoNota.UseMnemonic = False
        ' lblTanggal
        Me.lblTanggal.Name = "lblTanggal"
        Me.lblTanggal.Dock = DockStyle.Fill
        Me.lblTanggal.Margin = New Padding(0)
        Me.pnlInfo.Controls.Add(Me.lblTanggal, 1, 0)
        Me.lblTanggal.Text = "Tanggal"
        Me.lblTanggal.Font = New Font("Segoe UI", 10.0!, FontStyle.Regular)
        Me.lblTanggal.BackColor = System.Drawing.SystemColors.Control
        Me.lblTanggal.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTanggal.TextAlign = ContentAlignment.MiddleLeft
        Me.lblTanggal.Padding = New Padding(10, 0, 10, 0)
        Me.lblTanggal.AutoEllipsis = True
        Me.lblTanggal.UseMnemonic = False
        ' lblKasir
        Me.lblKasir.Name = "lblKasir"
        Me.lblKasir.Dock = DockStyle.Fill
        Me.lblKasir.Margin = New Padding(0)
        Me.pnlInfo.Controls.Add(Me.lblKasir, 2, 0)
        Me.lblKasir.Text = "Kasir"
        Me.lblKasir.Font = New Font("Segoe UI", 10.0!, FontStyle.Regular)
        Me.lblKasir.BackColor = System.Drawing.SystemColors.Control
        Me.lblKasir.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblKasir.TextAlign = ContentAlignment.MiddleLeft
        Me.lblKasir.Padding = New Padding(10, 0, 10, 0)
        Me.lblKasir.AutoEllipsis = True
        Me.lblKasir.UseMnemonic = False
        ' tlpMain
        Me.tlpMain.Name = "tlpMain"
        Me.tlpMain.Dock = DockStyle.Fill
        Me.tlpMain.Margin = New Padding(0)
        Me.tlpRoot.Controls.Add(Me.tlpMain, 0, 2)
        Me.tlpMain.ColumnCount = 2
        Me.tlpMain.RowCount = 1
        Me.tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 55.0!))
        Me.tlpMain.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 45.0!))
        Me.tlpMain.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        ' tlpSummary
        Me.tlpSummary.Name = "tlpSummary"
        Me.tlpSummary.Dock = DockStyle.Fill
        Me.tlpSummary.Margin = New Padding(0)
        Me.tlpMain.Controls.Add(Me.tlpSummary, 0, 0)
        Me.tlpSummary.ColumnCount = 1
        Me.tlpSummary.RowCount = 4
        Me.tlpSummary.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.tlpSummary.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0!))
        Me.tlpSummary.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        Me.tlpSummary.RowStyles.Add(New RowStyle(SizeType.Absolute, 43.0!))
        Me.tlpSummary.RowStyles.Add(New RowStyle(SizeType.Absolute, 64.0!))
        Me.tlpSummary.Margin = New Padding(0, 0, 6, 0)
        ' lblRingkasan
        Me.lblRingkasan.Name = "lblRingkasan"
        Me.lblRingkasan.Dock = DockStyle.Fill
        Me.lblRingkasan.Margin = New Padding(0)
        Me.tlpSummary.Controls.Add(Me.lblRingkasan, 0, 0)
        Me.lblRingkasan.Text = "Ringkasan Belanja"
        Me.lblRingkasan.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
        Me.lblRingkasan.BackColor = System.Drawing.SystemColors.ControlLight
        Me.lblRingkasan.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblRingkasan.TextAlign = ContentAlignment.MiddleLeft
        Me.lblRingkasan.Padding = New Padding(10, 0, 10, 0)
        Me.lblRingkasan.AutoEllipsis = True
        Me.lblRingkasan.UseMnemonic = False
        ' dgvRingkasan
        Me.dgvRingkasan.Name = "dgvRingkasan"
        Me.dgvRingkasan.Dock = DockStyle.Fill
        Me.dgvRingkasan.Margin = New Padding(6)
        Me.tlpSummary.Controls.Add(Me.dgvRingkasan, 0, 1)
        Me.dgvRingkasan.AllowUserToAddRows = False
        Me.dgvRingkasan.AllowUserToDeleteRows = False
        Me.dgvRingkasan.AllowUserToResizeRows = False
        Me.dgvRingkasan.RowHeadersVisible = False
        Me.dgvRingkasan.ReadOnly = True
        Me.dgvRingkasan.MultiSelect = False
        Me.dgvRingkasan.TabStop = False
        Me.dgvRingkasan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvRingkasan.ScrollBars = ScrollBars.Vertical
        Me.dgvRingkasan.BorderStyle = BorderStyle.FixedSingle
        Me.dgvRingkasan.BackgroundColor = System.Drawing.SystemColors.Window
        Me.dgvRingkasan.GridColor = System.Drawing.SystemColors.ControlDark
        Me.dgvRingkasan.Font = New Font("Segoe UI", 9.0F)
        Me.dgvRingkasan.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
        Me.dgvRingkasan.EnableHeadersVisualStyles = True
        Me.dgvRingkasan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        styleBaris.BackColor = System.Drawing.SystemColors.Window
        styleBaris.ForeColor = System.Drawing.SystemColors.WindowText
        styleBaris.SelectionBackColor = System.Drawing.SystemColors.Highlight
        styleBaris.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        Me.dgvRingkasan.DefaultCellStyle = styleBaris
        ' lblJumlahJenis
        Me.lblJumlahJenis.Name = "lblJumlahJenis"
        Me.lblJumlahJenis.Dock = DockStyle.Fill
        Me.lblJumlahJenis.Margin = New Padding(0)
        Me.tlpSummary.Controls.Add(Me.lblJumlahJenis, 0, 2)
        Me.lblJumlahJenis.Text = "0 jenis barang"
        Me.lblJumlahJenis.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.lblJumlahJenis.BackColor = System.Drawing.SystemColors.Control
        Me.lblJumlahJenis.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblJumlahJenis.TextAlign = ContentAlignment.MiddleLeft
        Me.lblJumlahJenis.Padding = New Padding(10, 0, 10, 0)
        Me.lblJumlahJenis.AutoEllipsis = True
        Me.lblJumlahJenis.UseMnemonic = False
        ' pnlTotal
        Me.pnlTotal.Name = "pnlTotal"
        Me.pnlTotal.Dock = DockStyle.Fill
        Me.pnlTotal.Margin = New Padding(0)
        Me.tlpSummary.Controls.Add(Me.pnlTotal, 0, 3)
        Me.pnlTotal.ColumnCount = 2
        Me.pnlTotal.RowCount = 1
        Me.pnlTotal.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 132.0!))
        Me.pnlTotal.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.pnlTotal.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        ' lblTagihan
        Me.lblTagihan.Name = "lblTagihan"
        Me.lblTagihan.Dock = DockStyle.Fill
        Me.lblTagihan.Margin = New Padding(0)
        Me.pnlTotal.Controls.Add(Me.lblTagihan, 0, 0)
        Me.lblTagihan.Text = "Total Tagihan"
        Me.lblTagihan.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold)
        Me.lblTagihan.BackColor = System.Drawing.SystemColors.Control
        Me.lblTagihan.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTagihan.TextAlign = ContentAlignment.MiddleLeft
        Me.lblTagihan.Padding = New Padding(10, 0, 10, 0)
        Me.lblTagihan.AutoEllipsis = True
        Me.lblTagihan.UseMnemonic = False
        ' lblTotalTagihan
        Me.lblTotalTagihan.Name = "lblTotalTagihan"
        Me.lblTotalTagihan.Dock = DockStyle.Fill
        Me.lblTotalTagihan.Margin = New Padding(0)
        Me.pnlTotal.Controls.Add(Me.lblTotalTagihan, 1, 0)
        Me.lblTotalTagihan.Text = "Rp0"
        Me.lblTotalTagihan.Font = New Font("Segoe UI", 21.0!, FontStyle.Bold)
        Me.lblTotalTagihan.BackColor = System.Drawing.SystemColors.Control
        Me.lblTotalTagihan.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTotalTagihan.TextAlign = ContentAlignment.MiddleRight
        Me.lblTotalTagihan.Padding = New Padding(10, 0, 10, 0)
        Me.lblTotalTagihan.AutoEllipsis = True
        Me.lblTotalTagihan.UseMnemonic = False
        ' tlpPayment
        Me.tlpPayment.Name = "tlpPayment"
        Me.tlpPayment.Dock = DockStyle.Fill
        Me.tlpPayment.Margin = New Padding(0)
        Me.tlpMain.Controls.Add(Me.tlpPayment, 1, 0)
        Me.tlpPayment.ColumnCount = 1
        Me.tlpPayment.RowCount = 11
        Me.tlpPayment.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.tlpPayment.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0!))
        Me.tlpPayment.RowStyles.Add(New RowStyle(SizeType.Absolute, 35.0!))
        Me.tlpPayment.RowStyles.Add(New RowStyle(SizeType.Absolute, 43.0!))
        Me.tlpPayment.RowStyles.Add(New RowStyle(SizeType.Absolute, 34.0!))
        Me.tlpPayment.RowStyles.Add(New RowStyle(SizeType.Absolute, 54.0!))
        Me.tlpPayment.RowStyles.Add(New RowStyle(SizeType.Absolute, 32.0!))
        Me.tlpPayment.RowStyles.Add(New RowStyle(SizeType.Absolute, 62.0!))
        Me.tlpPayment.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0!))
        Me.tlpPayment.RowStyles.Add(New RowStyle(SizeType.Absolute, 40.0!))
        Me.tlpPayment.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        Me.tlpPayment.RowStyles.Add(New RowStyle(SizeType.Absolute, 64.0!))
        Me.tlpPayment.Margin = New Padding(6, 0, 0, 0)
        ' lblDetail
        Me.lblDetail.Name = "lblDetail"
        Me.lblDetail.Dock = DockStyle.Fill
        Me.lblDetail.Margin = New Padding(0)
        Me.tlpPayment.Controls.Add(Me.lblDetail, 0, 0)
        Me.lblDetail.Text = "Detail Pembayaran"
        Me.lblDetail.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
        Me.lblDetail.BackColor = System.Drawing.SystemColors.ControlLight
        Me.lblDetail.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblDetail.TextAlign = ContentAlignment.MiddleLeft
        Me.lblDetail.Padding = New Padding(10, 0, 10, 0)
        Me.lblDetail.AutoEllipsis = True
        Me.lblDetail.UseMnemonic = False
        ' lblMetode
        Me.lblMetode.Name = "lblMetode"
        Me.lblMetode.Dock = DockStyle.Fill
        Me.lblMetode.Margin = New Padding(0)
        Me.tlpPayment.Controls.Add(Me.lblMetode, 0, 1)
        Me.lblMetode.Text = "Metode Pembayaran"
        Me.lblMetode.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.lblMetode.BackColor = System.Drawing.SystemColors.Control
        Me.lblMetode.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblMetode.TextAlign = ContentAlignment.MiddleLeft
        Me.lblMetode.Padding = New Padding(10, 0, 10, 0)
        Me.lblMetode.AutoEllipsis = True
        Me.lblMetode.UseMnemonic = False
        ' pnlMetode
        Me.pnlMetode.Name = "pnlMetode"
        Me.pnlMetode.Dock = DockStyle.Fill
        Me.pnlMetode.Margin = New Padding(0)
        Me.tlpPayment.Controls.Add(Me.pnlMetode, 0, 2)
        Me.pnlMetode.ColumnCount = 2
        Me.pnlMetode.RowCount = 1
        Me.pnlMetode.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0!))
        Me.pnlMetode.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 50.0!))
        Me.pnlMetode.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        ' rdoTunai
        Me.rdoTunai.Name = "rdoTunai"
        Me.rdoTunai.Dock = DockStyle.Fill
        Me.rdoTunai.Margin = New Padding(0)
        Me.pnlMetode.Controls.Add(Me.rdoTunai, 0, 0)
        Me.rdoTunai.Text = "Tunai   (F2)"
        Me.rdoTunai.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold)
        Me.rdoTunai.ForeColor = System.Drawing.SystemColors.ControlText
        Me.rdoTunai.Padding = New Padding(10, 0, 0, 0)
        Me.rdoTunai.TabIndex = 0
        ' rdoQRIS
        Me.rdoQRIS.Name = "rdoQRIS"
        Me.rdoQRIS.Dock = DockStyle.Fill
        Me.rdoQRIS.Margin = New Padding(0)
        Me.pnlMetode.Controls.Add(Me.rdoQRIS, 1, 0)
        Me.rdoQRIS.Text = "QRIS   (F3)"
        Me.rdoQRIS.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold)
        Me.rdoQRIS.ForeColor = System.Drawing.SystemColors.ControlText
        Me.rdoQRIS.Padding = New Padding(10, 0, 0, 0)
        Me.rdoQRIS.TabIndex = 1
        Me.rdoTunai.Checked = True
        ' lblJumlahBayar
        Me.lblJumlahBayar.Name = "lblJumlahBayar"
        Me.lblJumlahBayar.Dock = DockStyle.Fill
        Me.lblJumlahBayar.Margin = New Padding(0)
        Me.tlpPayment.Controls.Add(Me.lblJumlahBayar, 0, 3)
        Me.lblJumlahBayar.Text = "Uang Bayar (Rp)"
        Me.lblJumlahBayar.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold)
        Me.lblJumlahBayar.BackColor = System.Drawing.SystemColors.Control
        Me.lblJumlahBayar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblJumlahBayar.TextAlign = ContentAlignment.MiddleLeft
        Me.lblJumlahBayar.Padding = New Padding(10, 0, 10, 0)
        Me.lblJumlahBayar.AutoEllipsis = True
        Me.lblJumlahBayar.UseMnemonic = False
        ' txtJumlahBayar
        Me.txtJumlahBayar.Name = "txtJumlahBayar"
        Me.txtJumlahBayar.Dock = DockStyle.Fill
        Me.txtJumlahBayar.Margin = New Padding(0)
        Me.tlpPayment.Controls.Add(Me.txtJumlahBayar, 0, 4)
        Me.txtJumlahBayar.TextAlign = HorizontalAlignment.Right
        Me.txtJumlahBayar.Font = New Font("Segoe UI", 20.0!, FontStyle.Bold)
        Me.txtJumlahBayar.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtJumlahBayar.MaxLength = 22
        Me.txtJumlahBayar.TabIndex = 0
        Me.txtJumlahBayar.Margin = New Padding(10, 3, 10, 0)
        ' lblPetunjukBayar
        Me.lblPetunjukBayar.Name = "lblPetunjukBayar"
        Me.lblPetunjukBayar.Dock = DockStyle.Fill
        Me.lblPetunjukBayar.Margin = New Padding(0)
        Me.tlpPayment.Controls.Add(Me.lblPetunjukBayar, 0, 5)
        Me.lblPetunjukBayar.Text = "Contoh nominal 50.000"
        Me.lblPetunjukBayar.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
        Me.lblPetunjukBayar.BackColor = System.Drawing.SystemColors.Control
        Me.lblPetunjukBayar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblPetunjukBayar.TextAlign = ContentAlignment.MiddleLeft
        Me.lblPetunjukBayar.Padding = New Padding(10, 0, 10, 0)
        Me.lblPetunjukBayar.AutoEllipsis = True
        Me.lblPetunjukBayar.UseMnemonic = False
        ' pnlKembalian
        Me.pnlKembalian.Name = "pnlKembalian"
        Me.pnlKembalian.Dock = DockStyle.Fill
        Me.pnlKembalian.Margin = New Padding(0)
        Me.tlpPayment.Controls.Add(Me.pnlKembalian, 0, 6)
        Me.pnlKembalian.ColumnCount = 2
        Me.pnlKembalian.RowCount = 1
        Me.pnlKembalian.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 126.0!))
        Me.pnlKembalian.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.pnlKembalian.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        ' lblKembali
        Me.lblKembali.Name = "lblKembali"
        Me.lblKembali.Dock = DockStyle.Fill
        Me.lblKembali.Margin = New Padding(0)
        Me.pnlKembalian.Controls.Add(Me.lblKembali, 0, 0)
        Me.lblKembali.Text = "Kembalian"
        Me.lblKembali.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold)
        Me.lblKembali.BackColor = System.Drawing.SystemColors.Control
        Me.lblKembali.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblKembali.TextAlign = ContentAlignment.MiddleLeft
        Me.lblKembali.Padding = New Padding(10, 0, 10, 0)
        Me.lblKembali.AutoEllipsis = True
        Me.lblKembali.UseMnemonic = False
        ' lblKembalianValue
        Me.lblKembalianValue.Name = "lblKembalianValue"
        Me.lblKembalianValue.Dock = DockStyle.Fill
        Me.lblKembalianValue.Margin = New Padding(0)
        Me.pnlKembalian.Controls.Add(Me.lblKembalianValue, 1, 0)
        Me.lblKembalianValue.Text = "Rp0"
        Me.lblKembalianValue.Font = New Font("Segoe UI", 20.0!, FontStyle.Bold)
        Me.lblKembalianValue.BackColor = System.Drawing.SystemColors.Control
        Me.lblKembalianValue.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblKembalianValue.TextAlign = ContentAlignment.MiddleRight
        Me.lblKembalianValue.Padding = New Padding(10, 0, 10, 0)
        Me.lblKembalianValue.AutoEllipsis = True
        Me.lblKembalianValue.UseMnemonic = False
        ' lblStatusBayar
        Me.lblStatusBayar.Name = "lblStatusBayar"
        Me.lblStatusBayar.Dock = DockStyle.Fill
        Me.lblStatusBayar.Margin = New Padding(0)
        Me.tlpPayment.Controls.Add(Me.lblStatusBayar, 0, 7)
        Me.lblStatusBayar.Text = "Masukkan uang yang diterima."
        Me.lblStatusBayar.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.lblStatusBayar.BackColor = System.Drawing.SystemColors.Control
        Me.lblStatusBayar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblStatusBayar.TextAlign = ContentAlignment.MiddleLeft
        Me.lblStatusBayar.Padding = New Padding(10, 0, 10, 0)
        Me.lblStatusBayar.AutoEllipsis = True
        Me.lblStatusBayar.UseMnemonic = False
        ' chkCetakNota
        Me.chkCetakNota.Name = "chkCetakNota"
        Me.chkCetakNota.Dock = DockStyle.Fill
        Me.chkCetakNota.Margin = New Padding(0)
        Me.tlpPayment.Controls.Add(Me.chkCetakNota, 0, 8)
        Me.chkCetakNota.Text = "Cetak nota setelah disimpan   (F4)"
        Me.chkCetakNota.Checked = True
        Me.chkCetakNota.Padding = New Padding(10, 0, 0, 0)
        Me.chkCetakNota.TabIndex = 2
        ' pnlAksi
        Me.pnlAksi.Name = "pnlAksi"
        Me.pnlAksi.Dock = DockStyle.Fill
        Me.pnlAksi.Margin = New Padding(0)
        Me.tlpPayment.Controls.Add(Me.pnlAksi, 0, 10)
        Me.pnlAksi.ColumnCount = 2
        Me.pnlAksi.RowCount = 1
        Me.pnlAksi.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 140.0!))
        Me.pnlAksi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.pnlAksi.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        ' btnKembali
        Me.btnKembali.Name = "btnKembali"
        Me.btnKembali.Dock = DockStyle.Fill
        Me.btnKembali.Margin = New Padding(0)
        Me.pnlAksi.Controls.Add(Me.btnKembali, 0, 0)
        Me.btnKembali.Text = "Kembali  (Esc)"
        Me.btnKembali.UseMnemonic = False
        Me.btnKembali.FlatStyle = System.Windows.Forms.FlatStyle.Standard
        Me.btnKembali.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.btnKembali.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnKembali.UseVisualStyleBackColor = True
        Me.btnKembali.TabIndex = 1
        Me.btnKembali.Margin = New Padding(4, 4, 4, 4)
        ' btnSimpanCetak
        Me.btnSimpanCetak.Name = "btnSimpanCetak"
        Me.btnSimpanCetak.Dock = DockStyle.Fill
        Me.btnSimpanCetak.Margin = New Padding(0)
        Me.pnlAksi.Controls.Add(Me.btnSimpanCetak, 1, 0)
        Me.btnSimpanCetak.Text = "Simpan & Cetak  (F12)"
        Me.btnSimpanCetak.UseMnemonic = False
        Me.btnSimpanCetak.FlatStyle = System.Windows.Forms.FlatStyle.Standard
        Me.btnSimpanCetak.Font = New Font("Segoe UI", 11.0!, FontStyle.Bold)
        Me.btnSimpanCetak.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnSimpanCetak.UseVisualStyleBackColor = True
        Me.btnSimpanCetak.TabIndex = 0
        Me.btnSimpanCetak.Margin = New Padding(4, 4, 4, 4)
        ' lblStatus
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Dock = DockStyle.Fill
        Me.lblStatus.Margin = New Padding(0)
        Me.tlpRoot.Controls.Add(Me.lblStatus, 0, 3)
        Me.lblStatus.Text = "F2  Tunai     F3  QRIS     F4  Cetak nota     Enter / F12  Simpan     Esc  Kembali"
        Me.lblStatus.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
        Me.lblStatus.BackColor = System.Drawing.SystemColors.Control
        Me.lblStatus.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblStatus.TextAlign = ContentAlignment.MiddleLeft
        Me.lblStatus.Padding = New Padding(10, 0, 10, 0)
        Me.lblStatus.AutoEllipsis = True
        Me.lblStatus.UseMnemonic = False
        Me.AutoScaleDimensions = New SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.Font = New Font("Segoe UI", 10.0!, FontStyle.Regular)
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New Size(1280, 720)
        Me.MinimumSize = New Size(960, 620)
        Me.Controls.Add(Me.tlpRoot)
        Me.Name = "FrmPembayaran"
        Me.Text = "AgriMart - Pembayaran"
        Me.WindowState = FormWindowState.Maximized
        CType(Me.dgvRingkasan, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAksi.ResumeLayout(False)
        Me.pnlKembalian.ResumeLayout(False)
        Me.pnlMetode.ResumeLayout(False)
        Me.tlpPayment.ResumeLayout(False)
        Me.pnlTotal.ResumeLayout(False)
        Me.tlpSummary.ResumeLayout(False)
        Me.tlpMain.ResumeLayout(False)
        Me.pnlInfo.ResumeLayout(False)
        Me.tlpRoot.ResumeLayout(False)
        Me.tlpPayment.PerformLayout()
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
