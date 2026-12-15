<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmLaporanOwner
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FrmLaporanOwner))
        Me.pnlKonten = New System.Windows.Forms.Panel()
        Me.crvLaporan = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        Me.statusBar = New System.Windows.Forms.StatusStrip()
        Me.lblStatusPeriode = New System.Windows.Forms.ToolStripStatusLabel()
        Me.lblStatusJumlah = New System.Windows.Forms.ToolStripStatusLabel()
        Me.pnlFilter = New System.Windows.Forms.Panel()
        Me.lblDari = New System.Windows.Forms.Label()
        Me.dtpAwal = New System.Windows.Forms.DateTimePicker()
        Me.lblSampai = New System.Windows.Forms.Label()
        Me.dtpAkhir = New System.Windows.Forms.DateTimePicker()
        Me.btnTampilkan = New System.Windows.Forms.Button()
        Me.btnBulanIni = New System.Windows.Forms.Button()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblJudul = New System.Windows.Forms.Label()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.btnMenuPersediaan = New System.Windows.Forms.Button()
        Me.btnMenuMetode = New System.Windows.Forms.Button()
        Me.btnMenuTerlaris = New System.Windows.Forms.Button()
        Me.btnMenuPenjualan = New System.Windows.Forms.Button()
        Me.lblMenu = New System.Windows.Forms.Label()
        Me.lblLogo = New System.Windows.Forms.Label()
        Me.ttBantuan = New System.Windows.Forms.ToolTip(Me.components)
        Me.pnlKonten.SuspendLayout()
        Me.statusBar.SuspendLayout()
        Me.pnlFilter.SuspendLayout()
        Me.pnlHeader.SuspendLayout()
        Me.pnlSidebar.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlKonten
        '
        Me.pnlKonten.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.pnlKonten.Controls.Add(Me.crvLaporan)
        Me.pnlKonten.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKonten.Location = New System.Drawing.Point(200, 128)
        Me.pnlKonten.Name = "pnlKonten"
        Me.pnlKonten.Padding = New System.Windows.Forms.Padding(16)
        Me.pnlKonten.Size = New System.Drawing.Size(1166, 608)
        Me.pnlKonten.TabIndex = 0
        '
        'crvLaporan
        '
        Me.crvLaporan.ActiveViewIndex = -1
        Me.crvLaporan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.crvLaporan.Cursor = System.Windows.Forms.Cursors.Default
        Me.crvLaporan.Dock = System.Windows.Forms.DockStyle.Fill
        Me.crvLaporan.Location = New System.Drawing.Point(16, 16)
        Me.crvLaporan.Name = "crvLaporan"
        Me.crvLaporan.ShowGroupTreeButton = False
        Me.crvLaporan.ShowParameterPanelButton = False
        Me.crvLaporan.Size = New System.Drawing.Size(1134, 576)
        Me.crvLaporan.TabIndex = 0
        Me.crvLaporan.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
        '
        'statusBar
        '
        Me.statusBar.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(241, Byte), Integer), CType(CType(236, Byte), Integer))
        Me.statusBar.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.statusBar.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.statusBar.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.lblStatusPeriode, Me.lblStatusJumlah})
        Me.statusBar.Location = New System.Drawing.Point(200, 736)
        Me.statusBar.Name = "statusBar"
        Me.statusBar.Size = New System.Drawing.Size(1166, 32)
        Me.statusBar.SizingGrip = False
        Me.statusBar.TabIndex = 4
        '
        'lblStatusPeriode
        '
        Me.lblStatusPeriode.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblStatusPeriode.Name = "lblStatusPeriode"
        Me.lblStatusPeriode.Size = New System.Drawing.Size(1028, 25)
        Me.lblStatusPeriode.Spring = True
        Me.lblStatusPeriode.Text = "Periode: -"
        Me.lblStatusPeriode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblStatusJumlah
        '
        Me.lblStatusJumlah.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblStatusJumlah.Name = "lblStatusJumlah"
        Me.lblStatusJumlah.Size = New System.Drawing.Size(123, 25)
        Me.lblStatusJumlah.Text = "Jumlah data: -"
        '
        'pnlFilter
        '
        Me.pnlFilter.BackColor = System.Drawing.Color.White
        Me.pnlFilter.Controls.Add(Me.lblDari)
        Me.pnlFilter.Controls.Add(Me.dtpAwal)
        Me.pnlFilter.Controls.Add(Me.lblSampai)
        Me.pnlFilter.Controls.Add(Me.dtpAkhir)
        Me.pnlFilter.Controls.Add(Me.btnTampilkan)
        Me.pnlFilter.Controls.Add(Me.btnBulanIni)
        Me.pnlFilter.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlFilter.Location = New System.Drawing.Point(200, 64)
        Me.pnlFilter.Name = "pnlFilter"
        Me.pnlFilter.Size = New System.Drawing.Size(1166, 64)
        Me.pnlFilter.TabIndex = 1
        '
        'lblDari
        '
        Me.lblDari.AutoSize = True
        Me.lblDari.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblDari.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblDari.Location = New System.Drawing.Point(20, 21)
        Me.lblDari.Name = "lblDari"
        Me.lblDari.Size = New System.Drawing.Size(48, 28)
        Me.lblDari.TabIndex = 0
        Me.lblDari.Text = "Dari"
        '
        'dtpAwal
        '
        Me.dtpAwal.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpAwal.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpAwal.Location = New System.Drawing.Point(64, 18)
        Me.dtpAwal.Name = "dtpAwal"
        Me.dtpAwal.Size = New System.Drawing.Size(130, 34)
        Me.dtpAwal.TabIndex = 1
        '
        'lblSampai
        '
        Me.lblSampai.AutoSize = True
        Me.lblSampai.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblSampai.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblSampai.Location = New System.Drawing.Point(216, 21)
        Me.lblSampai.Name = "lblSampai"
        Me.lblSampai.Size = New System.Drawing.Size(77, 28)
        Me.lblSampai.TabIndex = 2
        Me.lblSampai.Text = "Sampai"
        '
        'dtpAkhir
        '
        Me.dtpAkhir.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.dtpAkhir.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtpAkhir.Location = New System.Drawing.Point(280, 18)
        Me.dtpAkhir.Name = "dtpAkhir"
        Me.dtpAkhir.Size = New System.Drawing.Size(130, 34)
        Me.dtpAkhir.TabIndex = 3
        '
        'btnTampilkan
        '
        Me.btnTampilkan.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.btnTampilkan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnTampilkan.FlatAppearance.BorderSize = 0
        Me.btnTampilkan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnTampilkan.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnTampilkan.ForeColor = System.Drawing.Color.White
        Me.btnTampilkan.Location = New System.Drawing.Point(436, 14)
        Me.btnTampilkan.Name = "btnTampilkan"
        Me.btnTampilkan.Size = New System.Drawing.Size(130, 36)
        Me.btnTampilkan.TabIndex = 4
        Me.btnTampilkan.Text = "&Tampilkan"
        Me.ttBantuan.SetToolTip(Me.btnTampilkan, "Tampilkan laporan sesuai periode (Alt+T)")
        Me.btnTampilkan.UseVisualStyleBackColor = False
        '
        'btnBulanIni
        '
        Me.btnBulanIni.BackColor = System.Drawing.Color.White
        Me.btnBulanIni.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnBulanIni.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.btnBulanIni.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnBulanIni.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnBulanIni.ForeColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.btnBulanIni.Location = New System.Drawing.Point(576, 14)
        Me.btnBulanIni.Name = "btnBulanIni"
        Me.btnBulanIni.Size = New System.Drawing.Size(130, 36)
        Me.btnBulanIni.TabIndex = 5
        Me.btnBulanIni.Text = "&Bulan Ini"
        Me.ttBantuan.SetToolTip(Me.btnBulanIni, "Atur periode dari tanggal 1 bulan ini sampai hari ini (Alt+B)")
        Me.btnBulanIni.UseVisualStyleBackColor = False
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.White
        Me.pnlHeader.Controls.Add(Me.lblJudul)
        Me.pnlHeader.Controls.Add(Me.lblUser)
        Me.pnlHeader.Controls.Add(Me.btnLogout)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(200, 0)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1166, 64)
        Me.pnlHeader.TabIndex = 2
        '
        'lblJudul
        '
        Me.lblJudul.AutoSize = True
        Me.lblJudul.Font = New System.Drawing.Font("Segoe UI", 16.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudul.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblJudul.Location = New System.Drawing.Point(20, 14)
        Me.lblJudul.Name = "lblJudul"
        Me.lblJudul.Size = New System.Drawing.Size(296, 45)
        Me.lblJudul.TabIndex = 0
        Me.lblJudul.Text = "Laporan Penjualan"
        '
        'lblUser
        '
        Me.lblUser.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.lblUser.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblUser.Location = New System.Drawing.Point(806, 0)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Size = New System.Drawing.Size(220, 64)
        Me.lblUser.TabIndex = 1
        Me.lblUser.Text = "Pengguna: owner"
        Me.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'btnLogout
        '
        Me.btnLogout.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.btnLogout.BackColor = System.Drawing.Color.White
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.btnLogout.ForeColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.btnLogout.Location = New System.Drawing.Point(1036, 14)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(110, 36)
        Me.btnLogout.TabIndex = 2
        Me.btnLogout.Text = "&Logout"
        Me.ttBantuan.SetToolTip(Me.btnLogout, "Keluar dari akun dan kembali ke halaman login (Alt+L)")
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'pnlSidebar
        '
        Me.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.pnlSidebar.Controls.Add(Me.btnMenuPersediaan)
        Me.pnlSidebar.Controls.Add(Me.btnMenuMetode)
        Me.pnlSidebar.Controls.Add(Me.btnMenuTerlaris)
        Me.pnlSidebar.Controls.Add(Me.btnMenuPenjualan)
        Me.pnlSidebar.Controls.Add(Me.lblMenu)
        Me.pnlSidebar.Controls.Add(Me.lblLogo)
        Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 0)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New System.Drawing.Size(200, 768)
        Me.pnlSidebar.TabIndex = 3
        '
        'btnMenuPersediaan
        '
        Me.btnMenuPersediaan.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.btnMenuPersediaan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuPersediaan.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnMenuPersediaan.FlatAppearance.BorderSize = 0
        Me.btnMenuPersediaan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.btnMenuPersediaan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuPersediaan.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.btnMenuPersediaan.ForeColor = System.Drawing.Color.White
        Me.btnMenuPersediaan.Location = New System.Drawing.Point(0, 240)
        Me.btnMenuPersediaan.Name = "btnMenuPersediaan"
        Me.btnMenuPersediaan.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnMenuPersediaan.Size = New System.Drawing.Size(200, 46)
        Me.btnMenuPersediaan.TabIndex = 5
        Me.btnMenuPersediaan.Text = "Persediaan"
        Me.btnMenuPersediaan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuPersediaan.UseVisualStyleBackColor = False
        '
        'btnMenuMetode
        '
        Me.btnMenuMetode.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.btnMenuMetode.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuMetode.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnMenuMetode.FlatAppearance.BorderSize = 0
        Me.btnMenuMetode.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.btnMenuMetode.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuMetode.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.btnMenuMetode.ForeColor = System.Drawing.Color.White
        Me.btnMenuMetode.Location = New System.Drawing.Point(0, 194)
        Me.btnMenuMetode.Name = "btnMenuMetode"
        Me.btnMenuMetode.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnMenuMetode.Size = New System.Drawing.Size(200, 46)
        Me.btnMenuMetode.TabIndex = 4
        Me.btnMenuMetode.Text = "Metode Pembayaran"
        Me.btnMenuMetode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuMetode.UseVisualStyleBackColor = False
        '
        'btnMenuTerlaris
        '
        Me.btnMenuTerlaris.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.btnMenuTerlaris.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuTerlaris.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnMenuTerlaris.FlatAppearance.BorderSize = 0
        Me.btnMenuTerlaris.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.btnMenuTerlaris.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuTerlaris.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.btnMenuTerlaris.ForeColor = System.Drawing.Color.White
        Me.btnMenuTerlaris.Location = New System.Drawing.Point(0, 148)
        Me.btnMenuTerlaris.Name = "btnMenuTerlaris"
        Me.btnMenuTerlaris.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnMenuTerlaris.Size = New System.Drawing.Size(200, 46)
        Me.btnMenuTerlaris.TabIndex = 3
        Me.btnMenuTerlaris.Text = "Barang Terlaris"
        Me.btnMenuTerlaris.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuTerlaris.UseVisualStyleBackColor = False
        '
        'btnMenuPenjualan
        '
        Me.btnMenuPenjualan.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(82, Byte), Integer))
        Me.btnMenuPenjualan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnMenuPenjualan.Dock = System.Windows.Forms.DockStyle.Top
        Me.btnMenuPenjualan.FlatAppearance.BorderSize = 0
        Me.btnMenuPenjualan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(38, Byte), Integer), CType(CType(110, Byte), Integer), CType(CType(72, Byte), Integer))
        Me.btnMenuPenjualan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnMenuPenjualan.Font = New System.Drawing.Font("Segoe UI", 10.5!, System.Drawing.FontStyle.Bold)
        Me.btnMenuPenjualan.ForeColor = System.Drawing.Color.White
        Me.btnMenuPenjualan.Location = New System.Drawing.Point(0, 102)
        Me.btnMenuPenjualan.Name = "btnMenuPenjualan"
        Me.btnMenuPenjualan.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.btnMenuPenjualan.Size = New System.Drawing.Size(200, 46)
        Me.btnMenuPenjualan.TabIndex = 2
        Me.btnMenuPenjualan.Text = "Penjualan"
        Me.btnMenuPenjualan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnMenuPenjualan.UseVisualStyleBackColor = False
        '
        'lblMenu
        '
        Me.lblMenu.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblMenu.Font = New System.Drawing.Font("Segoe UI", 9.0!, System.Drawing.FontStyle.Bold)
        Me.lblMenu.ForeColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(201, Byte), Integer))
        Me.lblMenu.Location = New System.Drawing.Point(0, 64)
        Me.lblMenu.Name = "lblMenu"
        Me.lblMenu.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.lblMenu.Size = New System.Drawing.Size(200, 38)
        Me.lblMenu.TabIndex = 1
        Me.lblMenu.Text = "MENU OWNER"
        Me.lblMenu.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblLogo
        '
        Me.lblLogo.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblLogo.Font = New System.Drawing.Font("Segoe UI", 14.0!, System.Drawing.FontStyle.Bold)
        Me.lblLogo.ForeColor = System.Drawing.Color.White
        Me.lblLogo.Location = New System.Drawing.Point(0, 0)
        Me.lblLogo.Name = "lblLogo"
        Me.lblLogo.Padding = New System.Windows.Forms.Padding(20, 0, 0, 0)
        Me.lblLogo.Size = New System.Drawing.Size(200, 64)
        Me.lblLogo.TabIndex = 0
        Me.lblLogo.Text = "TOKO PERTANIAN"
        Me.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'FrmLaporanOwner
        '
        Me.AcceptButton = Me.btnTampilkan
        Me.AutoScaleDimensions = New System.Drawing.SizeF(10.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(244, Byte), Integer), CType(CType(247, Byte), Integer), CType(CType(244, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1366, 768)
        Me.Controls.Add(Me.pnlKonten)
        Me.Controls.Add(Me.statusBar)
        Me.Controls.Add(Me.pnlFilter)
        Me.Controls.Add(Me.pnlHeader)
        Me.Controls.Add(Me.pnlSidebar)
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MinimumSize = New System.Drawing.Size(1024, 680)
        Me.Name = "FrmLaporanOwner"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Toko Pertanian - Laporan Owner"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlKonten.ResumeLayout(False)
        Me.statusBar.ResumeLayout(False)
        Me.statusBar.PerformLayout()
        Me.pnlFilter.ResumeLayout(False)
        Me.pnlFilter.PerformLayout()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlSidebar.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents pnlKonten As System.Windows.Forms.Panel
    Friend WithEvents statusBar As System.Windows.Forms.StatusStrip
    Friend WithEvents lblStatusPeriode As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents lblStatusJumlah As System.Windows.Forms.ToolStripStatusLabel
    Friend WithEvents pnlFilter As System.Windows.Forms.Panel
    Friend WithEvents lblDari As System.Windows.Forms.Label
    Friend WithEvents dtpAwal As System.Windows.Forms.DateTimePicker
    Friend WithEvents lblSampai As System.Windows.Forms.Label
    Friend WithEvents dtpAkhir As System.Windows.Forms.DateTimePicker
    Friend WithEvents btnTampilkan As System.Windows.Forms.Button
    Friend WithEvents btnBulanIni As System.Windows.Forms.Button
    Friend WithEvents pnlHeader As System.Windows.Forms.Panel
    Friend WithEvents lblJudul As System.Windows.Forms.Label
    Friend WithEvents lblUser As System.Windows.Forms.Label
    Friend WithEvents btnLogout As System.Windows.Forms.Button
    Friend WithEvents pnlSidebar As System.Windows.Forms.Panel
    Friend WithEvents btnMenuPersediaan As System.Windows.Forms.Button
    Friend WithEvents btnMenuMetode As System.Windows.Forms.Button
    Friend WithEvents btnMenuTerlaris As System.Windows.Forms.Button
    Friend WithEvents btnMenuPenjualan As System.Windows.Forms.Button
    Friend WithEvents lblMenu As System.Windows.Forms.Label
    Friend WithEvents lblLogo As System.Windows.Forms.Label
    Friend WithEvents ttBantuan As System.Windows.Forms.ToolTip
    Friend WithEvents crvLaporan As CrystalDecisions.Windows.Forms.CrystalReportViewer
End Class