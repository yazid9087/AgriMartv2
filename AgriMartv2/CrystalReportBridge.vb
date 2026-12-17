Imports System
Imports System.Data
Imports System.IO
Imports CrystalDecisions.CrystalReports.Engine
Imports CrystalDecisions.Shared
Imports CrystalDecisions.Windows.Forms

Public NotInheritable Class CrystalReportBridge
    Implements IDisposable

    Private _report As ReportDocument

    Public ReadOnly Property CurrentReport As ReportDocument
        Get
            Return _report
        End Get
    End Property

    ' Load file Crystal Report
    Public Sub LoadReport(reportPath As String)

        If String.IsNullOrWhiteSpace(reportPath) Then
            Throw New ArgumentException("Path laporan kosong.")
        End If

        If Not File.Exists(reportPath) Then
            Throw New FileNotFoundException(
                "File Crystal Report tidak ditemukan.", reportPath)
        End If

        ReleaseReport()

        _report = New ReportDocument()
        _report.Load(reportPath)

    End Sub

    ' Menghubungkan DataSet ke laporan utama
    Public Sub BindMainData(data As DataSet)

        EnsureReportLoaded()

        If data Is Nothing Then
            Throw New ArgumentNullException(NameOf(data))
        End If

        _report.SetDataSource(data)

    End Sub

    ' Menghubungkan DataTable ke laporan utama
    Public Sub BindMainDataTable(data As DataTable)

        EnsureReportLoaded()

        If data Is Nothing Then
            Throw New ArgumentNullException(NameOf(data))
        End If

        _report.SetDataSource(data)

    End Sub

    ' Menghubungkan DataTable ke subreport
    Public Sub BindSubreport(
        subreportName As String,
        data As DataTable)

        EnsureReportLoaded()

        If data Is Nothing Then
            Throw New ArgumentNullException(NameOf(data))
        End If

        If String.IsNullOrWhiteSpace(subreportName) Then
            Throw New ArgumentException("Nama subreport kosong.")
        End If

        Dim subReportDocument As ReportDocument =
            _report.OpenSubreport(subreportName)

        subReportDocument.SetDataSource(data)

    End Sub

    ' Mengisi satu parameter laporan (panggil SETELAH BindMainData)
    Public Sub SetParameter(parameterName As String, value As Object)

        EnsureReportLoaded()

        If String.IsNullOrWhiteSpace(parameterName) Then
            Throw New ArgumentException("Nama parameter kosong.")
        End If

        _report.SetParameterValue(parameterName, value)

    End Sub

    ' Mengisi otomatis parameter FilterDari dan FilterSampai (serta sisa parameter agar tidak Missing parameter values)
    Public Sub SetPeriodeFilter(dariTanggal As DateTime, sampaiTanggal As DateTime)

        EnsureReportLoaded()

        For Each param As ParameterFieldDefinition In _report.DataDefinition.ParameterFields
            If Not param.IsLinked() Then
                Select Case param.Name.ToLowerInvariant()
                    Case "filterdari", "daritanggal", "tgl_awal"
                        If param.ValueType = FieldValueType.StringField Then
                            _report.SetParameterValue(param.Name, dariTanggal.ToString("dd/MM/yyyy"))
                        Else
                            _report.SetParameterValue(param.Name, dariTanggal.Date)
                        End If

                    Case "filtersampai", "sampaitanggal", "tgl_akhir"
                        If param.ValueType = FieldValueType.StringField Then
                            _report.SetParameterValue(param.Name, sampaiTanggal.ToString("dd/MM/yyyy"))
                        Else
                            _report.SetParameterValue(param.Name, sampaiTanggal.Date)
                        End If

                    Case Else
                        If Not param.HasCurrentValue Then
                            If param.ValueType = FieldValueType.DateField OrElse param.ValueType = FieldValueType.DateTimeField Then
                                _report.SetParameterValue(param.Name, DateTime.Now.Date)
                            ElseIf param.ValueType = FieldValueType.NumberField OrElse param.ValueType = FieldValueType.Int32sField Then
                                _report.SetParameterValue(param.Name, 0)
                            Else
                                _report.SetParameterValue(param.Name, "-")
                            End If
                        End If
                End Select
            End If
        Next

    End Sub

    ' Menampilkan laporan di CrystalReportViewer
    Public Sub ShowInViewer(
        viewer As CrystalReportViewer)

        EnsureReportLoaded()

        If viewer Is Nothing Then
            Throw New ArgumentNullException(NameOf(viewer))
        End If

        viewer.ReportSource = _report
        viewer.RefreshReport()

    End Sub

    ' Membersihkan laporan lama
    Public Sub ReleaseReport()

        If _report IsNot Nothing Then

            _report.Close()
            _report.Dispose()
            _report = Nothing

        End If

    End Sub

    Private Sub EnsureReportLoaded()

        If _report Is Nothing Then
            Throw New InvalidOperationException(
                "Crystal Report belum dimuat.")
        End If

    End Sub

    Public Sub Dispose() Implements IDisposable.Dispose
        ReleaseReport()
    End Sub

End Class