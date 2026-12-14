Public Class FormLogin

    Private Sub chkTampilkanPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkTampilkanPassword.CheckedChanged
        txtKataSandi.UseSystemPasswordChar = Not chkTampilkanPassword.Checked
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnMasuk.Click
        Dim user As String = txtNamaPengguna.Text.Trim()
        Dim pass As String = txtKataSandi.Text.Trim()

        If user = "" OrElse pass = "" Then
            MessageBox.Show("Nama pengguna dan kata sandi harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim pesanError As String = ""
        If Database.LoginDatabase(user, pass, pesanError) Then
            txtKataSandi.Clear()
            Me.Hide()

            Select Case Database.SesiPeran
                Case "Admin"
                    Dim adminForm As New formUtamaAdmin()
                    adminForm.Show()
                Case "Kasir"
                    Try
                        Using kasirForm As New FrmUtamaKasir With {
            .UserMySql = user,
            .PasswordMySql = pass
        }
                            kasirForm.ShowDialog()
                        End Using
                    Finally
                        Me.Show()
                    End Try
                Case "Owner"
                    Dim ownerForm As New FrmUtamaOwner()
                    ownerForm.Show()
                Case Else
                    MessageBox.Show("Peran pengguna tidak dikenali!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    Me.Show()
            End Select
        Else
            MessageBox.Show(pesanError, "Gagal Login", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If
    End Sub

End Class