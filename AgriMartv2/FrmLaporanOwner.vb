Imports System.Configuration
Imports CrystalDecisions.CrystalReports.Engine
Imports MySql.Data.MySqlClient

Public Class FrmLaporanOwner

    ' Menu yang sedang aktif: Penjualan, Terlaris, Metode, Persediaan
    Private menuAktif As String = "Penjualan"
    Private rptAktif As ReportDocument
    Private sedangRefresh As Boolean = False

    ' =====================================================
    ' Form dibuka & otomatis refresh saat kembali aktif
    ' =====================================================
    Private Sub FrmLaporanOwner_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        crvLaporan.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None
        AturPeriodeBulanIni()
        AturTampilanMenu()
    End Sub

    Private Sub FrmLaporanOwner_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        TampilkanLaporan()
    End Sub

    Private Sub FrmLaporanOwner_Activated(sender As Object, e As EventArgs) Handles MyBase.Activated
        If Not sedangRefresh AndAlso rptAktif IsNot Nothing Then
            sedangRefresh = True
            TampilkanLaporan()
            sedangRefresh = False
        End If
    End Sub

    Private Sub FrmLaporanOwner_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        If rptAktif IsNot Nothing Then
            rptAktif.Close()
            rptAktif.Dispose()
            rptAktif = Nothing
        End If
    End Sub

    ' =====================================================
    ' Filter periode
    ' =====================================================
    Private Sub AturPeriodeBulanIni()
        dtpAwal.Value = New Date(Date.Today.Year, Date.Today.Month, 1)
        dtpAkhir.Value = Date.Today
    End Sub

    Private Sub btnTampilkan_Click(sender As Object, e As EventArgs) Handles btnTampilkan.Click
        TampilkanLaporan()
    End Sub

    Private Sub btnBulanIni_Click(sender As Object, e As EventArgs) Handles btnBulanIni.Click
        AturPeriodeBulanIni()
        TampilkanLaporan()
    End Sub

    ' =====================================================
    ' Menu sidebar
    ' =====================================================
    Private Sub btnMenuPenjualan_Click(sender As Object, e As EventArgs) Handles btnMenuPenjualan.Click
        PilihMenu("Penjualan")
    End Sub

    Private Sub btnMenuTerlaris_Click(sender As Object, e As EventArgs) Handles btnMenuTerlaris.Click
        PilihMenu("Terlaris")
    End Sub

    Private Sub btnMenuMetode_Click(sender As Object, e As EventArgs) Handles btnMenuMetode.Click
        PilihMenu("Metode")
    End Sub

    Private Sub btnMenuPersediaan_Click(sender As Object, e As EventArgs) Handles btnMenuPersediaan.Click
        PilihMenu("Persediaan")
    End Sub

    Private Sub PilihMenu(nama As String)
        menuAktif = nama
        AturTampilanMenu()
        TampilkanLaporan()
    End Sub

    Private Sub AturTampilanMenu()
        Dim semua() As Button = {btnMenuPenjualan, btnMenuTerlaris, btnMenuMetode, btnMenuPersediaan}
        For Each b As Button In semua
            b.BackColor = Color.FromArgb(27, 94, 58)
            b.Font = New Font("Segoe UI", 10.5F, FontStyle.Regular)
        Next

        Dim aktif As Button
        Select Case menuAktif
            Case "Terlaris"
                aktif = btnMenuTerlaris
                lblJudul.Text = "Laporan Barang Terlaris"
            Case "Metode"
                aktif = btnMenuMetode
                lblJudul.Text = "Laporan Metode Pembayaran"
            Case "Persediaan"
                aktif = btnMenuPersediaan
                lblJudul.Text = "Laporan Persediaan Barang"
            Case Else
                aktif = btnMenuPenjualan
                lblJudul.Text = "Laporan Penjualan"
        End Select
        aktif.BackColor = Color.FromArgb(46, 125, 82)
        aktif.Font = New Font("Segoe UI", 10.5F, FontStyle.Bold)

        ' Persediaan menampilkan kondisi stok saat ini, jadi tanpa filter tanggal
        Dim pakaiTanggal As Boolean = (menuAktif <> "Persediaan")
        dtpAwal.Enabled = pakaiTanggal
        dtpAkhir.Enabled = pakaiTanggal
        btnBulanIni.Enabled = pakaiTanggal
    End Sub

    ' =====================================================
    ' Logout
    ' =====================================================
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click
        Dim jawab As DialogResult = MessageBox.Show("Keluar dari akun ini?",
                                                    "Konfirmasi Logout",
                                                    MessageBoxButtons.YesNo,
                                                    MessageBoxIcon.Question)
        If jawab = DialogResult.Yes Then
            Me.Close()
        End If
    End Sub

    ' =====================================================
    ' Ambil data dari MySQL (tersambung ke Database.ConnString)
    ' =====================================================
    Private Function AmbilData(sql As String, namaTabel As String) As DataTable
        Dim dt As New DataTable(namaTabel)

        ' Prioritaskan ConnString dari Module Database agar 100% sama dengan Kasir & Admin
        Dim cs As String = Database.ConnString
        If String.IsNullOrWhiteSpace(cs) AndAlso ConfigurationManager.ConnectionStrings("DbToko") IsNot Nothing Then
            cs = ConfigurationManager.ConnectionStrings("DbToko").ConnectionString
        End If

        Using conn As New MySqlConnection(cs)
            Using cmd As New MySqlCommand(sql, conn)
                If sql.Contains("@awal") Then
                    cmd.Parameters.AddWithValue("@awal", dtpAwal.Value.Date)
                    cmd.Parameters.AddWithValue("@akhir", dtpAkhir.Value.Date.AddDays(1))
                End If
                Using da As New MySqlDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
        End Using
        Return dt
    End Function

    ' =====================================================
    ' Tampilkan report sesuai menu aktif
    ' =====================================================
    Private Sub TampilkanLaporan()
        If menuAktif <> "Persediaan" AndAlso dtpAwal.Value.Date > dtpAkhir.Value.Date Then
            MessageBox.Show("Tanggal awal tidak boleh lebih besar dari tanggal akhir.",
                            "Periode tidak valid", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim dt As DataTable
        Dim rpt As ReportDocument
        Dim pakaiParameter As Boolean = True

        Try
            Select Case menuAktif

                Case "Terlaris"
                    dt = AmbilData(
                        "SELECT kode_barang, nama_barang, " &
                        "CAST(SUM(jumlah) AS SIGNED) AS jumlah, SUM(subtotal) AS subtotal " &
                        "FROM v_penjualan_barang " &
                        "WHERE tanggal_transaksi >= @awal AND tanggal_transaksi < @akhir " &
                        "GROUP BY kode_barang, nama_barang " &
                        "ORDER BY SUM(jumlah) DESC, SUM(subtotal) DESC " &
                        "LIMIT 10", "BarangTerlaris")
                    rpt = New rptBarangTerlaris()

                Case "Metode"
                    dt = AmbilData(
                        "SELECT metode_pembayaran, " &
                        "CAST(COUNT(*) AS SIGNED) AS jumlah_transaksi, " &
                        "SUM(total_transaksi) AS total_penjualan " &
                        "FROM v_laporan_penjualan " &
                        "WHERE tanggal_transaksi >= @awal AND tanggal_transaksi < @akhir " &
                        "GROUP BY metode_pembayaran " &
                        "ORDER BY SUM(total_transaksi) DESC", "MetodeBayar")
                    rpt = New rptMetodeBayar()

                Case "Persediaan"
                    dt = AmbilData(
                        "SELECT kode_barang, nama_barang, kategori, satuan, stok " &
                        "FROM BARANG WHERE status_aktif = 1 " &
                        "ORDER BY kategori, nama_barang", "Persediaan")
                    rpt = New rptPersediaan()
                    pakaiParameter = False

                Case Else
                    dt = AmbilData(
                        "SELECT no_nota, tanggal_transaksi, kasir, metode_pembayaran, total_transaksi " &
                        "FROM v_laporan_penjualan " &
                        "WHERE tanggal_transaksi >= @awal AND tanggal_transaksi < @akhir " &
                        "ORDER BY tanggal_transaksi", "Penjualan")
                    rpt = New rptPenjualan()
            End Select

            rpt.SetDataSource(dt)
            If pakaiParameter Then
                rpt.SetParameterValue("TglAwal", dtpAwal.Value.Date)
                rpt.SetParameterValue("TglAkhir", dtpAkhir.Value.Date)
            End If

        Catch ex As Exception
            MessageBox.Show("Laporan tidak dapat ditampilkan." & vbCrLf & ex.Message,
                            "Kesalahan", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try

        ' Pasang report baru, lalu tutup report lama supaya memori tidak menumpuk
        Dim lama As ReportDocument = rptAktif
        rptAktif = rpt
        crvLaporan.ReportSource = rpt
        If lama IsNot Nothing Then
            lama.Close()
            lama.Dispose()
        End If

        ' Status bar
        If pakaiParameter Then
            lblStatusPeriode.Text = "Periode: " & dtpAwal.Value.ToString("dd/MM/yyyy") &
                                    " s.d. " & dtpAkhir.Value.ToString("dd/MM/yyyy")
        Else
            lblStatusPeriode.Text = "Kondisi stok saat ini"
        End If
        lblStatusJumlah.Text = "Jumlah data: " & dt.Rows.Count.ToString()
    End Sub

End Class