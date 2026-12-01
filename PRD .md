# PRD — AgriMart

Versi 3.1 · 30 November 2026  
Proyek desktop VB.NET Windows Forms untuk operasional toko pertanian  
Cakupan produk meliputi Login, Admin, Kasir, dan Owner  
Dokumen kerja agen tersedia di [AGENTS.md](AGENTS.md).

## Panduan membaca

Tujuan AgriMart adalah menyambungkan pekerjaan tiga peran. Admin mengelola barang dan mencatat kiriman. Kasir menjual barang dari persediaan yang sama. Owner membaca penjualan tersimpan dan persediaan terkini. Keberhasilan alur terlihat ketika data barang, stok, rincian transaksi, dan angka laporan dapat ditelusuri setelah pengguna berpindah peran.

| Pekerjaan | Bagian yang dibaca |
|---|---|
| Masuk, keluar, dan hak akses | 2–4 serta 12.1 |
| Dashboard, Data Barang, dan Barang Masuk | 5 serta 12.2–12.4 |
| Penjualan, keranjang, dan riwayat Kasir | 6 serta 12.5–12.6 |
| Dashboard, laporan penjualan, dan persediaan Owner | 7 serta 12.7–12.9 |
| Konsistensi data, tahapan, dan pengujian | 8–11 serta 13–15 |

Bagian 12 memperinci perilaku tiap halaman. Bagian 13–15 menghubungkan proses, urutan kerja, dan bukti penerimaan. Gunakan instruksi terbaru pengguna untuk memilih irisan pekerjaan. Cakupan dokumentasi seluruh peran berlaku untuk orientasi proyek.

## 1. Tujuan aplikasi

AgriMart membantu toko mencatat produk dan penerimaan, menjalankan penjualan, serta membaca hasil operasional dari data yang sama. Admin menjaga data barang dan mencatat kiriman. Kasir menggunakan data barang untuk melayani penjualan. Owner memantau penjualan dan persediaan melalui ringkasan serta laporan.

Rancangan Admin mengikuti keputusan terbaru. Data Barang memuat identitas, harga, status, stok, dan kondisi stok dalam satu daftar. Barang Masuk menampung proses pencatatan kiriman. Dashboard menunjukkan produk yang membutuhkan perhatian dan penerimaan terbaru.

### Status kebutuhan

| Bagian | Dasar | Cara memperlakukannya |
|---|---|---|
| Data Barang dan pemantauan stok dasar | Arahan pengguna terbaru dan PRD sebelumnya | Gunakan sebagai rancangan yang berlaku. |
| Dashboard Admin dan Barang Masuk | Rancangan yang dibahas dan sebagian dituangkan ke usulan Designer | Cocokkan dengan proyek. Kontrol yang terlihat belum membuktikan alur data berjalan. |
| Login bersama | Konteks form login dan pemisahan peran | Pertahankan alur autentikasi proyek sampai tugas terkait diberikan. |
| Menu Kasir, perilaku penjualan, dan menu Owner | Rancangan produk yang disusun untuk melengkapi dokumen seluruh peran | Gunakan sebagai usulan dasar. Cocokkan dengan source, skema, dan kebutuhan pengguna sebelum mengubah perilaku yang berpengaruh pada data atau akses. |
| Source terbaru, nama form Kasir/Owner, hasil build, dan hak database aktual | Belum diperiksa dalam revisi dokumen ini | Temukan jawabannya di proyek. Laporkan bagian yang belum diketahui. |

PRD ini mencakup seluruh produk. Implementasi mengikuti tugas terbaru pengguna. Jika tugas yang diteruskan adalah desain Data Barang, perubahan kode tetap pada Data Barang dan interaksi UI yang dibutuhkan. Tugas lintas peran, perubahan menu, penjualan, laporan, autentikasi, dan database dikerjakan ketika diminta. Pembaruan dokumen ini memberi konteks bagi semua tugas tersebut.

## 2. Peta halaman

| Bagian | Halaman utama | Pertanyaan yang dijawab |
|---|---|---|
| Login | Masuk | Siapa pengguna dan ruang kerja mana yang berhak dibuka? |
| Admin | Dashboard, Data Barang, Barang Masuk | Barang mana perlu dipantau, apa pengaturan produknya, dan kiriman apa yang diterima? |
| Kasir | Penjualan, Riwayat Penjualan | Barang apa yang dijual, berapa totalnya, dan transaksi apa yang telah tercatat? |
| Owner | Dashboard, Laporan Penjualan, Laporan Persediaan | Bagaimana penjualan dan ketersediaan barang dalam periode yang diperiksa? |

Pertahankan empat pintu utama yang dibahas, yakni login dan ruang kerja Admin, Kasir, serta Owner. Gunakan panel untuk halaman di dalam ruang kerja saat sesuai struktur proyek. Nama form Admin yang diketahui adalah `formUtamaAdmin`. Ambil nama form lain dari source. Detail barang, rincian transaksi, dan rincian laporan dapat berada dalam panel terkait agar alur kembali ke daftar tetap jelas.

Untuk Admin, struktur tujuan Dashboard → Data Barang → Barang Masuk menjadi acuan desain menu. Versi proyek dapat masih memakai Data Stok sebagai panel lama dengan penerimaan di dalamnya. Migrasikan label, panel, dan shortcut dashboard bersama saat tugas tersebut diminta. Pemeriksaan produk dan stok dasar sudah mempunyai rumah pada Data Barang.

## 3. Matriks akses produk

Akses berikut menjelaskan tanggung jawab yang diusulkan untuk aplikasi. Audit aturan yang benar-benar diterapkan di event, layanan, dan database sebelum mengubah atau mengklaim hak akses.

| Tindakan | Admin | Kasir | Owner |
|---|---|---|---|
| Masuk dan membuka ruang kerja | Untuk peran sendiri | Untuk peran sendiri | Untuk peran sendiri |
| Melihat identitas produk | Semua produk | Informasi yang diperlukan untuk penjualan | Melalui laporan persediaan |
| Melihat harga jual dan ketersediaan | Ya | Ya | Ya, sesuai laporan |
| Melihat harga beli terakhir/nilai penerimaan | Ya untuk Barang Masuk dan Data Barang | Di luar kebutuhan penjualan | Cakupan akses mengikuti laporan dan hak aktual |
| Mendaftarkan atau mengubah data produk | Ya | — | — |
| Mengubah status aktif/nonaktif produk | Ya melalui editor sesuai aturan proyek | — | — |
| Mencatat kiriman dan menambah stok | Ya melalui Barang Masuk | — | — |
| Mencatat penjualan | — | Ya | — |
| Mengurangi stok | Melalui proses yang mendapat otorisasi tersendiri jika kelak dibutuhkan | Sebagai dampak penjualan tersimpan | — |
| Melihat transaksi penjualan | Sesuai hak aktual yang diberikan | Riwayat operasional dengan cakupan sesuai otorisasi | Rekap lintas kasir sesuai hak dan periode |
| Melihat laporan penjualan dan persediaan | Ringkasan operasional pada modul Admin | Informasi transaksi yang diizinkan | Ya, baca saja |
| Mengelola akun, retur, koreksi, atau hapus transaksi | Kebijakan tersendiri jika diminta | Kebijakan tersendiri jika diminta | Kebijakan tersendiri jika diminta |

Tanda — berarti aksi berada di luar tanggung jawab yang diusulkan. Owner diposisikan sebagai pemantau baca saja. Rancangan ini tidak dengan sendirinya menghapus hak existing atau memberi izin baru. Jika tugas mencakup kontrol akses, periksa izin di titik eksekusi. Keadaan tombol dan menu membantu antarmuka memberi petunjuk kepada pengguna.

## 4. Login dan sesi

### Masuk

- Gunakan form login yang tersedia dengan identitas AgriMart, input username dan password, opsi Tampilkan Password, serta tombol Masuk.
- Password tersamarkan saat halaman dibuka. Perubahan pilihan tampil/sembunyi berlaku pada tampilan input.
- Jika proyek sudah memiliki pilihan peran, cocokkan pilihan dengan peran yang berasal dari hasil autentikasi. Jika proyek menentukan peran otomatis, lanjutkan dengan mekanisme itu.
- Setelah autentikasi berhasil, buka satu ruang kerja sesuai peran yang terverifikasi. Tangani kredensial salah, peran tidak dikenal, serta kegagalan koneksi secara jelas. Pengguna dapat memperbaiki input dan mencoba lagi.
- Gunakan aturan akun yang berlaku di proyek. Cek status akun jika skema autentikasi menyediakan status tersebut.

### Selama sesi dan keluar

Halaman utama menampilkan nama pengguna atau identitas operator yang relevan. Simpan konteks peran dan petugas sesuai pola proyek agar transaksi/penerimaan memakai identitas sesi yang benar. Saat keluar, bersihkan konteks sesi dan kembali ke login. Jika ada rancangan penerimaan atau keranjang belum disimpan, gunakan penanganan pembuangan perubahan sesuai pola UI yang berlaku.

Registrasi mandiri, pemulihan password, perubahan cara penyimpanan password, dan pengelolaan pengguna mempunyai cakupan terpisah. Perubahan desain login mempertahankan autentikasi yang sudah ada.

## 5. Admin

### 5.1 Dashboard

Dashboard berada di `pnlDashboard` dalam `formUtamaAdmin`. Susun kartu ringkasan di atas tab pemantauan, lalu tampilkan riwayat penerimaan singkat. Kartu menghitung jumlah jenis barang dengan aturan berikut.

| Kartu | Populasi |
|---|---|
| Barang Aktif | Seluruh barang berstatus Aktif |
| Stok Menipis | Barang Aktif dengan stok lebih dari 0 sampai 10 |
| Stok Habis | Barang Aktif dengan stok 0 |
| Barang Nonaktif | Seluruh barang berstatus Nonaktif, termasuk yang masih bersisa stok |

- **Perlu Restok** memuat kode, nama, satuan, stok, kondisi, dan akses menuju halaman yang relevan. Urutkan Habis di awal lalu Menipis dari stok terendah.
- **Barang Nonaktif** memuat kode, nama, kategori, sisa stok, satuan, dan akses ke Data Barang. Dahulukan produk yang memiliki sisa stok.
- **Riwayat Barang Masuk Terbaru** menargetkan lima dokumen penerimaan tersimpan terbaru. Tampilkan nomor, tanggal, petugas, dan nilai penerimaan. Jika kolom Jumlah Unit lama masih ada, periksa maknanya pada penerimaan dengan satuan campuran sebelum mengisi atau menggantinya.
- Kartu Total Stok lintas satuan tidak digunakan dalam rancangan terbaru. Keempat kartu tidak dapat dijumlahkan sebagai total barang karena Menipis dan Habis adalah bagian dari Aktif.
- Dalam migrasi menu kelak, arahkan shortcut restok ke Data Barang dengan filter atau produk terkait. Sampai saat itu, periksa tujuan shortcut existing sebelum menyatakan sudah berubah.

### 5.2 Data Barang

| Area | Isi dan perilaku |
|---|---|
| Header | Data Barang, deskripsi singkat, dan tombol Daftarkan Barang Baru. |
| Pencarian | Cocokkan kode atau nama. Pertahankan nol awal pada kode barang. |
| Filter | Kategori, Status Produk, dan Kondisi Stok. Awal Semua. Filter saling mempersempit hasil. Reset mengembalikan pencarian dan filter saja. |
| Daftar | Kode, nama, kategori, satuan, stok saat ini, kondisi, harga beli terakhir, harga jual, status, Detail, dan Ubah Data. |
| Detail | Informasi baca saja. Sediakan Ubah Data dan Kembali ke Daftar. Tampilkan riwayat hanya jika integrasinya tersedia. |
| Editor | Satu editor dengan mode Daftarkan Barang Baru dan Ubah Data Barang. Kode, nama, kategori, satuan, harga jual per unit, dan status. |
| Aksi | Simpan Barang pada mode tambah, Simpan Perubahan pada mode ubah, dan Batal. Aksi edit memakai ikon gambar dengan penjelasan yang mudah ditemukan. |

Keadaan awal mengutamakan tabel dan filter. Admin dapat membuka detail lalu kembali tanpa mengulang pencarian jika struktur existing memungkinkan. Saat membuka editor mode tambah, bersihkan nilai produk sebelumnya. Saat membuka mode ubah, ambil produk berdasarkan identitasnya. Batal membuang edit lokal tanpa menyimpan. Perpindahan mode atau produk memberi penjelasan bila perubahan yang belum disimpan akan dibuang.

Stok dan harga beli terakhir dapat dibaca pada daftar/detail. Harga beli terakhir berasal dari penerimaan yang sudah tersimpan. Editor menggunakan TextBox untuk harga jual. Tentukan aturan pengkodean, nilai uang, duplikasi, dan perubahan kode dari implementasi proyek. Keberadaan tombol Hapus pada versi lama perlu ditinjau bersama relasi historis bila kelak menjadi tugas.

Pengguna dapat memfilter kategori Pupuk, status Aktif, dan kondisi Menipis secara bersamaan. Pengguna juga dapat memeriksa barang Nonaktif yang masih memiliki stok. Pendaftaran produk membuat identitas produk. Admin mencatat jumlah fisik yang diterima melalui Barang Masuk.

### 5.3 Barang Masuk

| Bagian | Rancangan |
|---|---|
| Informasi penerimaan | Nomor dokumen, tanggal, dan petugas. Pada snapshot lama nomor dan petugas baca saja. Ikuti sumber nomor dan identitas sesi di proyek. |
| Tambah item | Produk terdaftar, satuan, stok saat ini jika tersedia, jumlah diterima, harga beli per unit, dan Tambahkan. |
| Rincian | Kode, nama, satuan bila tersedia, jumlah, harga beli, subtotal, dan Keluarkan. |
| Penyelesaian | Total penerimaan dalam rupiah, Batal, dan Simpan Penerimaan. |
| Riwayat | Daftar penerimaan yang sudah tersimpan dan akses detail sesuai hak. |

Admin membuka penerimaan → memilih produk → memasukkan jumlah dan harga beli → meninjau rincian → menyimpan. Gunakan TextBox `txtHargaBeliMasuk` untuk harga beli. Pertahankan pengaturan input jumlah yang berlaku, termasuk `nudJumlahMasuk` jika masih digunakan. Keluarkan menghapus item dari rancangan penerimaan. Identitas produk dan riwayat tersimpan tetap utuh.

Saat backend dikerjakan, subtotal adalah jumlah diterima × harga beli per unit dan total menjumlahkan subtotal. Validasi jumlah positif, harga yang sah, dan produk yang layak diterima. Simpan header, detail, dan penambahan stok sebagai satu operasi konsisten. Jika penyimpanan gagal, rancangan masih dapat diperbaiki atau dicoba lagi tanpa menambah stok dua kali. Aturan produk Nonaktif pada penerimaan, penomoran, dan penggabungan item yang sama perlu dicocokkan dengan proyek.

## 6. Kasir — rancangan produk

### 6.1 Penjualan

| Bagian | Isi |
|---|---|
| Informasi transaksi | Nomor bila tersedia, waktu, dan petugas dari sesi. |
| Pencarian produk | Kode/nama, harga jual, satuan, dan ketersediaan yang diperlukan untuk memilih barang. |
| Keranjang | Produk, jumlah, harga jual per unit, subtotal, tindakan ubah jumlah atau keluarkan baris. |
| Ringkasan | Total yang harus dibayar dan input pembayaran sesuai metode yang didukung proyek. |
| Tindakan | Batal transaksi yang belum tersimpan dan Simpan Penjualan. |
| Hasil | Nomor transaksi tersimpan dan akses rincian. Gunakan struk apabila fitur dan formatnya tersedia atau diminta. |

1. Kasir membuka Penjualan dan mencari produk.
2. Kasir memilih produk yang dapat dijual dan memasukkan jumlah positif. Rancangan awal membatasi penjualan pada barang Aktif dengan stok cukup.
3. Kasir memeriksa keranjang. Pengubahan jumlah dan pengeluaran baris berlaku pada rancangan tersebut. UI memperlihatkan subtotal per baris dan total.
4. Jika alur tunai tersedia, masukkan nominal diterima. Pembayaran kurang memerlukan perbaikan input. Kembalian berasal dari selisih nominal diterima dan total.
5. Saat pengguna menyimpan, periksa ulang ketersediaan di sumber data karena stok dapat berubah sejak barang dipilih. Cegah penyimpanan ganda dan tampilkan hasil berdasarkan status commit.
6. Penyimpanan berhasil menghasilkan satu penjualan tersimpan, rincian penjualan, dan pengurangan stok yang sesuai. Tampilkan nomor transaksi sebagai rujukan.
7. Jika gagal, tampilkan alasan yang dapat ditindaklanjuti dan pertahankan rancangan sejauh bisa. Jika hasil commit belum diketahui, cek status transaksi sebelum mengulang.

Harga jual pada transaksi berasal dari aturan yang berlaku ketika transaksi disahkan. Simpan nilai historis pada rincian sesuai model data yang berlaku, sehingga laporan lama tetap akurat setelah harga katalog berubah. Kemampuan override harga, diskon, pajak, pembayaran digital, dan pembayaran gabungan memerlukan keputusan tersendiri.

### 6.2 Riwayat Penjualan

Daftar memuat nomor transaksi, tanggal/waktu, petugas jika otorisasi mengizinkan, dan total. Pencarian nomor, filter tanggal, dan detail transaksi menjadi usulan dasar. Detail memperlihatkan item, jumlah, harga saat transaksi, subtotal, total, dan informasi pembayaran yang memang disimpan.

Cakupan riwayat kasir perlu diverifikasi. Rekomendasi pembatasan awal adalah transaksi miliknya sendiri. Akses lintas kasir ditentukan oleh otorisasi proyek. Keranjang yang masih dirancang terpisah dari penjualan tersimpan. Retur, void, dan koreksi transaksi mempunyai alur dan hak akses tersendiri jika dibutuhkan.

### 6.3 Keadaan yang perlu ditangani

| Keadaan | Respons |
|---|---|
| Kode/nama tidak ditemukan | Beri umpan balik dan pertahankan keranjang. |
| Barang Nonaktif atau habis | Tampilkan keterangan kelayakan dan cegah penambahan pada rancangan awal. |
| Jumlah melebihi stok | Tampilkan jumlah tersedia dalam satuan yang tepat dan minta koreksi. |
| Stok berubah sebelum simpan | Periksa ulang di backend dan pertahankan transaksi dalam keadaan konsisten. |
| Klik Simpan berulang | Satu penjualan menghasilkan satu pencatatan serta satu perubahan stok. |
| Batal sebelum simpan | Keranjang ditutup sesuai pola UI. Persediaan tetap utuh. |
| Putus koneksi saat simpan | Periksa hasil commit aktual sebelum mencoba lagi. |

## 7. Owner — rancangan produk

### 7.1 Dashboard Owner

Owner membuka ringkasan periode, melihat nominal penjualan tercatat, jumlah transaksi tersimpan, dan barang aktif yang membutuhkan restok. Sediakan akses ke Laporan Penjualan serta Laporan Persediaan untuk memeriksa rincian. Periode default mengikuti kebutuhan atau implementasi yang tersedia. Perlihatkan periode aktif dekat angka ringkasan agar perbandingan antarperiode jelas.

Nilai penjualan diturunkan dari transaksi yang termasuk definisi laporan, dalam rupiah. Periode tanpa transaksi yang berhasil dimuat dapat menampilkan nol. Kegagalan muat dan sumber yang belum terhubung diberi keadaan masing-masing. Metrik laba menunggu dasar harga pokok yang disepakati. Harga beli terakhir saja belum memberikan nilai laba historis.

### 7.2 Laporan Penjualan

| Area | Rancangan |
|---|---|
| Filter | Rentang tanggal mulai–akhir. Filter kasir dapat dipakai bila data/hak akses mendukung. |
| Ringkasan | Jumlah transaksi dan nominal penjualan tercatat untuk filter aktif. |
| Tabel | Nomor transaksi, tanggal/waktu, kasir, total, dan akses detail. |
| Detail | Produk, jumlah, satuan jika tersedia, harga jual saat transaksi, subtotal, dan total. |
| Keadaan kosong atau gagal | Bedakan tidak ada transaksi dalam periode dengan kegagalan membaca data. |

Owner memilih periode → meninjau ringkasan → membuka transaksi untuk menelusuri angka. Gunakan filter yang sama untuk angka ringkasan dan tabel. Saat laporan memakai pagination, total periode tetap merepresentasikan semua hasil filter. Total dihitung satu kali per transaksi meskipun transaksi memiliki banyak detail. Penyertaan transaksi batal atau retur mengikuti status dan kebijakan yang benar-benar ada.

### 7.3 Laporan Persediaan

Tampilkan keadaan stok pada waktu pemuatan. Gunakan kolom kode, nama, kategori, satuan, stok, kondisi, dan status. Sediakan filter kategori, kondisi, dan status sesuai sumber data. Riwayat penerimaan dapat digunakan sebagai penelusuran bila sudah tersedia dan diizinkan. Tampilan Owner bersifat baca saja. Penyajian persediaan historis per tanggal membutuhkan sumber histori yang memadai jika diminta nanti.

Ekspor, cetak laporan baru, omzet neto, laba, dan analisis barang terlaris termasuk pengembangan lanjutan jika dibutuhkan. Tiap angka memerlukan definisi dan sumber yang dapat diperiksa.

## 8. Alur antarperan dan konsistensi data

```mermaid
flowchart LR
  A["Admin mendaftarkan barang"] --> B["Admin menyimpan penerimaan"]
  B --> C["Stok tersedia untuk penjualan"]
  C --> D["Kasir menyimpan penjualan"]
  D --> E["Owner membaca laporan"]
```

Contoh uji menggunakan satuan yang sama. Admin mendaftarkan satu jenis pupuk. Setelah penerimaan 20 karung berhasil disimpan, stok bertambah 20. Kasir menjual 3 karung dengan stok yang mencukupi. Jika stok sebelum penerimaan adalah 0, stok menjadi 17 setelah penjualan tersimpan. Laporan menampilkan satu transaksi dengan tiga karung pada rincian, menggunakan harga saat transaksi. Perubahan nama atau harga katalog setelahnya tidak mengubah total penjualan historis.

### Aturan bersama

| Aturan | Dampak di aplikasi |
|---|---|
| Status produk terpisah dari kondisi stok | Produk Nonaktif dengan stok 7 tetap menunjukkan Nonaktif, 7, dan Menipis di Data Barang. |
| Tersedia >10, Menipis >0 sampai 10, Habis =0 | Kondisi ditampilkan pada data stok yang diketahui. Dashboard restok menyaring barang Aktif. |
| Nilai tidak diketahui | Gunakan tanda —. Nilai 0 menunjukkan hasil yang diketahui nol. |
| Satuan melekat pada barang dan jumlah | Pisahkan karung, kilogram, botol, dan satuan lain saat menjelaskan jumlah. |
| Penerimaan dan penjualan berpengaruh setelah penyimpanan berhasil | Hindari mutasi stok ketika pengguna sekadar menambah item ke daftar rancangan. |
| Harga historis mengikuti transaksi | Harga beli dan jual pada dokumen lama harus tetap dapat ditelusuri setelah katalog berubah. |
| Data status lama dan stok negatif | Tinjau arti nilai pada skema aktual. Hindari perbaikan, pembulatan, atau reklasifikasi diam-diam. |
| Refresh bersumber dari keadaan tersimpan | Setelah operasi berhasil, baca keadaan terbaru sesuai mekanisme proyek. Transaksi yang belum tersimpan tetap berada di UI pembuatnya. |

### Data konseptual

| Entitas | Informasi dan relasi |
|---|---|
| Pengguna | ID, username, peran, dan status akun jika tersedia. Identitas petugas merujuk sesi yang sah. |
| Barang | ID/kode stabil, nama, kategori, satuan, harga jual, status, dan sumber nilai stok. |
| Penerimaan | ID/nomor, waktu/tanggal, petugas, dan total dokumen. Memiliki satu atau beberapa detail. |
| Detail penerimaan | Referensi dokumen/barang, jumlah, satuan sesuai model, harga beli, dan subtotal. |
| Penjualan | ID/nomor, waktu, kasir, total, dan informasi pembayaran yang didukung model. Memiliki satu atau beberapa detail. |
| Detail penjualan | Referensi transaksi/barang, jumlah, satuan sesuai model, harga jual saat transaksi, dan subtotal. |
| Laporan | Proyeksi data transaksi dan persediaan sesuai periode, status, dan hak pengguna. |

Verifikasi tabel/kolom fisik, provider, hak akses, dan versi framework di source dan skema. Saat backend masuk scope, gunakan parameter untuk input database, tipe nilai uang yang sesuai, validasi di titik eksekusi, dan transaksi atomik untuk operasi yang menggabungkan header, detail, dan stok. Periksa mekanisme konkurensi proyek agar dua penjualan terhadap persediaan yang sama tidak menghasilkan stok negatif. Jaga konfigurasi dan kredensial sesuai mekanisme proyek.

## 9. Desain dan kualitas antarmuka

- Gunakan Bahasa Indonesia, Segoe UI, sidebar hijau AgriMart, dan tabel yang mudah dibaca. Acuan sidebar RGB(23,82,44), latar konten RGB(247,250,247).
- Gunakan ikon gambar dari resource proyek. Sidebar memakai area klik dan hover yang menyatu antara ikon, tulisan, dan latar. Teks status tetap terlihat bersama warna.
- Header, menu terpilih, dan panel yang terlihat harus konsisten. Tombol Kembali dan Batal memiliki tujuan jelas. Pertahankan masukan pengguna saat terjadi kegagalan yang masih bisa diperbaiki.
- Gunakan kontrol native dan tata letak yang masih dapat dipelihara di Windows Forms Designer. Periksa form pada ukuran normal dan minimum serta DPI yang tersedia.
- Bedakan halaman tanpa data, filter tanpa hasil, sumber belum terhubung, dan kesalahan baca. Pakai data uji terisolasi untuk demonstrasi.
- Jika diminta kode lengkap dalam textbox, sertakan seluruh isi file yang dimaksud. Beri urutan dan batas sambungan jika perlu beberapa blok.

## 10. Kriteria penerimaan

Kriteria fungsional berikut berlaku ketika modul terkait dikerjakan. Untuk tugas desain, uji interaksi yang diizinkan dan catat integrasi yang masih menunggu.

| ID | Alur | Bukti penerimaan |
|---|---|---|
| LOG-01 | Login valid pada tiap peran | Masing-masing akun masuk ke ruang kerja yang sesuai. |
| LOG-02 | Kredensial salah/peran tak dikenal | Akses ditolak dan UI tetap dapat digunakan untuk mencoba kembali. |
| LOG-03 | Keluar | Sesi lama berakhir. Login berikutnya membuka ruang kerja yang sesuai haknya. |
| ADM-01 | Buka Data Barang | Tabel dan filter tampil dahulu, termasuk stok, satuan, harga, serta dua jenis status. |
| ADM-02 | Cari dan filter | Kategori + Aktif + Menipis memberi irisan yang sesuai bila binding tersedia. Reset mempertahankan data sumber. |
| ADM-03 | Tambah, detail, dan ubah | Mode jelas. Stok dan harga beli terakhir baca saja. Batal menjaga nilai yang telah tersimpan. |
| ADM-04 | Dashboard | Empat kartu, dua tab, dan riwayat. Barang Nonaktif terpisah dari peringatan restok aktif. |
| ADM-05 | Simpan penerimaan | Dokumen, detail, dan kenaikan stok sesuai. Kegagalan tidak meninggalkan perubahan parsial. |
| KAS-01 | Produk layak jual dan stok cukup | Keranjang serta total sesuai produk, harga dan jumlah terpilih. |
| KAS-02 | Stok kurang/berubah saat simpan | Transaksi tidak menghasilkan stok negatif atau catatan parsial. |
| KAS-03 | Penjualan sukses/klik berulang | Satu transaksi tercatat dan stok berkurang satu kali. |
| KAS-04 | Riwayat kasir | Akses hanya untuk cakupan yang diizinkan. Detail tetap benar setelah harga katalog berubah. |
| OWN-01 | Laporan periode | Ringkasan dan detail memakai filter sama. Satu transaksi dengan banyak barang dihitung sekali. |
| OWN-02 | Persediaan | Owner bisa memeriksa jumlah, satuan, kondisi, dan status tanpa alur mutasi. |
| OWN-03 | Periode kosong atau gagal baca | UI menampilkan keadaan yang benar dan tidak memberi angka palsu. |
| INT-01 | Admin menerima, Kasir menjual, Owner melihat | Stok akhir dan laporan sejalan dengan transaksi yang tersimpan. |
| INT-02 | Uji hak akses | Aksi sensitif hanya berjalan untuk akun yang memiliki izin. |
| UI-01 | Verifikasi WinForms | Build, Designer, dan runtime diperiksa terpisah. Keterbatasan ditulis sesuai bukti. |

## 11. Urutan pengembangan dan keputusan terbuka

Jika agen menerima tugas Data Barang yang sudah disepakati, mulai dari layout dan interaksi yang didukung source. Jika pengguna meminta alur menyeluruh, samakan kontrak login/sesi dan barang, lanjutkan penerimaan serta penjualan, lalu bangun laporan dari data tersimpan dan uji satu skenario lintas peran. Sesuaikan urutan dengan kode yang sudah tersedia dan tugas yang diberikan.

| Keputusan yang masih terbuka | Cara menindaklanjuti |
|---|---|
| Nama form, framework, skema, dan otorisasi aktual | Baca proyek dan konfigurasi yang relevan. |
| Pilihan peran pada login, status akun, dan pemetaan akses | Cocokkan dengan alur yang terpasang dan ketentuan proyek. |
| Metode bayar, cakupan riwayat kasir, penomoran, dan struk | Pertahankan pola existing dan minta keputusan jika perubahan memengaruhi tugas. |
| Hak Owner untuk harga beli, format laporan, periode awal, dan ekspor | Verifikasi sumber/otorisasi. Gunakan rekomendasi hanya sampai kebijakan dipilih. |
| Retur, transaksi batal, perubahan harga, stok pecahan, dan konversi satuan | Definisikan bersama saat termasuk pekerjaan. |
| Hapus barang dengan histori, penerimaan barang Nonaktif, dan koreksi stok | Periksa konsekuensi bisnis serta relasi data sebelum memberi aksi. |
| Migrasi menu Data Stok lama dan perbaikan shortcut dashboard | Kerjakan sebagai perubahan menu saat diminta. Validasi Designer dan runtime secara terpisah. |

Dokumen lama dan skill tetap membantu menelusuri keputusan serta teknis WinForms. Gunakan PRD ini untuk susunan produk terbaru dan AGENTS.md untuk prosedur kerja. Catat perubahan kebutuhan bersama tugas yang memicunya agar konteks Admin, Kasir, dan Owner tetap selaras.

## 12. Spesifikasi alur dan keadaan per halaman

Bagian Kasir dan Owner di bawah adalah rancangan pengembangan. Cocokkan detail metode bayar, akses, penanggalan, dan fitur laporan dengan proyek. Jika ada perbedaan kebijakan, gunakan keputusan pengguna dan sumber yang relevan sebelum mengubah operasi bisnis. Alur dasar di bagian ini dapat digunakan untuk merancang tampilan dan menyiapkan contoh uji terisolasi.

### 12.1 Login, sesi, dan pembukaan form

**Prasyarat.** Pengguna berada di form Masuk. Aplikasi memakai sumber autentikasi dan cara menentukan peran yang tersedia. Akun dan peran aktual diverifikasi apabila pekerjaan menyentuh akses.

| Langkah atau keadaan | Perilaku | Bukti yang dicari |
|---|---|---|
| Form dibuka | Password tersamar. Fokus dan urutan keyboard mengikuti username, password, serta aksi masuk. | Isi password tidak terbuka saat awal. |
| Field wajib kosong | Tunjukkan input yang perlu diperbaiki. | Ruang kerja belum dibuka. |
| Sedang verifikasi | Satu upaya masuk diproses. Cegah rangkaian klik yang membuka dua ruang kerja. | Satu sesi hasil autentikasi. |
| Kredensial salah | Beri pesan kegagalan yang dapat dipahami. Pengguna dapat mencoba lagi. | Halaman peran tetap tertutup. |
| Sumber autentikasi gagal | Nyatakan proses masuk belum dapat diselesaikan. | Kesalahan akses data dibedakan dari hasil verifikasi kredensial. |
| Peran sah | Buka ruang kerja Login → Admin, Kasir, atau Owner sesuai otorisasi. | Peran UI sesuai hasil verifikasi. |
| Pilihan peran tidak cocok | Jika proyek memiliki pilihan peran, arahkan pengguna memperbaiki pilihan. | Pengguna tidak dialihkan ke peran lain secara otomatis. |
| Keluar | Jika ada input belum tersimpan, ikuti pola konfirmasi pembuangan. Akhiri sesi dan kembali ke Masuk. | Akun baru mendapat keadaan awal dan aksesnya sendiri. |

Identitas petugas pada penerimaan atau penjualan harus terkait sesi sesuai implementasi. Saat mengganti akun, periksa menu, aksi, dan daftar yang terbatas izin. Pemeriksaan akses juga berlaku pada saat aksi dijalankan. Perubahan password, registrasi, dan pemulihan akun mengikuti tugas autentikasi yang terpisah.

### 12.2 Admin Dashboard

1. Admin membuka Dashboard dan meninjau jumlah Barang Aktif, Stok Menipis, Stok Habis, serta Barang Nonaktif. Angka mewakili jumlah jenis barang dalam seluruh kelompok yang sesuai, walaupun tabel hanya menampilkan satu halaman.
2. Tab Perlu Restok mendahulukan barang aktif habis, kemudian barang aktif menipis dari persediaan terendah. Admin dapat membuka produk atau daftar terkait untuk menelusuri angka. Setelah migrasi menu, tujuan ini adalah Data Barang dengan konteks produk atau filter.
3. Tab Barang Nonaktif menampilkan produk nonaktif dan sisanya. Produk dengan stok tersisa diprioritaskan. Aksi menuju identitas produk yang dipilih.
4. Riwayat terbaru memakai satu baris per dokumen penerimaan. Bila dua dokumen menggunakan tanggal sama, pakai pengurut tambahan yang tersedia agar daftar konsisten. Rincian memakai identitas dokumen yang tersimpan.
5. Nilai yang belum tersedia ditampilkan sebagai —. Jika proses membaca data gagal, pengguna melihat keadaan gagal muat dan dapat mencoba ulang sesuai pola halaman.

Kartu Aktif mencakup barang aktif yang habis dan menipis. Angka keempat kartu memiliki kelompok yang berbeda sehingga penjumlahannya tidak memberikan total produk. Stok 0 pada produk nonaktif termasuk kelompok Nonaktif. Pembeda ini perlu terlihat jelas di tabel dan pada skenario uji.

### 12.3 Admin Data Barang

| Keadaan | Masukan atau tindakan | Hasil dan langkah berikutnya |
|---|---|---|
| Daftar awal | Buka Data Barang | Tampilkan filter, tabel, dan Daftarkan Barang Baru. |
| Cari/filter | Masukkan kode atau nama, lalu pilih kategori, status, atau kondisi | Ambil produk yang memenuhi pencarian dan semua filter aktif. Pertahankan nol awal kode. |
| Reset | Klik Reset Filter | Kosongkan pencarian dan kembalikan filter ke Semua. Data sumber tetap sama. |
| Buka detail | Pilih tindakan Detail pada produk | Perlihatkan identitas, stok, satuan, kondisi, status, dan harga secara baca saja. |
| Daftar barang baru | Klik Daftarkan Barang Baru | Buka editor mode tambah dengan nilai awal sesuai desain dan aturan proyek. |
| Ubah barang | Pilih tindakan Ubah pada produk | Buka editor mode ubah dan isi field dari produk yang benar. |
| Simpan berhasil | Gunakan handler yang sah dan verifikasi hasilnya | Tampilkan hasil tersimpan dan perbarui daftar. Jika item tidak lagi cocok dengan filter, filter tetap menjelaskan isi daftar. |
| Batal atau simpan gagal | Batal menutup edit. Kegagalan simpan memberi alasan. | Pertahankan nilai tersimpan. Saat gagal, pertahankan input lokal yang masih dapat diperbaiki. |
| Katalog kosong atau hasil filter kosong | Tampilkan pesan sesuai data yang berhasil dibaca | Daftarkan Barang Baru untuk katalog kosong atau Reset Filter untuk hasil filter kosong. |

Field editor adalah kode, nama, kategori, satuan, harga jual, dan status. Harga jual memakai TextBox. Stok dan harga beli terakhir tetap informasi baca saja. Pendaftaran barang diikuti penerimaan jika admin ingin mencatat barang fisik. Penonaktifan mempertahankan identitas, stok, dan riwayat. Jika pengguna baru saja mengurutkan atau memfilter tabel, aksi detail/ubah tetap mengarah ke produk semula berdasarkan identitas stabil.

**Contoh penerimaan UI.** Produk Nonaktif dengan stok 7 tetap muncul saat filter status Semua. Filter Nonaktif + Menipis dapat menemukan produk tersebut. Pada dashboard, barang yang sama hanya termasuk kelompok Nonaktif. Saat data belum terhubung, uji pembukaan daftar, detail, editor, dan Batal sesuai data uji yang tersedia lalu laporkan batas integrasinya.

### 12.4 Admin Barang Masuk

1. Admin mulai dari rancangan penerimaan. Nomor, tanggal, dan petugas diisi atau dibaca sesuai mekanisme proyek. Identitas petugas yang mengikuti sesi tetap konsisten.
2. Admin memilih barang terdaftar, melihat satuannya, memasukkan jumlah diterima dan harga beli per unit, lalu menambahkan baris. Bila barang belum terdaftar, alur pendaftarannya berada di Data Barang.
3. Rincian memuat barang, jumlah, harga beli satuan, dan subtotal. Keluarkan baris menghitung ulang total rancangan.
4. Sebelum menyimpan, periksa ada item yang sah, jumlah positif, dan nilai harga sesuai aturan. Jika backend termasuk tugas, verifikasi ulang produk dan izin petugas saat operasi dimulai.
5. Penyimpanan berhasil menampilkan nomor atau referensi dokumen. Penerimaan baru dapat ditelusuri di riwayat. Stok dan harga beli terakhir diperbarui dari hasil yang benar-benar tersimpan.
6. Batal membuang rancangan sesuai pola proyek. Gagal sebelum komit mempertahankan input yang masih dapat diperbaiki. Jika hasil komit tidak diketahui, periksa dokumen sebelum mencoba lagi.

Harga beli terakhir menunjuk baris penerimaan yang sah untuk barang tersebut. Aturan tanggal mundur, penerimaan dengan tanggal sama, produk Nonaktif, dan penggabungan item sejenis diperiksa pada implementasi. Harga beli tetap menggunakan TextBox yang kompatibel dengan form existing.

### 12.5 Kasir Penjualan

| Langkah | Informasi dan aksi | Hasil yang diharapkan |
|---|---|---|
| Mulai transaksi | Buka penjualan dengan keranjang kosong. Tampilkan petugas sesi. | Sesi yang berizin melakukan pencatatan. |
| Cari produk | Cari berdasarkan kode atau nama. Lihat satuan, harga jual, dan ketersediaan yang dibutuhkan. | Produk dapat dipilih sesuai kebijakan kelayakan penjualan. |
| Isi jumlah | Masukkan jumlah positif, tambah ke keranjang, atau ubah baris | Total jumlah produk di seluruh keranjang diperiksa terhadap stok yang diketahui. |
| Tinjau | Periksa setiap subtotal, total, dan metode bayar yang tersedia | Kasir dapat mengeluarkan baris, membetulkan jumlah, atau melanjutkan. |
| Bayar | Jalankan alur metode existing | Bila tunai, nominal kurang memerlukan koreksi. Pas menghasilkan kembalian nol. Lebih menghasilkan kembalian sebesar selisih. |
| Simpan | Validasi ulang peran, status, jumlah, harga yang berlaku, dan stok pada saat operasi backend | Satu transaksi tersimpan lengkap dan stok berkurang sesuai rincian. |
| Hasil | Perlihatkan nomor transaksi dan akses riwayat | Kasir dapat menelusuri transaksi yang sama. |
| Batal/gagal | Tutup rancangan bila dibatalkan atau beri umpan balik bila gagal | Persediaan mengikuti komit aktual. Rancangan yang gagal dapat diperbaiki sejauh mungkin. |

Penyimpanan perlu melindungi stok saat dua kasir menjual barang sama. Periksa jumlah gabungan produk dalam satu transaksi bila produk muncul pada beberapa baris. Cegah klik Simpan ganda dan periksa status simpan saat koneksi terputus setelah permintaan dikirim. Jika stok atau harga berubah sebelum pengesahan, gunakan kebijakan existing dan tampilkan nilai yang perlu ditinjau pengguna. Harga jual historis terikat pada transaksi yang sudah tersimpan.

Subtotal baris berasal dari jumlah × harga jual per unit. Total mengikuti subtotal dan penyesuaian yang memang didukung. Tetapkan waktu penguncian harga, metode pembayaran, pembulatan, diskon, pajak, dan hak override berdasarkan keputusan proyek. Saat metode tertentu belum ada, spesifikasinya tetap usulan.

### 12.6 Kasir Riwayat Penjualan

Kasir memilih riwayat, mencari nomor atau memilih periode bila tersedia, lalu membuka detail transaksi sesuai otorisasinya. Detail menampilkan produk, jumlah, harga pada saat transaksi, subtotal, total, dan pembayaran yang benar-benar tercatat. Kembali dari detail mempertahankan filter jika struktur memungkinkan. Membuka detail atau mencetak ulang struk yang tersedia merupakan pembacaan transaksi existing. Aktivitas itu tidak membuat transaksi atau mutasi stok tambahan.

Secara awal usulkan akses kasir ke transaksi miliknya. Verifikasi cakupan historis dan izin sebelum membuka akses lintas kasir. Koreksi transaksi tersimpan, void, dan retur membutuhkan aturan dan persetujuan terpisah sebelum masuk implementasi.

### 12.7 Owner Dashboard

Saat membuka dashboard, Owner melihat periode aktif dan ruang lingkup rekap. Nominal penjualan serta jumlah transaksi mengikuti filter yang dipakai laporan penjualan. Indikator restok berasal dari stok terkini. Beri penanda konteks yang cukup ketika periode penjualan dan waktu stok tampil dalam layar yang sama.

Akses detail dari kartu mengarah ke laporan sumber. Jika kartu menunjukkan nominal penjualan 1–30 November, buka laporan dengan periode yang sama bila navigasinya mendukung. Jika metrik belum terhubung, tunjukkan keadaan data belum tersedia. Pisahkan kegagalan baca dari hasil nol yang sah. Harga beli terakhir tidak dipakai sebagai dasar laba historis tanpa keputusan tentang harga pokok.

### 12.8 Owner Laporan Penjualan

1. Owner membuka laporan dan memilih tanggal mulai dan akhir. Gunakan filter kasir hanya sesuai otorisasi.
2. Tampilkan jumlah transaksi dan nominal penjualan tercatat untuk lingkup yang sama dengan tabel. Jika ada pagination, rekap mengikuti seluruh hasil pemilihan.
3. Tabel menggunakan satu baris per transaksi dan membuka detail berdasarkan identitas transaksi. Tampilkan nomor, waktu, kasir, dan total.
4. Rincian memakai harga historis serta jumlah per barang. Nilai pembayaran diterima dan kembalian dapat ditampilkan jika disimpan. Nilai penjualan mengacu total transaksi dalam definisi laporan.
5. Untuk tanggal awal dan akhir, periksa batas waktu bisnis. Tujuan tampilan adalah menyertakan transaksi yang masih berada pada akhir tanggal yang dipilih. Status batal/retur dimasukkan sesuai kebijakan yang benar-benar berlaku.

Jika transaksi berisi tiga baris item, transaksi itu tetap memberi satu unit pada hitungan transaksi. Jika aplikasi belum menyimpan harga historis atau status yang dibutuhkan, catat dampaknya pada laporan sebelum membangun metrik di atas data yang tidak lengkap.

### 12.9 Owner Laporan Persediaan

Owner melihat stok per produk, satuan, kategori, status, dan kondisi. Laporan menyediakan filter yang sesuai dan menunjukkan kapan stok dibaca. Dari daftar, Owner dapat membuka rincian atau sumber data terkait yang diizinkan. Desain Owner mempertahankan peran baca saja.

Filter tanggal laporan penjualan tidak memundurkan stok ke waktu lampau. Permintaan persediaan historis memerlukan sumber mutasi atau snapshot yang memadai. Barang Nonaktif bersisa stok dapat terlihat melalui filter status. Jumlah berbagai satuan tetap ditampilkan pada cakupannya.

## 13. Kontrak data dan skenario lintas peran

### 13.1 Sumber dan konsumen data

| Informasi yang dipertukarkan | Produsen dan waktu berubah | Konsumen | Keputusan saat ada selisih |
|---|---|---|---|
| Identitas dan status barang | Data Barang setelah ubah berhasil | Penerimaan, Kasir, semua laporan terkait | Gunakan kunci stabil serta nilai sesuai hak dan kebutuhan layar. |
| Harga jual terbaru | Data Barang setelah perubahan harga tersimpan | Rancangan penjualan baru | Ikuti waktu penguncian harga yang telah ditetapkan proyek. |
| Harga beli terakhir | Baris penerimaan sah mengikuti pengurut proyek | Data Barang dan laporan yang berizin | Tampilkan — jika belum dapat ditentukan. |
| Stok saat ini | Hasil operasi penerimaan/penjualan tersimpan dan sumber persediaan existing | Admin, Kasir, Owner | Cek sumber kebenaran sebelum menghitung ulang atau menulis nilai. |
| Rincian dan total penjualan | Penyimpanan transaksi yang sah | Riwayat Kasir, Laporan Owner | Jejak transaksi memakai nilai historis. |
| Identitas petugas dan hak akses | Login dan sesi sah | Semua operasi berdasarkan peran | Cocokkan izin dengan aksi dan data yang diakses. |

Jika proyek menyimpan stok sebagai saldo atau menghitungnya dari mutasi, ikuti mekanisme nyata tersebut. Periksa apakah perubahan stok sudah dilakukan di salah satu lapisan supaya penambahan handler baru tidak menggandakan mutasi. Penerimaan, penjualan, dan laporan memakai satu definisi data yang dapat ditelusuri.

### 13.2 Contoh uji menyeluruh dengan dua satuan

Angka berikut merupakan fixture pengujian. Asumsikan harga tetap, tanpa diskon atau pajak, kedua produk aktif, stok awal nol, dan transaksi masuk periode laporan.

| Langkah | Data uji | Hasil yang dapat diperiksa |
|---|---|---|
| Admin membuat produk | Pupuk satuan karung dan Pestisida satuan botol | Kedua identitas ditemukan pada Data Barang. Pendaftaran tidak membuat dokumen penerimaan. |
| Admin menerima barang | 20 karung × Rp70.000 dan 8 botol × Rp40.000 | Satu dokumen senilai Rp1.720.000. Stok 20 karung dan 8 botol. Harga beli terakhir masing-masing sesuai rincian. |
| Kasir menyusun keranjang | 3 karung × Rp85.000 dan 2 botol × Rp55.000 | Subtotal Rp255.000 dan Rp110.000. Total Rp365.000. Stok tetap seperti sebelum simpan. |
| Kasir menyimpan penjualan | Kedua baris dalam satu transaksi | Stok akhir 17 karung dan 6 botol. Dashboard Admin dapat menghitung satu barang aktif menipis. |
| Owner membuka periode yang sesuai | Satu transaksi dengan dua rincian | Jumlah transaksi 1 dan nominal Rp365.000 jika fixture adalah seluruh data periode. |
| Admin mengubah harga jual produk | Harga katalog pupuk menjadi Rp90.000 | Penjualan historis tetap menggunakan Rp85.000 per karung dan total transaksi tetap Rp365.000. |
| Admin menonaktifkan Pestisida | Produk masih bersisa 6 botol | Data Barang menampilkan Nonaktif dengan 6 botol. Dashboard menampilkan produk itu pada kelompok Nonaktif. |

Ulangi alur dengan simpan penerimaan gagal, stok berubah tepat sebelum kasir menyimpan, dan percobaan simpan ganda. Periksa bahwa jumlah dokumen dan perubahan stok sesuai hasil penyimpanan. Jika sumber data atau akses tak tersedia, catat skenario yang belum dapat diverifikasi.

## 14. Tahapan pengembangan

Tahapan ini adalah urutan dependensi untuk pekerjaan lintas peran. Posisi proyek aktual ditentukan dari bukti kode dan pengujian. Untuk permintaan yang hanya menyentuh satu layar, pakai bagian tahapan yang relevan.

| Tahap | Hasil yang dituju | Syarat sebelum lanjut |
|---|---|---|
| 0. Pemetaan proyek | Form, kontrol, resource, alur navigasi, source data, dan versi framework teridentifikasi | Agen dapat membedakan rancangan PRD dari perilaku yang sudah terbukti. |
| 1. Login dan navigasi peran | Ruang kerja yang sesuai dengan sesi dapat dibuka dan ditutup | Nama form, pemetaan peran, dan cara uji diketahui. |
| 2. Admin Data Barang | Daftar/detail/editor dan pemantauan stok dasar konsisten | Aksi produk menargetkan identitas yang benar. Stok dan harga beli terakhir baca saja. |
| 3. Admin Barang Masuk | Operasi penerimaan dan dampaknya dapat ditelusuri | Stok bersumber dari dokumen sah. Uji kegagalan penyimpanan tersedia ketika backend masuk cakupan. |
| 4. Kasir Penjualan dan riwayat | Penjualan memakai produk/stok yang sama dan menghasilkan transaksi tersimpan | Ketersediaan, harga historis, rollback, serta cakupan akses riwayat terverifikasi sesuai tugas. |
| 5. Dashboard dan laporan | Rekap Admin dan Owner memakai definisi dan data sumber yang jelas | Angka cocok dengan daftar, detail, filter, dan waktu pembacaan yang dipakai. |
| 6. Integrasi dan perapian menu | Jalankan alur lintas peran lalu tinjau navigasi lama sesuai tugas | Shortcut, panel, dan konten cocok. Masalah yang tersisa dicatat bersama bukti. |

Desain dashboard dan laporan dapat dikerjakan lebih awal dengan keadaan data belum terhubung. Pengesahan fungsi angkanya menunggu sumber data dan aturan yang tersedia. Perubahan menu Data Stok lama direncanakan ketika navigasi menjadi bagian pekerjaan. Rincian scope aktif Data Barang tetap dapat diteruskan menggunakan kontrak bagian 5 dan 12.3.

## 15. Verifikasi rinci bagi agen

| Skenario | Cakupan | Bukti yang diharapkan |
|---|---|---|
| LOGIN-KELUAR | Login/sesi | Pilihan sebelumnya dan hak akses lama tidak terbawa ketika akun berbeda masuk. |
| ADMIN-STATUS | Data Barang/Dashboard | Nonaktif stok 7 muncul pada daftar umum dan pada kelompok Nonaktif. Restok dashboard hanya menghitung Aktif. |
| ADMIN-RECEIVE | Barang Masuk | Keluarkan satu baris menghitung ulang draf. Simpan sukses menghasilkan tepat satu dokumen. |
| KASIR-STOK | Penjualan | Stok 3, dua input untuk produk yang sama sejumlah 2 dan 2, ditangani sebagai permintaan total 4. Tidak ada penjualan parsial. |
| KASIR-TUNAI | Penjualan tunai, jika tersedia | Nilai kurang, pas, dan lebih mengikuti aturan pembayaran yang berlaku. |
| OWNER-PERIODE | Laporan | Transaksi pada awal dan akhir periode diperiksa. Filter, detail, dan rekap tetap sejalan. |
| OWNER-MULTIITEM | Laporan | Satu transaksi dua baris dihitung satu kali. Nominal mengikuti total yang tersimpan. |
| LINTAS-PERAN | Integrasi | Stok 20→17 dan 8→6 pada fixture bagian 13.2. Riwayat dan laporan merujuk transaksi yang sama. |
| SIMPAN-GAGAL | Penerimaan/Penjualan | Tidak ada catatan parsial, perubahan stok tersembunyi, atau pesan sukses palsu. |
| BUILD-DESAIN | WinForms | Simpan hasil pemeriksaan struktural, build, pembukaan Designer, dan runtime sebagai bukti terpisah. |

Gunakan kriteria dari bagian 10 bersama skenario yang relevan di atas. Untuk pengujian UI tanpa data, laporkan bahwa keadaan layout dan navigasi yang tersedia telah diperiksa. Untuk backend, pakai lingkungan uji yang mendukung pemulihan. Bukti akhir harus menjelaskan kasus yang benar-benar diperiksa, hasilnya, dan batas akses yang masih perlu diuji.
