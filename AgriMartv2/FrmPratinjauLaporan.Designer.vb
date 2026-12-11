<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FrmPratinjauLaporan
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
        pnlAreaLaporan = New Panel()
        pnlKertas = New Panel()
        lblAreaReport = New Label()
        pnlToolbar = New Panel()
        btnCetakLaporan = New Button()
        btnEksporPdf = New Button()
        btnEksporExcel = New Button()
        pnlHeader = New Panel()
        lblJudulHalaman = New Label()
        btnKembali = New Button()
        pnlGarisHeader = New Panel()
        pnlAreaLaporan.SuspendLayout()
        pnlKertas.SuspendLayout()
        pnlToolbar.SuspendLayout()
        pnlHeader.SuspendLayout()
        pnlGarisHeader.SuspendLayout()
        SuspendLayout()
        ' 
        ' pnlAreaLaporan
        ' 
        pnlAreaLaporan.BackColor = Color.FromArgb(209, 213, 219)
        pnlAreaLaporan.Dock = DockStyle.Fill
        pnlAreaLaporan.Padding = New Padding(24)
        pnlAreaLaporan.Size = New Size(1000, 580)
        pnlAreaLaporan.Controls.Add(pnlKertas)
        pnlAreaLaporan.Name = "pnlAreaLaporan"
        ' 
        ' pnlKertas
        ' 
        pnlKertas.BackColor = Color.White
        pnlKertas.Dock = DockStyle.Fill
        pnlKertas.Size = New Size(900, 500)
        pnlKertas.Controls.Add(lblAreaReport)
        pnlKertas.Name = "pnlKertas"
        ' 
        ' lblAreaReport
        ' 
        lblAreaReport.Text = "Isi laporan akan tampil di sini (ReportViewer dipasang saat tahap implementasi)"
        lblAreaReport.Dock = DockStyle.Fill
        lblAreaReport.Font = New Font("Segoe UI", 11.0F)
        lblAreaReport.ForeColor = Color.FromArgb(31, 41, 55)
        lblAreaReport.TextAlign = ContentAlignment.MiddleCenter
        lblAreaReport.Name = "lblAreaReport"
        ' 
        ' pnlToolbar
        ' 
        pnlToolbar.BackColor = Color.FromArgb(235, 236, 234)
        pnlToolbar.Dock = DockStyle.Top
        pnlToolbar.Size = New Size(1000, 56)
        pnlToolbar.Controls.Add(btnCetakLaporan)
        pnlToolbar.Controls.Add(btnEksporPdf)
        pnlToolbar.Controls.Add(btnEksporExcel)
        pnlToolbar.Name = "pnlToolbar"
        ' 
        ' btnCetakLaporan
        ' 
        btnCetakLaporan.BackColor = Color.FromArgb(46, 125, 50)
        btnCetakLaporan.Cursor = Cursors.Hand
        btnCetakLaporan.FlatAppearance.BorderSize = 0
        btnCetakLaporan.FlatStyle = FlatStyle.Flat
        btnCetakLaporan.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnCetakLaporan.ForeColor = Color.White
        btnCetakLaporan.Location = New Point(24, 10)
        btnCetakLaporan.Size = New Size(140, 36)
        btnCetakLaporan.Text = "Cetak"
        btnCetakLaporan.UseVisualStyleBackColor = False
        btnCetakLaporan.Name = "btnCetakLaporan"
        ' 
        ' btnEksporPdf
        ' 
        btnEksporPdf.BackColor = Color.White
        btnEksporPdf.Cursor = Cursors.Hand
        btnEksporPdf.FlatAppearance.BorderSize = 1
        btnEksporPdf.FlatAppearance.BorderColor = Color.FromArgb(27, 94, 58)
        btnEksporPdf.FlatStyle = FlatStyle.Flat
        btnEksporPdf.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnEksporPdf.ForeColor = Color.FromArgb(27, 94, 58)
        btnEksporPdf.Location = New Point(176, 10)
        btnEksporPdf.Size = New Size(140, 36)
        btnEksporPdf.Text = "Ekspor PDF"
        btnEksporPdf.UseVisualStyleBackColor = False
        btnEksporPdf.Name = "btnEksporPdf"
        ' 
        ' btnEksporExcel
        ' 
        btnEksporExcel.BackColor = Color.White
        btnEksporExcel.Cursor = Cursors.Hand
        btnEksporExcel.FlatAppearance.BorderSize = 1
        btnEksporExcel.FlatAppearance.BorderColor = Color.FromArgb(27, 94, 58)
        btnEksporExcel.FlatStyle = FlatStyle.Flat
        btnEksporExcel.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnEksporExcel.ForeColor = Color.FromArgb(27, 94, 58)
        btnEksporExcel.Location = New Point(328, 10)
        btnEksporExcel.Size = New Size(140, 36)
        btnEksporExcel.Text = "Ekspor Excel"
        btnEksporExcel.UseVisualStyleBackColor = False
        btnEksporExcel.Name = "btnEksporExcel"
        ' 
        ' pnlHeader
        ' 
        pnlHeader.BackColor = Color.White
        pnlHeader.Dock = DockStyle.Top
        pnlHeader.Size = New Size(1000, 56)
        pnlHeader.Controls.Add(lblJudulHalaman)
        pnlHeader.Controls.Add(btnKembali)
        pnlHeader.Controls.Add(pnlGarisHeader)
        pnlHeader.Name = "pnlHeader"
        ' 
        ' lblJudulHalaman
        ' 
        lblJudulHalaman.Text = "Pratinjau Laporan"
        lblJudulHalaman.AutoSize = True
        lblJudulHalaman.Font = New Font("Segoe UI", 15.0F, FontStyle.Bold)
        lblJudulHalaman.ForeColor = Color.FromArgb(31, 41, 55)
        lblJudulHalaman.Location = New Point(24, 14)
        lblJudulHalaman.Name = "lblJudulHalaman"
        ' 
        ' btnKembali
        ' 
        btnKembali.BackColor = Color.White
        btnKembali.Cursor = Cursors.Hand
        btnKembali.FlatAppearance.BorderSize = 1
        btnKembali.FlatAppearance.BorderColor = Color.FromArgb(27, 94, 58)
        btnKembali.FlatStyle = FlatStyle.Flat
        btnKembali.Font = New Font("Segoe UI", 10.0F, FontStyle.Bold)
        btnKembali.ForeColor = Color.FromArgb(27, 94, 58)
        btnKembali.Location = New Point(836, 10)
        btnKembali.Size = New Size(140, 36)
        btnKembali.Text = "Kembali"
        btnKembali.UseVisualStyleBackColor = False
        btnKembali.Anchor = AnchorStyles.Top Or AnchorStyles.Right
        btnKembali.Name = "btnKembali"
        ' 
        ' pnlGarisHeader
        ' 
        pnlGarisHeader.BackColor = Color.FromArgb(209, 213, 219)
        pnlGarisHeader.Dock = DockStyle.Bottom
        pnlGarisHeader.Size = New Size(1000, 1)
        pnlGarisHeader.Name = "pnlGarisHeader"
        ' 
        ' FrmPratinjauLaporan
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(243, 244, 242)
        ClientSize = New Size(1000, 700)
        MinimumSize = New Size(800, 500)
        StartPosition = FormStartPosition.CenterParent
        Text = "Toko Pertanian - Pratinjau Laporan"
        Controls.Add(pnlAreaLaporan)
        Controls.Add(pnlToolbar)
        Controls.Add(pnlHeader)
        Name = "FrmPratinjauLaporan"
        pnlAreaLaporan.ResumeLayout(False)
        pnlKertas.ResumeLayout(False)
        pnlToolbar.ResumeLayout(False)
        pnlHeader.ResumeLayout(False)
        pnlGarisHeader.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents pnlAreaLaporan As Panel
    Friend WithEvents pnlKertas As Panel
    Friend WithEvents lblAreaReport As Label
    Friend WithEvents pnlToolbar As Panel
    Friend WithEvents btnCetakLaporan As Button
    Friend WithEvents btnEksporPdf As Button
    Friend WithEvents btnEksporExcel As Button
    Friend WithEvents pnlHeader As Panel
    Friend WithEvents lblJudulHalaman As Label
    Friend WithEvents btnKembali As Button
    Friend WithEvents pnlGarisHeader As Panel

End Class