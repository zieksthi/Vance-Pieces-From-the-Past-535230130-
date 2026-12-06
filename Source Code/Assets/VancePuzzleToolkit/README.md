# Vance Puzzle Toolkit

Untuk Unity 2022.3, Android. Tidak butuh aset tambahan.

Setiap pekerjaan punya tool sendiri di menu **Vance**, jadi Anda tidak perlu mencari-cari di satu jendela besar.

| Menu | Untuk apa |
|---|---|
| **0. Perbaiki Scene** | Membereskan komponen rusak setelah paket diganti |
| **1. Siapkan Scene** | Sekali per scene: pemain, kamera, pengatur permainan |
| **2. Puzzle** | Membuat 7 jenis puzzle |
| **3. Pintu & Kunci** | Pintu, rak geser, penghalang, dan penguncinya |
| **4. Dialog** | Percakapan karakter |
| **5. Item & Catatan** | Benda yang bisa diambil, catatan, gabung item |
| **6. Suara** | Musik latar dan suara langkah kaki |
| **7. Menu & Tampilan** | Menu Utama, Pengaturan, Tentang, Jeda |
| **8. Periksa Alur Permainan** | Memastikan semua puzzle bisa diselesaikan |
| **9. Paket Contoh Proposal** | Semua puzzle proposal, siap dicoba |
| **10. Karakter & Animasi** | Animator jalan dan jongkok |
| **11. Ending & Papan Skor** | GOOD/BAD ending, waktu bermain, papan skor, tombol LEWATI |
| **12. Galeri** | Gambar hadiah yang terbuka setelah tamat |

---

## Yang baru di versi 2.5.0

- **Galeri**: halaman gambar di Menu Utama yang terbuka setelah pemain tamat sekali. Lihat bagian 12.
- Menu baru: **Vance > 12. Galeri**.

## Yang baru di versi 2.4.0

- **Dua ending, GOOD dan BAD**, ditentukan oleh waktu bermain. Lihat bagian 11.
- **Waktu bermain** dicatat untuk seluruh permainan, ikut tersimpan, dan tampil di layar.
- **Papan skor** waktu tercepat di perangkat, dengan tombol PAPAN SKOR di Menu Utama.
- **Tombol LEWATI** untuk percakapan. Lihat bagian 4.
- Menu baru: **Vance > 11. Ending & Papan Skor**.

Save game dari versi 2.3.1 tetap bisa dilanjutkan. Waktu bermainnya dimulai dari 0 karena versi lama belum mencatat waktu.

---

## Pasang ke project

Ekstrak zip, salin folder `VancePuzzleToolkit` ke dalam `Assets/` project Anda. Tunggu Unity selesai compile. Menu **Vance** muncul di bar menu atas.

Ikut sertakan file `VancePuzzleToolkit.meta` yang ada di samping foldernya.

### Cara mengganti ke versi baru

**Timpa isinya, jangan hapus foldernya.** Salin folder baru ke tempat yang sama dan pilih Replace / Ganti saat ditanya.

Kalau folder lama dihapus lebih dulu, Unity menganggap semua script sebagai script baru. Semua komponen yang sudah dipasang di scene berubah jadi **Missing (Mono Script)**, dan pemain, tombol, serta titik tengah layar ikut hilang. Paket ini sekarang membawa file `.meta` sendiri agar hal itu tidak terjadi lagi, tetapi tetap lebih aman menimpa daripada menghapus.

Jangan pernah ada dua folder toolkit sekaligus di dalam `Assets`. Itu membuat seluruh project gagal compile.

### Kalau terlanjur rusak

Buka **Vance > 0. Perbaiki Scene**. Jendela itu memeriksa Console, membersihkan komponen rusak, dan menunjukkan apa yang perlu dipasang ulang.

---

## 1. Siapkan Scene

Buka **Vance > 1. Siapkan Scene**. Jendela ini menunjukkan apa yang sudah dan belum ada.

**Belum punya pemain:** klik **Buat Semuanya Sekaligus**. Anda langsung dapat pemain dengan joystick di kiri layar, usap layar untuk melihat ke segala arah, serta tombol SENTER dan JONGKOK di kanan bawah.

**Sudah punya pemain sendiri:** pilih kamera pemain di Hierarchy, lalu klik **Pasang ke Pemain yang Sudah Ada**. Tambahkan juga 2 baris ini di awal `Update()` script gerak Anda supaya pemain berhenti saat puzzle terbuka:

```csharp
var rt = Vance.PuzzleToolkit.PuzzleRuntime.Instance;
if (rt != null && rt.IsBusy) return;
```

---

## 2. Puzzle

Pilih objek di Hierarchy, lalu klik jenis puzzlenya. Tanpa memilih apa pun, dibuatkan kubus penanda yang bisa Anda ganti modelnya nanti.

| Jenis | Cara main | Puzzle proposal |
|---|---|---|
| **Keypad Kode** | Ketik kode, tekan OK | 5A Brankas, 5C Brankas Loteng |
| **Susun Urutan** | Ketuk dua benda untuk menukar | 3A Rak Buku, 3B Piringan Hitam |
| **Jam** | Putar jarum ke waktu tertentu | 2A Jam Dinding |
| **Radio** | Geser frekuensi sampai tepat | 2B Radio Komunikasi |
| **Sambung Kabel** | Sambung kabel sewarna, 3 tingkat kesulitan | 4A Kotak Sekring |
| **Sirkuit Putar** | Putar potongan kabel sampai lampu menyala | 4A versi sulit |
| **Jigsaw** | Susun kepingan, bisa dilanjut kode | 5B Passkey Pintu Utama |
| **Butuh Item** | Tanpa mini-game, perlu membawa item | 1A Laci, 4B Slot Sekring |

### Keypad huruf
Proposal menyebut mekanik Cipher memakai huruf atau angka. Centang **Izinkan huruf A-Z** di Inspector, lalu isi kode dengan huruf kapital. Keypad otomatis berubah jadi papan huruf.

### Kartu bergambar untuk Susun Urutan
Setiap entri di kolom **Sequence** punya tiga isian:

- **Label** — teks pada kartu. Kalau ada gambar, label jadi keterangan di bawahnya. Label tidak boleh ada yang sama.
- **Image** — sampul buku atau piringan hitam. Seret Sprite ke sini.
- **Color** — warna kartu, dipakai hanya kalau Image dikosongkan.

Jadi untuk 3B Koleksi Piringan Hitam, isi Image dengan gambar sampul tiap album dan Label dengan tahun rilisnya. Pemain menyusun berdasarkan sampulnya, persis seperti di proposal.

Gambar harus bertipe **Sprite (2D and UI)**. Klik file gambarnya, ubah Texture Type di Inspector, lalu Apply.

### Dua jenis puzzle kabel

**Sambung Kabel** — terminal berwarna di kiri dan kanan, pemain menyambungkannya. Kabelnya digambar melengkung dengan sambungan dan bayangan, bukan garis lurus polos. Ada tiga tingkat:

| Tingkat | Perbedaan |
|---|---|
| **Mudah** | Sisi kiri urut, kanan diacak |
| **Sedang** | Kedua sisi diacak |
| **Sulit** | Kedua sisi diacak, harus disambung berurutan dari kabel pertama, dan satu kesalahan melepas semua kabel |

Untuk tingkat Sulit, isi **Wire Labels** dengan nama tiap kabel (Merah, Biru, dan seterusnya) supaya pesan di layar menyebut nama kabel yang seharusnya disambung berikutnya. Urutan yang benar diambil dari urutan warna di kolom Wire Colors, jadi Anda bisa menaruh petunjuk urutan itu di catatan lain.

**Sirkuit Putar** — papan berisi potongan kabel yang diputar satu per satu sampai arus dari sumber listrik sampai ke lampu. Ini yang paling sulit. Jalur yang sudah teraliri listrik menyala kuning, jadi pemain bisa melihat kemajuannya.

Yang bisa diatur: ukuran papan 3 sampai 5, dan jumlah lampu 1 sampai 3. Papan 3x3 cukup mudah, 5x5 butuh waktu lama. Semua ubin selalu terhubung dalam satu jaringan, jadi tidak ada ubin yang percuma, dan papannya diacak ulang setiap kali puzzle dibuka sehingga pemain tidak bisa menghafal jawabannya.

### Tombol PETUNJUK
Isi **Teks petunjuk** atau **Gambar petunjuk** di Inspector puzzle. Tombol PETUNJUK akan muncul di layar puzzle, jadi pemain tidak perlu bolak-balik ke ruangan lain untuk menghafal kode.

---

## 3. Pintu & Kunci

Pilih objek pintu di Hierarchy, pilih cara membukanya, lalu klik **Buat Pintu**.

| Gerakan | Untuk |
|---|---|
| **Swing** | Pintu biasa. Berputar pada engsel. |
| **Slide** | Rak buku yang menggeser, pintu geser, panel rahasia. |
| **Disappear** | Penghalang, papan kayu, puing. |

Untuk Swing, pilih posisi engsel kiri atau kanan. Tool membuat objek engsel otomatis di tepi pintu, jadi pintu berputar seperti pintu sungguhan, bukan berputar di tengah. Anda tidak perlu menyusun hierarchy manual.

### Mengunci pintu
Isi bagian **Syarat** di Inspector pintu:

- **Kunci fisik** — isi "Item yang harus dibawa pemain" dengan item kunci. Centang "Item itu habis setelah dipakai" kalau kuncinya patah setelah dipakai.
- **Terkunci sampai puzzle selesai** — isi "Penanda yang harus sudah ada" dengan penanda dari puzzle itu.
- **Tidak terkunci** — kosongkan keduanya.

Pilihan lain: **Boleh ditutup lagi** (pintu bisa dibuka-tutup), **Menutup sendiri setelah** sekian detik, serta suara membuka, menutup, dan suara saat masih terkunci.

---

## 4. Dialog

Buka **Vance > 4. Dialog**.

1. Klik **Buat Dialog Baru**.
2. Isi nama pembicara dan wajah karakter (opsional, berupa Sprite).
3. Tulis kalimat di kotak bawah, lalu tekan **Tambah Baris**. Ulangi sampai percakapan selesai. Daftar barisnya terlihat di atas, dan tombol x menghapus baris.
4. Pilih objek di Hierarchy, lalu pasang dengan salah satu cara:
   - **Dialog Saat Diajak Bicara** — pemain mendekat lalu menekan tombol.
   - **Dialog Saat Pemain Lewat** — berjalan sendiri saat pemain memasuki area. Kotak tak terlihat dibuat otomatis.

Untuk narasi tanpa nama, tulis tanda minus saja di kolom Pembicara.

Dialog juga bisa memberi item atau penanda setelah selesai. Klik aset dialognya, lalu isi bagian Reward di Inspector. Jadi percakapan bisa menjadi bagian dari rantai puzzle.

### Tombol LEWATI

Selama percakapan masih punya baris berikutnya, tombol **LEWATI** muncul di atas sudut kanan kotak dialog. Sekali ketuk, sisa percakapan langsung selesai. Ini berlaku untuk semua dialog, termasuk prolog dan epilog.

- Baris yang dilewati tetap tercatat di LOG, jadi pemain bisa membacanya lagi.
- Hadiah dari dialog (item, penanda, tujuan baru) tetap diberikan.
- Pada baris terakhir tombolnya tidak muncul, karena mengetuk kotak dialog sudah sama dengan melewatinya.

Tulisan tombol dan tombolnya sendiri diatur di komponen **Puzzle Runtime**, bagian Dialog, atau lewat Vance > 11. Ending & Papan Skor.

---

## 5. Item & Catatan

| Tombol | Fungsi |
|---|---|
| **Item yang Bisa Diambil** | Masuk inventory. Aset itemnya dibuat sekaligus. |
| **Catatan / Petunjuk** | Teks atau gambar yang dibaca di layar, bisa diulang. |
| **Petunjuk Senter** | Coretan yang hanya terlihat saat disorot senter (puzzle 5C). |
| **Buat Resep Gabung** | Item A + item B = item C (puzzle 1B). |

---

## Rantai puzzle

Rantai dibuat lewat dua kolom yang ada di setiap objek: **Syarat** dan **Hadiah**.

**Dengan item**, paling mudah dipahami:
1. Vas → Item yang Bisa Diambil, itemnya "Kunci Laci".
2. Laci → puzzle Butuh Item, Syaratnya "Kunci Laci".

**Dengan penanda**, untuk hal yang bukan benda:
1. Kotak sekring → Hadiah, "Penanda yang diberikan" diisi `listrik_menyala`.
2. Komputer → Syarat, "Penanda yang harus sudah ada" diisi `listrik_menyala`.

Nama penanda bebas, tapi ejaannya harus sama persis. Inspector menampilkan daftar penanda yang sudah ada supaya tidak salah tulis.

**Puzzle terakhir:** centang "INI PUZZLE TERAKHIR" di bagian Hadiah. Tanpa itu permainan tidak punya akhir.

Setelah selesai menyusun, jalankan **Vance > 8. Periksa Alur Permainan**.

---

## 6. Suara

Satu jendela, semuanya tinggal diseret. Tidak perlu membuat daftar lagu sendiri.

Kalau komponen musik dan langkah kaki belum ada, jendela ini menampilkan satu tombol **Siapkan Musik & Suara Langkah**. Tekan sekali, lalu semua kotak isian muncul.

**Musik latar** — empat baris siap pakai: Menu Utama, Dalam Permainan, Basement, dan Loteng. Seret satu file musik ke baris yang Anda mau. Nama lagunya diurus toolkit, jadi Anda tidak perlu mengetik apa pun. Baris yang dikosongkan berarti tidak ada musik di bagian itu.

Untuk ruangan lain, tekan **Buat Area Ganti Musik**, letakkan kotaknya di pintu masuk ruangan, lalu isi nama lagunya (`basement` atau `attic`). Musik otomatis mengecil saat puzzle atau dialog terbuka.

Dari kode, kalau perlu:

```csharp
Vance.PuzzleToolkit.MusicPlayer.I.Play("basement");
```

**Suara langkah kaki** — ada satu kotak lebar. Pilih 3 sampai 5 file sekaligus di Project, lalu seret semuanya ke kotak itu dalam satu kali tarik. Variasi inilah yang membuat langkah tidak terdengar monoton. Di bawahnya ada tiga baris tambahan: jongkok turun, jongkok bangun, dan mendarat.

**Efek suara** — enam baris: ketuk tombol, ambil barang, kunci terbuka, masih terkunci, jawaban salah, dan puzzle selesai. Yang dikosongkan tetap berbunyi memakai nada bawaan toolkit, jadi game Anda tidak pernah bisu.

**Volume** — slider di bagian bawah jendela adalah batas atasnya. Pemain tetap bisa mengatur Volume Utama, Musik, dan Efek Suara sendiri lewat menu Pengaturan, dan pilihannya tersimpan otomatis.

Jongkok memakai tombol JONGKOK di layar. Kalau Anda memakai controller sendiri, sambungkan **On Crouch Changed** ke fungsi jongkok milik Anda. Berlari terdeteksi otomatis dari kecepatan, tidak perlu tombol.

Suara langkah berbeda per jenis lantai masih bisa diatur lewat Tag di komponen **Player Footsteps**, kalau Anda membutuhkannya.

---

## 7. Menu & Tampilan

Satu tombol membuat semuanya:

- **Menu Utama** — judul besar di kolom kiri dengan gambar latar pilihan Anda, lalu MULAI BARU, LANJUTKAN, PAPAN SKOR, GALERI, PENGATURAN, TENTANG, KELUAR. GALERI hanya muncul kalau galeri berisi gambar. Tombol LANJUTKAN mati sendiri kalau belum ada progres.
- **Pengaturan** — Volume Utama, Musik, Efek Suara, Kecerahan, Sensitivitas Kamera. Tersimpan otomatis.
- **Tentang** — teks penjelasan game, bisa digeser naik-turun kalau panjang.
- **Jeda** — tombol bundar berlambang jeda di pojok kanan atas layar, terpisah dari tombol SENTER dan JONGKOK. Tombol itu menghilang sendiri saat dialog atau layar puzzle sedang terbuka.

Latar Menu Utama, Pengaturan, dan Tentang menutup rapat scene 3D di belakangnya, jadi yang terlihat hanya hitam atau gambar latar pilihan Anda. Hanya panel Jeda yang sengaja dibuat tembus pandang, supaya pemain tetap melihat permainannya sedang berhenti.

### Prolog, epilog, dan layar hitam

Prolog dibacakan di atas layar hitam, lalu layar memudar ke permainan setelah baris terakhir. Epilog kebalikannya: layar memudar ke hitam dulu, baru epilog dibacakan, lalu muncul layar GOOD ENDING atau BAD ENDING, layar tulis nama, dan papan skor. Setelah itu permainan kembali ke Menu Utama dengan sendirinya. Lihat bagian 11.

Yang bisa diatur di komponen **Puzzle Runtime**, bagian Layar hitam:

- **Blackout Prologue** — matikan kalau Anda ingin prolog tampil di atas permainan, bukan di atas layar hitam.
- **Fade In Seconds** — lama layar memudar dari hitam ke permainan. Bawaannya 1,6 detik.
- **Fade Out Seconds** — lama layar memudar ke hitam sebelum epilog.
- **Return To Menu On End** — matikan kalau Anda ingin pemain tetap berada di dalam scene setelah tamat.

Tombol LANJUTKAN tidak memutar prolog dan tidak memakai layar hitam, karena pemain sudah pernah menontonnya.

Dari kode, layar hitam bisa dipanggil sendiri untuk pergantian adegan:

```csharp
var rt = Vance.PuzzleToolkit.PuzzleRuntime.Instance;
rt.FadeToBlack(1f, () => rt.FadeFromBlack(1f, null));
```

### Mengubah tampilan dan teks

Semuanya ada di jendela **Vance > 7. Menu & Tampilan**, setelah menu dibuat:

- **Gambar latar** — seret file gambar ke kolom ini. Gambarnya harus bisa disambung (seamless) supaya gerakannya mulus; klik file gambar di Project dan pastikan **Wrap Mode = Repeat**, lalu Apply. Kosongkan kolom ini kalau mau latar polos gelap.
- **Kecerahan latar** — menggelapkan gambar supaya tulisan tetap terbaca.
- **Jumlah ulangan** — berapa kali gambar diulang dari atas ke bawah layar. Makin besar, motifnya makin kecil dan rapat.
- **Kecepatan geser** — latar bergeser pelan selama Menu Utama terbuka. Positif bergerak ke kanan, negatif ke kiri, 0 berarti diam. Ini bukan video, melainkan tekstur yang digeser, jadi hampir tidak membebani HP dan tidak menambah besar ukuran APK.
- **Tombol KELUAR** — bawaannya mati. Nyalakan kalau Anda ingin menampilkannya.
- **Teks pojok bawah** — baris kecil di bawah tombol, misalnya nama dan asal kampus. Bawaannya kosong.
### Halaman Tentang

Susunannya tetap: panah kembali di kiri atas, judul di tengah atas, isi teks di tengah, nama-nama di kiri bawah, logo di kanan bawah. Yang Anda isi sendiri lewat **Vance > 7. Menu & Tampilan**:

- **Judul halaman** — tulisan besar di atas, bawaannya "About".
- **Isi teks di tengah** — penjelasan game. Bisa digeser naik-turun dengan jari kalau panjang. Kalau dikosongkan, teks diambil dari `PuzzleSettings.asset`.
- **Nama-nama di kiri bawah** — satu baris satu orang, misalnya `Developer : Nama` lalu `Dosen Pembimbing 1 : Nama + Gelar`.
- **Logo kanan bawah** — logo GameDev atau logo kampus. Harus bertipe Sprite seperti gambar latar, dan besarnya diatur lewat slider. Rasio gambar tetap terjaga, jadi tidak gepeng.

Judul game dan subjudul tetap di aset `Assets/Puzzles/PuzzleSettings.asset`.

Setelah menu dipasang, permainan tidak langsung mulai saat Play, melainkan menunggu MULAI BARU ditekan. Itu memang seharusnya. Tombol KELUAR hanya berfungsi di build Android, bukan di Editor.

---

## 11. Ending & Papan Skor

Buka **Vance > 11. Ending & Papan Skor**. Semua yang ada di bagian ini diatur dari satu jendela itu.

### Dua ending: GOOD dan BAD

Ending ditentukan oleh waktu bermain. Isi **Batas GOOD ending (menit)**, bawaannya 20 menit.

| Waktu saat puzzle terakhir selesai | Hasil |
|---|---|
| Sama dengan batas atau lebih cepat | **GOOD ending** |
| Lebih lama dari batas | **BAD ending** |

Isi batas dengan 0 kalau tidak mau memakai batas waktu. Pemain akan selalu mendapat GOOD ending.

Setiap ending punya isiannya sendiri:

- **Judul layar penutup** — tulisan besar, misalnya `GOOD ENDING` dan `BAD ENDING`.
- **Epilog** — dialog yang dibacakan setelah layar menghitam. Epilog GOOD adalah kolom Epilogue yang sudah ada sejak versi lama. Kalau epilog BAD dikosongkan, BAD ending memakai epilog GOOD.
- **Teks layar penutup** — kalimat di bawah judul.
- **Lagu** — nama lagu di Music Player yang diputar saat ending itu. Boleh kosong.

Pada BAD ending, layar penutup bisa menuliskan batas waktunya, misalnya "Tamatkan dalam 20 menit untuk melihat GOOD ENDING.", supaya pemain terdorong mencoba lagi. Matikan **Beri tahu batas waktunya** kalau Anda ingin aturannya dirahasiakan.

Urutan setelah puzzle terakhir selesai: dialog hadiah puzzle itu, layar memudar, epilog, layar GOOD/BAD ENDING berisi waktu bermain, layar tulis nama, papan skor, lalu kembali ke Menu Utama.

Dari kode, ending bisa didengar lewat event:

```csharp
var rt = Vance.PuzzleToolkit.PuzzleRuntime.Instance;
rt.EndingReached += good => Debug.Log(good ? "GOOD" : "BAD");
```

Komponen **Puzzle Runtime** juga punya kolom **On Good Ending** dan **On Bad Ending** di Inspector, untuk menyalakan objek atau memanggil fungsi tanpa menulis kode.

### Waktu bermain

Waktu mulai berjalan setelah prolog selesai dan berhenti tepat saat puzzle terakhir selesai. Yang tidak dihitung:

- prolog di atas layar hitam,
- menu jeda,
- waktu saat aplikasi ditinggal ke latar belakang,
- dialog penutup setelah puzzle terakhir.

Dialog di tengah permainan dan layar puzzle tetap dihitung, jadi tombol LEWATI juga berguna untuk mengejar waktu.

Waktu ikut tersimpan di save game. Pemain yang keluar lalu menekan LANJUTKAN meneruskan waktunya, bukan mulai dari nol.

Waktu tampil di pojok kanan atas layar, di sebelah tombol jeda. Warnanya berubah merah setelah melewati batas GOOD ending. Keduanya bisa dimatikan: **Tampilkan waktu di layar** dan **Waktu memerah setelah lewat batas**.

### Papan skor

Game ini offline, jadi papan skornya disimpan di perangkat tempat game dimainkan. Setiap HP punya papan skor sendiri, dan semua orang yang bermain di HP yang sama masuk ke papan yang sama. Papan skor terpisah dari save game, jadi MULAI BARU tidak menghapusnya.

- Setelah layar ending, pemain menulis namanya (maksimal 12 huruf). Kalau dikosongkan, namanya menjadi `PEMAIN`.
- Semua yang tamat masuk papan skor, baik GOOD maupun BAD. Urutannya dari waktu tercepat.
- Papan menampilkan 10 besar: peringkat, nama, waktu, ending, dan tanggal. Baris pemain yang baru tamat disorot. Kalau ia di luar 10 besar, barisnya tetap ditampilkan di paling bawah beserta peringkatnya.
- Di Menu Utama ada tombol **PAPAN SKOR** untuk melihatnya kapan saja.

Menghapus papan skor:

- **Di Editor** — tombol **Hapus semua catatan** di jendela 11. Ingat, papan skor Editor berbeda dengan papan skor di HP.
- **Di HP** — nyalakan **Tombol HAPUS SEMUA di halaman itu**. Tombol itu perlu diketuk dua kali. Bawaannya mati supaya pengunjung pameran tidak bisa menghapus papan skor. Cara lain: Pengaturan HP > Aplikasi > game ini > Hapus data. Cara ini ikut menghapus save game.

Matikan **Tulis nama & papan skor setelah tamat** kalau Anda tidak memakai papan skor. Matikan juga **Tombol PAPAN SKOR di Menu Utama**.

### Mencoba ending tanpa menamatkan game

Tekan Play, lalu MULAI BARU. Di jendela 11, bagian **Coba ending**, tekan **Tamat sekarang: GOOD** atau **Tamat sekarang: BAD**. Permainan langsung tamat dengan ending itu, lengkap dengan epilog, layar nama, dan papan skor. Hasil percobaan ikut masuk papan skor Editor, jadi hapus lewat tombol di atasnya kalau perlu.

Tombol **Isi 5 data contoh** mengisi papan skor Editor dengan lima nama, untuk melihat tampilan tabelnya.

---

## 12. Galeri

Hadiah setelah tamat. Buka **Vance > 12. Galeri**.

Galeri adalah halaman di Menu Utama berisi gambar pilihan Anda, misalnya konsep art, karakter, atau ruangan mansion. Galeri terbuka setelah pemain menamatkan permainan sekali, baik GOOD maupun BAD ending, dan tetap terbuka seterusnya. MULAI BARU tidak menguncinya lagi.

### Mengisi galeri

1. Pastikan setiap gambar bertipe **Sprite (2D and UI)**: klik file gambarnya di Project, ubah Texture Type di Inspector, lalu Apply.
2. Pilih beberapa gambar sekaligus di Project, lalu seret ke kotak **Seret satu atau beberapa gambar ke sini**.
3. Judul terisi otomatis dari nama file, misalnya `konsep_ruang_tamu` menjadi "Konsep Ruang Tamu". Ganti judulnya dan isi **Caption** (keterangan) di daftar di bawahnya kalau perlu.

Urutan di daftar sama dengan urutan di galeri. Tombol **GALERI** baru muncul di Menu Utama setelah ada minimal satu gambar.

### Yang dilihat pemain

- **Sebelum tamat** — tombol bertuliskan GALERI (TERKUNCI). Isinya kotak bertanda tanya sebanyak jumlah gambar, dengan pesan "Tamatkan permainan sekali, GOOD atau BAD ending, untuk membuka galeri." Pemain jadi tahu ada hadiah yang menunggu.
- **Saat tamat pertama kali** — layar GOOD/BAD ENDING menampilkan "BARU: GALERI terbuka di Menu Utama".
- **Setelah terbuka** — gambar kecil 4 x 2 per halaman. Ketuk satu gambar untuk melihatnya besar, lengkap dengan judul dan keterangan, lalu geser ke gambar berikutnya dengan panah kiri dan kanan.

### Untuk demo ke penguji

Sesi uji biasanya terlalu singkat untuk menamatkan permainan. Nyalakan **Buka tanpa harus tamat** supaya galeri langsung terbuka, lalu **matikan lagi sebelum build final**.

Untuk mencoba di Editor, pakai tombol **Buka galeri** dan **Kunci lagi**. Status itu milik Editor saja, tidak ikut ke HP.

---

## Kontrol & Kamera

Layar dibagi dua, seperti game mobile pada umumnya. **Sisi kiri hanya untuk joystick**, dan usapan di sana tidak pernah memutar kamera. **Sisi kanan hanya untuk memutar pandangan**. Lebar pembagiannya diatur lewat **Joystick Area Width** di Mobile Player Controller, bawaannya 42 persen dari lebar layar.

Lingkaran joystick berpindah ke tempat jempol menyentuh, jadi pemain tidak perlu membidik tepat ke lingkarannya. Matikan **Joystick Follows Thumb** kalau Anda ingin lingkarannya tetap diam di satu tempat.

Sentuhan untuk kamera dibaca langsung dari layar, tidak lewat EventSystem Unity, supaya tiap jari punya sesi yang jelas: mulai saat menyentuh, selesai saat diangkat. Mengetuk layar tidak pernah memutar pandangan. Jari harus digeser melewati jarak ambang kecil dulu, baru kamera ikut bergerak, dan jarak ambang itu sendiri tidak ikut diputar. Tombol SENTER, JONGKOK, jeda, dan tombol interaksi juga berada di lapisan yang lebih atas, jadi menekannya tidak menggeser kamera.

**Lock Horizontal Fov sebaiknya dibiarkan mati.** Kalau dinyalakan, pemandangan terasa lebih dekat seperti di-zoom, karena sudut pandang tegaknya menyempit. Pada HP berlayar 20:9, mengunci sudut mendatar 90 derajat membuat sudut tegaknya turun dari 60 menjadi 48 derajat. Nyalakan hanya kalau tampilan di HP terasa melebar seperti lensa fisheye, dan naikkan angkanya sampai terasa pas.

Kamera bebas 360 derajat ke kiri dan kanan, serta mendongak dan menunduk sampai batas yang Anda tentukan. Yang bisa diatur di **Mobile Player Controller**: kepekaan mendatar dan tegak terpisah, batas mendongak dan menunduk, Invert Y, sudut pandang mendatar, dan apakah ikut slider Sensitivitas di menu Pengaturan.

Saat tes di Editor, tahan klik kanan lalu gerakkan mouse. Usap dengan klik kiri juga berfungsi seperti layar sentuh.

---

## 10. Karakter & Animasi

Untuk model karakter yang bisa jalan dan jongkok. Model harus sudah ber-rig **Humanoid** (klik file FBX, tab Rig, Animation Type = Humanoid, Apply).

1. Ambil animasi gratis di **mixamo.com**: Idle, Walking, Running, Crouch Idle, Crouched Walking. Format FBX for Unity.
2. Buka **Vance > 10. Karakter & Animasi**, seret tiap animasi ke kotaknya, isi kolom Pasang ke pemain, lalu tekan tombolnya.
3. Jadikan model sebagai anak dari objek Pemain, geser agar kaki menyentuh lantai.

Karena game ini orang-pertama, komponen Character Animator secara default menyetel model agar hanya menampilkan bayangan.

---

## Build Android

1. File > Build Settings > Android > Switch Platform.
2. Player Settings > Resolution and Presentation: **Landscape Left**.
3. Player Settings > Other Settings: Minimum API Level 24 atau lebih.
4. File musik panjang: Load Type = Streaming, Compression Format = Vorbis. Suara pendek: Decompress On Load.

---

## Kalau ada masalah

| Masalah | Penyebab |
|---|---|
| Pemain, tombol, dan titik tengah hilang semua | Folder lama dihapus lalu disalin ulang, atau ada error merah di Console. Buka Vance > 0. Perbaiki Scene. |
| Inspector menampilkan Missing (Mono Script) | Sama seperti di atas. Bersihkan lewat Vance > 0. Perbaiki Scene, lalu pasang ulang. |
| Tombol interaksi tidak muncul | Kamera belum disiapkan (ulangi langkah 1), atau objek terlalu jauh. |
| Puzzle tidak bisa dibuka padahal syarat sudah ada | Ejaan penanda berbeda. Jalankan Periksa Alur Permainan. |
| Pintu berputar di tengah, bukan di engsel | Pintu dibuat manual. Hapus komponennya, lalu buat ulang lewat Vance > 3. Pintu & Kunci. |
| Objek tidak hilang setelah selesai | Kolom "Matikan objek ini saat selesai" harus diisi objek lain, bukan objek itu sendiri. |
| Tampilan di HP terasa ter-zoom dibanding Game view | Matikan Lock Horizontal Fov di Mobile Player Controller. |
| Kamera meloncat ke arah titik yang diketuk | Pakai versi toolkit terbaru. Pada versi lama, sesi usapan yang tidak tertutup membuat ketukan berikutnya dihitung sebagai lanjutan usapan sebelumnya. |
| Suara langkah tidak terdengar | Clips belum diisi, atau jarak antar langkah terlalu besar. Coba 1.5. |
| Musik tidak berbunyi | Nama di Play On Start harus sama persis dengan Name di daftar Tracks. |
| Permainan tidak mulai saat Play | Normal kalau menu dipasang. Tekan MULAI BARU. |
| Kamera tidak mau menunduk | Pastikan Max Look Down tidak 0, dan usapan dilakukan di luar area joystick. |
| Dialog tidak muncul saat pemain lewat | Objek pemain harus punya tag Player, dan kotaknya harus Is Trigger. |
| Selalu GOOD ending, padahal sudah lewat batas | Batas GOOD ending diisi 0, atau Puzzle Runtime belum memakai aset PuzzleSettings. Buka Vance > 11. Ending & Papan Skor. |
| Papan skor di HP kosong, padahal di Editor ada isinya | Normal. Papan skor tersimpan per perangkat, dan Editor punya papan sendiri. |
| Tombol LEWATI tidak muncul | Percakapan tinggal satu baris (cukup ketuk kotak dialog), atau Show Skip Button dimatikan. |

---

## Catatan

Paket ini belum pernah dikompilasi di Unity oleh pembuatnya, hanya diperiksa sintaksnya. Kalau ada error merah di Console setelah import, kirim teks error-nya.
