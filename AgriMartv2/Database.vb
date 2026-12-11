Imports MySql.Data.MySqlClient

Module Database
    Public ConnString As String = ""
    Public SesiIdPengguna As Integer = 0
    Public SesiNamaPengguna As String = ""
    Public SesiPeran As String = ""

    Public Function AmbilKoneksi() As MySqlConnection
        Return New MySqlConnection(ConnString)
    End Function

    Public Sub MuatInfoPenggunaAktif()
        Try
            Using conn As MySqlConnection = AmbilKoneksi()
                conn.Open()
                Dim query As String =
                    "SELECT id_pengguna, nama_pengguna, peran " &
                    "FROM PENGGUNA WHERE nama_pengguna = @nama AND status_aktif = 1 LIMIT 1"
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nama", If(String.IsNullOrWhiteSpace(SesiNamaPengguna), "admin", SesiNamaPengguna))
                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        If rd.Read() Then
                            SesiIdPengguna = Convert.ToInt32(rd("id_pengguna"))
                            SesiNamaPengguna = rd("nama_pengguna").ToString()
                            SesiPeran = rd("peran").ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch
            ' Biarkan tetap berjalan saat pengujian langsung
        End Try
    End Sub

    Public Function LoginDatabase(username As String, password As String, ByRef pesanError As String) As Boolean
        Dim tempConnStr As String = $"Server=127.0.0.1;Port=3306;Database=AgriMart;Uid={username};Pwd={password};"

        Using conn As New MySqlConnection(tempConnStr)
            Try
                conn.Open()

                Dim query As String = "SELECT id_pengguna, nama_pengguna, peran, status_aktif " &
                                      "FROM PENGGUNA WHERE nama_pengguna = @nama LIMIT 1"

                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@nama", username)

                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        If rd.Read() Then
                            Dim aktif As Boolean = Convert.ToBoolean(rd("status_aktif"))
                            If Not aktif Then
                                pesanError = "Akun pengguna ini sedang dinonaktifkan!"
                                Return False
                            End If

                            ConnString = tempConnStr
                            SesiIdPengguna = Convert.ToInt32(rd("id_pengguna"))
                            SesiNamaPengguna = rd("nama_pengguna").ToString()
                            SesiPeran = rd("peran").ToString()
                            Return True
                        Else
                            pesanError = "User MySQL valid, tetapi tidak terdaftar di tabel PENGGUNA."
                            Return False
                        End If
                    End Using
                End Using

            Catch ex As MySqlException
                If ex.Number = 1045 Then
                    pesanError = "Username atau Password salah!"
                Else
                    pesanError = "Gagal terhubung ke MySQL: " & ex.Message
                End If
                Return False
            Catch ex As Exception
                pesanError = "Terjadi kesalahan: " & ex.Message
                Return False
            End Try
        End Using
    End Function
End Module