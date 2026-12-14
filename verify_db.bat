@echo off
"C:\xampp\mysql\bin\mysql.exe" -u root -e "USE AgriMart; SHOW TABLES; SELECT id_pengguna, nama_pengguna, peran FROM PENGGUNA; SELECT COUNT(*) FROM BARANG;"
pause