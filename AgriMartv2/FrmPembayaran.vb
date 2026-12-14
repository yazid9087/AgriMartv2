Option Strict On
Option Infer On
Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Drawing.Printing
Imports System.Globalization
Imports System.Linq
Imports System.Text.RegularExpressions
Imports System.Windows.Forms
Imports MySqlConnector

Public Class FrmPembayaran
    Friend Koneksi, Kasir, Nota As String
    Friend KasirId As Integer
    Friend Belanja As List(Of FrmUtamaKasir.Produk)
    Private total As Decimal
    Private siap, sibuk, selesai As Boolean

    Private Sub Awal(sender As Object, e As EventArgs) Handles MyBase.Load
        If Belanja Is Nothing OrElse Belanja.Count = 0 OrElse String.IsNullOrEmpty(Koneksi) OrElse String.IsNullOrWhiteSpace(Nota) Then
            MessageBox.Show("Buka pembayaran dari keranjang kasir.")
            DialogResult = DialogResult.Cancel
            Return
        End If
        FrmUtamaKasir.Kolom(dgvRingkasan, "Barang", "Jml", "Harga", "Subtotal")
        dgvRingkasan.Columns(0).FillWeight = 210
        dgvRingkasan.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter
        dgvRingkasan.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        dgvRingkasan.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight
        lblNoNota.Text = "No. Nota  " & Nota
        lblKasir.Text = "Kasir: " & Kasir

        ' ShowDialog(Me) menyediakan form asal beserta tanggal nota yang ditampilkan.
        Dim utama = TryCast(Me.Owner, FrmUtamaKasir)
        If utama IsNot Nothing AndAlso utama.txtNoNota.Text = Nota Then
            lblTanggal.Text = utama.txtTanggal.Text
        Else
            Dim tanggalNota As Date
            Dim bagian = Nota.Split("-"c)
            If bagian.Length < 2 OrElse Not Date.TryParseExact(bagian(1), "yyyyMMdd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, tanggalNota) Then
                tanggalNota = Date.Today
            End If
            lblTanggal.Text = tanggalNota.ToString("dd MMMM yyyy", FrmUtamaKasir.Indo)
        End If
        For Each p In Belanja
            dgvRingkasan.Rows.Add(p.Nama, p.Jumlah, FrmUtamaKasir.Rp(p.Harga), FrmUtamaKasir.Rp(p.Subtotal))
        Next
        total = Belanja.Sum(Function(p) p.Subtotal)
        lblJumlahJenis.Text = Belanja.Count & " jenis barang - " & Belanja.Sum(Function(p) CLng(p.Jumlah)) & " barang"
        lblTotalTagihan.Text = FrmUtamaKasir.Rp(total)
        rdoTunai.Checked = True
        siap = True
        GantiMetode(rdoTunai, e)
    End Sub

    Private uangTunai As String = ""

    Private Sub FokusTunai()
        rdoTunai.Checked = True
        txtJumlahBayar.Focus()
        txtJumlahBayar.SelectAll()
    End Sub

    Private Sub Tampil(sender As Object, e As EventArgs) Handles MyBase.Shown
        If siap Then FokusTunai()
    End Sub

    Private Sub GantiMetode(sender As Object, e As EventArgs) Handles rdoQRIS.CheckedChanged, rdoTunai.CheckedChanged
        If Not siap OrElse Not DirectCast(sender, RadioButton).Checked Then Return
        If rdoQRIS.Checked Then
            uangTunai = txtJumlahBayar.Text
            txtJumlahBayar.ReadOnly = True
            txtJumlahBayar.TabStop = False
            txtJumlahBayar.Text = total.ToString("#,##0.##", FrmUtamaKasir.Indo)
            lblJumlahBayar.Text = "Nominal QRIS (Rp)"
            lblPetunjukBayar.Text = "Periksa dana masuk di aplikasi merchant."
        Else
            txtJumlahBayar.ReadOnly = False
            txtJumlahBayar.TabStop = True
            txtJumlahBayar.Text = uangTunai
            lblJumlahBayar.Text = "Uang Bayar (Rp)"
            lblPetunjukBayar.Text = "Masukkan angka saja. Contoh 50000"
            If Visible Then FokusTunai()
        End If
        Hitung(sender, e)
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If Not siap OrElse sibuk OrElse selesai Then Return MyBase.ProcessCmdKey(msg, keyData)
        Select Case keyData
            Case Keys.F2
                FokusTunai()
            Case Keys.F3
                rdoQRIS.Checked = True
                rdoQRIS.Focus()
            Case Keys.F4
                chkCetakNota.Checked = Not chkCetakNota.Checked
            Case Keys.Escape
                btnKembali.PerformClick()
            Case Keys.Enter, Keys.F12
                If keyData = Keys.Enter AndAlso btnKembali.Focused Then
                    btnKembali.PerformClick()
                ElseIf btnSimpanCetak.Enabled Then
                    btnSimpanCetak.PerformClick()
                ElseIf rdoTunai.Checked Then
                    FokusTunai()
                End If
            Case Else
                Return MyBase.ProcessCmdKey(msg, keyData)
        End Select
        Return True
    End Function

    Private Sub UangBayar_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtJumlahBayar.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso (e.KeyChar < "0"c OrElse e.KeyChar > "9"c) Then
            e.Handled = True
        End If
    End Sub

    Private Function Nominal(ByRef nilai As Decimal) As Boolean
        Dim s = txtJumlahBayar.Text.Trim()
        If Not Regex.IsMatch(s, "^(?:[0-9]+|[0-9]{1,3}(?:\.[0-9]{3})+)(?:,[0-9]{1,2})?$") Then Return False
        Return Decimal.TryParse(s.Replace(".", ""), NumberStyles.AllowDecimalPoint, FrmUtamaKasir.Indo, nilai) AndAlso nilai <= FrmUtamaKasir.Batas
    End Function

    Private Sub Hitung(sender As Object, e As EventArgs) Handles txtJumlahBayar.TextChanged, chkCetakNota.CheckedChanged
        If Not siap Then Return
        If rdoTunai.Checked AndAlso Not txtJumlahBayar.ReadOnly Then
            If Regex.IsMatch(txtJumlahBayar.Text, "[^0-9]") Then
                Dim posisi = txtJumlahBayar.SelectionStart
                txtJumlahBayar.Text = uangTunai
                txtJumlahBayar.SelectionStart = Math.Min(posisi, uangTunai.Length)
                Return
            End If
            uangTunai = txtJumlahBayar.Text
        End If
        Dim uang As Decimal
        Dim valid = Nominal(uang)
        Dim cukup = valid AndAlso uang >= total AndAlso (Not rdoQRIS.Checked OrElse uang = total)
        lblKembalianValue.Text = FrmUtamaKasir.Rp(If(cukup, uang - total, 0D))
        If String.IsNullOrWhiteSpace(txtJumlahBayar.Text) Then
            lblStatusBayar.Text = "Masukkan uang yang diterima."
            lblStatusBayar.ForeColor = Color.DimGray
        ElseIf Not valid Then
            lblStatusBayar.Text = "Periksa format nominal."
            lblStatusBayar.ForeColor = Color.Firebrick
        ElseIf Not cukup Then
            lblStatusBayar.Text = "Kurang " & FrmUtamaKasir.Rp(total - uang)
            lblStatusBayar.ForeColor = Color.Firebrick
        Else
            lblStatusBayar.Text = If(rdoQRIS.Checked, "Menunggu konfirmasi kasir", "Pembayaran mencukupi")
            lblStatusBayar.ForeColor = Color.DarkGreen
        End If
        btnSimpanCetak.Text = If(chkCetakNota.Checked, "Simpan & Cetak  (F12)", "Simpan  (F12)")
        btnSimpanCetak.Enabled = cukup AndAlso Not sibuk AndAlso Not selesai
    End Sub

    Private Function Simpan(uang As Decimal, metode As String) As String
        Using db As New MySqlConnection(Koneksi)
            db.Open()
            Using tr = db.BeginTransaction()
                Dim mencobaCommit As Boolean = False
                Try
                    If FrmUtamaKasir.Identitas(db, tr) <> KasirId Then Throw New InvalidOperationException("Sesi kasir berubah.")
                    Dim id As Long
                    Using cmd As New MySqlCommand("INSERT INTO TRANSAKSI (no_nota,id_pengguna,metode_pembayaran,total_transaksi,jumlah_bayar) VALUES (@n,@k,@m,@t,@u)", db, tr)
                        cmd.Parameters.AddWithValue("@n", Nota)
                        cmd.Parameters.AddWithValue("@k", KasirId)
                        cmd.Parameters.AddWithValue("@m", metode)
                        cmd.Parameters.AddWithValue("@t", total)
                        cmd.Parameters.AddWithValue("@u", uang)
                        cmd.ExecuteNonQuery()
                        id = cmd.LastInsertedId
                    End Using
                    ' Kunci barang menurut urutan ID yang sama pada setiap kasir.
                    For Each p In Belanja.OrderBy(Function(x) x.Id)
                        Dim modal As Decimal
                        If p.Jumlah <= 0 Then Throw New InvalidOperationException("Jumlah tidak valid.")
                        Using cmd As New MySqlCommand("SELECT harga_beli,harga_jual,stok,nama_barang FROM BARANG WHERE id_barang=@b AND status_aktif=1 FOR UPDATE", db, tr)
                            cmd.Parameters.AddWithValue("@b", p.Id)
                            Using r = cmd.ExecuteReader()
                                If Not r.Read() OrElse r.GetInt32(2) < p.Jumlah Then Throw New InvalidOperationException(p.Nama & " tidak aktif atau stok kurang. Kembali ke kasir dan periksa jumlah barang.")
                                If r.GetDecimal(1) <> p.Harga OrElse r.GetString(3) <> p.Nama Then Throw New InvalidOperationException("Data " & p.Nama & " berubah. Kembali ke kasir dan pilih Bayar untuk memeriksa harga terbaru.")
                                modal = r.GetDecimal(0)
                            End Using
                        End Using
                        Using cmd As New MySqlCommand("INSERT INTO DETAIL_TRANSAKSI (id_transaksi,id_barang,jumlah,harga_beli,harga_jual) VALUES (@t,@b,@j,@h,@v)", db, tr)
                            cmd.Parameters.AddWithValue("@t", id)
                            cmd.Parameters.AddWithValue("@b", p.Id)
                            cmd.Parameters.AddWithValue("@j", p.Jumlah)
                            cmd.Parameters.AddWithValue("@h", modal)
                            cmd.Parameters.AddWithValue("@v", p.Harga)
                            cmd.ExecuteNonQuery()
                        End Using
                        Using cmd As New MySqlCommand("UPDATE BARANG SET stok=stok-@j WHERE id_barang=@b AND status_aktif=1 AND stok>=@j", db, tr)
                            cmd.Parameters.AddWithValue("@b", p.Id)
                            cmd.Parameters.AddWithValue("@j", p.Jumlah)
                            If cmd.ExecuteNonQuery() <> 1 Then Throw New InvalidOperationException("Stok tidak cukup untuk " & p.Nama)
                        End Using
                    Next
                    Dim struk = FrmRiwayatPenjualan.BacaNota(db, id, KasirId, tr)
                    mencobaCommit = True
                    tr.Commit()
                    Return struk
                Catch ex As Exception
                    If mencobaCommit Then
                        Throw New InvalidOperationException("Status penyimpanan belum pasti. Cek riwayat nota " & Nota & " sebelum mengulang. " & ex.Message, ex)
                    End If
                    Try
                        tr.Rollback()
                    Catch gagal As Exception
                        Throw New InvalidOperationException("Cek riwayat " & Nota & ". " & ex.Message & " / " & gagal.Message, ex)
                    End Try
                    Throw
                End Try
            End Using
        End Using
    End Function

    Private Sub Proses(sender As Object, e As EventArgs) Handles btnSimpanCetak.Click
        Dim uang As Decimal
        If sibuk OrElse selesai OrElse Not Nominal(uang) OrElse uang < total Then Return
        Dim metode = If(rdoQRIS.Checked, "QRIS", "Tunai")
        If rdoQRIS.Checked Then
            If uang <> total OrElse MessageBox.Show("Sudah memastikan " & FrmUtamaKasir.Rp(total) & " masuk di aplikasi merchant?", "Konfirmasi QRIS", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) <> DialogResult.Yes Then Return
        End If
        sibuk = True
        btnSimpanCetak.Enabled = False
        btnKembali.Enabled = False
        Dim struk As String
        Try
            struk = Simpan(uang, metode)
            selesai = True
        Catch ex As Exception
            MessageBox.Show(ex.Message, "Periksa transaksi")
            Return
        Finally
            sibuk = False
            btnKembali.Enabled = True
            Hitung(sender, e)
        End Try
        MessageBox.Show(Me, "Nota " & Nota & " tersimpan." & Environment.NewLine & "Kembalian " & FrmUtamaKasir.Rp(uang - total), "Pembayaran berhasil")
        Try
            If chkCetakNota.Checked Then Cetak(struk)
        Catch ex As Exception
            MessageBox.Show("Transaksi sudah tersimpan. Cetak gagal. Buka riwayat dan tekan Ctrl+P. " & ex.Message)
        Finally
            DialogResult = DialogResult.OK
        End Try
    End Sub

    Friend Shared Sub Cetak(struk As String)
        Dim baris = struk.Replace(vbCr, "").TrimEnd(ChrW(10)).Split(ChrW(10))
        Dim indeks As Integer = 0
        Using dok As New PrintDocument(), pilih As New PrintDialog()
            dok.DocumentName = "Nota AgriMart"
            dok.DefaultPageSettings.Margins = New Margins(10, 10, 15, 15)
            pilih.Document = dok
            pilih.UseEXDialog = True
            If pilih.ShowDialog() <> DialogResult.OK Then Return
            AddHandler dok.PrintPage,
                Sub(obj As Object, ev As PrintPageEventArgs)
                    Dim g = ev.Graphics
                    Dim area As RectangleF = ev.MarginBounds
                    area.Offset(-ev.PageSettings.HardMarginX, -ev.PageSettings.HardMarginY)
                    area = RectangleF.Intersect(area, g.VisibleClipBounds)
                    Dim contoh = New String("0"c, FrmRiwayatPenjualan.LebarNota)
                    Using format As StringFormat = StringFormat.GenericTypographic
                        format.FormatFlags = format.FormatFlags Or StringFormatFlags.NoWrap Or StringFormatFlags.MeasureTrailingSpaces
                        Dim lebar As Single
                        Using uji As New Font("Consolas", 9.0F)
                            lebar = g.MeasureString(contoh, uji, PointF.Empty, format).Width
                        End Using
                        Dim ukuran = Math.Min(9.0F, 9.0F * (area.Width - 3.0F) / lebar)
                        If ukuran < 5.0F Then Throw New InvalidOperationException("Lebar kertas terlalu kecil.")
                        Using huruf As New Font("Consolas", ukuran)
                            Dim tinggi = CSng(Math.Ceiling(g.MeasureString("Ag", huruf, PointF.Empty, format).Height)) + 1.0F
                            If tinggi > area.Height Then Throw New InvalidOperationException("Tinggi kertas terlalu kecil.")
                            Dim y = area.Top
                            While indeks < baris.Length AndAlso y + tinggi <= area.Bottom
                                g.DrawString(baris(indeks), huruf, Brushes.Black, New PointF(area.Left, y), format)
                                indeks += 1
                                y += tinggi
                            End While
                        End Using
                    End Using
                    ev.HasMorePages = indeks < baris.Length
                End Sub
            dok.Print()
        End Using
    End Sub

    Private Sub Kembali(sender As Object, e As EventArgs) Handles btnKembali.Click
        If Not sibuk AndAlso Not selesai Then DialogResult = DialogResult.Cancel
    End Sub
End Class
