Option Strict On
Option Infer On
Imports System
Imports System.Text
Imports System.Windows.Forms
Imports MySqlConnector

Public Class FrmRiwayatPenjualan
    Friend Koneksi, Kasir As String
    Friend KasirId As Integer
    Private mengisi As Boolean

    Private Class Ringkas
        Public Id As Long
        Public Bayar, Total As Decimal
    End Class

    Private Sub Awal(sender As Object, e As EventArgs) Handles MyBase.Load
        If String.IsNullOrEmpty(Koneksi) Then
            MessageBox.Show("Buka riwayat dari form utama kasir.")
            DialogResult = DialogResult.Cancel
            Return
        End If
        FrmUtamaKasir.Kolom(dgvTransaksi, "No. Nota", "Tanggal / jam", "Metode", "Total")
        dgvTransaksi.Columns(1).FillWeight = 150
        lblUser.Text = Kasir & " | Kasir"
        cmbMetode.Items.Clear()
        cmbMetode.Items.AddRange(New Object() {"Semua", "Tunai", "QRIS"})
        cmbMetode.SelectedIndex = 0
        dtpDari.Value = Date.Today
        dtpSampai.Value = Date.Today
        KeyPreview = True
        CancelButton = btnKembali
        Tampilkan(sender, e)
    End Sub

    Private Sub Bersihkan()
        rtbNota.Clear()
        lblKasirValue.Text = "-"
        lblDibayarValue.Text = "-"
        lblKembaliValue.Text = "-"
    End Sub

    Private Sub Tampilkan(sender As Object, e As EventArgs) Handles btnTampilkan.Click
        mengisi = True
        Bersihkan()
        dgvTransaksi.Rows.Clear()
        lblJumlahTransaksi.Text = "0 transaksi"
        Try
            If dtpDari.Value.Date > dtpSampai.Value.Date Then
                lblStatus.Text = "Tanggal awal harus sama atau lebih awal dari tanggal akhir."
                Return
            End If
            Dim sql = "SELECT id_transaksi,no_nota,tanggal_transaksi,metode_pembayaran,total_transaksi,jumlah_bayar " &
                      "FROM TRANSAKSI WHERE id_pengguna=@k AND tanggal_transaksi>=@awal AND tanggal_transaksi<@akhir " &
                      "AND INSTR(no_nota,@cari)>0 "
            If cmbMetode.SelectedIndex > 0 Then sql &= "AND metode_pembayaran=@metode "
            sql &= "ORDER BY id_transaksi DESC"
            Using db As New MySqlConnection(Koneksi), cmd As New MySqlCommand(sql, db)
                db.Open()
                If FrmUtamaKasir.Identitas(db) <> KasirId Then Throw New InvalidOperationException("Sesi kasir berubah.")
                cmd.Parameters.AddWithValue("@k", KasirId)
                cmd.Parameters.AddWithValue("@awal", dtpDari.Value.Date)
                cmd.Parameters.AddWithValue("@akhir", dtpSampai.Value.Date.AddDays(1))
                cmd.Parameters.AddWithValue("@cari", txtCariNota.Text.Trim())
                If cmbMetode.SelectedIndex > 0 Then cmd.Parameters.AddWithValue("@metode", cmbMetode.Text)
                Using r = cmd.ExecuteReader()
                    While r.Read()
                        Dim item As New Ringkas With {.Id = r.GetInt64(0), .Total = r.GetDecimal(4), .Bayar = r.GetDecimal(5)}
                        Dim i = dgvTransaksi.Rows.Add(r.GetString(1), r.GetDateTime(2).ToString("dd/MM/yyyy HH:mm:ss"), r.GetString(3), FrmUtamaKasir.Rp(item.Total))
                        dgvTransaksi.Rows(i).Tag = item
                    End While
                End Using
            End Using
            If dgvTransaksi.Rows.Count > 0 Then
                dgvTransaksi.CurrentCell = dgvTransaksi.Rows(0).Cells(0)
                dgvTransaksi.FirstDisplayedScrollingRowIndex = 0
                dgvTransaksi.Focus()
            End If
            lblJumlahTransaksi.Text = dgvTransaksi.Rows.Count & " transaksi"
            lblStatus.Text = If(dgvTransaksi.Rows.Count = 0, "Tidak ada nota sesuai filter.", "Terakhir ditambahkan di atas. Gunakan panah untuk memilih nota dan Ctrl+P untuk mencetak.")
        Catch ex As Exception
            dgvTransaksi.Rows.Clear()
            lblStatus.Text = "Gagal memuat riwayat."
            MessageBox.Show(ex.Message)
            Return
        Finally
            mengisi = False
        End Try
        PilihNota(sender, e)
    End Sub

    Private Sub PilihNota(sender As Object, e As EventArgs) Handles dgvTransaksi.CurrentCellChanged
        If mengisi Then Return
        Bersihkan()
        If dgvTransaksi.CurrentRow Is Nothing Then Return
        Dim item = TryCast(dgvTransaksi.CurrentRow.Tag, Ringkas)
        If item Is Nothing Then Return
        Try
            Using db As New MySqlConnection(Koneksi)
                db.Open()
                If FrmUtamaKasir.Identitas(db) <> KasirId Then Throw New InvalidOperationException("Sesi kasir berubah.")
                rtbNota.Text = BacaNota(db, item.Id, KasirId)
            End Using
            lblKasirValue.Text = Kasir
            lblDibayarValue.Text = FrmUtamaKasir.Rp(item.Bayar)
            lblKembaliValue.Text = FrmUtamaKasir.Rp(item.Bayar - item.Total)
        Catch ex As Exception
            MessageBox.Show("Tidak bisa membaca nota. " & ex.Message)
        End Try
    End Sub

    ' Dipakai saat pembayaran dan saat membuka kembali riwayat.
    Friend Shared Function BacaNota(db As MySqlConnection, id As Long, pengguna As Integer,
                                    Optional tr As MySqlTransaction = Nothing) As String
        Dim sql = "SELECT t.no_nota,t.tanggal_transaksi,p.nama_pengguna,t.metode_pembayaran," &
                  "t.total_transaksi,t.jumlah_bayar,b.nama_barang,d.jumlah,d.harga_jual " &
                  "FROM TRANSAKSI t JOIN PENGGUNA p ON p.id_pengguna=t.id_pengguna " &
                  "JOIN DETAIL_TRANSAKSI d ON d.id_transaksi=t.id_transaksi " &
                  "JOIN BARANG b ON b.id_barang=d.id_barang " &
                  "WHERE t.id_transaksi=@id AND t.id_pengguna=@k ORDER BY d.id_detail"
        Dim teks As New StringBuilder()
        Dim garis = New String("-"c, LebarNota)
        Using cmd As New MySqlCommand(sql, db, tr)
            cmd.Parameters.AddWithValue("@id", id)
            cmd.Parameters.AddWithValue("@k", pengguna)
            Using r = cmd.ExecuteReader()
                If Not r.Read() Then Throw New InvalidOperationException("Rincian nota tidak ditemukan.")
                teks.AppendLine(Tengah("AgriMart"))
                teks.AppendLine(Tengah("NOTA PENJUALAN"))
                teks.AppendLine(garis)
                Pasangan(teks, "Nota", r.GetString(0))
                Pasangan(teks, "Tanggal", r.GetDateTime(1).ToString("dd/MM/yyyy HH:mm:ss"))
                Pasangan(teks, "Kasir", r.GetString(2))
                Pasangan(teks, "Metode", r.GetString(3))
                teks.AppendLine(garis)
                Dim total = r.GetDecimal(4)
                Dim bayar = r.GetDecimal(5)
                Dim jumlahHarga As Decimal = 0D
                Do
                    Dim j = r.GetInt32(7)
                    Dim harga = r.GetDecimal(8)
                    jumlahHarga += j * harga
                    TulisNama(teks, r.GetString(6))
                    Pasangan(teks, j & " x " & FrmUtamaKasir.Rp(harga), FrmUtamaKasir.Rp(j * harga))
                Loop While r.Read()
                If jumlahHarga <> total Then Throw New InvalidOperationException("Total di nota berbeda dengan rincian barang.")
                teks.AppendLine(garis)
                Pasangan(teks, "TOTAL", FrmUtamaKasir.Rp(total))
                Pasangan(teks, "Bayar", FrmUtamaKasir.Rp(bayar))
                Pasangan(teks, "Kembalian", FrmUtamaKasir.Rp(bayar - total))
                teks.AppendLine(garis)
                teks.AppendLine(Tengah("Terima kasih"))
            End Using
        End Using
        Return teks.ToString()
    End Function

    Friend Const LebarNota As Integer = 32

    Private Shared Function Tengah(isi As String) As String
        Return New String(" "c, (LebarNota - isi.Length) \ 2) & isi
    End Function

    Private Shared Sub TulisNama(teks As StringBuilder, nama As String)
        Dim sisa = System.Text.RegularExpressions.Regex.Replace(nama, "\s+", " ").Trim()
        While sisa.Length > LebarNota
            Dim batas = sisa.LastIndexOf(" "c, LebarNota)
            If batas > 0 AndAlso Char.IsDigit(sisa(batas - 1)) AndAlso Char.IsLetter(sisa(batas + 1)) Then
                Dim sebelumAngka = sisa.LastIndexOf(" "c, batas - 1)
                If sebelumAngka > 0 Then batas = sebelumAngka
            End If
            If batas <= 0 Then batas = LebarNota
            teks.AppendLine(sisa.Substring(0, batas))
            sisa = sisa.Substring(batas).TrimStart()
        End While
        teks.AppendLine(sisa)
    End Sub

    Private Shared Sub Pasangan(teks As StringBuilder, kiri As String, kanan As String)
        kanan = System.Text.RegularExpressions.Regex.Replace(kanan, "\s+", " ").Trim()
        If kiri.Length + kanan.Length < LebarNota Then
            teks.AppendLine(kiri & kanan.PadLeft(LebarNota - kiri.Length))
        Else
            TulisNama(teks, kiri)
            If kanan.Length > LebarNota Then
                TulisNama(teks, kanan)
            Else
                teks.AppendLine(kanan.PadLeft(LebarNota))
            End If
        End If
    End Sub

    Private Sub Siap(sender As Object, e As EventArgs) Handles MyBase.Shown
        If dgvTransaksi.Rows.Count > 0 Then
            dgvTransaksi.Focus()
        Else
            txtCariNota.Focus()
        End If
    End Sub

    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
        If cmbMetode.DroppedDown AndAlso (keyData = Keys.Escape OrElse keyData = Keys.Enter) Then
            cmbMetode.DroppedDown = False
            If keyData = Keys.Enter Then btnTampilkan.PerformClick()
            Return True
        End If
        Select Case keyData
            Case Keys.F2
                txtCariNota.Focus()
                txtCariNota.SelectAll()
            Case Keys.F3
                cmbMetode.Focus()
                cmbMetode.DroppedDown = True
            Case Keys.F4
                dtpDari.Focus()
            Case Keys.F5
                dtpSampai.Focus()
            Case Keys.F6
                dgvTransaksi.Focus()
            Case Keys.Enter
                If btnKembali.Focused Then
                    btnKembali.PerformClick()
                ElseIf dgvTransaksi.Focused Then
                    rtbNota.Focus()
                ElseIf rtbNota.Focused Then
                    dgvTransaksi.Focus()
                Else
                    btnTampilkan.PerformClick()
                End If
            Case Keys.Escape
                btnKembali.PerformClick()
            Case Keys.F12, Keys.Control Or Keys.P
                If rtbNota.TextLength = 0 Then Return True
                Try
                    FrmPembayaran.Cetak(rtbNota.Text)
                Catch ex As Exception
                    MessageBox.Show("Gagal mencetak. " & ex.Message)
                End Try
            Case Else
                Return MyBase.ProcessCmdKey(msg, keyData)
        End Select
        Return True
    End Function

    Private Sub rtbNota_TextChanged(sender As Object, e As EventArgs) Handles rtbNota.TextChanged

    End Sub

    Private Sub Kembali(sender As Object, e As EventArgs) Handles btnKembali.Click
        DialogResult = DialogResult.Cancel
    End Sub
End Class
