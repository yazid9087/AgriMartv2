Option Strict On
Option Infer On
Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.Linq
Imports System.Windows.Forms
Imports MySqlConnector

Public Class FrmUtamaKasir
    ' Jika sudah ada form login, isi kedua properti sebelum Show/ShowDialog.
    Public Property UserMySql As String = "kasir"
    Public Property PasswordMySql As String
    Friend Shared ReadOnly Indo As CultureInfo = CultureInfo.GetCultureInfo("id-ID")
    Friend Const Batas As Decimal = 999999999999.99D
    Private koneksi As String
    Private idKasir As Integer
    Private nama As String
    Private editItem As Produk
    Private _kembaliKeLogin As Boolean = False
    Private Const Petunjuk As String = "F2  Cari barang     F3  Ubah jumlah     Del  Hapus item     Enter  Pilih     Esc  Batal"
    Private ReadOnly katalog As New List(Of Produk)
    Private ReadOnly keranjang As New List(Of Produk)

    Friend Class Produk
        Public Overrides Function ToString() As String
            Return Kode & "   " & Nama & "    |    " & Rp(Harga) & "    |    Stok " & Stok & " " & Satuan
        End Function
        Public Id, Stok, Jumlah As Integer
        Public Kode, Nama, Satuan, Kategori As String
        Public Harga As Decimal
        Public Function Salin() As Produk
            Return DirectCast(MemberwiseClone(), Produk)
        End Function
        Public ReadOnly Property Subtotal As Decimal
            Get
                Return Harga * Jumlah
            End Get
        End Property
    End Class

    Friend Shared Function Rp(nilai As Decimal) As String
        Return "Rp" & nilai.ToString("#,##0.##", Indo)
    End Function

    Friend Shared Sub Kolom(grid As DataGridView, ParamArray judul As String())
        grid.AllowUserToAddRows = False
        grid.AllowUserToDeleteRows = False
        grid.MultiSelect = False
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect
        grid.ReadOnly = True
        grid.Columns.Clear()
        For Each teks In judul
            Dim c As New DataGridViewTextBoxColumn With {
                .HeaderText = teks, .SortMode = DataGridViewColumnSortMode.NotSortable,
                .FillWeight = If(teks = "Barang" OrElse teks = "No. Nota", 185.0F, 100.0F)}
            If teks = "Stok" OrElse teks = "Jml" Then c.FillWeight = 55
            grid.Columns.Add(c)
        Next
    End Sub

    ' Koneksi dibuka dengan akun MySQL yang sedang dipakai.
    Friend Shared Function Identitas(db As MySqlConnection, Optional tr As MySqlTransaction = Nothing) As Integer
        Dim sql = "SELECT id_pengguna FROM PENGGUNA WHERE nama_pengguna=SUBSTRING_INDEX(CURRENT_USER(),'@',1) " &
                  "AND peran='Kasir' AND status_aktif=1"
        Using cmd As New MySqlCommand(sql, db, tr)
            Dim hasil = Convert.ToInt32(cmd.ExecuteScalar())
            If hasil <= 0 Then Throw New InvalidOperationException("Akun bukan kasir aktif.")
            Return hasil
        End Using
    End Function

    Private Sub Awal(sender As Object, e As EventArgs) Handles MyBase.Shown
        colHarga.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        colSubtotal.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        colJumlah.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        colNo.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter

        Try
            If String.IsNullOrWhiteSpace(UserMySql) OrElse PasswordMySql Is Nothing Then
                Throw New InvalidOperationException("Silakan masuk melalui Form Login.")
            End If

            Dim opsi As New MySqlConnectionStringBuilder With {
                .Server = "localhost",
                .Port = 3306UI,
                .Database = "AgriMart",
                .UserID = UserMySql,
                .Password = PasswordMySql
            }
            PasswordMySql = Nothing
            koneksi = opsi.ConnectionString

            Using db As New MySqlConnection(koneksi)
                db.Open()
                idKasir = Identitas(db)
            End Using

            nama = opsi.UserID
            txtKasir.Text = "Kasir: " & nama
            NotaBaru()
            MuatBarang()
            GambarKeranjang()
        Catch ex As Exception
            koneksi = Nothing
            MessageBox.Show(Me, "Gagal membuka kasir. " & ex.Message,
                            "AgriMart", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Close()
        End Try
    End Sub

    Private Sub NotaBaru()
        txtNoNota.Text = "TRX-" & Date.Today.ToString("yyyyMMdd") & "-" & Guid.NewGuid().ToString("N").Substring(0, 12).ToUpperInvariant()
        txtTanggal.Text = Date.Today.ToString("dd MMMM yyyy", Indo)
    End Sub

    Private Sub MuatBarang()
        Dim data As New List(Of Produk)
        Using db As New MySqlConnection(koneksi)
            db.Open()
            If Identitas(db) <> idKasir Then Throw New InvalidOperationException("Masuk ulang sebagai kasir.")
            Using cmd As New MySqlCommand("SELECT id_barang,kode_barang,nama_barang,kategori,satuan,harga_jual,stok FROM BARANG WHERE status_aktif=1 ORDER BY nama_barang", db),
                  r = cmd.ExecuteReader()
                While r.Read()
                    Dim p As New Produk With {.Id = r.GetInt32(0), .Kode = r.GetString(1),
                        .Nama = r.GetString(2), .Kategori = r.GetString(3), .Satuan = r.GetString(4),
                        .Harga = r.GetDecimal(5), .Stok = r.GetInt32(6)}
                    data.Add(p)
                End While
            End Using
        End Using
        katalog.Clear()
        katalog.AddRange(data)
    End Sub

    Private Sub GambarKeranjang()
        txtInput.Visible = False
        lstSaran.Visible = False
        editItem = Nothing
        dgvKeranjang.Rows.Clear()
        For Each p In keranjang
            Dim i = dgvKeranjang.Rows.Add(dgvKeranjang.Rows.Count + 1, p.Kode, p.Nama, p.Satuan,
                                          p.Jumlah, Rp(p.Harga), Rp(p.Subtotal))
            dgvKeranjang.Rows(i).Tag = p
        Next
        dgvKeranjang.Rows.Add(keranjang.Count + 1, "Cari barang...")
        lblRingkas.Text = keranjang.Count & " jenis barang  ·  " & keranjang.Sum(Function(p) CLng(p.Jumlah)) & " unit"
        lblTotalBelanja.Text = Rp(keranjang.Sum(Function(p) p.Subtotal))
        btnCheckout.Enabled = keranjang.Count > 0
        btnKosongkan.Enabled = keranjang.Count > 0
        btnHapusItem.Enabled = keranjang.Count > 0
        btnUbahJumlah.Enabled = keranjang.Count > 0
        MulaiInput(Nothing)
    End Sub

    Private Sub MulaiInput(item As Produk)
        editItem = item
        lstSaran.Hide()
        txtInput.Hide()
        Dim baris = If(item Is Nothing, keranjang.Count, keranjang.IndexOf(item))
        Dim kolomAktif = If(item Is Nothing, colKode.Index, colJumlah.Index)
        dgvKeranjang.CurrentCell = dgvKeranjang.Rows(baris).Cells(kolomAktif)
        txtInput.Text = If(item Is Nothing, "", item.Jumlah.ToString())
        lblStatus.Text = If(item Is Nothing, Petunjuk, item.Nama & "    |    Stok " & item.Stok & " " & item.Satuan & "    |    Enter untuk menyimpan jumlah")
        txtInput.Show()
        AturPosisi()
        txtInput.Focus()
        txtInput.SelectAll()
    End Sub

    Private Sub AturPosisi()
        If Not txtInput.Visible OrElse dgvKeranjang.CurrentCell Is Nothing Then Return
        Dim sel = dgvKeranjang.CurrentCell
        Dim area = dgvKeranjang.GetCellDisplayRectangle(sel.ColumnIndex, sel.RowIndex, False)
        If area.Height < txtInput.Height OrElse area.Top < dgvKeranjang.ColumnHeadersHeight OrElse area.Bottom > pnlGrid.Height Then
            txtInput.Hide()
            lstSaran.Hide()
            lblStatus.Text = "F2  Kembali ke pencarian barang"
            Return
        End If
        txtInput.SetBounds(area.X + 1, area.Y + (area.Height - txtInput.Height) \ 2, area.Width - 2, txtInput.Height)
        Dim tinggi = Math.Min(6, lstSaran.Items.Count) * lstSaran.ItemHeight + 6
        Dim atas = If(area.Bottom + tinggi <= pnlGrid.Height, area.Bottom, area.Top - tinggi)
        lstSaran.SetBounds(area.Left, Math.Max(0, atas), Math.Min(720, pnlGrid.Width - area.Left), tinggi)
        lstSaran.BringToFront()
    End Sub

    Private Sub PosisiGrid(sender As Object, e As EventArgs) Handles pnlGrid.Resize, dgvKeranjang.Scroll, dgvKeranjang.ColumnWidthChanged
        If txtInput IsNot Nothing Then AturPosisi()
    End Sub

    Private Sub Cari(sender As Object, e As EventArgs) Handles txtInput.TextChanged
        lstSaran.Hide()
        lstSaran.Items.Clear()
        Dim kata = txtInput.Text.Trim()
        If Not txtInput.Visible OrElse editItem IsNot Nothing OrElse kata = "" Then Return
        If kata.Length = 1 OrElse katalog.Count = 0 Then
            Try
                MuatBarang()
            Catch ex As Exception
                lblStatus.Text = ex.Message
                katalog.Clear()
                Return
            End Try
        End If
        Dim hasil = katalog.Where(Function(p) (p.Kode & " " & p.Nama).IndexOf(kata, StringComparison.OrdinalIgnoreCase) >= 0).
            OrderByDescending(Function(p) String.Equals(p.Kode, kata, StringComparison.OrdinalIgnoreCase)).
            ThenByDescending(Function(p) p.Nama.StartsWith(kata, StringComparison.OrdinalIgnoreCase))
        For Each p In hasil
            lstSaran.Items.Add(p)
        Next
        If lstSaran.Items.Count = 0 Then
            lblStatus.Text = "Barang tidak ditemukan. Coba nama atau kode lain."
            Return
        End If
        lblStatus.Text = "Pilih dengan panah atas/bawah lalu Enter, atau klik barang. Esc untuk batal."
        lstSaran.SelectedIndex = 0
        AturPosisi()
        lstSaran.Show()
    End Sub

    Private Sub PilihSaran()
        Dim pilihan = TryCast(lstSaran.SelectedItem, Produk)
        If pilihan Is Nothing Then Return
        Dim item = keranjang.Find(Function(p) p.Id = pilihan.Id)
        If pilihan.Stok <= If(item Is Nothing, 0, item.Jumlah) Then
            lblStatus.Text = "Stok tidak cukup. Tersedia " & pilihan.Stok & " " & pilihan.Satuan
            Return
        End If
        If item Is Nothing Then
            item = pilihan.Salin()
            keranjang.Add(item)
        End If
        item.Jumlah += 1
        GambarKeranjang()
    End Sub

    Private Sub KlikSaran(sender As Object, e As MouseEventArgs) Handles lstSaran.MouseClick
        If e.Button = MouseButtons.Left AndAlso lstSaran.IndexFromPoint(e.Location) >= 0 Then PilihSaran()
    End Sub

    Private Function SimpanJumlah() As Boolean
        If editItem Is Nothing Then Return True
        Dim nilai As Integer
        If Not Integer.TryParse(txtInput.Text, nilai) OrElse nilai < 1 OrElse nilai > editItem.Stok Then
            MessageBox.Show("Masukkan jumlah positif sesuai stok. Stok tersedia " & editItem.Stok & ".")
            MulaiInput(editItem)
            Return False
        End If
        editItem.Jumlah = nilai
        GambarKeranjang()
        Return True
    End Function

    Private Sub KlikGrid(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKeranjang.CellClick
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        Dim baris = e.RowIndex
        If Not SimpanJumlah() Then Return
        txtInput.Hide()
        lstSaran.Hide()
        If baris = keranjang.Count Then
            MulaiInput(Nothing)
        ElseIf e.ColumnIndex = colJumlah.Index Then
            MulaiInput(keranjang(baris))
        Else
            dgvKeranjang.CurrentCell = dgvKeranjang.Rows(baris).Cells(e.ColumnIndex)
            dgvKeranjang.Focus()
            lblStatus.Text = keranjang(baris).Nama & "    |    F3  Ubah jumlah     Del  Hapus item"
        End If
    End Sub

    Private Function ItemAktif() As Produk
        If keranjang.Count = 0 Then Return Nothing
        If dgvKeranjang.CurrentRow Is Nothing Then Return Nothing
        Return TryCast(dgvKeranjang.CurrentRow.Tag, Produk)
    End Function

    Private Sub Ubah(sender As Object, e As EventArgs) Handles btnUbahJumlah.Click
        If keranjang.Count > 0 Then MulaiInput(If(ItemAktif(), keranjang.Last()))
    End Sub

    Private Sub Hapus(sender As Object, e As EventArgs) Handles btnHapusItem.Click
        Dim item = ItemAktif()
        If item Is Nothing Then
            lblStatus.Text = "Klik baris barang yang ingin dihapus."
            Return
        End If
        keranjang.Remove(item)
        GambarKeranjang()
    End Sub

    Private Sub Kosong(sender As Object, e As EventArgs) Handles btnKosongkan.Click
        If MessageBox.Show("Kosongkan keranjang?", "Kasir", MessageBoxButtons.YesNo) <> DialogResult.Yes Then Return
        keranjang.Clear()
        NotaBaru()
        GambarKeranjang()
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If tlpRoot Is Nothing OrElse Not tlpRoot.Visible OrElse dgvKeranjang.Rows.Count = 0 Then Return MyBase.ProcessCmdKey(msg, keyData)
        Select Case keyData
            Case Keys.F2, Keys.Escape
                MulaiInput(Nothing)
            Case Keys.F3
                btnUbahJumlah.PerformClick()
            Case Keys.F4
                btnMenuRiwayat.PerformClick()
            Case Keys.F5
                If SimpanJumlah() Then PeriksaKeranjang()
            Case Keys.F12
                btnCheckout.PerformClick()
            Case Keys.Delete
                If txtInput.Focused Then Return MyBase.ProcessCmdKey(msg, keyData)
                btnHapusItem.PerformClick()
            Case Keys.Up, Keys.Down
                If lstSaran.Visible Then
                    lstSaran.SelectedIndex = Math.Max(0, Math.Min(lstSaran.Items.Count - 1, lstSaran.SelectedIndex + If(keyData = Keys.Up, -1, 1)))
                ElseIf txtInput.Focused AndAlso editItem Is Nothing AndAlso keyData = Keys.Up AndAlso keranjang.Count > 0 Then
                    txtInput.Hide()
                    dgvKeranjang.CurrentCell = dgvKeranjang.Rows(keranjang.Count - 1).Cells(colJumlah.Index)
                    dgvKeranjang.Focus()
                Else
                    Return MyBase.ProcessCmdKey(msg, keyData)
                End If
            Case Keys.Enter
                If lstSaran.Visible Then
                    PilihSaran()
                ElseIf editItem IsNot Nothing Then
                    SimpanJumlah()
                ElseIf dgvKeranjang.Focused Then
                    MulaiInput(ItemAktif())
                ElseIf Not txtInput.Focused Then
                    Return MyBase.ProcessCmdKey(msg, keyData)
                End If
            Case Else
                Return MyBase.ProcessCmdKey(msg, keyData)
        End Select
        Return True
    End Function

    Private Function PeriksaKeranjang() As Boolean
        Try
            MuatBarang()
        Catch ex As Exception
            MessageBox.Show(ex.Message)
            Return False
        End Try
        Dim berubah As Boolean = False
        Dim kurang As New List(Of String)
        For Each p In keranjang
            Dim baru = katalog.Find(Function(x) x.Id = p.Id)
            p.Stok = If(baru Is Nothing, 0, baru.Stok)
            If p.Stok < p.Jumlah Then kurang.Add(p.Nama & " (tersedia " & p.Stok & ")")
            If baru Is Nothing Then Continue For
            If p.Harga <> baru.Harga OrElse p.Nama <> baru.Nama OrElse p.Satuan <> baru.Satuan Then berubah = True
            p.Harga = baru.Harga
            p.Nama = baru.Nama
            p.Satuan = baru.Satuan
            p.Kode = baru.Kode
        Next
        GambarKeranjang()
        If kurang.Count > 0 Then
            MessageBox.Show("Sesuaikan jumlah atau hapus barang berikut. " & String.Join(", ", kurang))
            Return False
        End If
        If berubah Then
            MessageBox.Show("Data barang berubah. Cek kembali harga dan total sebelum membayar.")
            Return False
        End If
        If keranjang.Sum(Function(p) p.Subtotal) > Batas Then
            MessageBox.Show("Total melebihi batas database.")
            Return False
        End If
        Return True
    End Function

    Private Sub Bayar(sender As Object, e As EventArgs) Handles btnCheckout.Click
        If Not SimpanJumlah() OrElse keranjang.Count = 0 Then Return
        If txtInput.Visible AndAlso txtInput.Text.Trim() <> "" Then
            lblStatus.Text = "Pilih barang dengan Enter atau batalkan pencarian dengan Esc sebelum membayar."
            txtInput.Focus()
            Return
        End If
        If Not PeriksaKeranjang() Then Return
        Using f As New FrmPembayaran With {.Koneksi = koneksi, .KasirId = idKasir,
            .Kasir = nama, .Nota = txtNoNota.Text, .Belanja = keranjang.Select(Function(p) p.Salin()).ToList()}
            If f.ShowDialog(Me) <> DialogResult.OK Then Return
        End Using
        keranjang.Clear()
        NotaBaru()
        GambarKeranjang()
        Try
            MuatBarang()
        Catch ex As Exception
            katalog.Clear()
            lblStatus.Text = "Nota tersimpan. Gagal membaca stok terbaru. " & ex.Message
        End Try
    End Sub

    Private Sub Riwayat(sender As Object, e As EventArgs) Handles btnMenuRiwayat.Click
        Using f As New FrmRiwayatPenjualan With {.Koneksi = koneksi, .KasirId = idKasir, .Kasir = nama}
            f.ShowDialog(Me)
        End Using
    End Sub

    Private Sub Keluar(sender As Object, e As EventArgs) Handles btnKeluar.Click
        Dim pesan As String = If(keranjang.Count > 0,
            "Keluar dari sesi Kasir, membuang isi keranjang, dan kembali ke halaman Login?",
            "Keluar dari sesi Kasir dan kembali ke halaman Login?")

        Dim result As DialogResult = MessageBox.Show(Me, pesan, "Konfirmasi Keluar", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            _kembaliKeLogin = True
            koneksi = Nothing
            Database.SesiIdPengguna = 0
            Database.SesiNamaPengguna = ""
            Dim frmLogin As New FormLogin()
            frmLogin.Show()
            Me.Close()
        End If
    End Sub

    Private Sub Tutup(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
        If Not _kembaliKeLogin AndAlso keranjang.Count > 0 Then
            If MessageBox.Show(Me, "Keluar dan membuang isi keranjang?", "Konfirmasi Keluar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
                e.Cancel = True
                Return
            End If
        End If

        If Not e.Cancel Then
            koneksi = Nothing
            If Not _kembaliKeLogin AndAlso Application.OpenForms.OfType(Of FormLogin)().Count() = 0 Then
                Dim frmLogin As New FormLogin()
                frmLogin.Show()
            End If
        End If
    End Sub

    Private Sub dgvKeranjang_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles dgvKeranjang.CellContentClick

    End Sub

    Private Sub lblTotalCaption_Click(sender As Object, e As EventArgs) Handles lblTotalCaption.Click

    End Sub
End Class