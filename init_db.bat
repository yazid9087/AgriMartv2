@echo off
"C:\xampp\mysql\bin\mysql.exe" -u root < "C:\Code\Visual Studio\AgriMartv2\AgriMart.sql"
echo Database schema loaded.
"C:\xampp\mysql\bin\mysql.exe" -u root < "C:\Code\Visual Studio\AgriMartv2\AgriMart_DML_1000_Barang.sql"
echo Sample data loaded.
pause