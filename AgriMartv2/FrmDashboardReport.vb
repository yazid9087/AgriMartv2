Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Windows.Forms
Imports CrystalDecisions.Shared
Imports System.Data
Imports System.IO

Public Class FrmDashboardReport
    Private _rpt As ReportDocument
    Private _parentForm As formUtamaAdmin

    Public Sub New(parentForm As formUtamaAdmin)
        InitializeComponent()
        _parentForm = parentForm
    End Sub

    Private Sub FrmDashboardReport_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Try
            ' Generate the report .rpt file programmatically from parent form
            Dim rptPath As String = _parentForm.GenerateDashboardReportRpt()

            _rpt = New ReportDocument()
            If Not String.IsNullOrEmpty(rptPath) AndAlso File.Exists(rptPath) Then
                _rpt.Load(rptPath)
            Else
                MessageBox.Show("Gagal membuat file laporan.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            CrystalReportViewer1.ReportSource = _rpt
            CrystalReportViewer1.Refresh()
        Catch ex As Exception
            MessageBox.Show("Gagal memuat laporan: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Me.Close()
        End Try
    End Sub

    Private Sub btnCetak_Click(sender As Object, e As EventArgs) Handles btnCetak.Click
        Try
            _rpt.PrintToPrinter(1, False, 0, 0)
            MessageBox.Show("Laporan dikirim ke printer.", "Cetak", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Gagal mencetak: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEksporPdf_Click(sender As Object, e As EventArgs) Handles btnEksporPdf.Click
        Try
            Dim sfd As New SaveFileDialog()
            sfd.Filter = "PDF Files|*.pdf"
            sfd.FileName = "Dashboard_Admin_" & DateTime.Now.ToString("yyyyMMdd_HHmm") & ".pdf"
            If sfd.ShowDialog() = DialogResult.OK Then
                Dim exportOpts As New ExportOptions()
                Dim pdfOpts As New PdfRtfWordFormatOptions()
                exportOpts.ExportFormatType = ExportFormatType.PortableDocFormat
                exportOpts.ExportDestinationType = ExportDestinationType.DiskFile
                exportOpts.DestinationOptions = New DiskFileDestinationOptions() With {.DiskFileName = sfd.FileName}
                exportOpts.FormatOptions = pdfOpts
                _rpt.Export(exportOpts)
                MessageBox.Show("Laporan diekspor ke PDF: " & sfd.FileName, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal ekspor PDF: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnEksporExcel_Click(sender As Object, e As EventArgs) Handles btnEksporExcel.Click
        Try
            Dim sfd As New SaveFileDialog()
            sfd.Filter = "Excel Files|*.xlsx"
            sfd.FileName = "Dashboard_Admin_" & DateTime.Now.ToString("yyyyMMdd_HHmm") & ".xlsx"
            If sfd.ShowDialog() = DialogResult.OK Then
                Dim exportOpts As New ExportOptions()
                exportOpts.ExportFormatType = ExportFormatType.Excel
                exportOpts.ExportDestinationType = ExportDestinationType.DiskFile
                exportOpts.DestinationOptions = New DiskFileDestinationOptions() With {.DiskFileName = sfd.FileName}
                _rpt.Export(exportOpts)
                MessageBox.Show("Laporan diekspor ke Excel: " & sfd.FileName, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information)
            End If
        Catch ex As Exception
            MessageBox.Show("Gagal ekspor Excel: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnTutup_Click(sender As Object, e As EventArgs) Handles btnTutup.Click
        Me.Close()
    End Sub

    Private Sub FrmDashboardReport_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If _rpt IsNot Nothing Then
            _rpt.Close()
            _rpt.Dispose()
        End If
    End Sub
End Class