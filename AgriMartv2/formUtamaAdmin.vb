Imports System.Drawing
Imports System.Windows.Forms

Public Class formUtamaAdmin

    Private Sub formUtamaAdmin_Load(
        sender As Object,
        e As EventArgs
    ) Handles MyBase.Load

        TampilkanPanel(
            pnlDashboard,
            btnDashboard,
            "Dashboard"
        )

    End Sub

    Private Sub TampilkanPanel(
        panelTujuan As Panel,
        tombolAktif As Button,
        judul As String
    )

        ' Sembunyikan semua panel.
        pnlDashboard.Visible = False
        pnlDataBarang.Visible = False
        pnlBarangMasuk.Visible = False

        ' Tampilkan panel yang dipilih.
        panelTujuan.Visible = True
        panelTujuan.BringToFront()

        ' Perbarui judul halaman.
        lblJudulHalaman.Text = judul

        ' Kembalikan warna semua menu.
        btnDashboard.BackColor = Color.FromArgb(23, 82, 44)
        btnDataBarang.BackColor = Color.FromArgb(23, 82, 44)
        btnBarangMasuk.BackColor = Color.FromArgb(23, 82, 44)

        ' Tandai menu aktif.
        tombolAktif.BackColor = Color.FromArgb(43, 106, 64)

    End Sub

    Private Sub btnDashboard_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDashboard.Click

        TampilkanPanel(
            pnlDashboard,
            btnDashboard,
            "Dashboard"
        )

    End Sub

    Private Sub btnDataBarang_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnDataBarang.Click

        TampilkanPanel(
            pnlDataBarang,
            btnDataBarang,
            "Kelola Data Barang"
        )

    End Sub

    Private Sub btnBarangMasuk_Click(
        sender As Object,
        e As EventArgs
    ) Handles btnBarangMasuk.Click

        TampilkanPanel(
            pnlBarangMasuk,
            btnBarangMasuk,
            "Penerimaan Stok"
        )

    End Sub

End Class