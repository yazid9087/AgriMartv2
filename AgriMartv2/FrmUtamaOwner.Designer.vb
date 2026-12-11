<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmUtamaOwner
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
        Dim DataGridViewCellStyle9 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle10 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle12 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle11 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.pnlKonten = New System.Windows.Forms.Panel()
        Me.tlpBody = New System.Windows.Forms.TableLayoutPanel()
        Me.tlpKartu = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlKartu1 = New System.Windows.Forms.Panel()
        Me.lblOmzetHariIni = New System.Windows.Forms.Label()
        Me.lblJudulKartu1 = New System.Windows.Forms.Label()
        Me.pnlAksenKartu1 = New System.Windows.Forms.Panel()
        Me.pnlKartu2 = New System.Windows.Forms.Panel()
        Me.lblOmzetBulanIni = New System.Windows.Forms.Label()
        Me.lblJudulKartu2 = New System.Windows.Forms.Label()
        Me.pnlAksenKartu2 = New System.Windows.Forms.Panel()
        Me.pnlKartu3 = New System.Windows.Forms.Panel()
        Me.lblTransaksiHariIni = New System.Windows.Forms.Label()
        Me.lblJudulKartu3 = New System.Windows.Forms.Label()
        Me.pnlAksenKartu3 = New System.Windows.Forms.Panel()
        Me.pnlKartu4 = New System.Windows.Forms.Panel()
        Me.lblStokMenipis = New System.Windows.Forms.Label()
        Me.lblJudulKartu4 = New System.Windows.Forms.Label()
        Me.pnlAksenKartu4 = New System.Windows.Forms.Panel()
        Me.tlpIsi = New System.Windows.Forms.TableLayoutPanel()
        Me.pnlGrafik = New System.Windows.Forms.Panel()
        Me.tlpGrafik = New System.Windows.Forms.TableLayoutPanel()
        Me.lblTgl1 = New System.Windows.Forms.Label()
        Me.pbOmzet1 = New System.Windows.Forms.ProgressBar()
        Me.lblNilai1 = New System.Windows.Forms.Label()
        Me.lblTgl2 = New System.Windows.Forms.Label()
        Me.pbOmzet2 = New System.Windows.Forms.ProgressBar()
        Me.lblNilai2 = New System.Windows.Forms.Label()
        Me.lblTgl3 = New System.Windows.Forms.Label()
        Me.pbOmzet3 = New System.Windows.Forms.ProgressBar()
        Me.lblNilai3 = New System.Windows.Forms.Label()
        Me.lblTgl4 = New System.Windows.Forms.Label()
        Me.pbOmzet4 = New System.Windows.Forms.ProgressBar()
        Me.lblNilai4 = New System.Windows.Forms.Label()
        Me.lblTgl5 = New System.Windows.Forms.Label()
        Me.pbOmzet5 = New System.Windows.Forms.ProgressBar()
        Me.lblNilai5 = New System.Windows.Forms.Label()
        Me.lblTgl6 = New System.Windows.Forms.Label()
        Me.pbOmzet6 = New System.Windows.Forms.ProgressBar()
        Me.lblNilai6 = New System.Windows.Forms.Label()
        Me.lblTgl7 = New System.Windows.Forms.Label()
        Me.pbOmzet7 = New System.Windows.Forms.ProgressBar()
        Me.lblNilai7 = New System.Windows.Forms.Label()
        Me.lnkLaporanPenjualan = New System.Windows.Forms.LinkLabel()
        Me.lblJudulGrafik = New System.Windows.Forms.Label()
        Me.pnlStok = New System.Windows.Forms.Panel()
        Me.dgvStokMenipis = New System.Windows.Forms.DataGridView()
        Me.colStokKode = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStokNama = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.colStokJumlah = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.lnkPersediaan = New System.Windows.Forms.LinkLabel()
        Me.lblJudulStok = New System.Windows.Forms.Label()
        Me.pnlHeader = New System.Windows.Forms.Panel()
        Me.lblJudulHalaman = New System.Windows.Forms.Label()
        Me.lblUser = New System.Windows.Forms.Label()
        Me.pnlGarisHeader = New System.Windows.Forms.Panel()
        Me.pnlSidebar = New System.Windows.Forms.Panel()
        Me.btnLogout = New System.Windows.Forms.Button()
        Me.btnLaporan = New System.Windows.Forms.Button()
        Me.btnRingkasan = New System.Windows.Forms.Button()
        Me.lblVersi = New System.Windows.Forms.Label()
        Me.lblLogo = New System.Windows.Forms.Label()
        Me.pnlKonten.SuspendLayout()
        Me.tlpBody.SuspendLayout()
        Me.tlpKartu.SuspendLayout()
        Me.pnlKartu1.SuspendLayout()
        Me.pnlKartu2.SuspendLayout()
        Me.pnlKartu3.SuspendLayout()
        Me.pnlKartu4.SuspendLayout()
        Me.tlpIsi.SuspendLayout()
        Me.pnlGrafik.SuspendLayout()
        Me.tlpGrafik.SuspendLayout()
        Me.pnlStok.SuspendLayout()
        CType(Me.dgvStokMenipis, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlHeader.SuspendLayout()
        Me.pnlSidebar.SuspendLayout()
        Me.SuspendLayout()
        '
        'pnlKonten
        '
        Me.pnlKonten.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.pnlKonten.Controls.Add(Me.tlpBody)
        Me.pnlKonten.Controls.Add(Me.pnlHeader)
        Me.pnlKonten.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKonten.Location = New System.Drawing.Point(257, 0)
        Me.pnlKonten.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pnlKonten.Name = "pnlKonten"
        Me.pnlKonten.Size = New System.Drawing.Size(1389, 960)
        Me.pnlKonten.TabIndex = 0
        '
        'tlpBody
        '
        Me.tlpBody.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.tlpBody.ColumnCount = 1
        Me.tlpBody.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpBody.Controls.Add(Me.tlpKartu, 0, 0)
        Me.tlpBody.Controls.Add(Me.tlpIsi, 0, 1)
        Me.tlpBody.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpBody.Location = New System.Drawing.Point(0, 75)
        Me.tlpBody.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.tlpBody.Name = "tlpBody"
        Me.tlpBody.Padding = New System.Windows.Forms.Padding(31, 27, 31, 27)
        Me.tlpBody.RowCount = 2
        Me.tlpBody.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 128.0!))
        Me.tlpBody.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpBody.Size = New System.Drawing.Size(1389, 885)
        Me.tlpBody.TabIndex = 0
        '
        'tlpKartu
        '
        Me.tlpKartu.ColumnCount = 4
        Me.tlpKartu.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpKartu.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpKartu.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpKartu.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25.0!))
        Me.tlpKartu.Controls.Add(Me.pnlKartu1, 0, 0)
        Me.tlpKartu.Controls.Add(Me.pnlKartu2, 1, 0)
        Me.tlpKartu.Controls.Add(Me.pnlKartu3, 2, 0)
        Me.tlpKartu.Controls.Add(Me.pnlKartu4, 3, 0)
        Me.tlpKartu.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpKartu.Location = New System.Drawing.Point(31, 27)
        Me.tlpKartu.Margin = New System.Windows.Forms.Padding(0)
        Me.tlpKartu.Name = "tlpKartu"
        Me.tlpKartu.RowCount = 1
        Me.tlpKartu.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpKartu.Size = New System.Drawing.Size(1327, 128)
        Me.tlpKartu.TabIndex = 0
        '
        'pnlKartu1
        '
        Me.pnlKartu1.BackColor = System.Drawing.Color.White
        Me.pnlKartu1.Controls.Add(Me.lblOmzetHariIni)
        Me.pnlKartu1.Controls.Add(Me.lblJudulKartu1)
        Me.pnlKartu1.Controls.Add(Me.pnlAksenKartu1)
        Me.pnlKartu1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKartu1.Location = New System.Drawing.Point(0, 0)
        Me.pnlKartu1.Margin = New System.Windows.Forms.Padding(0, 0, 21, 0)
        Me.pnlKartu1.Name = "pnlKartu1"
        Me.pnlKartu1.Padding = New System.Windows.Forms.Padding(23, 13, 15, 13)
        Me.pnlKartu1.Size = New System.Drawing.Size(310, 128)
        Me.pnlKartu1.TabIndex = 0
        '
        'lblOmzetHariIni
        '
        Me.lblOmzetHariIni.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblOmzetHariIni.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblOmzetHariIni.ForeColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblOmzetHariIni.Location = New System.Drawing.Point(29, 45)
        Me.lblOmzetHariIni.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblOmzetHariIni.Name = "lblOmzetHariIni"
        Me.lblOmzetHariIni.Size = New System.Drawing.Size(266, 70)
        Me.lblOmzetHariIni.TabIndex = 0
        Me.lblOmzetHariIni.Text = "Rp 380.000"
        Me.lblOmzetHariIni.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblJudulKartu1
        '
        Me.lblJudulKartu1.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudulKartu1.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulKartu1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblJudulKartu1.Location = New System.Drawing.Point(29, 13)
        Me.lblJudulKartu1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblJudulKartu1.Name = "lblJudulKartu1"
        Me.lblJudulKartu1.Size = New System.Drawing.Size(266, 32)
        Me.lblJudulKartu1.TabIndex = 1
        Me.lblJudulKartu1.Text = "Omzet Hari Ini"
        '
        'pnlAksenKartu1
        '
        Me.pnlAksenKartu1.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.pnlAksenKartu1.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAksenKartu1.Location = New System.Drawing.Point(23, 13)
        Me.pnlAksenKartu1.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pnlAksenKartu1.Name = "pnlAksenKartu1"
        Me.pnlAksenKartu1.Size = New System.Drawing.Size(6, 102)
        Me.pnlAksenKartu1.TabIndex = 2
        '
        'pnlKartu2
        '
        Me.pnlKartu2.BackColor = System.Drawing.Color.White
        Me.pnlKartu2.Controls.Add(Me.lblOmzetBulanIni)
        Me.pnlKartu2.Controls.Add(Me.lblJudulKartu2)
        Me.pnlKartu2.Controls.Add(Me.pnlAksenKartu2)
        Me.pnlKartu2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKartu2.Location = New System.Drawing.Point(331, 0)
        Me.pnlKartu2.Margin = New System.Windows.Forms.Padding(0, 0, 21, 0)
        Me.pnlKartu2.Name = "pnlKartu2"
        Me.pnlKartu2.Padding = New System.Windows.Forms.Padding(23, 13, 15, 13)
        Me.pnlKartu2.Size = New System.Drawing.Size(310, 128)
        Me.pnlKartu2.TabIndex = 1
        '
        'lblOmzetBulanIni
        '
        Me.lblOmzetBulanIni.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblOmzetBulanIni.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblOmzetBulanIni.ForeColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblOmzetBulanIni.Location = New System.Drawing.Point(29, 45)
        Me.lblOmzetBulanIni.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblOmzetBulanIni.Name = "lblOmzetBulanIni"
        Me.lblOmzetBulanIni.Size = New System.Drawing.Size(266, 70)
        Me.lblOmzetBulanIni.TabIndex = 0
        Me.lblOmzetBulanIni.Text = "Rp 1.250.000"
        Me.lblOmzetBulanIni.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblJudulKartu2
        '
        Me.lblJudulKartu2.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudulKartu2.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulKartu2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblJudulKartu2.Location = New System.Drawing.Point(29, 13)
        Me.lblJudulKartu2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblJudulKartu2.Name = "lblJudulKartu2"
        Me.lblJudulKartu2.Size = New System.Drawing.Size(266, 32)
        Me.lblJudulKartu2.TabIndex = 1
        Me.lblJudulKartu2.Text = "Omzet Bulan Ini"
        '
        'pnlAksenKartu2
        '
        Me.pnlAksenKartu2.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.pnlAksenKartu2.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAksenKartu2.Location = New System.Drawing.Point(23, 13)
        Me.pnlAksenKartu2.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pnlAksenKartu2.Name = "pnlAksenKartu2"
        Me.pnlAksenKartu2.Size = New System.Drawing.Size(6, 102)
        Me.pnlAksenKartu2.TabIndex = 2
        '
        'pnlKartu3
        '
        Me.pnlKartu3.BackColor = System.Drawing.Color.White
        Me.pnlKartu3.Controls.Add(Me.lblTransaksiHariIni)
        Me.pnlKartu3.Controls.Add(Me.lblJudulKartu3)
        Me.pnlKartu3.Controls.Add(Me.pnlAksenKartu3)
        Me.pnlKartu3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKartu3.Location = New System.Drawing.Point(662, 0)
        Me.pnlKartu3.Margin = New System.Windows.Forms.Padding(0, 0, 21, 0)
        Me.pnlKartu3.Name = "pnlKartu3"
        Me.pnlKartu3.Padding = New System.Windows.Forms.Padding(23, 13, 15, 13)
        Me.pnlKartu3.Size = New System.Drawing.Size(310, 128)
        Me.pnlKartu3.TabIndex = 2
        '
        'lblTransaksiHariIni
        '
        Me.lblTransaksiHariIni.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTransaksiHariIni.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblTransaksiHariIni.ForeColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lblTransaksiHariIni.Location = New System.Drawing.Point(29, 45)
        Me.lblTransaksiHariIni.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTransaksiHariIni.Name = "lblTransaksiHariIni"
        Me.lblTransaksiHariIni.Size = New System.Drawing.Size(266, 70)
        Me.lblTransaksiHariIni.TabIndex = 0
        Me.lblTransaksiHariIni.Text = "2"
        Me.lblTransaksiHariIni.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblJudulKartu3
        '
        Me.lblJudulKartu3.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudulKartu3.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulKartu3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblJudulKartu3.Location = New System.Drawing.Point(29, 13)
        Me.lblJudulKartu3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblJudulKartu3.Name = "lblJudulKartu3"
        Me.lblJudulKartu3.Size = New System.Drawing.Size(266, 32)
        Me.lblJudulKartu3.TabIndex = 1
        Me.lblJudulKartu3.Text = "Transaksi Hari Ini"
        '
        'pnlAksenKartu3
        '
        Me.pnlAksenKartu3.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.pnlAksenKartu3.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAksenKartu3.Location = New System.Drawing.Point(23, 13)
        Me.pnlAksenKartu3.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pnlAksenKartu3.Name = "pnlAksenKartu3"
        Me.pnlAksenKartu3.Size = New System.Drawing.Size(6, 102)
        Me.pnlAksenKartu3.TabIndex = 2
        '
        'pnlKartu4
        '
        Me.pnlKartu4.BackColor = System.Drawing.Color.White
        Me.pnlKartu4.Controls.Add(Me.lblStokMenipis)
        Me.pnlKartu4.Controls.Add(Me.lblJudulKartu4)
        Me.pnlKartu4.Controls.Add(Me.pnlAksenKartu4)
        Me.pnlKartu4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlKartu4.Location = New System.Drawing.Point(993, 0)
        Me.pnlKartu4.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlKartu4.Name = "pnlKartu4"
        Me.pnlKartu4.Padding = New System.Windows.Forms.Padding(23, 13, 15, 13)
        Me.pnlKartu4.Size = New System.Drawing.Size(334, 128)
        Me.pnlKartu4.TabIndex = 3
        '
        'lblStokMenipis
        '
        Me.lblStokMenipis.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblStokMenipis.Font = New System.Drawing.Font("Segoe UI", 18.0!, System.Drawing.FontStyle.Bold)
        Me.lblStokMenipis.ForeColor = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(9, Byte), Integer))
        Me.lblStokMenipis.Location = New System.Drawing.Point(29, 45)
        Me.lblStokMenipis.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblStokMenipis.Name = "lblStokMenipis"
        Me.lblStokMenipis.Size = New System.Drawing.Size(290, 70)
        Me.lblStokMenipis.TabIndex = 0
        Me.lblStokMenipis.Text = "1 barang"
        Me.lblStokMenipis.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblJudulKartu4
        '
        Me.lblJudulKartu4.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudulKartu4.Font = New System.Drawing.Font("Segoe UI", 10.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulKartu4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblJudulKartu4.Location = New System.Drawing.Point(29, 13)
        Me.lblJudulKartu4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblJudulKartu4.Name = "lblJudulKartu4"
        Me.lblJudulKartu4.Size = New System.Drawing.Size(290, 32)
        Me.lblJudulKartu4.TabIndex = 1
        Me.lblJudulKartu4.Text = "Stok Menipis"
        '
        'pnlAksenKartu4
        '
        Me.pnlAksenKartu4.BackColor = System.Drawing.Color.FromArgb(CType(CType(180, Byte), Integer), CType(CType(83, Byte), Integer), CType(CType(9, Byte), Integer))
        Me.pnlAksenKartu4.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlAksenKartu4.Location = New System.Drawing.Point(23, 13)
        Me.pnlAksenKartu4.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pnlAksenKartu4.Name = "pnlAksenKartu4"
        Me.pnlAksenKartu4.Size = New System.Drawing.Size(6, 102)
        Me.pnlAksenKartu4.TabIndex = 2
        '
        'tlpIsi
        '
        Me.tlpIsi.ColumnCount = 2
        Me.tlpIsi.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58.0!))
        Me.tlpIsi.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42.0!))
        Me.tlpIsi.Controls.Add(Me.pnlGrafik, 0, 0)
        Me.tlpIsi.Controls.Add(Me.pnlStok, 1, 0)
        Me.tlpIsi.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpIsi.Location = New System.Drawing.Point(31, 176)
        Me.tlpIsi.Margin = New System.Windows.Forms.Padding(0, 21, 0, 0)
        Me.tlpIsi.Name = "tlpIsi"
        Me.tlpIsi.RowCount = 1
        Me.tlpIsi.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpIsi.Size = New System.Drawing.Size(1327, 682)
        Me.tlpIsi.TabIndex = 1
        '
        'pnlGrafik
        '
        Me.pnlGrafik.BackColor = System.Drawing.Color.White
        Me.pnlGrafik.Controls.Add(Me.tlpGrafik)
        Me.pnlGrafik.Controls.Add(Me.lnkLaporanPenjualan)
        Me.pnlGrafik.Controls.Add(Me.lblJudulGrafik)
        Me.pnlGrafik.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlGrafik.Location = New System.Drawing.Point(0, 0)
        Me.pnlGrafik.Margin = New System.Windows.Forms.Padding(0, 0, 21, 0)
        Me.pnlGrafik.Name = "pnlGrafik"
        Me.pnlGrafik.Padding = New System.Windows.Forms.Padding(21, 16, 21, 16)
        Me.pnlGrafik.Size = New System.Drawing.Size(748, 682)
        Me.pnlGrafik.TabIndex = 0
        '
        'tlpGrafik
        '
        Me.tlpGrafik.ColumnCount = 3
        Me.tlpGrafik.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 82.0!))
        Me.tlpGrafik.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.tlpGrafik.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 129.0!))
        Me.tlpGrafik.Controls.Add(Me.lblTgl1, 0, 0)
        Me.tlpGrafik.Controls.Add(Me.pbOmzet1, 1, 0)
        Me.tlpGrafik.Controls.Add(Me.lblNilai1, 2, 0)
        Me.tlpGrafik.Controls.Add(Me.lblTgl2, 0, 1)
        Me.tlpGrafik.Controls.Add(Me.pbOmzet2, 1, 1)
        Me.tlpGrafik.Controls.Add(Me.lblNilai2, 2, 1)
        Me.tlpGrafik.Controls.Add(Me.lblTgl3, 0, 2)
        Me.tlpGrafik.Controls.Add(Me.pbOmzet3, 1, 2)
        Me.tlpGrafik.Controls.Add(Me.lblNilai3, 2, 2)
        Me.tlpGrafik.Controls.Add(Me.lblTgl4, 0, 3)
        Me.tlpGrafik.Controls.Add(Me.pbOmzet4, 1, 3)
        Me.tlpGrafik.Controls.Add(Me.lblNilai4, 2, 3)
        Me.tlpGrafik.Controls.Add(Me.lblTgl5, 0, 4)
        Me.tlpGrafik.Controls.Add(Me.pbOmzet5, 1, 4)
        Me.tlpGrafik.Controls.Add(Me.lblNilai5, 2, 4)
        Me.tlpGrafik.Controls.Add(Me.lblTgl6, 0, 5)
        Me.tlpGrafik.Controls.Add(Me.pbOmzet6, 1, 5)
        Me.tlpGrafik.Controls.Add(Me.lblNilai6, 2, 5)
        Me.tlpGrafik.Controls.Add(Me.lblTgl7, 0, 6)
        Me.tlpGrafik.Controls.Add(Me.pbOmzet7, 1, 6)
        Me.tlpGrafik.Controls.Add(Me.lblNilai7, 2, 6)
        Me.tlpGrafik.Dock = System.Windows.Forms.DockStyle.Fill
        Me.tlpGrafik.Location = New System.Drawing.Point(21, 56)
        Me.tlpGrafik.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.tlpGrafik.Name = "tlpGrafik"
        Me.tlpGrafik.RowCount = 7
        Me.tlpGrafik.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.tlpGrafik.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.tlpGrafik.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.tlpGrafik.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.tlpGrafik.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.tlpGrafik.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.tlpGrafik.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 14.28571!))
        Me.tlpGrafik.Size = New System.Drawing.Size(706, 570)
        Me.tlpGrafik.TabIndex = 0
        '
        'lblTgl1
        '
        Me.lblTgl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTgl1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTgl1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblTgl1.Location = New System.Drawing.Point(4, 0)
        Me.lblTgl1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTgl1.Name = "lblTgl1"
        Me.lblTgl1.Size = New System.Drawing.Size(74, 81)
        Me.lblTgl1.TabIndex = 0
        Me.lblTgl1.Text = "27/10"
        Me.lblTgl1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbOmzet1
        '
        Me.pbOmzet1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbOmzet1.Location = New System.Drawing.Point(82, 11)
        Me.pbOmzet1.Margin = New System.Windows.Forms.Padding(0, 11, 15, 11)
        Me.pbOmzet1.Name = "pbOmzet1"
        Me.pbOmzet1.Size = New System.Drawing.Size(480, 59)
        Me.pbOmzet1.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        Me.pbOmzet1.TabIndex = 1
        Me.pbOmzet1.Value = 32
        '
        'lblNilai1
        '
        Me.lblNilai1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNilai1.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNilai1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblNilai1.Location = New System.Drawing.Point(581, 0)
        Me.lblNilai1.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblNilai1.Name = "lblNilai1"
        Me.lblNilai1.Size = New System.Drawing.Size(121, 81)
        Me.lblNilai1.TabIndex = 2
        Me.lblNilai1.Text = "Rp 120.000"
        Me.lblNilai1.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblTgl2
        '
        Me.lblTgl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTgl2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTgl2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblTgl2.Location = New System.Drawing.Point(4, 81)
        Me.lblTgl2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTgl2.Name = "lblTgl2"
        Me.lblTgl2.Size = New System.Drawing.Size(74, 81)
        Me.lblTgl2.TabIndex = 3
        Me.lblTgl2.Text = "28/10"
        Me.lblTgl2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbOmzet2
        '
        Me.pbOmzet2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbOmzet2.Location = New System.Drawing.Point(82, 92)
        Me.pbOmzet2.Margin = New System.Windows.Forms.Padding(0, 11, 15, 11)
        Me.pbOmzet2.Name = "pbOmzet2"
        Me.pbOmzet2.Size = New System.Drawing.Size(480, 59)
        Me.pbOmzet2.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        Me.pbOmzet2.TabIndex = 4
        '
        'lblNilai2
        '
        Me.lblNilai2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNilai2.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNilai2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblNilai2.Location = New System.Drawing.Point(581, 81)
        Me.lblNilai2.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblNilai2.Name = "lblNilai2"
        Me.lblNilai2.Size = New System.Drawing.Size(121, 81)
        Me.lblNilai2.TabIndex = 5
        Me.lblNilai2.Text = "Rp 0"
        Me.lblNilai2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblTgl3
        '
        Me.lblTgl3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTgl3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTgl3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblTgl3.Location = New System.Drawing.Point(4, 162)
        Me.lblTgl3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTgl3.Name = "lblTgl3"
        Me.lblTgl3.Size = New System.Drawing.Size(74, 81)
        Me.lblTgl3.TabIndex = 6
        Me.lblTgl3.Text = "29/10"
        Me.lblTgl3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbOmzet3
        '
        Me.pbOmzet3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbOmzet3.Location = New System.Drawing.Point(82, 173)
        Me.pbOmzet3.Margin = New System.Windows.Forms.Padding(0, 11, 15, 11)
        Me.pbOmzet3.Name = "pbOmzet3"
        Me.pbOmzet3.Size = New System.Drawing.Size(480, 59)
        Me.pbOmzet3.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        Me.pbOmzet3.TabIndex = 7
        Me.pbOmzet3.Value = 64
        '
        'lblNilai3
        '
        Me.lblNilai3.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNilai3.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNilai3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblNilai3.Location = New System.Drawing.Point(581, 162)
        Me.lblNilai3.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblNilai3.Name = "lblNilai3"
        Me.lblNilai3.Size = New System.Drawing.Size(121, 81)
        Me.lblNilai3.TabIndex = 8
        Me.lblNilai3.Text = "Rp 245.000"
        Me.lblNilai3.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblTgl4
        '
        Me.lblTgl4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTgl4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTgl4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblTgl4.Location = New System.Drawing.Point(4, 243)
        Me.lblTgl4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTgl4.Name = "lblTgl4"
        Me.lblTgl4.Size = New System.Drawing.Size(74, 81)
        Me.lblTgl4.TabIndex = 9
        Me.lblTgl4.Text = "30/10"
        Me.lblTgl4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbOmzet4
        '
        Me.pbOmzet4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbOmzet4.Location = New System.Drawing.Point(82, 254)
        Me.pbOmzet4.Margin = New System.Windows.Forms.Padding(0, 11, 15, 11)
        Me.pbOmzet4.Name = "pbOmzet4"
        Me.pbOmzet4.Size = New System.Drawing.Size(480, 59)
        Me.pbOmzet4.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        Me.pbOmzet4.TabIndex = 10
        Me.pbOmzet4.Value = 47
        '
        'lblNilai4
        '
        Me.lblNilai4.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNilai4.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNilai4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblNilai4.Location = New System.Drawing.Point(581, 243)
        Me.lblNilai4.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblNilai4.Name = "lblNilai4"
        Me.lblNilai4.Size = New System.Drawing.Size(121, 81)
        Me.lblNilai4.TabIndex = 11
        Me.lblNilai4.Text = "Rp 180.000"
        Me.lblNilai4.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblTgl5
        '
        Me.lblTgl5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTgl5.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTgl5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblTgl5.Location = New System.Drawing.Point(4, 324)
        Me.lblTgl5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTgl5.Name = "lblTgl5"
        Me.lblTgl5.Size = New System.Drawing.Size(74, 81)
        Me.lblTgl5.TabIndex = 12
        Me.lblTgl5.Text = "31/10"
        Me.lblTgl5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbOmzet5
        '
        Me.pbOmzet5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbOmzet5.Location = New System.Drawing.Point(82, 335)
        Me.pbOmzet5.Margin = New System.Windows.Forms.Padding(0, 11, 15, 11)
        Me.pbOmzet5.Name = "pbOmzet5"
        Me.pbOmzet5.Size = New System.Drawing.Size(480, 59)
        Me.pbOmzet5.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        Me.pbOmzet5.TabIndex = 13
        Me.pbOmzet5.Value = 82
        '
        'lblNilai5
        '
        Me.lblNilai5.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNilai5.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNilai5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblNilai5.Location = New System.Drawing.Point(581, 324)
        Me.lblNilai5.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblNilai5.Name = "lblNilai5"
        Me.lblNilai5.Size = New System.Drawing.Size(121, 81)
        Me.lblNilai5.TabIndex = 14
        Me.lblNilai5.Text = "Rp 310.000"
        Me.lblNilai5.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblTgl6
        '
        Me.lblTgl6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTgl6.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTgl6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblTgl6.Location = New System.Drawing.Point(4, 405)
        Me.lblTgl6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTgl6.Name = "lblTgl6"
        Me.lblTgl6.Size = New System.Drawing.Size(74, 81)
        Me.lblTgl6.TabIndex = 15
        Me.lblTgl6.Text = "01/11"
        Me.lblTgl6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbOmzet6
        '
        Me.pbOmzet6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbOmzet6.Location = New System.Drawing.Point(82, 416)
        Me.pbOmzet6.Margin = New System.Windows.Forms.Padding(0, 11, 15, 11)
        Me.pbOmzet6.Name = "pbOmzet6"
        Me.pbOmzet6.Size = New System.Drawing.Size(480, 59)
        Me.pbOmzet6.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        Me.pbOmzet6.TabIndex = 16
        Me.pbOmzet6.Value = 25
        '
        'lblNilai6
        '
        Me.lblNilai6.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNilai6.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblNilai6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblNilai6.Location = New System.Drawing.Point(581, 405)
        Me.lblNilai6.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblNilai6.Name = "lblNilai6"
        Me.lblNilai6.Size = New System.Drawing.Size(121, 81)
        Me.lblNilai6.TabIndex = 17
        Me.lblNilai6.Text = "Rp 95.000"
        Me.lblNilai6.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lblTgl7
        '
        Me.lblTgl7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblTgl7.Font = New System.Drawing.Font("Segoe UI", 9.5!)
        Me.lblTgl7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblTgl7.Location = New System.Drawing.Point(4, 486)
        Me.lblTgl7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblTgl7.Name = "lblTgl7"
        Me.lblTgl7.Size = New System.Drawing.Size(74, 84)
        Me.lblTgl7.TabIndex = 18
        Me.lblTgl7.Text = "02/11"
        Me.lblTgl7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pbOmzet7
        '
        Me.pbOmzet7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pbOmzet7.Location = New System.Drawing.Point(82, 497)
        Me.pbOmzet7.Margin = New System.Windows.Forms.Padding(0, 11, 15, 11)
        Me.pbOmzet7.Name = "pbOmzet7"
        Me.pbOmzet7.Size = New System.Drawing.Size(480, 62)
        Me.pbOmzet7.Style = System.Windows.Forms.ProgressBarStyle.Continuous
        Me.pbOmzet7.TabIndex = 19
        Me.pbOmzet7.Value = 100
        '
        'lblNilai7
        '
        Me.lblNilai7.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lblNilai7.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lblNilai7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblNilai7.Location = New System.Drawing.Point(581, 486)
        Me.lblNilai7.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblNilai7.Name = "lblNilai7"
        Me.lblNilai7.Size = New System.Drawing.Size(121, 84)
        Me.lblNilai7.TabIndex = 20
        Me.lblNilai7.Text = "Rp 380.000"
        Me.lblNilai7.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'lnkLaporanPenjualan
        '
        Me.lnkLaporanPenjualan.ActiveLinkColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(79, Byte), Integer))
        Me.lnkLaporanPenjualan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lnkLaporanPenjualan.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.lnkLaporanPenjualan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lnkLaporanPenjualan.LinkColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lnkLaporanPenjualan.Location = New System.Drawing.Point(21, 626)
        Me.lnkLaporanPenjualan.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lnkLaporanPenjualan.Name = "lnkLaporanPenjualan"
        Me.lnkLaporanPenjualan.Size = New System.Drawing.Size(706, 40)
        Me.lnkLaporanPenjualan.TabIndex = 1
        Me.lnkLaporanPenjualan.TabStop = True
        Me.lnkLaporanPenjualan.Text = "Lihat laporan penjualan  >"
        Me.lnkLaporanPenjualan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lnkLaporanPenjualan.VisitedLinkColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        '
        'lblJudulGrafik
        '
        Me.lblJudulGrafik.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudulGrafik.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulGrafik.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblJudulGrafik.Location = New System.Drawing.Point(21, 16)
        Me.lblJudulGrafik.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblJudulGrafik.Name = "lblJudulGrafik"
        Me.lblJudulGrafik.Size = New System.Drawing.Size(706, 40)
        Me.lblJudulGrafik.TabIndex = 2
        Me.lblJudulGrafik.Text = "Omzet 7 Hari Terakhir"
        Me.lblJudulGrafik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlStok
        '
        Me.pnlStok.BackColor = System.Drawing.Color.White
        Me.pnlStok.Controls.Add(Me.dgvStokMenipis)
        Me.pnlStok.Controls.Add(Me.lnkPersediaan)
        Me.pnlStok.Controls.Add(Me.lblJudulStok)
        Me.pnlStok.Dock = System.Windows.Forms.DockStyle.Fill
        Me.pnlStok.Location = New System.Drawing.Point(769, 0)
        Me.pnlStok.Margin = New System.Windows.Forms.Padding(0)
        Me.pnlStok.Name = "pnlStok"
        Me.pnlStok.Padding = New System.Windows.Forms.Padding(21, 16, 21, 16)
        Me.pnlStok.Size = New System.Drawing.Size(558, 682)
        Me.pnlStok.TabIndex = 1
        '
        'dgvStokMenipis
        '
        Me.dgvStokMenipis.AllowUserToAddRows = False
        Me.dgvStokMenipis.AllowUserToDeleteRows = False
        Me.dgvStokMenipis.AllowUserToResizeRows = False
        DataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(CType(CType(246, Byte), Integer), CType(CType(249, Byte), Integer), CType(CType(246, Byte), Integer))
        Me.dgvStokMenipis.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle9
        Me.dgvStokMenipis.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill
        Me.dgvStokMenipis.BackgroundColor = System.Drawing.Color.White
        Me.dgvStokMenipis.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.dgvStokMenipis.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal
        DataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle10.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        DataGridViewCellStyle10.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        DataGridViewCellStyle10.ForeColor = System.Drawing.Color.White
        DataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        DataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.White
        DataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.dgvStokMenipis.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle10
        Me.dgvStokMenipis.ColumnHeadersHeight = 34
        Me.dgvStokMenipis.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        Me.dgvStokMenipis.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.colStokKode, Me.colStokNama, Me.colStokJumlah})
        DataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle12.BackColor = System.Drawing.Color.White
        DataGridViewCellStyle12.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        DataGridViewCellStyle12.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        DataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(CType(CType(200, Byte), Integer), CType(CType(230, Byte), Integer), CType(CType(201, Byte), Integer))
        DataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        DataGridViewCellStyle12.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.dgvStokMenipis.DefaultCellStyle = DataGridViewCellStyle12
        Me.dgvStokMenipis.Dock = System.Windows.Forms.DockStyle.Fill
        Me.dgvStokMenipis.EnableHeadersVisualStyles = False
        Me.dgvStokMenipis.GridColor = System.Drawing.Color.Gainsboro
        Me.dgvStokMenipis.Location = New System.Drawing.Point(21, 56)
        Me.dgvStokMenipis.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.dgvStokMenipis.MultiSelect = False
        Me.dgvStokMenipis.Name = "dgvStokMenipis"
        Me.dgvStokMenipis.ReadOnly = True
        Me.dgvStokMenipis.RowHeadersVisible = False
        Me.dgvStokMenipis.RowHeadersWidth = 62
        Me.dgvStokMenipis.RowTemplate.Height = 28
        Me.dgvStokMenipis.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect
        Me.dgvStokMenipis.Size = New System.Drawing.Size(516, 570)
        Me.dgvStokMenipis.TabIndex = 0
        '
        'colStokKode
        '
        Me.colStokKode.HeaderText = "Kode"
        Me.colStokKode.MinimumWidth = 8
        Me.colStokKode.Name = "colStokKode"
        Me.colStokKode.ReadOnly = True
        '
        'colStokNama
        '
        Me.colStokNama.HeaderText = "Nama Barang"
        Me.colStokNama.MinimumWidth = 8
        Me.colStokNama.Name = "colStokNama"
        Me.colStokNama.ReadOnly = True
        '
        'colStokJumlah
        '
        DataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight
        DataGridViewCellStyle11.Format = "N0"
        Me.colStokJumlah.DefaultCellStyle = DataGridViewCellStyle11
        Me.colStokJumlah.HeaderText = "Stok"
        Me.colStokJumlah.MinimumWidth = 8
        Me.colStokJumlah.Name = "colStokJumlah"
        Me.colStokJumlah.ReadOnly = True
        '
        'lnkPersediaan
        '
        Me.lnkPersediaan.ActiveLinkColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(79, Byte), Integer))
        Me.lnkPersediaan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.lnkPersediaan.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.lnkPersediaan.Font = New System.Drawing.Font("Segoe UI", 9.5!, System.Drawing.FontStyle.Bold)
        Me.lnkPersediaan.LinkColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.lnkPersediaan.Location = New System.Drawing.Point(21, 626)
        Me.lnkPersediaan.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lnkPersediaan.Name = "lnkPersediaan"
        Me.lnkPersediaan.Size = New System.Drawing.Size(516, 40)
        Me.lnkPersediaan.TabIndex = 1
        Me.lnkPersediaan.TabStop = True
        Me.lnkPersediaan.Text = "Lihat persediaan  >"
        Me.lnkPersediaan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lnkPersediaan.VisitedLinkColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        '
        'lblJudulStok
        '
        Me.lblJudulStok.Dock = System.Windows.Forms.DockStyle.Top
        Me.lblJudulStok.Font = New System.Drawing.Font("Segoe UI", 11.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulStok.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblJudulStok.Location = New System.Drawing.Point(21, 16)
        Me.lblJudulStok.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblJudulStok.Name = "lblJudulStok"
        Me.lblJudulStok.Size = New System.Drawing.Size(516, 40)
        Me.lblJudulStok.TabIndex = 2
        Me.lblJudulStok.Text = "Perlu Restock (Stok 10 atau Kurang)"
        Me.lblJudulStok.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'pnlHeader
        '
        Me.pnlHeader.BackColor = System.Drawing.Color.White
        Me.pnlHeader.Controls.Add(Me.lblJudulHalaman)
        Me.pnlHeader.Controls.Add(Me.lblUser)
        Me.pnlHeader.Controls.Add(Me.pnlGarisHeader)
        Me.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top
        Me.pnlHeader.Location = New System.Drawing.Point(0, 0)
        Me.pnlHeader.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pnlHeader.Name = "pnlHeader"
        Me.pnlHeader.Size = New System.Drawing.Size(1389, 75)
        Me.pnlHeader.TabIndex = 1
        '
        'lblJudulHalaman
        '
        Me.lblJudulHalaman.AutoSize = True
        Me.lblJudulHalaman.Font = New System.Drawing.Font("Segoe UI", 15.0!, System.Drawing.FontStyle.Bold)
        Me.lblJudulHalaman.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblJudulHalaman.Location = New System.Drawing.Point(31, 19)
        Me.lblJudulHalaman.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblJudulHalaman.Name = "lblJudulHalaman"
        Me.lblJudulHalaman.Size = New System.Drawing.Size(164, 41)
        Me.lblJudulHalaman.TabIndex = 0
        Me.lblJudulHalaman.Text = "Ringkasan"
        '
        'lblUser
        '
        Me.lblUser.Dock = System.Windows.Forms.DockStyle.Right
        Me.lblUser.Font = New System.Drawing.Font("Segoe UI", 10.0!)
        Me.lblUser.ForeColor = System.Drawing.Color.FromArgb(CType(CType(31, Byte), Integer), CType(CType(41, Byte), Integer), CType(CType(55, Byte), Integer))
        Me.lblUser.Location = New System.Drawing.Point(1003, 0)
        Me.lblUser.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblUser.Name = "lblUser"
        Me.lblUser.Padding = New System.Windows.Forms.Padding(0, 0, 31, 0)
        Me.lblUser.Size = New System.Drawing.Size(386, 74)
        Me.lblUser.TabIndex = 1
        Me.lblUser.Text = "owner  |  Owner"
        Me.lblUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'pnlGarisHeader
        '
        Me.pnlGarisHeader.BackColor = System.Drawing.Color.FromArgb(CType(CType(209, Byte), Integer), CType(CType(213, Byte), Integer), CType(CType(219, Byte), Integer))
        Me.pnlGarisHeader.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.pnlGarisHeader.Location = New System.Drawing.Point(0, 74)
        Me.pnlGarisHeader.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pnlGarisHeader.Name = "pnlGarisHeader"
        Me.pnlGarisHeader.Size = New System.Drawing.Size(1389, 1)
        Me.pnlGarisHeader.TabIndex = 2
        '
        'pnlSidebar
        '
        Me.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.pnlSidebar.Controls.Add(Me.btnLogout)
        Me.pnlSidebar.Controls.Add(Me.btnLaporan)
        Me.pnlSidebar.Controls.Add(Me.btnRingkasan)
        Me.pnlSidebar.Controls.Add(Me.lblVersi)
        Me.pnlSidebar.Controls.Add(Me.lblLogo)
        Me.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left
        Me.pnlSidebar.Location = New System.Drawing.Point(0, 0)
        Me.pnlSidebar.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.pnlSidebar.Name = "pnlSidebar"
        Me.pnlSidebar.Size = New System.Drawing.Size(257, 960)
        Me.pnlSidebar.TabIndex = 1
        '
        'btnLogout
        '
        Me.btnLogout.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom
        Me.btnLogout.FlatAppearance.BorderSize = 0
        Me.btnLogout.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(79, Byte), Integer))
        Me.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLogout.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.btnLogout.ForeColor = System.Drawing.Color.White
        Me.btnLogout.Location = New System.Drawing.Point(0, 896)
        Me.btnLogout.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnLogout.Name = "btnLogout"
        Me.btnLogout.Size = New System.Drawing.Size(257, 64)
        Me.btnLogout.TabIndex = 0
        Me.btnLogout.Text = "Logout"
        Me.btnLogout.UseVisualStyleBackColor = False
        '
        'btnLaporan
        '
        Me.btnLaporan.BackColor = System.Drawing.Color.FromArgb(CType(CType(27, Byte), Integer), CType(CType(94, Byte), Integer), CType(CType(58, Byte), Integer))
        Me.btnLaporan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnLaporan.FlatAppearance.BorderSize = 0
        Me.btnLaporan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(79, Byte), Integer))
        Me.btnLaporan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnLaporan.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.btnLaporan.ForeColor = System.Drawing.Color.White
        Me.btnLaporan.Location = New System.Drawing.Point(0, 200)
        Me.btnLaporan.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnLaporan.Name = "btnLaporan"
        Me.btnLaporan.Padding = New System.Windows.Forms.Padding(26, 0, 0, 0)
        Me.btnLaporan.Size = New System.Drawing.Size(257, 64)
        Me.btnLaporan.TabIndex = 1
        Me.btnLaporan.Text = "Laporan"
        Me.btnLaporan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnLaporan.UseVisualStyleBackColor = False
        '
        'btnRingkasan
        '
        Me.btnRingkasan.BackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(79, Byte), Integer))
        Me.btnRingkasan.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnRingkasan.FlatAppearance.BorderSize = 0
        Me.btnRingkasan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(CType(CType(46, Byte), Integer), CType(CType(125, Byte), Integer), CType(CType(79, Byte), Integer))
        Me.btnRingkasan.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnRingkasan.Font = New System.Drawing.Font("Segoe UI", 10.5!)
        Me.btnRingkasan.ForeColor = System.Drawing.Color.White
        Me.btnRingkasan.Location = New System.Drawing.Point(0, 136)
        Me.btnRingkasan.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.btnRingkasan.Name = "btnRingkasan"
        Me.btnRingkasan.Padding = New System.Windows.Forms.Padding(26, 0, 0, 0)
        Me.btnRingkasan.Size = New System.Drawing.Size(257, 64)
        Me.btnRingkasan.TabIndex = 2
        Me.btnRingkasan.Text = "Ringkasan"
        Me.btnRingkasan.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.btnRingkasan.UseVisualStyleBackColor = False
        '
        'lblVersi
        '
        Me.lblVersi.Font = New System.Drawing.Font("Segoe UI", 8.5!)
        Me.lblVersi.ForeColor = System.Drawing.Color.White
        Me.lblVersi.Location = New System.Drawing.Point(0, 75)
        Me.lblVersi.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblVersi.Name = "lblVersi"
        Me.lblVersi.Padding = New System.Windows.Forms.Padding(26, 0, 0, 0)
        Me.lblVersi.Size = New System.Drawing.Size(257, 32)
        Me.lblVersi.TabIndex = 3
        Me.lblVersi.Text = "OWNER VERSION"
        Me.lblVersi.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblLogo
        '
        Me.lblLogo.Font = New System.Drawing.Font("Segoe UI", 13.0!, System.Drawing.FontStyle.Bold)
        Me.lblLogo.ForeColor = System.Drawing.Color.White
        Me.lblLogo.Location = New System.Drawing.Point(0, 21)
        Me.lblLogo.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lblLogo.Name = "lblLogo"
        Me.lblLogo.Size = New System.Drawing.Size(257, 53)
        Me.lblLogo.TabIndex = 4
        Me.lblLogo.Text = "TOKO PERTANIAN"
        Me.lblLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'FrmUtamaOwner
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(243, Byte), Integer), CType(CType(244, Byte), Integer), CType(CType(242, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(1646, 960)
        Me.Controls.Add(Me.pnlKonten)
        Me.Controls.Add(Me.pnlSidebar)
        Me.Margin = New System.Windows.Forms.Padding(4, 4, 4, 4)
        Me.MinimumSize = New System.Drawing.Size(1310, 835)
        Me.Name = "FrmUtamaOwner"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Toko Pertanian - Ringkasan Owner"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlKonten.ResumeLayout(False)
        Me.tlpBody.ResumeLayout(False)
        Me.tlpKartu.ResumeLayout(False)
        Me.pnlKartu1.ResumeLayout(False)
        Me.pnlKartu2.ResumeLayout(False)
        Me.pnlKartu3.ResumeLayout(False)
        Me.pnlKartu4.ResumeLayout(False)
        Me.tlpIsi.ResumeLayout(False)
        Me.pnlGrafik.ResumeLayout(False)
        Me.tlpGrafik.ResumeLayout(False)
        Me.pnlStok.ResumeLayout(False)
        CType(Me.dgvStokMenipis, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlHeader.ResumeLayout(False)
        Me.pnlHeader.PerformLayout()
        Me.pnlSidebar.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlKonten As Panel
    Friend WithEvents tlpBody As TableLayoutPanel
    Friend WithEvents tlpKartu As TableLayoutPanel
    Friend WithEvents pnlKartu1 As Panel
    Friend WithEvents lblOmzetHariIni As Label
    Friend WithEvents lblJudulKartu1 As Label
    Friend WithEvents pnlAksenKartu1 As Panel
    Friend WithEvents pnlKartu2 As Panel
    Friend WithEvents lblOmzetBulanIni As Label
    Friend WithEvents lblJudulKartu2 As Label
    Friend WithEvents pnlAksenKartu2 As Panel
    Friend WithEvents pnlKartu3 As Panel
    Friend WithEvents lblTransaksiHariIni As Label
    Friend WithEvents lblJudulKartu3 As Label
    Friend WithEvents pnlAksenKartu3 As Panel
    Friend WithEvents pnlKartu4 As Panel
    Friend WithEvents lblStokMenipis As Label
    Friend WithEvents lblJudulKartu4 As Label
    Friend WithEvents pnlAksenKartu4 As Panel
    Friend WithEvents tlpIsi As TableLayoutPanel
    Friend WithEvents pnlGrafik As Panel
    Friend WithEvents tlpGrafik As TableLayoutPanel
    Friend WithEvents lblTgl1 As Label
    Friend WithEvents pbOmzet1 As ProgressBar
    Friend WithEvents lblNilai1 As Label
    Friend WithEvents lblTgl2 As Label
    Friend WithEvents pbOmzet2 As ProgressBar
    Friend WithEvents lblNilai2 As Label
    Friend WithEvents lblTgl3 As Label
    Friend WithEvents pbOmzet3 As ProgressBar
    Friend WithEvents lblNilai3 As Label
    Friend WithEvents lblTgl4 As Label
    Friend WithEvents pbOmzet4 As ProgressBar
    Friend WithEvents lblNilai4 As Label
    Friend WithEvents lblTgl5 As Label
    Friend WithEvents pbOmzet5 As ProgressBar
    Friend WithEvents lblNilai5 As Label
    Friend WithEvents lblTgl6 As Label
    Friend WithEvents pbOmzet6 As ProgressBar
    Friend WithEvents lblNilai6 As Label
    Friend WithEvents lblTgl7 As Label
    Friend WithEvents pbOmzet7 As ProgressBar
    Friend WithEvents lblNilai7 As Label
    Friend WithEvents lnkLaporanPenjualan As LinkLabel
    Friend WithEvents lblJudulGrafik As Label
    Friend WithEvents pnlStok As Panel
    Friend WithEvents dgvStokMenipis As DataGridView
    Friend WithEvents colStokKode As DataGridViewTextBoxColumn
    Friend WithEvents colStokNama As DataGridViewTextBoxColumn
    Friend WithEvents colStokJumlah As DataGridViewTextBoxColumn
    Friend WithEvents lnkPersediaan As LinkLabel
    Friend WithEvents lblJudulStok As Label
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblJudulHalaman As Label
    Friend WithEvents lblUser As Label
    Friend WithEvents pnlGarisHeader As Panel
    Friend WithEvents pnlSidebar As Panel
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnLaporan As Button
    Friend WithEvents btnRingkasan As Button
    Friend WithEvents lblVersi As Label
    Friend WithEvents lblLogo As Label

End Class