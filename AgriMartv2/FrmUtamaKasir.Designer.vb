Imports System.Drawing
Imports System.Windows.Forms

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
        Dim styleHeader As New DataGridViewCellStyle()
        Dim styleRow As New DataGridViewCellStyle()
        Me.tlpRoot = New TableLayoutPanel()
        Me.lblBrand = New Label()
        Me.pnlInfo = New TableLayoutPanel()
        Me.txtNoNota = New Label()
        Me.txtTanggal = New Label()
        Me.txtKasir = New Label()
        Me.btnMenuRiwayat = New Button()
        Me.pnlTotal = New TableLayoutPanel()
        Me.lblTotalCaption = New Label()
        Me.lblTotalBelanja = New Label()
        Me.lblTransaksi = New Label()
        Me.pnlGrid = New Panel()
        Me.dgvKeranjang = New DataGridView()
        Me.colNo = New DataGridViewTextBoxColumn()
        Me.colKode = New DataGridViewTextBoxColumn()
        Me.colNama = New DataGridViewTextBoxColumn()
        Me.colSatuan = New DataGridViewTextBoxColumn()
        Me.colJumlah = New DataGridViewTextBoxColumn()
        Me.colHarga = New DataGridViewTextBoxColumn()
        Me.colSubtotal = New DataGridViewTextBoxColumn()
        Me.txtInput = New TextBox()
        Me.lstSaran = New ListBox()
        Me.pnlAksi = New TableLayoutPanel()
        Me.lblRingkas = New Label()
        Me.btnUbahJumlah = New Button()
        Me.btnHapusItem = New Button()
        Me.btnKosongkan = New Button()
        Me.btnCheckout = New Button()
        Me.pnlStatus = New TableLayoutPanel()
        Me.lblStatus = New Label()
        Me.btnKeluar = New Button()
        Me.tlpRoot.SuspendLayout()
        Me.pnlInfo.SuspendLayout()
        Me.pnlTotal.SuspendLayout()
        Me.pnlGrid.SuspendLayout()
        Me.pnlAksi.SuspendLayout()
        Me.pnlStatus.SuspendLayout()
        CType(Me.dgvKeranjang, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        ' tlpRoot
        Me.tlpRoot.Name = "tlpRoot"
        Me.tlpRoot.ColumnCount = 1
        Me.tlpRoot.RowCount = 6
        Me.tlpRoot.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0!))
        Me.tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 46.0!))
        Me.tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 35.0!))
        Me.tlpRoot.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        Me.tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 100.0!))
        Me.tlpRoot.RowStyles.Add(New RowStyle(SizeType.Absolute, 44.0!))
        Me.tlpRoot.Dock = DockStyle.Fill
        Me.tlpRoot.Size = New Size(1280, 720)
        ' lblBrand
        Me.lblBrand.Name = "lblBrand"
        Me.lblBrand.Dock = DockStyle.Fill
        Me.lblBrand.Margin = New Padding(0)
        Me.tlpRoot.Controls.Add(Me.lblBrand, 0, 0)
        Me.lblBrand.Text = "AgriMart   /   Penjualan"
        Me.lblBrand.Font = New Font("Segoe UI", 13.0!, FontStyle.Bold)
        Me.lblBrand.TextAlign = ContentAlignment.MiddleLeft
        Me.lblBrand.AutoEllipsis = True
        Me.lblBrand.ForeColor = System.Drawing.Color.FromArgb(0, 77, 54)
        Me.lblBrand.BackColor = System.Drawing.SystemColors.Control
        Me.lblBrand.Padding = New Padding(8, 0, 8, 0)
        ' pnlInfo
        Me.pnlInfo.Name = "pnlInfo"
        Me.pnlInfo.Dock = DockStyle.Fill
        Me.pnlInfo.Margin = New Padding(0)
        Me.tlpRoot.Controls.Add(Me.pnlInfo, 0, 1)
        Me.pnlInfo.ColumnCount = 4
        Me.pnlInfo.RowCount = 1
        Me.pnlInfo.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 32.0!))
        Me.pnlInfo.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 18.0!))
        Me.pnlInfo.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 15.0!))
        Me.pnlInfo.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 135.0!))
        Me.pnlInfo.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        ' txtNoNota
        Me.txtNoNota.Name = "txtNoNota"
        Me.txtNoNota.Dock = DockStyle.Fill
        Me.txtNoNota.Margin = New Padding(0)
        Me.pnlInfo.Controls.Add(Me.txtNoNota, 0, 0)
        Me.txtNoNota.Text = "Nota"
        Me.txtNoNota.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.txtNoNota.TextAlign = ContentAlignment.MiddleLeft
        Me.txtNoNota.AutoEllipsis = True
        Me.txtNoNota.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtNoNota.BackColor = System.Drawing.SystemColors.Control
        Me.txtNoNota.Padding = New Padding(8, 0, 8, 0)
        ' txtTanggal
        Me.txtTanggal.Name = "txtTanggal"
        Me.txtTanggal.Dock = DockStyle.Fill
        Me.txtTanggal.Margin = New Padding(0)
        Me.pnlInfo.Controls.Add(Me.txtTanggal, 1, 0)
        Me.txtTanggal.Text = "Tanggal"
        Me.txtTanggal.Font = New Font("Segoe UI", 10.0!, FontStyle.Regular)
        Me.txtTanggal.TextAlign = ContentAlignment.MiddleLeft
        Me.txtTanggal.AutoEllipsis = True
        Me.txtTanggal.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtTanggal.BackColor = System.Drawing.SystemColors.Control
        Me.txtTanggal.Padding = New Padding(8, 0, 8, 0)
        ' txtKasir
        Me.txtKasir.Name = "txtKasir"
        Me.txtKasir.Dock = DockStyle.Fill
        Me.txtKasir.Margin = New Padding(0)
        Me.pnlInfo.Controls.Add(Me.txtKasir, 2, 0)
        Me.txtKasir.Text = "Kasir"
        Me.txtKasir.Font = New Font("Segoe UI", 10.0!, FontStyle.Regular)
        Me.txtKasir.TextAlign = ContentAlignment.MiddleLeft
        Me.txtKasir.AutoEllipsis = True
        Me.txtKasir.ForeColor = System.Drawing.SystemColors.ControlText
        Me.txtKasir.BackColor = System.Drawing.SystemColors.Control
        Me.txtKasir.Padding = New Padding(8, 0, 8, 0)
        ' btnMenuRiwayat
        Me.btnMenuRiwayat.Name = "btnMenuRiwayat"
        Me.btnMenuRiwayat.Dock = DockStyle.Fill
        Me.btnMenuRiwayat.Margin = New Padding(0)
        Me.pnlInfo.Controls.Add(Me.btnMenuRiwayat, 3, 0)
        Me.btnMenuRiwayat.Text = "Riwayat   F4"
        Me.btnMenuRiwayat.FlatStyle = System.Windows.Forms.FlatStyle.Standard
        Me.btnMenuRiwayat.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.btnMenuRiwayat.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnMenuRiwayat.UseVisualStyleBackColor = True
        Me.btnMenuRiwayat.Margin = New Padding(5, 6, 5, 6)
        ' pnlTotal
        Me.pnlTotal.Name = "pnlTotal"
        Me.pnlTotal.ColumnCount = 2
        Me.pnlTotal.RowCount = 1
        Me.pnlTotal.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 92.0!))
        Me.pnlTotal.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.pnlTotal.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        Me.pnlTotal.Dock = DockStyle.Fill
        Me.pnlTotal.Margin = New Padding(5, 0, 5, 0)
        ' lblTotalCaption
        Me.lblTotalCaption.Name = "lblTotalCaption"
        Me.lblTotalCaption.Dock = DockStyle.Fill
        Me.lblTotalCaption.Margin = New Padding(0)
        Me.pnlTotal.Controls.Add(Me.lblTotalCaption, 0, 0)
        Me.lblTotalCaption.Text = "Total Belanja"
        Me.lblTotalCaption.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.lblTotalCaption.TextAlign = ContentAlignment.MiddleRight
        Me.lblTotalCaption.AutoEllipsis = True
        Me.lblTotalCaption.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTotalCaption.BackColor = System.Drawing.SystemColors.Control
        Me.lblTotalCaption.Padding = New Padding(8, 0, 8, 0)
        ' lblTotalBelanja
        Me.lblTotalBelanja.Name = "lblTotalBelanja"
        Me.lblTotalBelanja.Dock = DockStyle.Fill
        Me.lblTotalBelanja.Margin = New Padding(0)
        Me.pnlTotal.Controls.Add(Me.lblTotalBelanja, 1, 0)
        Me.lblTotalBelanja.Text = "Rp0"
        Me.lblTotalBelanja.Font = New Font("Segoe UI", 17.0!, FontStyle.Bold)
        Me.lblTotalBelanja.TextAlign = ContentAlignment.MiddleRight
        Me.lblTotalBelanja.AutoEllipsis = True
        Me.lblTotalBelanja.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTotalBelanja.BackColor = System.Drawing.SystemColors.Control
        Me.lblTotalBelanja.Padding = New Padding(8, 0, 8, 0)
        ' lblTransaksi
        Me.lblTransaksi.Name = "lblTransaksi"
        Me.lblTransaksi.Dock = DockStyle.Fill
        Me.lblTransaksi.Margin = New Padding(0)
        Me.tlpRoot.Controls.Add(Me.lblTransaksi, 0, 2)
        Me.lblTransaksi.Text = "Transaksi Penjualan"
        Me.lblTransaksi.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
        Me.lblTransaksi.TextAlign = ContentAlignment.MiddleLeft
        Me.lblTransaksi.AutoEllipsis = True
        Me.lblTransaksi.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblTransaksi.BackColor = System.Drawing.SystemColors.ControlLight
        Me.lblTransaksi.Padding = New Padding(8, 0, 8, 0)
        ' pnlGrid
        Me.pnlGrid.Name = "pnlGrid"
        Me.pnlGrid.Dock = DockStyle.Fill
        Me.pnlGrid.Margin = New Padding(0)
        Me.tlpRoot.Controls.Add(Me.pnlGrid, 0, 3)
        ' dgvKeranjang
        Me.dgvKeranjang.Name = "dgvKeranjang"
        Me.dgvKeranjang.Dock = DockStyle.Fill
        Me.dgvKeranjang.AllowUserToAddRows = False
        Me.dgvKeranjang.AllowUserToDeleteRows = False
        Me.dgvKeranjang.AllowUserToResizeRows = False
        Me.dgvKeranjang.RowHeadersVisible = False
        Me.dgvKeranjang.ReadOnly = True
        Me.dgvKeranjang.MultiSelect = False
        Me.dgvKeranjang.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        Me.dgvKeranjang.ScrollBars = ScrollBars.Vertical
        Me.dgvKeranjang.BackgroundColor = System.Drawing.SystemColors.Window
        Me.dgvKeranjang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.dgvKeranjang.GridColor = System.Drawing.SystemColors.ControlDark
        Me.dgvKeranjang.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvKeranjang.EnableHeadersVisualStyles = True
        Me.dgvKeranjang.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvKeranjang.ColumnHeadersHeight = 39
        Me.dgvKeranjang.RowTemplate.Height = 38
        styleHeader.BackColor = System.Drawing.SystemColors.Control
        styleHeader.ForeColor = System.Drawing.SystemColors.ControlText
        styleHeader.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        styleRow.SelectionBackColor = System.Drawing.SystemColors.Highlight
        styleRow.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        styleRow.Padding = New Padding(4, 0, 4, 0)
        Me.dgvKeranjang.ColumnHeadersDefaultCellStyle = styleHeader
        Me.dgvKeranjang.DefaultCellStyle = styleRow
        ' colNo
        Me.colNo.Name = "colNo"
        Me.colNo.HeaderText = "No."
        Me.colNo.FillWeight = 5.0!
        Me.colNo.ReadOnly = True
        Me.colNo.SortMode = DataGridViewColumnSortMode.NotSortable
        ' colKode
        Me.colKode.Name = "colKode"
        Me.colKode.HeaderText = "Kode / Cari Barang"
        Me.colKode.FillWeight = 19.0!
        Me.colKode.ReadOnly = True
        Me.colKode.SortMode = DataGridViewColumnSortMode.NotSortable
        ' colNama
        Me.colNama.Name = "colNama"
        Me.colNama.HeaderText = "Nama Barang"
        Me.colNama.FillWeight = 29.0!
        Me.colNama.ReadOnly = True
        Me.colNama.SortMode = DataGridViewColumnSortMode.NotSortable
        ' colSatuan
        Me.colSatuan.Name = "colSatuan"
        Me.colSatuan.HeaderText = "Satuan"
        Me.colSatuan.FillWeight = 10.0!
        Me.colSatuan.ReadOnly = True
        Me.colSatuan.SortMode = DataGridViewColumnSortMode.NotSortable
        ' colJumlah
        Me.colJumlah.Name = "colJumlah"
        Me.colJumlah.HeaderText = "Jumlah"
        Me.colJumlah.FillWeight = 9.0!
        Me.colJumlah.ReadOnly = True
        Me.colJumlah.SortMode = DataGridViewColumnSortMode.NotSortable
        ' colHarga
        Me.colHarga.Name = "colHarga"
        Me.colHarga.HeaderText = "Harga Jual"
        Me.colHarga.FillWeight = 14.0!
        Me.colHarga.ReadOnly = True
        Me.colHarga.SortMode = DataGridViewColumnSortMode.NotSortable
        ' colSubtotal
        Me.colSubtotal.Name = "colSubtotal"
        Me.colSubtotal.HeaderText = "Subtotal"
        Me.colSubtotal.FillWeight = 14.0!
        Me.colSubtotal.ReadOnly = True
        Me.colSubtotal.SortMode = DataGridViewColumnSortMode.NotSortable
        Me.dgvKeranjang.Columns.AddRange(New DataGridViewColumn() {Me.colNo, Me.colKode, Me.colNama, Me.colSatuan, Me.colJumlah, Me.colHarga, Me.colSubtotal})
        ' txtInput
        Me.txtInput.Name = "txtInput"
        Me.txtInput.Visible = False
        Me.txtInput.BackColor = System.Drawing.SystemColors.Window
        Me.txtInput.ForeColor = System.Drawing.SystemColors.WindowText
        Me.txtInput.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.txtInput.MaxLength = 100
        ' lstSaran
        Me.lstSaran.Name = "lstSaran"
        Me.lstSaran.Visible = False
        Me.lstSaran.IntegralHeight = False
        Me.lstSaran.TabStop = False
        Me.lstSaran.BackColor = System.Drawing.SystemColors.Window
        Me.lstSaran.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lstSaran.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.pnlGrid.Controls.Add(Me.lstSaran)
        Me.pnlGrid.Controls.Add(Me.txtInput)
        Me.pnlGrid.Controls.Add(Me.dgvKeranjang)
        ' pnlAksi
        Me.pnlAksi.Name = "pnlAksi"
        Me.pnlAksi.Dock = DockStyle.Fill
        Me.pnlAksi.Margin = New Padding(0)
        Me.tlpRoot.Controls.Add(Me.pnlAksi, 0, 4)
        Me.pnlAksi.ColumnCount = 5
        Me.pnlAksi.RowCount = 2
        Me.pnlAksi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.pnlAksi.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 145.0!))
        Me.pnlAksi.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 130.0!))
        Me.pnlAksi.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 130.0!))
        Me.pnlAksi.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 55.0!))
        Me.pnlAksi.RowStyles.Add(New RowStyle(SizeType.Absolute, 38.0!))
        Me.pnlAksi.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        Me.pnlAksi.Controls.Add(Me.pnlTotal, 4, 0)
        ' lblRingkas
        Me.lblRingkas.Name = "lblRingkas"
        Me.lblRingkas.Dock = DockStyle.Fill
        Me.lblRingkas.Margin = New Padding(0)
        Me.pnlAksi.Controls.Add(Me.lblRingkas, 0, 1)
        Me.lblRingkas.Text = "0 jenis barang  ·  0 unit"
        Me.lblRingkas.Font = New Font("Segoe UI", 12.0!, FontStyle.Bold)
        Me.lblRingkas.TextAlign = ContentAlignment.MiddleLeft
        Me.lblRingkas.AutoEllipsis = True
        Me.lblRingkas.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblRingkas.BackColor = System.Drawing.SystemColors.Control
        Me.lblRingkas.Padding = New Padding(8, 0, 8, 0)
        ' btnUbahJumlah
        Me.btnUbahJumlah.Name = "btnUbahJumlah"
        Me.btnUbahJumlah.Dock = DockStyle.Fill
        Me.btnUbahJumlah.Margin = New Padding(0)
        Me.pnlAksi.Controls.Add(Me.btnUbahJumlah, 1, 1)
        Me.btnUbahJumlah.Text = "Ubah Jumlah"
        Me.btnUbahJumlah.FlatStyle = System.Windows.Forms.FlatStyle.Standard
        Me.btnUbahJumlah.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.btnUbahJumlah.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnUbahJumlah.UseVisualStyleBackColor = True
        Me.btnUbahJumlah.Margin = New Padding(5, 6, 5, 6)
        ' btnHapusItem
        Me.btnHapusItem.Name = "btnHapusItem"
        Me.btnHapusItem.Dock = DockStyle.Fill
        Me.btnHapusItem.Margin = New Padding(0)
        Me.pnlAksi.Controls.Add(Me.btnHapusItem, 2, 1)
        Me.btnHapusItem.Text = "Hapus Item"
        Me.btnHapusItem.FlatStyle = System.Windows.Forms.FlatStyle.Standard
        Me.btnHapusItem.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.btnHapusItem.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnHapusItem.UseVisualStyleBackColor = True
        Me.btnHapusItem.Margin = New Padding(5, 6, 5, 6)
        ' btnKosongkan
        Me.btnKosongkan.Name = "btnKosongkan"
        Me.btnKosongkan.Dock = DockStyle.Fill
        Me.btnKosongkan.Margin = New Padding(0)
        Me.pnlAksi.Controls.Add(Me.btnKosongkan, 3, 1)
        Me.btnKosongkan.Text = "Kosongkan"
        Me.btnKosongkan.FlatStyle = System.Windows.Forms.FlatStyle.Standard
        Me.btnKosongkan.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.btnKosongkan.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnKosongkan.UseVisualStyleBackColor = True
        Me.btnKosongkan.Margin = New Padding(5, 6, 5, 6)
        ' btnCheckout
        Me.btnCheckout.Name = "btnCheckout"
        Me.btnCheckout.Dock = DockStyle.Fill
        Me.btnCheckout.Margin = New Padding(0)
        Me.pnlAksi.Controls.Add(Me.btnCheckout, 4, 1)
        Me.btnCheckout.Text = "Bayar   F12"
        Me.btnCheckout.FlatStyle = System.Windows.Forms.FlatStyle.Standard
        Me.btnCheckout.Font = New Font("Segoe UI", 16.0!, FontStyle.Bold)
        Me.btnCheckout.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnCheckout.UseVisualStyleBackColor = True
        Me.btnCheckout.Margin = New Padding(5, 6, 5, 6)
        ' pnlStatus
        Me.pnlStatus.Name = "pnlStatus"
        Me.pnlStatus.Dock = DockStyle.Fill
        Me.pnlStatus.Margin = New Padding(0)
        Me.tlpRoot.Controls.Add(Me.pnlStatus, 0, 5)
        Me.pnlStatus.ColumnCount = 2
        Me.pnlStatus.RowCount = 1
        Me.pnlStatus.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0!))
        Me.pnlStatus.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 100.0!))
        Me.pnlStatus.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0!))
        ' lblStatus
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Dock = DockStyle.Fill
        Me.lblStatus.Margin = New Padding(0)
        Me.pnlStatus.Controls.Add(Me.lblStatus, 0, 0)
        Me.lblStatus.Text = "F2  Cari barang     F3  Ubah jumlah     Del  Hapus item"
        Me.lblStatus.Font = New Font("Segoe UI", 9.0!, FontStyle.Regular)
        Me.lblStatus.TextAlign = ContentAlignment.MiddleLeft
        Me.lblStatus.AutoEllipsis = True
        Me.lblStatus.ForeColor = System.Drawing.SystemColors.ControlText
        Me.lblStatus.BackColor = System.Drawing.SystemColors.Control
        Me.lblStatus.Padding = New Padding(8, 0, 8, 0)
        ' btnKeluar
        Me.btnKeluar.Name = "btnKeluar"
        Me.btnKeluar.Dock = DockStyle.Fill
        Me.btnKeluar.Margin = New Padding(0)
        Me.pnlStatus.Controls.Add(Me.btnKeluar, 1, 0)
        Me.btnKeluar.Text = "Keluar"
        Me.btnKeluar.FlatStyle = System.Windows.Forms.FlatStyle.Standard
        Me.btnKeluar.Font = New Font("Segoe UI", 10.0!, FontStyle.Bold)
        Me.btnKeluar.ForeColor = System.Drawing.SystemColors.ControlText
        Me.btnKeluar.UseVisualStyleBackColor = True
        Me.btnKeluar.Margin = New Padding(5, 6, 5, 6)
        Me.AutoScaleDimensions = New SizeF(96.0!, 96.0!)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.Font = New Font("Segoe UI", 10.0!, FontStyle.Regular)
        Me.BackColor = System.Drawing.SystemColors.Control
        Me.ClientSize = New Size(1280, 720)
        Me.MinimumSize = New Size(960, 540)
        Me.Controls.Add(Me.tlpRoot)
        Me.Name = "FrmUtamaKasir"
        Me.Text = "AgriMart - Kasir"
        Me.WindowState = FormWindowState.Maximized
        Me.KeyPreview = True
        CType(Me.dgvKeranjang, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlStatus.ResumeLayout(False)
        Me.pnlAksi.ResumeLayout(False)
        Me.pnlGrid.ResumeLayout(False)
        Me.pnlTotal.ResumeLayout(False)
        Me.pnlInfo.ResumeLayout(False)
        Me.tlpRoot.ResumeLayout(False)
        Me.pnlGrid.PerformLayout()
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
