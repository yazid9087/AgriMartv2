Public Class FormLogin

    ' Design phase: simple in-memory authentication
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnMasuk.Click
        Dim user As String = txtNamaPengguna.Text.Trim()
        Dim pass As String = txtKataSandi.Text.Trim()

        If user = "" OrElse pass = "" Then
            MessageBox.Show("Nama pengguna dan kata sandi harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Design phase: accept any credentials, default to Admin
        Dim peran As String = "Admin"
        Dim namaPengguna As String = user

        ' Simple role selection for testing (could be based on username prefix)
        If user.StartsWith("kasir", StringComparison.OrdinalIgnoreCase) Then
            peran = "Kasir"
        ElseIf user.StartsWith("owner", StringComparison.OrdinalIgnoreCase) Then
            peran = "Owner"
        End If

        txtKataSandi.Clear()
        Me.Hide()

        ' Arahkan ke form sesuai peran
        Select Case peran
            Case "Admin"
                Dim adminForm As New formUtamaAdmin()
                adminForm.Show()
            Case "Kasir"
                Dim kasirForm As New Forms.FrmUtamaKasir()
                kasirForm.Show()
            Case "Owner"
                Dim ownerForm As New FrmUtamaOwner()
                ownerForm.Show()
            Case Else
                MessageBox.Show("Peran pengguna tidak dikenali!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Show()
        End Select
    End Sub

End Class