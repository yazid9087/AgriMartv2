Revisi Dashboard Admin AgriMart pada proyek VB.NET Windows Forms (.NET Framework) yang sudah ada. Kerjakan langsung pada source code proyek aktif. Mulai dengan memeriksa startup project, formUtamaAdmin, kontrol Dashboard, koneksi database, dan alur cetak yang benar-benar dipakai saat aplikasi dijalankan.

ACUAN VISUAL DAN BATAS TEKNOLOGI

Saya akan mengirimkan sebuah foto HANYA UNTUK REFERENSI VISUAL. Gunakan foto sebagai acuan kerapian, jarak, dan proporsi diagram. Ikuti susunan, warna, dan isi Dashboard AgriMart pada instruksi ini.

Gunakan kontrol desktop WinForms, seperti TableLayoutPanel, Panel, Label, ComboBox, dan komponen diagram yang sudah tersedia di proyek. Pertahankan VB.NET, target .NET Framework, dan integrasi Crystal Reports yang sudah dipakai. Jangan menggunakan HTML, CSS, JavaScript, WebView, browser tertanam, Electron, atau library grafik berbasis web. Gunakan kembali komponen yang tersedia untuk menghindari dependensi baru.

SUSUNAN DALAM SATU LAYAR

- Pertahankan header dan tombol “Cetak Diagram”.
- Baris atas dibagi dua kolom sama lebar. “Kondisi Stok Barang” di kiri dan “5 Produk Paling Sering Dibeli” di kanan. Tinggi kedua diagram sama dan judulnya sejajar.
- Baris bawah berisi satu grafik “Tren Transaksi” yang membentang selebar kedua diagram di atasnya. Gunakan dua kolom persentase dan ColumnSpan pada TableLayoutPanel. Mulai dari proporsi tinggi sekitar 55% untuk atas dan 45% untuk bawah, lalu sesuaikan agar label tetap terbaca.
- Ketiga diagram harus terlihat bersamaan pada ukuran minimum form yang didukung proyek dan saat dimaksimalkan. Letakkan dropdown dalam header diagram masing-masing agar tidak memakan ruang plot. Dashboard tidak boleh memerlukan scroll vertikal atau horizontal.
- Dashboard hanya berisi tiga diagram untuk pemantauan stok dan permintaan. Jangan tambahkan kartu ringkasan, tabel, riwayat, tab, atau panel tugas lain.

TAMPILAN DESKTOP YANG RAPI

Gunakan Segoe UI, latar plot putih, warna hijau tua AgriMart untuk judul, garis kisi tipis, dan ruang yang cukup untuk label. Rapikan kontrol bawaan lewat ukuran, perataan, dan jarak yang konsisten. Gunakan warna hanya ketika membantu membaca data. Hindari grafik 3D, bayangan tebal, bingkai bertumpuk, dan judul yang muncul dua kali. Pastikan fokus keyboard pada dropdown dan tombol cetak tetap terlihat.

KIRI ATAS — KONDISI STOK BARANG

Buat diagram batang vertikal. Sumbu X menampilkan Habis, Menipis, Tersedia, dan Nonaktif. Sumbu Y menampilkan jumlah jenis barang, dimulai dari 0 dengan batas atas yang menyesuaikan data. Tampilkan angka sekali di atas batang. Untuk kategori bernilai 0, tampilkan angka 0 di garis dasar.

Gunakan aturan berikut:
- Habis: barang aktif dengan stok 0, warna merah.
- Menipis: barang aktif dengan stok 1–10, warna jingga.
- Tersedia: barang aktif dengan stok di atas 10, warna hijau.
- Nonaktif: barang berstatus nonaktif, berapa pun stoknya, warna abu-abu.

Gunakan kolom status_aktif dan stok dari tabel BARANG. Setiap produk hanya masuk satu kategori. Diagram ini menampilkan kondisi stok terkini, tanpa dropdown periode.

KANAN ATAS — 5 PRODUK PALING SERING DIBELI

Buat diagram batang horizontal. Nama produk tampil di kiri, produk dengan jumlah nota terbanyak berada di atas, dan jumlah nota tampil di ujung batang. Gunakan sumbu angka dari 0 dan tampilkan sampai lima produk yang memenuhi syarat.

Tambahkan ComboBox dengan pilihan “7 hari terakhir”, “30 hari terakhir”, dan “90 hari terakhir”. Pilihan awal adalah “30 hari terakhir”. Semua pilihan dihitung dalam hari kalender, termasuk hari ini. Cantumkan periode aktif pada header diagram atau pada label ComboBox yang terlihat.

Hitung jumlah nota berbeda yang memuat setiap produk. Jika satu nota berisi lima unit produk yang sama, hitung satu nota untuk produk itu. Kelompokkan berdasarkan ID produk. Untuk hasil seri, urutkan berdasarkan nama produk, lalu ID agar urutannya konsisten. Perubahan dropdown hanya memuat ulang diagram ini.

BAWAH — TREN TRANSAKSI TAHUNAN

Buat grafik garis dengan sumbu X Januari–Desember dan sumbu Y jumlah transaksi. Setiap titik mewakili jumlah nota unik pada bulan tersebut. Tampilkan bulan dan jumlah transaksi di tooltip.

Tambahkan ComboBox tahun. Pilih tahun berjalan secara default dan isi pilihan lain dari tahun yang tersedia di data. Cantumkan tahun aktif pada judul, misalnya “Tren Transaksi 2026”. Perubahan dropdown tahun hanya memuat ulang diagram ini.

Jika query berhasil, tampilkan 0 untuk bulan yang sudah lewat tanpa transaksi. Tandai bulan berjalan sebagai “sementara” karena totalnya masih bisa bertambah. Biarkan bulan yang belum dimulai tanpa titik.

EFISIENSI RESOURCE DAN KETEPATAN DATA

- Ambil hasil agregat dari database. Untuk stok, ambil empat hitungan dalam satu query. Untuk peringkat produk, ambil maksimal lima hasil setelah agregasi. Untuk tren, kelompokkan transaksi per bulan dalam satu query untuk tahun yang dipilih. Hindari mengambil seluruh riwayat transaksi ke memori untuk dihitung ulang di form.
- Gunakan rentang tanggal dan parameter query untuk periode yang dipilih. Isi bulan yang kosong dari hasil agregat di aplikasi, tanpa menjalankan satu query untuk setiap bulan.
- Muat data saat Dashboard dibuka dan saat dropdown terkait berubah. Perubahan ukuran form hanya menata ulang tampilan. Ganti pilihan dropdown dengan nilai yang sama tanpa memicu pemuatan ulang yang tidak perlu.
- Gunakan kembali kontrol diagram dan event handler. Hindari membuat kontrol atau mendaftarkan handler baru setiap kali data dimuat. Kelola koneksi dan resource laporan sesuai pola proyek, serta pastikan proses baca tidak membuat UI berhenti merespons.
- Jika pilihan dropdown diganti cepat, pastikan hasil lama tidak menimpa hasil pilihan terbaru. Tampilkan status pemuatan seperlunya dan perbarui hanya diagram yang terkait.
- Bedakan hasil kosong, pembacaan gagal, dan akses yang belum tersedia. Gunakan data aktual. Jika akun Admin belum memiliki akses baca untuk ringkasan penjualan, tampilkan status “Data penjualan belum dapat ditampilkan” dan laporkan kebutuhan aksesnya. Jangan mengubah GRANT, akun, atau skema database.

CETAK DAN RUANG LINGKUP

Pertahankan fungsi “Cetak Diagram” dan Crystal Reports yang sudah ada. Untuk setiap diagram yang dicakup laporan, gunakan angka serta periode yang sedang terlihat di Dashboard. Jika template .rpt perlu penyesuaian dan Crystal Reports Designer tidak tersedia, sebutkan nama file dan perubahan yang diperlukan.

Batasi revisi pada Dashboard Admin dan laporan Dashboard yang secara langsung terkait. Pertahankan perilaku sidebar, navigasi, Data Barang, Barang Masuk, Login, Kasir, dan Owner.

VERIFIKASI

Rebuild startup project dan buka Dashboard sebagai Admin. Periksa ketiga diagram pada ukuran minimum form dan saat dimaksimalkan. Uji dropdown dengan memastikan masing-masing hanya mengubah diagramnya sendiri. Cocokkan satu nota yang berisi beberapa unit produk, satu bulan tanpa transaksi, bulan mendatang, dan kategori stok bernilai 0 dengan data sumber. Uji juga pratinjau dan cetak jika runtime tersedia.

Laporkan file yang diubah, pengujian yang benar-benar dijalankan, dan pekerjaan yang masih memerlukan Visual Studio atau Crystal Reports Designer.

KETENTUAN WAJIB OPTIMASI PERFORMA DAN EFISIENSI RESOURCE
DASHBOARD AGRIMART

Aplikasi AgriMart merupakan aplikasi desktop berbasis VB.NET
Windows Forms dengan database MySQL melalui XAMPP dan integrasi
Crystal Reports.

Database akan menggunakan minimal 1.000 data dummy barang,
dengan kemungkinan jumlah transaksi dan detail transaksi
mencapai puluhan ribu record.

Pastikan implementasi dashboard tetap ringan, stabil, responsif,
dan nyaman digunakan pada perangkat dengan spesifikasi terbatas.

1. BATASAN RUANG LINGKUP

- Hanya melakukan revisi pada Dashboard Administrator.
- Jangan mengubah alur bisnis yang sudah berjalan.
- Jangan mengubah menu lain.
- Jangan mengubah sistem login.
- Jangan mengubah struktur database maupun hak akses tanpa
  persetujuan.
- Jangan mengimplementasikan teknologi berbasis web.
- Jangan menggunakan WebView, HTML, CSS, JavaScript, Electron,
  maupun library dashboard berbasis browser.
- Pertahankan teknologi desktop yang digunakan project.

2. STRUKTUR DASHBOARD

Pertahankan tiga diagram dalam satu panel.

- Kiri atas menggunakan diagram batang vertikal kondisi stok.
- Kanan atas menggunakan diagram batang horizontal lima produk
  yang paling sering dibeli.
- Bagian bawah menggunakan diagram garis tren transaksi
  bulanan dalam satu tahun dengan lebar penuh.

Seluruh diagram harus terlihat dalam satu tampilan tanpa
scroll horizontal maupun vertikal.

Dilarang menambahkan kartu KPI, kartu ringkasan, tabel,
riwayat transaksi, maupun komponen yang tidak diperlukan.

3. OPTIMASI PENGAMBILAN DATA

- Gunakan query agregasi langsung pada database.
- Hindari SELECT *.
- Hindari mengambil seluruh record untuk dihitung di VB.NET.
- Gunakan COUNT, SUM, CASE, GROUP BY, ORDER BY dan LIMIT
  sesuai kebutuhan.
- Gunakan parameterized query.
- Jangan melakukan query di dalam perulangan produk.
- Hindari masalah N+1 Query.
- Gunakan filter rentang tanggal yang memungkinkan pemanfaatan
  indeks database.
- Jangan mengambil data yang tidak digunakan oleh diagram.

Hasil utama yang diberikan kepada diagram dibatasi menjadi:

- Kondisi stok sebanyak 4 kategori.
- Produk paling sering dibeli maksimal 5 produk.
- Tren transaksi maksimal 12 titik bulanan.

Total maksimal 21 titik data utama.

4. OPTIMASI CRYSTAL REPORTS

- Gunakan satu CrystalReportViewer untuk seluruh dashboard
  apabila preview Crystal Reports wajib ditampilkan langsung.
- Gunakan satu file .rpt yang memuat ketiga diagram.
- Hindari membuat tiga CrystalReportViewer secara terpisah.
- Gunakan dataset hasil agregasi.
- Jangan mengirim seluruh isi tabel database kepada report.
- Hindari memuat ulang file .rpt setiap terjadi perubahan
  ukuran form.
- Kelola ReportDocument dengan benar.
- Gunakan Close dan Dispose ketika report sudah tidak digunakan.
- Jangan menutup report yang masih digunakan viewer.
- Hindari membuat objek report baru berulang kali tanpa
  melepaskan objek sebelumnya.
- Pastikan hasil cetak konsisten dengan periode dan data
  yang sedang ditampilkan.

5. OPTIMASI DROPDOWN

Pada diagram produk paling sering dibeli, gunakan periode:

- 7 hari terakhir.
- 30 hari terakhir sebagai default.
- 90 hari terakhir.

Pada diagram tren transaksi, gunakan dropdown tahun dengan
tahun berjalan sebagai default.

Gunakan ComboBox native Windows Forms.

Ketika dropdown produk berubah, hanya ambil ulang data produk
paling sering dibeli.

Ketika dropdown tahun berubah, hanya ambil ulang data tren
transaksi.

Jangan menjalankan ulang seluruh query dashboard apabila
hanya satu filter yang berubah.

Gunakan kembali hasil agregasi diagram lain yang masih valid.

6. OPTIMASI MEMORY DAN CPU

- Inisialisasi kontrol dashboard satu kali.
- Gunakan kembali kontrol yang sudah dibuat.
- Jangan membuat ulang seluruh panel ketika berpindah menu.
- Hindari registrasi event handler berulang.
- Hindari penggunaan Timer untuk refresh terus-menerus.
- Jangan menjalankan query pada event Paint, Resize,
  MouseMove maupun Layout.
- Gunakan Using untuk objek koneksi, command dan reader
  yang dimiliki dashboard.
- Hindari penggunaan GC.Collect secara manual.
- Hindari animasi, shadow berlebihan, gradient berat,
  dan efek visual yang tidak diperlukan.
- Manfaatkan Dock, Anchor dan TableLayoutPanel untuk layout.
- Pastikan proses pengambilan data tidak membekukan UI.
- Gunakan mekanisme asynchronous yang kompatibel dengan
  versi .NET dan library database pada project.
- Pastikan pembaruan kontrol dilakukan pada UI thread.
- Cegah query ganda ketika pengguna mengganti filter
  secara cepat.

7. VALIDITAS DATA

- Seluruh data wajib berasal dari database MySQL yang aktif.
- Jangan menggunakan data hardcode sebagai pengganti ketika
  koneksi database gagal.
- Bedakan kondisi data kosong dengan kegagalan koneksi.
- Pastikan nama kolom sesuai database aktual.
- Gunakan status_aktif sesuai struktur tabel BARANG.
- Periksa hak akses akun Administrator terhadap data penjualan.
- Apabila akses tidak tersedia, laporkan kendala tersebut.
- Jangan menggunakan akun root sebagai jalan pintas.

8. PENGUJIAN PERFORMA

Lakukan pengujian dengan skenario berikut apabila lingkungan
pengembangan mendukung:

- Minimal 1.000 data barang.
- 10.000 transaksi.
- 50.000 detail transaksi.
- Membuka dashboard berulang kali.
- Berpindah menu sebanyak 20 kali.
- Mengubah dropdown sebanyak 20 kali.
- Melakukan preview dan pencetakan berulang.
- Mengubah ukuran form.
- Menguji kondisi database kosong dan koneksi terputus.

Pastikan tidak terjadi peningkatan penggunaan memori secara
terus-menerus, query berulang yang tidak diperlukan, UI freeze,
kontrol bertumpuk maupun kebocoran resource.

9. HASIL AKHIR

Setelah implementasi selesai, jelaskan:

- File yang dimodifikasi.
- Query yang digunakan masing-masing diagram.
- Mekanisme pengambilan dan pembaruan data.
- Mekanisme pengelolaan memory.
- Mekanisme pengelolaan Crystal Reports.
- Potensi bottleneck yang ditemukan.
- Hasil pengujian performa aktual.
- Bagian yang belum dapat diuji.

Jangan mengklaim aplikasi sudah ringan apabila belum melakukan
pengukuran aktual.

Prioritaskan kesederhanaan implementasi, kemudahan maintenance,
efisiensi resource dan kenyamanan pengguna aplikasi desktop.
Hindari overengineering.