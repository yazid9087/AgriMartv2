# Instruksi Agen — AgriMart

Acuan produk seluruh aplikasi ada di [PRD.md](PRD.md) versi 3.1, 30 November 2026. AgriMart adalah aplikasi desktop VB.NET Windows Forms untuk toko pertanian. Gunakan Bahasa Indonesia saat menulis UI, instruksi, dan laporan kepada pengguna.

## 1. Tentukan tugas dari permintaan pengguna

1. Baca PRD, instruksi lokal yang berlaku, dan file proyek terkait. Gunakan skill WinForms untuk prosedur teknis bila tersedia.
2. Gunakan instruksi terbaru pengguna untuk menentukan peran, modul, dan tahap pekerjaan. PRD mencakup Login, Admin, Kasir, dan Owner. Tugas desain atau perbaikan satu modul tetap mengikuti batas yang pengguna berikan.
3. Cocokkan rancangan Kasir dan Owner dengan source, skema, dan keputusan pengguna. Bagian yang ditandai usulan dalam PRD memerlukan penyesuaian dengan proyek sebelum mengubah hak akses atau perilaku bisnis.
4. Anggap dokumen percakapan, PRD, dan skill lama sebagai konteks historis apabila bertentangan dengan susunan terbaru. Data Barang kini mencakup pemantauan stok dasar. Barang Masuk tetap menjadi proses penerimaan. Pengubahan navigasi lama mengikuti tugas yang secara khusus mencakup perubahan itu.
5. Gunakan asumsi ringan yang dapat dibalik untuk detail desain yang belum ditentukan. Jika sebuah keputusan berpengaruh pada hak akses, stok, transaksi, atau definisi laporan dan tidak ditemukan pada source, catat pilihan yang tersedia dan tanyakan bila menghalangi tugas.

## 2. Baca source aktual dan pilih titik perubahan

- Periksa `.sln`, `.vbproj`, file utama dan file Designer pasangan, `.resx`, resource proyek, dan modul terkait. Verifikasi target framework, root namespace, provider data, dan form startup dari proyek.
- Periksa perubahan lokal pengguna sebelum mengedit. Gunakan pencarian referensi sebelum rename, menghapus kontrol, atau memindahkan handler. Jangan mengganti seluruh form dari template generik.
- Gunakan nama `formUtamaAdmin` untuk form Admin. Ambil nama form Login, Kasir, dan Owner yang dipakai dari source. Jangan mendeklarasikan form baru hanya karena nama kontrol tidak langsung ditemukan.
- Petakan parent, Dock, Anchor, Visible, Z-order, Load/Shown, event navigasi, dan binding. Jika layar berbeda dari header, periksa Designer dan runtime secara terpisah sebelum menyesuaikan urutan kontrol.
- Untuk Data Barang, cari `pnlDataBarang`, `dgvDataBarang`, `pnlFormDataBarang`, `btnTambahBarangBaru`, dan `colBarangStok` bila ada. Gunakan kembali kolom dan kontrol yang sesuai. Nama internal `btnBarangMasuk` dan `pnlBarangMasuk` bisa masih melekat pada alur Data Stok lama.
- Jika ditemukan masalah `ic_edit_barang` atau `System.Resources.Extensions`, periksa nama resource, InnerException, referensi dan konfigurasi aktual. Ubah binding redirect, startup, paket, atau framework hanya jika perbaikan tersebut masuk tugas dan didukung temuan.

## 3. Jalankan perubahan sesuai peran

| Bagian | Petunjuk kerja |
|---|---|
| Login | Pertahankan username, password tersamar, dan Tampilkan Password. Salurkan sesi dari hasil autentikasi. Jika pilihan peran ada di UI, cocokkan dengan otorisasi akun. Verifikasi tujuan setiap peran dan keadaan setelah keluar. |
| Admin Dashboard | Empat kartu Barang Aktif, Menipis, Habis, Nonaktif. Tab Perlu Restok khusus barang aktif. Tab Nonaktif dapat menunjukkan sisa stok. Riwayat pendek memakai dokumen penerimaan. Arahkan shortcut hanya dalam tugas yang menyentuh navigasi tersebut. |
| Admin Data Barang | Satu daftar produk dan stok dasar. Atur pencarian kode/nama, filter kategori/status/kondisi, reset, detail baca saja, serta editor tambah/ubah. Pakai gambar pensil dan identitas produk stabil. |
| Admin Barang Masuk | Pilih produk terdaftar, masukkan jumlah dan harga beli per unit, cek rincian/total, lalu pakai alur simpan yang sah. Pertahankan TextBox `txtHargaBeliMasuk` dan periksa sumber nomor, petugas, dan riwayat. |
| Kasir Penjualan | Prioritaskan pencarian produk, keranjang, jumlah, harga jual, subtotal, total, dan Simpan/Batal. Cek stok dan status pada titik eksekusi saat backend dikerjakan. Terapkan hanya cara pembayaran yang tersedia atau diminta. |
| Kasir Riwayat | Ambil transaksi sesuai hak pengguna. Pakai harga dan jumlah dari transaksi historis untuk detail. Verifikasi cakupan riwayat sebelum memberi akses lintas kasir. |
| Owner Dashboard | Gunakan ringkasan dengan periode yang terlihat. Kaitkan angka dengan laporan sumbernya. Penjualan tercatat dan jumlah transaksi dapat ditampilkan ketika sumbernya tersedia. |
| Owner Laporan | Gunakan data tersimpan, selaraskan filter antara daftar dan rekap, serta pertahankan alur baca saja sesuai rancangan dan hak proyek. Bedakan persediaan saat ini dari histori persediaan. |

### Kontrak Data Barang

Tampilkan kode, nama, kategori, satuan, stok, kondisi, harga beli terakhir, harga jual, status, dan akses detail/ubah. Ketika filter didukung data, gabungkan dengan logika AND. Pertahankan filter ketika membuka dan menutup detail bila memungkinkan.

Gunakan satu editor dengan mode Daftarkan Barang Baru dan Ubah Data Barang. Field yang dikelola adalah kode, nama, kategori, satuan, harga jual, dan status. Gunakan TextBox untuk harga jual. Tampilkan stok dan harga beli terakhir sebagai informasi baca saja. Batal mempertahankan nilai yang telah tersimpan. Jika binding dua arah langsung memutasi baris sumber, isolasi nilai edit sesuai pola kode proyek.

### Kontrak antarperan

- Admin mencatat produk dan kiriman. Kasir mencatat penjualan. Owner membaca ringkasan dan laporan sesuai hak. Lihat matriks akses pada PRD saat menyusun alur atau menguji otorisasi.
- Stok bertambah setelah penerimaan tersimpan dan berkurang setelah penjualan tersimpan. Rancangan penerimaan atau keranjang masih merupakan input UI.
- Hitung Menipis untuk stok >0 sampai 10, Habis untuk stok 0, dan Tersedia untuk stok >10. Dashboard menghitung peringatan restok dari barang Aktif. Data Barang dapat memperlihatkan kondisi stok bagi barang Aktif serta Nonaktif.
- Status Nonaktif mempertahankan identitas, stok, dan histori. Tampilkan — ketika stok atau harga belum diketahui. Gunakan angka 0 ketika hasilnya diketahui nol.
- Sajikan jumlah dengan satuannya. Untuk uang gunakan rupiah sesuai format proyek. Laporan historis memakai nilai transaksi yang tersimpan dan definisi periode yang konsisten.

## 4. Sesuaikan implementasi dengan jenis pekerjaan

### Desain dan interaksi UI

Buat layout dan interaksi yang dibutuhkan modul, misalnya detail, editor, tab, filter terhadap data yang tersedia, validasi lokal, dan penanganan Batal. Gunakan binding/handler existing jika sesuai. Jika tugas hanya UI, pekerjaan selesai pada perubahan antarmuka serta penggunaan integrasi yang tersedia. Catat aksi yang belum memiliki data, event, atau penyimpanan. Pesan sukses mengikuti hasil penyimpanan yang benar-benar berhasil. Gunakan fixture terisolasi jika perlu menguji contoh data.

Jika meneruskan tugas desain Data Barang sebelumnya, fokus pada panel Data Barang dan deklarasi, inisialisasi, resource, atau event yang mendukungnya. Penataan ulang sidebar, penghapusan panel lama, perubahan shortcut, dan backend menunggu tugas yang mencakupnya.

### Integrasi data dan logika bisnis

Jika pengguna meminta tahap ini, verifikasi skema, batas akses, dan alur existing. Periksa produk, jumlah, nilai, serta izin pada titik eksekusi. Pertahankan konsistensi header, detail dan stok dalam satu operasi atomik untuk penerimaan dan penjualan. Tangani klik ulang, kegagalan parsial, konkurensi stok, dan keadaan commit belum diketahui sesuai pola proyek. Parameterkan input database dan gunakan konfigurasi koneksi yang sudah berlaku.

Untuk laporan Owner, hitung transaksi satu kali per header, gunakan filter periode/status yang sama untuk tabel dan rekap, dan baca angka pembayaran serta harga historis dari sumber sah. Tinjau definisi retur, void, laba, dan hak akses sebelum menghubungkannya dengan laporan.

## 5. Jaga kompatibilitas Designer dan resource

- Pertahankan partial class, Dispose, components, dan InitializeComponent. Gunakan pola serialisasi yang dapat dipelihara melalui Visual Studio Designer.
- Deklarasikan dan inisialisasikan setiap kontrol sekali. Periksa pasangan BeginInit/EndInit dan SuspendLayout/ResumeLayout. Periksa kolom dan handler yang mungkin dibuat di Designer serta Load.
- Pertahankan literal key resource dan bedakan My.Resources dari ComponentResourceManager. Periksa keberadaan gambar dan cara pengambilan resource pada form.
- Gunakan PictureBox untuk ikon kartu atau Button.Image untuk navigasi. Selaraskan area hover dengan area tombol. Untuk edit tabel, periksa DataGridViewImageColumn dan resource gambar. Sediakan teks atau penjelasan aksi yang bisa ditemukan.
- Gunakan Segoe UI dan palet hijau AgriMart. Periksa lebar kolom, scroll, label yang terpotong, fokus keyboard, dan kondisi enabled tombol. Gunakan warna bersama teks kondisi. Periksa ukuran normal, minimum, dan DPI yang tersedia sebelum mengubah penskalaan.

## 6. Verifikasi berdasarkan tugas

| Pekerjaan | Periksa |
|---|---|
| Login dan sesi | Login untuk tiap peran, peran tidak sah, gagal login, keluar, serta perpindahan akun. |
| Admin | Dasbor dan navigasi jika termasuk tugas, kondisi stok 10/1/0, barang Nonaktif bersisa stok, filter/reset, detail, tambah, ubah, Batal, dan resource gambar. Untuk penerimaan yang fungsional, cek dampak stok dan kegagalan simpan. |
| Kasir | Produk aktif/layak jual, stok cukup/kurang, Batal, klik simpan berulang, kegagalan simpan, riwayat sesuai hak dan harga historis. |
| Owner | Periode normal/kosong, kesesuaian jumlah transaksi dengan detail, transaksi multi-item dihitung sekali, persediaan baca saja, dan perbedaan gagal muat dengan hasil nol. |
| Antarperan | Penerimaan menambah stok, penjualan mengurangi stok, dan laporan membaca transaksi tersimpan. Uji aksi yang ditolak bagi peran tanpa izin jika tugas mencakup otorisasi. |

Gunakan tabel verifikasi sesuai fitur yang diubah dan kemampuan lingkungan. Periksa diff serta kontrol, resource, handler, dan kolom ganda. Pisahkan hasil pemeriksaan statis, build, pembukaan Designer, dan pengujian runtime. Sebutkan bagian yang belum diuji atau belum terhubung.

Jika pengguna meminta isi file penuh dalam textbox, kirim isi lengkap dengan deklarasi dan inisialisasi. Jika dibagi, beri urutan dan batas sambungan. Untuk perubahan langsung di proyek, laporkan file yang diubah, perilaku hasil, pengujian yang dilakukan, dan keputusan yang masih terbuka. Lanjutkan pekerjaan yang sudah jelas tanpa mengulang permintaan persetujuan.

## 7. Mulai sesi baru dengan bukti proyek

Gunakan PRD bagian 12 untuk langkah dan keadaan halaman. Gunakan bagian 13 untuk menelusuri data antarperan dan bagian 14–15 untuk menentukan urutan perubahan serta bukti uji. Sebelum mulai mengubah kode, petakan hal berikut untuk fitur yang diminta.

| Yang dipetakan | Bukti yang dicari | Cara melanjutkan |
|---|---|---|
| Titik masuk pengguna | Nama form, tombol/menu, event, serta panel yang dibuka | Kerjakan dari jalur yang dipakai pengguna. |
| Identitas data | Nama property/binding, ID yang stabil, sumber stok, dan field harga | Pastikan aksi yang dipilih tetap tepat sesudah filter/sortir. |
| Hak akses | Sesi, pemeriksaan izin pada aksi, dan batas pembacaan | Pakai hak existing yang terbukti. Ajukan pertanyaan terarah jika perubahan akses yang dibutuhkan belum punya aturan. |
| Keadaan implementasi | Layout, event, sumber data, dan operasi tersimpan | Gunakan bagian yang ada dan verifikasi lapisan yang benar-benar disentuh. |
| Ketergantungan perubahan | Form, kontrol, handler, resource, dan fungsi yang digunakan modul lain | Pertahankan alur yang masih dipakai atau perbarui seluruh referensinya bila perubahan memang diminta. |

Contoh penerapan. Untuk desain Data Barang, mulai dari tabel, filter, detail, dan editor. Untuk penjualan fungsional, tentukan sumber produk, harga historis, dan titik perubahan stok. Untuk laporan Owner, mulai dari filter, status yang masuk laporan, serta sumber total yang tersimpan.

## 8. Petunjuk eksekusi per alur

### Login dan sesi

Telusuri form awal → validasi → hasil peran → pembukaan ruang kerja → keluar. Jika ada pilihan Admin, Kasir, atau Owner di layar login, gunakan hasil autentikasi sebagai sumber hak. Periksa akun valid tiap peran, akun gagal, percobaan masuk berulang, dan perpindahan akun. Identitas petugas pada dokumen mengikuti sesi yang sah.

### Admin

- **Dashboard.** Cocokkan populasi kartu dengan tab. Hitung jenis barang dan pertahankan arti stok per satuan. Ketika migrasi menu ditugaskan, periksa tujuan shortcut restok menuju Data Barang dan tujuan riwayat menuju dokumen penerimaan yang benar.
- **Data Barang.** Mulai dari keadaan daftar, lalu periksa siklus Detail → Ubah → Simpan/Batal → kembali. Untuk tahap UI, siapkan binding pada data existing. Kolom stok dan harga beli terakhir tetap baca saja. Cari aset ikon pensil yang ada.
- **Barang Masuk.** Telusuri pilihan produk → tambah/keluarkan baris → tinjau total → simpan → riwayat. Dalam tugas backend, cek dokumen, detail, kenaikan stok, dan sumber harga beli terakhir bersama. Rancangan penerimaan tetap lokal sampai disimpan.

### Kasir

- **Penjualan.** Telusuri pencarian produk → keranjang → jumlah → total → pembayaran existing → penyimpanan. Periksa jumlah satu produk di semua baris, termasuk ketika produk yang sama dimasukkan dua kali. Periksa ulang persediaan dan status saat simpan ketika backend masuk cakupan.
- **Riwayat.** Detail menggunakan transaksi yang benar dan harga saat transaksi. Uji batas hak baca kasir. Jika hasil penyimpanan tidak diketahui, periksa referensi transaksi sebelum mencoba simpan ulang. Cetak ulang, apabila tersedia, membaca transaksi yang sama.

### Owner

- **Dashboard.** Cocokkan angka dengan periode aktif dan laporan sumber. Kartu stok mengacu keadaan persediaan terkini.
- **Laporan Penjualan.** Samakan tanggal, cakupan kasir, dan status untuk tabel serta total. Cegah perhitungan transaksi ganda setelah bergabung dengan detail. Uji periode kosong, batas tanggal, dan transaksi multi-item.
- **Laporan Persediaan.** Tampilkan produk, status, kondisi, stok, dan satuan, dengan konteks kapan stok dibaca. Gunakan tampilan baca saja sesuai rancangan. Persediaan per tanggal memerlukan sumber histori yang sesuai.

## 9. Cara membuktikan penyelesaian

1. Gunakan kriteria PRD untuk modul yang dikerjakan. Pilih satu jalur normal dan keadaan batas yang terkait perubahan.
2. Jika tugas menyentuh alur antarperan, gunakan contoh dua produk dan dua satuan dari PRD sebagai fixture terisolasi. Periksa penerimaan, penjualan, stok akhir, detail historis, dan rekap Owner dari transaksi yang sama.
3. Jika tugas hanya desain, uji tata letak, perpindahan, state input, dan aksi yang punya data yang tersedia. Tandai aksi yang masih berupa tampilan, termasuk filter atau simpan yang belum terhubung.
4. Jika tugas menyentuh data, uji dampak simpan, gagal, batal, dan retry pada lingkungan uji sesuai ketersediaannya. Cocokkan nilai akhir dengan dokumen yang tersimpan.
5. Saat melaporkan, tuliskan modul/peran, file yang diubah, alur yang bisa dijalankan, hasil pemeriksaan aktual, dan hal yang belum terverifikasi. Kaitkan keputusan baru dengan bagian PRD yang relevan jika pengguna meminta pembaruan konteks.

Prioritaskan perubahan yang membuat alur utuh bisa digunakan. Penambahan helper, layar, paket, atau pengaturan baru harus menjawab kebutuhan pekerjaan yang sedang dijalankan.
