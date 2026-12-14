Imports System.Drawing
Imports System.Windows.Forms
Imports MySql.Data.MySqlClient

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
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmUtamaKasir))
        Me.tlpRoot = New System.Windows.Forms.TableLayoutPanel()
        Me.lblBrand = New System.Windows.Forms.Label()
        Me.pnlInfo = New System.Windows.Forms.TableLayoutPanel()
        Me.txtNoNota = New System.Windows.Forms.Label()
        Me.txtTanggal = New System.Windows.Forms.Label()
        Me.txtKasir = New System.Windows.Forms.Label()
        Me.btnMenuRiwayat = New System.Windows.Forms.Button()
        Me.lblTransaksi = New System.Windows.Forms.Label()
        Me.pnlGrid = New System.Windows.Forms.Panel()
        Me.lstSaran = New System.Windows.Forms.ListBox()
        Me.txtInput = New System.Windows.Forms.TextBox()
        Me.dgvKeranjang = New System.Windows.Forms.DataGridView()
        Me.colNo = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colKode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colNama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colSatuan = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colJumlah = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colHarga = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colSubtotal = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.pnlAksi = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlTotal = New System.Windows.Forms.TableLayoutPanel()
        Me.lblTotalCaption = New System.Windows.Forms.Label()
        Me.lblTotalBelanja = New System.Windows.Forms.Label()
        Me.lblRingkas = New System.Windows.Forms.Label()
        Me.btnUbahJumlah = New System.Windows.Forms.Button()
        Me.btnHapusItem = New System.Windows.Forms.Button()
        Me.btnKosongkan = New System.Windows.Forms.Button()
        Me.btnCheckout = New System.Windows.Forms.Button()
        Me.pnlStatus = New System.Windows.Forms.TableLayoutPanel()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.btnKeluar = New System.Windows.Forms.Button()
        Me.tlpRoot.SuspendLayout()
        Me.pnlInfo.SuspendLayout()
        Me.pnlGrid.SuspendLayout()
        CType(Me.dgvKeranjang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlAksi.SuspendLayout()
        Me.pnlTotal.SuspendLayout()
        Me.pnlStatus.SuspendLayout()
        Me.SuspendLayout()
        '
        'tlpRoot
        '
        Me.tlpRoot.ColumnCount = 1
        Me.tlpRoot.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpRoot.Controls.Add(Me.lblBrand, 0, 0)
        Me.tlpRoot.Controls.Add(Me.pnlInfo, 0, 1)
        Me.tlpRoot.Controls.Add(Me.lblTransaksi, 0, 2)
        Me.tlpRoot.Controls.Add(Me.pnlGrid, 0, 3)
        Me.tlpRoot.Controls.Add(Me.pnlAksi, 0, 4)
        Me.tlpRoot.Controls.Add(Me.pnlStatus, 0, 5)
        Me.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpRoot.Location = New System.Drawing.Point(0, 0)
        Me.tlpRoot.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.tlpRoot.Name = "tlpRoot"
        Me.tlpRoot.RowCount = 6
        Me.tlpRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 45.0!))
        Me.tlpRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58.0!))
        Me.tlpRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44.0!))
        Me.tlpRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 125.0!))
        Me.tlpRoot.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 55.0!))
        Me.tlpRoot.Size = New System.Drawing.Size(1600, 900)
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
        Me.lblBrand.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Me.lblBrand.Size = New System.Drawing.Size(1600, 45)
        Me.lblBrand.TabIndex = 0
        Me.lblBrand.Text = "AgriMart   /   Penjualan"
        Me.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlInfo
        '
        Me.pnlInfo.ColumnCount = 4
        Me.pnlInfo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 32.0!))
        Me.pnlInfo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 18.0!))
        Me.pnlInfo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 15.0!))
        Me.pnlInfo.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 169.0!))
        Me.pnlInfo.Controls.Add(Me.txtNoNota, 0, 0)
        Me.pnlInfo.Controls.Add(Me.txtTanggal, 1, 0)
        Me.pnlInfo.Controls.Add(Me.txtKasir, 2, 0)
        Me.pnlInfo.Controls.Add(Me.btnMenuRiwayat, 3, 0)
        Me.pnlInfo.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlInfo.Location = New System.Drawing.Point(0, 45)
        Me.pnlInfo.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlInfo.Name = "pnlInfo"
        Me.pnlInfo.RowCount = 1
        Me.pnlInfo.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlInfo.Size = New System.Drawing.Size(1600, 58)
        Me.pnlInfo.TabIndex = 1
        '
        'txtNoNota
        '
        Me.txtNoNota.AutoEllipsis = True
        Me.txtNoNota.BackColor = System.Drawing.SystemColors.Control
        Me.txtNoNota.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtNoNota.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.txtNoNota.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtNoNota.Location = New System.Drawing.Point(0, 0)
        Me.txtNoNota.Margin = New System.Windows.Forms.Padding(0)
        Me.txtNoNota.Name = "txtNoNota"
        Me.txtNoNota.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Me.txtNoNota.Size = New System.Drawing.Size(704, 58)
        Me.txtNoNota.TabIndex = 0
        Me.txtNoNota.Text = "Nota"
        Me.txtNoNota.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtTanggal
        '
        Me.txtTanggal.AutoEllipsis = True
        Me.txtTanggal.BackColor = System.Drawing.SystemColors.Control
        Me.txtTanggal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtTanggal.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtTanggal.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtTanggal.Location = New System.Drawing.Point(704, 0)
        Me.txtTanggal.Margin = New System.Windows.Forms.Padding(0)
        Me.txtTanggal.Name = "txtTanggal"
        Me.txtTanggal.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Me.txtTanggal.Size = New System.Drawing.Size(396, 58)
        Me.txtTanggal.TabIndex = 1
        Me.txtTanggal.Text = "Tanggal"
        Me.txtTanggal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'txtKasir
        '
        Me.txtKasir.AutoEllipsis = True
        Me.txtKasir.BackColor = System.Drawing.SystemColors.Control
        Me.txtKasir.Dock = System.Windows.Forms.DockStyle.Fill
        Me.txtKasir.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.txtKasir.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtKasir.Location = New System.Drawing.Point(1100, 0)
        Me.txtKasir.Margin = New System.Windows.Forms.Padding(0)
        Me.txtKasir.Name = "txtKasir"
        Me.txtKasir.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Me.txtKasir.Size = New System.Drawing.Size(330, 58)
        Me.txtKasir.TabIndex = 2
        Me.txtKasir.Text = "Kasir"
        Me.txtKasir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnMenuRiwayat
        '
        Me.btnMenuRiwayat.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnMenuRiwayat.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnMenuRiwayat.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnMenuRiwayat.Location = New System.Drawing.Point(1436, 8)
        Me.btnMenuRiwayat.Margin = New System.Windows.Forms.Padding(6, 8, 6, 8)
        Me.btnMenuRiwayat.Name = "btnMenuRiwayat"
        Me.btnMenuRiwayat.Size = New System.Drawing.Size(158, 42)
        Me.btnMenuRiwayat.TabIndex = 3
        Me.btnMenuRiwayat.Text = "Riwayat   F4"
        Me.btnMenuRiwayat.UseVisualStyleBackColor = True
        '
        'lblTransaksi
        '
        Me.lblTransaksi.AutoEllipsis = True
        Me.lblTransaksi.BackColor = System.Drawing.SystemColors.ControlLight
        Me.lblTransaksi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTransaksi.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblTransaksi.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTransaksi.Location = New System.Drawing.Point(0, 103)
        Me.lblTransaksi.Margin = New System.Windows.Forms.Padding(0)
        Me.lblTransaksi.Name = "lblTransaksi"
        Me.lblTransaksi.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Me.lblTransaksi.Size = New System.Drawing.Size(1600, 44)
        Me.lblTransaksi.TabIndex = 2
        Me.lblTransaksi.Text = "Transaksi Penjualan"
        Me.lblTransaksi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlGrid
        '
        Me.pnlGrid.Controls.Add(Me.lstSaran)
        Me.pnlGrid.Controls.Add(Me.txtInput)
        Me.pnlGrid.Controls.Add(Me.dgvKeranjang)
        Me.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGrid.Location = New System.Drawing.Point(0, 147)
        Me.pnlGrid.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlGrid.Name = "pnlGrid"
        Me.pnlGrid.Size = New System.Drawing.Size(1600, 573)
        Me.pnlGrid.TabIndex = 3
        '
        'lstSaran
        '
        Me.lstSaran.BackColor = System.Drawing.SystemColors.Window
        Me.lstSaran.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lstSaran.IntegralHeight = False
        Me.lstSaran.ItemHeight = 23
        Me.lstSaran.Location = New System.Drawing.Point(0, 0)
        Me.lstSaran.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.lstSaran.Name = "lstSaran"
        Me.lstSaran.Size = New System.Drawing.Size(149, 119)
        Me.lstSaran.TabIndex = 0
        Me.lstSaran.TabStop = False
        Me.lstSaran.Visible = False
        '
        'txtInput
        '
        Me.txtInput.BackColor = System.Drawing.SystemColors.Window
        Me.txtInput.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtInput.Location = New System.Drawing.Point(0, 0)
        Me.txtInput.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.txtInput.MaxLength = 100
        Me.txtInput.Name = "txtInput"
        Me.txtInput.Size = New System.Drawing.Size(124, 30)
        Me.txtInput.TabIndex = 1
        Me.txtInput.Visible = False
        '
        'dgvKeranjang
        '
        Me.dgvKeranjang.AllowUserToAddRows = False
        Me.dgvKeranjang.AllowUserToDeleteRows = False
        Me.dgvKeranjang.AllowUserToResizeRows = False
        Me.dgvKeranjang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvKeranjang.BackgroundColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.dgvKeranjang.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.dgvKeranjang.ColumnHeadersHeight = 39
        Me.dgvKeranjang.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvKeranjang.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colNo, Me.colKode, Me.colNama, Me.colSatuan, Me.colJumlah, Me.colHarga, Me.colSubtotal})
        DataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle2.Padding = New System.Windows.Forms.Padding(4, 0, 4, 0)
        DataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvKeranjang.DefaultCellStyle = DataGridViewCellStyle2
        Me.dgvKeranjang.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvKeranjang.Location = New System.Drawing.Point(0, 0)
        Me.dgvKeranjang.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dgvKeranjang.MultiSelect = False
        Me.dgvKeranjang.Name = "dgvKeranjang"
        Me.dgvKeranjang.ReadOnly = True
        Me.dgvKeranjang.RowHeadersVisible = False
        Me.dgvKeranjang.RowHeadersWidth = 51
        Me.dgvKeranjang.RowTemplate.Height = 38
        Me.dgvKeranjang.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.dgvKeranjang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvKeranjang.Size = New System.Drawing.Size(1600, 573)
        Me.dgvKeranjang.TabIndex = 2
        '
        'colNo
        '
        Me.colNo.FillWeight = 5.0!
        Me.colNo.HeaderText = "No."
        Me.colNo.MinimumWidth = 6
        Me.colNo.Name = "colNo"
        Me.colNo.ReadOnly = True
        Me.colNo.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'colKode
        '
        Me.colKode.FillWeight = 19.0!
        Me.colKode.HeaderText = "Kode / Cari Barang"
        Me.colKode.MinimumWidth = 6
        Me.colKode.Name = "colKode"
        Me.colKode.ReadOnly = True
        Me.colKode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'colNama
        '
        Me.colNama.FillWeight = 29.0!
        Me.colNama.HeaderText = "Nama Barang"
        Me.colNama.MinimumWidth = 6
        Me.colNama.Name = "colNama"
        Me.colNama.ReadOnly = True
        Me.colNama.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'colSatuan
        '
        Me.colSatuan.FillWeight = 10.0!
        Me.colSatuan.HeaderText = "Satuan"
        Me.colSatuan.MinimumWidth = 6
        Me.colSatuan.Name = "colSatuan"
        Me.colSatuan.ReadOnly = True
        Me.colSatuan.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'colJumlah
        '
        Me.colJumlah.FillWeight = 9.0!
        Me.colJumlah.HeaderText = "Jumlah"
        Me.colJumlah.MinimumWidth = 6
        Me.colJumlah.Name = "colJumlah"
        Me.colJumlah.ReadOnly = True
        Me.colJumlah.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'colHarga
        '
        Me.colHarga.FillWeight = 14.0!
        Me.colHarga.HeaderText = "Harga Jual"
        Me.colHarga.MinimumWidth = 6
        Me.colHarga.Name = "colHarga"
        Me.colHarga.ReadOnly = True
        Me.colHarga.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'colSubtotal
        '
        Me.colSubtotal.FillWeight = 14.0!
        Me.colSubtotal.HeaderText = "Subtotal"
        Me.colSubtotal.MinimumWidth = 6
        Me.colSubtotal.Name = "colSubtotal"
        Me.colSubtotal.ReadOnly = True
        Me.colSubtotal.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable
        '
        'pnlAksi
        '
        Me.pnlAksi.ColumnCount = 5
        Me.pnlAksi.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlAksi.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 181.0!))
        Me.pnlAksi.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 162.0!))
        Me.pnlAksi.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 162.0!))
        Me.pnlAksi.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55.0!))
        Me.pnlAksi.Controls.Add(Me.pnlTotal, 4, 0)
        Me.pnlAksi.Controls.Add(Me.lblRingkas, 0, 1)
        Me.pnlAksi.Controls.Add(Me.btnUbahJumlah, 1, 1)
        Me.pnlAksi.Controls.Add(Me.btnHapusItem, 2, 1)
        Me.pnlAksi.Controls.Add(Me.btnKosongkan, 3, 1)
        Me.pnlAksi.Controls.Add(Me.btnCheckout, 4, 1)
        Me.pnlAksi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlAksi.Location = New System.Drawing.Point(0, 720)
        Me.pnlAksi.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlAksi.Name = "pnlAksi"
        Me.pnlAksi.RowCount = 2
        Me.pnlAksi.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48.0!))
        Me.pnlAksi.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlAksi.Size = New System.Drawing.Size(1600, 125)
        Me.pnlAksi.TabIndex = 4
        '
        'pnlTotal
        '
        Me.pnlTotal.ColumnCount = 2
        Me.pnlTotal.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 115.0!))
        Me.pnlTotal.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlTotal.Controls.Add(Me.lblTotalCaption, 0, 0)
        Me.pnlTotal.Controls.Add(Me.lblTotalBelanja, 1, 0)
        Me.pnlTotal.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlTotal.Location = New System.Drawing.Point(1217, 0)
        Me.pnlTotal.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
        Me.pnlTotal.Name = "pnlTotal"
        Me.pnlTotal.RowCount = 1
        Me.pnlTotal.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlTotal.Size = New System.Drawing.Size(377, 48)
        Me.pnlTotal.TabIndex = 0
        '
        'lblTotalCaption
        '
        Me.lblTotalCaption.AutoEllipsis = True
        Me.lblTotalCaption.BackColor = System.Drawing.SystemColors.Control
        Me.lblTotalCaption.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTotalCaption.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalCaption.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTotalCaption.Location = New System.Drawing.Point(0, 0)
        Me.lblTotalCaption.Margin = New System.Windows.Forms.Padding(0)
        Me.lblTotalCaption.Name = "lblTotalCaption"
        Me.lblTotalCaption.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Me.lblTotalCaption.Size = New System.Drawing.Size(115, 48)
        Me.lblTotalCaption.TabIndex = 0
        Me.lblTotalCaption.Text = "Total Belanja"
        Me.lblTotalCaption.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblTotalBelanja
        '
        Me.lblTotalBelanja.AutoEllipsis = True
        Me.lblTotalBelanja.BackColor = System.Drawing.SystemColors.Control
        Me.lblTotalBelanja.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTotalBelanja.Font = New System.Drawing.Font("Segoe UI", 17.0!, System.Drawing.FontStyle.Bold)
        Me.lblTotalBelanja.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTotalBelanja.Location = New System.Drawing.Point(115, 0)
        Me.lblTotalBelanja.Margin = New System.Windows.Forms.Padding(0)
        Me.lblTotalBelanja.Name = "lblTotalBelanja"
        Me.lblTotalBelanja.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Me.lblTotalBelanja.Size = New System.Drawing.Size(262, 48)
        Me.lblTotalBelanja.TabIndex = 1
        Me.lblTotalBelanja.Text = "Rp0"
        Me.lblTotalBelanja.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblRingkas
        '
        Me.lblRingkas.AutoEllipsis = True
        Me.lblRingkas.BackColor = System.Drawing.SystemColors.Control
        Me.lblRingkas.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblRingkas.Font = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Bold)
        Me.lblRingkas.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblRingkas.Location = New System.Drawing.Point(0, 48)
        Me.lblRingkas.Margin = New System.Windows.Forms.Padding(0)
        Me.lblRingkas.Name = "lblRingkas"
        Me.lblRingkas.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Me.lblRingkas.Size = New System.Drawing.Size(706, 77)
        Me.lblRingkas.TabIndex = 1
        Me.lblRingkas.Text = "0 jenis barang  ·  0 unit"
        Me.lblRingkas.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnUbahJumlah
        '
        Me.btnUbahJumlah.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnUbahJumlah.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnUbahJumlah.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnUbahJumlah.Location = New System.Drawing.Point(712, 56)
        Me.btnUbahJumlah.Margin = New System.Windows.Forms.Padding(6, 8, 6, 8)
        Me.btnUbahJumlah.Name = "btnUbahJumlah"
        Me.btnUbahJumlah.Size = New System.Drawing.Size(169, 61)
        Me.btnUbahJumlah.TabIndex = 2
        Me.btnUbahJumlah.Text = "Ubah Jumlah"
        Me.btnUbahJumlah.UseVisualStyleBackColor = True
        '
        'btnHapusItem
        '
        Me.btnHapusItem.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnHapusItem.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnHapusItem.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnHapusItem.Location = New System.Drawing.Point(893, 56)
        Me.btnHapusItem.Margin = New System.Windows.Forms.Padding(6, 8, 6, 8)
        Me.btnHapusItem.Name = "btnHapusItem"
        Me.btnHapusItem.Size = New System.Drawing.Size(150, 61)
        Me.btnHapusItem.TabIndex = 3
        Me.btnHapusItem.Text = "Hapus Item"
        Me.btnHapusItem.UseVisualStyleBackColor = True
        '
        'btnKosongkan
        '
        Me.btnKosongkan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnKosongkan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnKosongkan.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnKosongkan.Location = New System.Drawing.Point(1055, 56)
        Me.btnKosongkan.Margin = New System.Windows.Forms.Padding(6, 8, 6, 8)
        Me.btnKosongkan.Name = "btnKosongkan"
        Me.btnKosongkan.Size = New System.Drawing.Size(150, 61)
        Me.btnKosongkan.TabIndex = 4
        Me.btnKosongkan.Text = "Kosongkan"
        Me.btnKosongkan.UseVisualStyleBackColor = True
        '
        'btnCheckout
        '
        Me.btnCheckout.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnCheckout.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.btnCheckout.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnCheckout.Location = New System.Drawing.Point(1217, 56)
        Me.btnCheckout.Margin = New System.Windows.Forms.Padding(6, 8, 6, 8)
        Me.btnCheckout.Name = "btnCheckout"
        Me.btnCheckout.Size = New System.Drawing.Size(377, 61)
        Me.btnCheckout.TabIndex = 5
        Me.btnCheckout.Text = "Bayar   F12"
        Me.btnCheckout.UseVisualStyleBackColor = True
        '
        'pnlStatus
        '
        Me.pnlStatus.ColumnCount = 2
        Me.pnlStatus.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlStatus.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 125.0!))
        Me.pnlStatus.Controls.Add(Me.lblStatus, 0, 0)
        Me.pnlStatus.Controls.Add(Me.btnKeluar, 1, 0)
        Me.pnlStatus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlStatus.Location = New System.Drawing.Point(0, 845)
        Me.pnlStatus.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlStatus.Name = "pnlStatus"
        Me.pnlStatus.RowCount = 1
        Me.pnlStatus.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.pnlStatus.Size = New System.Drawing.Size(1600, 55)
        Me.pnlStatus.TabIndex = 5
        '
        'lblStatus
        '
        Me.lblStatus.AutoEllipsis = True
        Me.lblStatus.BackColor = System.Drawing.SystemColors.Control
        Me.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblStatus.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.lblStatus.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblStatus.Location = New System.Drawing.Point(0, 0)
        Me.lblStatus.Margin = New System.Windows.Forms.Padding(0)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Padding = New System.Windows.Forms.Padding(10, 0, 10, 0)
        Me.lblStatus.Size = New System.Drawing.Size(1475, 55)
        Me.lblStatus.TabIndex = 0
        Me.lblStatus.Text = "F2  Cari barang     F3  Ubah jumlah     Del  Hapus item"
        Me.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'btnKeluar
        '
        Me.btnKeluar.Dock = System.Windows.Forms.DockStyle.Fill
        Me.btnKeluar.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnKeluar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnKeluar.Location = New System.Drawing.Point(1481, 8)
        Me.btnKeluar.Margin = New System.Windows.Forms.Padding(6, 8, 6, 8)
        Me.btnKeluar.Name = "btnKeluar"
        Me.btnKeluar.Size = New System.Drawing.Size(113, 39)
        Me.btnKeluar.TabIndex = 1
        Me.btnKeluar.Text = "Keluar"
        Me.btnKeluar.UseVisualStyleBackColor = True
        '
        'FrmUtamaKasir
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(120.0!, 120.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New System.Drawing.Size(1600, 900)
        Me.Controls.Add(Me.tlpRoot)
        Me.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.KeyPreview = True
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.MinimumSize = New System.Drawing.Size(1196, 663)
        Me.Name = "FrmUtamaKasir"
        Me.Text = "AgriMart - Kasir"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.tlpRoot.ResumeLayout(False)
        Me.pnlInfo.ResumeLayout(False)
        Me.pnlGrid.ResumeLayout(False)
        Me.pnlGrid.PerformLayout()
        CType(Me.dgvKeranjang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlAksi.ResumeLayout(False)
        Me.pnlTotal.ResumeLayout(False)
        Me.pnlStatus.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents tlpRoot As TableLayoutPanel
    Friend WithEvents lblBrand As Label
    Friend WithEvents pnlInfo As TableLayoutPanel
    Friend WithEvents txtNoNota As Label
    Friend WithEvents txtTanggal As Label
    Friend WithEvents txtKasir As Label
    Friend WithEvents btnMenuRiwayat As Button
    Friend WithEvents pnlTotal As TableLayoutPanel
    Friend WithEvents lblTotalCaption As Label
    Friend WithEvents lblTotalBelanja As Label
    Friend WithEvents lblTransaksi As Label
    Friend WithEvents pnlGrid As Panel
    Friend WithEvents dgvKeranjang As DataGridView
    Friend WithEvents colNo As DataGridViewTextBoxColumn
    Friend WithEvents colKode As DataGridViewTextBoxColumn
    Friend WithEvents colNama As DataGridViewTextBoxColumn
    Friend WithEvents colSatuan As DataGridViewTextBoxColumn
    Friend WithEvents colJumlah As DataGridViewTextBoxColumn
    Friend WithEvents colHarga As DataGridViewTextBoxColumn
    Friend WithEvents colSubtotal As DataGridViewTextBoxColumn
    Friend WithEvents txtInput As TextBox
    Friend WithEvents lstSaran As ListBox
    Friend WithEvents pnlAksi As TableLayoutPanel
    Friend WithEvents lblRingkas As Label
    Friend WithEvents btnUbahJumlah As Button
    Friend WithEvents btnHapusItem As Button
    Friend WithEvents btnKosongkan As Button
    Friend WithEvents btnCheckout As Button
    Friend WithEvents pnlStatus As TableLayoutPanel
    Friend WithEvents lblStatus As Label
    Friend WithEvents btnKeluar As Button
End Class
