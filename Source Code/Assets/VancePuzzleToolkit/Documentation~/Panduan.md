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

### Suara untuk puzzle Radio

Puzzle Radio bisa dimainkan pakai telinga, bukan cuma mata. Di Inspector puzzlenya ada bagian **Radio - suara**, semuanya opsional:

- **Suara desis** — rekaman noise radio. Diputar berulang, dan mengecil saat frekuensi mendekati yang benar.
- **Suara siaran yang dicari** — isi inilah yang membuat puzzlenya berarti: rekaman suara korban, pesan terakhir, atau musik lama. Diputar berulang, dan perlahan menguat saat frekuensi mendekat, jadi pemain bisa memutar tombol sambil menebak dari telinga.
- **Suara sekali saat frekuensi tepat** — bunyi klik atau denting saat siaran terkunci.
- **Volume radio** — batas atasnya. Tetap mengikuti slider Efek Suara di menu Pengaturan.

Pemutarnya dibuat otomatis saat layar puzzle dibuka dan ikut terhapus saat ditutup, jadi Anda tidak perlu menambahkan Audio Source apa pun ke scene. Kalau ketiga kolom suara dikosongkan, puzzlenya berjalan seperti sebelumnya: dibaca dari batang SINYAL di layar.

Kalau cuma satu kolom yang diisi, yang ada saja yang dipakai. Mengisi **suara siaran** saja sudah cukup untuk membuat puzzlenya jauh lebih hidup.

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

Semua suara permainan ada di **satu** aset: **Audio Bank**. Buka **Vance > 6. Suara**, tekan **Buat Audio Bank** sekali, lalu seret semua file Anda ke kotak-kotaknya — musik, efek suara, pintu, langkah kaki, radio, dan suara ruangan, semuanya di satu layar.

Asetnya dibuat di `Assets/Puzzles/Resources/VanceAudioBank.asset`. **Jangan dipindahkan keluar dari folder Resources**: di situlah permainan mencarinya saat berjalan di HP. Tidak perlu diseret ke komponen mana pun; semua objek menemukannya sendiri.

Aturannya satu kalimat: **kolom suara di sebuah objek selalu menang, dan bank hanya dipakai untuk yang dikosongkan.** Jadi Anda cukup mengisi bank sekali, lalu kalau ada satu pintu besi di basement yang bunyinya harus beda, isi kolom suara di pintu itu saja — pintu lain tidak ikut berubah. Begitu juga satu puzzle radio yang siarannya khusus.

Isi Audio Bank:

- **Musik latar** — Menu Utama, Dalam Permainan, Basement, Loteng. Plus **Lagu tambahan** dengan nama bebas, untuk dipanggil lewat Area Ganti Musik atau dari kode.
- **Efek suara** — ketuk tombol, ambil barang, kunci terbuka, masih terkunci, jawaban salah, puzzle selesai. Yang dikosongkan tetap berbunyi memakai nada bawaan toolkit, jadi permainan tidak pernah bisu.
- **Pintu** — dibuka, ditutup, terkunci. Dipakai semua Puzzle Door sekaligus.
- **Langkah kaki** — ada dua cara, pilih salah satu:
  - **Suara jalan (menerus)** — satu rekaman suara jalan yang berputar selama pemain bergerak dan berhenti begitu pemain diam. Paling mudah, cukup satu file. Nadanya otomatis naik saat berlari dan turun saat jongkok, jadi satu rekaman cocok untuk ketiganya. Suaranya memudar pelan di awal dan akhir, bukan dipotong, supaya tidak terdengar bunyi "klik".
  - **Variasi satu langkah** — satu kotak lebar; pilih 3 sampai 5 file di Project lalu seret semuanya sekaligus, dibunyikan bergantian tiap beberapa langkah. Lebih terdengar alami kalau filenya pas.
  
  Kalau Suara Jalan diisi, cara itu yang dipakai dan daftar variasi diabaikan — kalau keduanya jalan bersamaan, terdengar seperti dua orang berjalan. Plus jongkok turun, jongkok bangun, dan mendarat.
- **Puzzle radio** — desis, siaran, dan bunyi saat frekuensi tepat, untuk semua puzzle Radio sekaligus.
- **Suara ruangan** — berbunyi terus selama bermain: angin, derit rumah tua, hujan di luar. Diputar berulang dan ikut mengecil saat dialog atau puzzle terbuka, supaya percakapan tetap jelas.

Satu hal yang mudah membingungkan: bank **menyimpan** suaranya, tapi suara tetap butuh pemutar di scene. Kalau objek Music atau komponen Suara Langkah belum ada, jendela ini memberi tahu dan menyediakan tombol **Pasang Pemutar di Scene**.

Untuk ruangan lain, tekan **Buat Area Ganti Musik**, letakkan kotaknya di pintu masuk ruangan, lalu isi nama lagunya (`basement` atau `attic`, atau nama dari daftar Lagu tambahan).

Dari kode, kalau perlu:

```csharp
Vance.PuzzleToolkit.MusicPlayer.I.Play("basement");
```

Berlari terdeteksi otomatis dari kecepatan, tidak perlu tombol. Jongkok memakai tombol JONGKOK di layar; kalau Anda memakai controller sendiri, sambungkan **On Crouch Changed** ke fungsi jongkok milik Anda. Suara langkah berbeda per jenis lantai masih bisa diatur lewat Tag di komponen **Player Footsteps**, kalau Anda membutuhkannya.

---

## LOG (catatan perjalanan)

Pemain escape room sering berhenti di tengah lalu lupa petunjuk yang disebut sebuah dialog beberapa menit sebelumnya. Tanpa catatan, satu-satunya jalan adalah mengulang dari awal.

Tombol **LOG** muncul sendiri di layar, selalu di urutan paling atas tepat di atas SENTER. Isinya dua tab: **Percakapan** dan **Puzzle Selesai**, keduanya bisa digeser dengan jari. Yang terbaru ada di atas, karena itu yang paling sering dicari pemain saat kembali bermain setelah lama berhenti.

Semuanya terisi otomatis, tidak ada yang perlu Anda pasang. Tiap baris dialog tercatat saat tampil lengkap dengan nama pembicaranya; narasi tanpa nama dicatat dalam tanda kutip. Tiap puzzle yang selesai tercatat berikut tujuan berikutnya, jadi tab itu sekaligus jadi daftar kemajuan. LOG ikut tersimpan bersama permainan, jadi masih ada setelah pemain keluar dan menekan LANJUTKAN.

### Mengganti nama puzzle di LOG

Bawaannya, yang ditulis adalah nama objeknya. Untuk kalimat yang lebih bercerita, isi kolom **Nama di LOG** di Inspector objek puzzlenya — misalnya "Brankas loteng akhirnya terbuka" alih-alih "Brankas Loteng". Dikosongkan berarti memakai nama objek seperti biasa.

Kolomnya ada di tiap objek puzzle, pintu, item, dan catatan, tepat di bawah Nama objek.

### Mengganti warna LOG

Empat warna di **Puzzle Runtime**, bagian LOG:

- **Log Speaker Color** — nama pembicara di tab Percakapan.
- **Log Text Color** — isi percakapannya.
- **Log Solved Color** — nama puzzle di tab Puzzle Selesai.
- **Log Objective Color** — baris "Berikutnya:" dan narasi tanpa nama.

Warnanya diterapkan saat layar LOG dibuka, bukan saat catatan dibuat. Jadi mengubah warna langsung berlaku untuk **seluruh catatan lama**, bukan cuma yang dibuat sesudahnya. Warna tab di atas layar ikut menyesuaikan sendiri.

### Pengaturan lain

- **Journal Label** — tulisan pada tombol dan judul layarnya, bawaannya `LOG`. Ganti kalau Anda mau menyebutnya lain.
- **Show Journal Button** — matikan kalau Anda tidak mau tombolnya muncul di layar. Kalau dimatikan, LOG hanya bisa dibuka dari kode lewat `PuzzleRuntime.Instance.OpenJournal()`.
- **Journal Limit** — jumlah catatan terakhir yang disimpan, bawaannya 150. Yang lebih lama dibuang supaya file simpanan tidak membengkak dan makin lama ditulis tiap kali menyimpan otomatis.

---

## Simpan & Lanjutkan

Tombol LANJUTKAN di Menu Utama memuat kembali flag, isi inventory, tujuan yang sedang berjalan, dan **tempat pemain berada**. Kalau pemain selalu kembali ke pintu masuk, hampir pasti penyebabnya salah satu dari dua hal di bawah.

**Kolom Player Root kosong.** Posisi hanya ikut tersimpan kalau Puzzle Runtime tahu objek mana yang pemain. Sejak versi ini, kalau kolom itu dikosongkan, objek ber-Character Controller di scene dicari sendiri dan ditulis ke Console sebagai catatan. Tapi lebih pasti kalau Anda isi sendiri: pilih objek **Puzzle Runtime**, lalu seret objek pemain ke kolom **Player Root**.

**Permainan tidak pernah sempat disimpan.** Dulu penyimpanan hanya terjadi saat sebuah puzzle selesai atau dua item digabung. Kalau pemain menutup aplikasi setelah berkeliling tanpa menyelesaikan puzzle, yang tersimpan masih keadaan jauh sebelumnya. Sekarang permainan disimpan pada lima kesempatan: puzzle selesai, item digabung, barang diambil, tiap sekian detik selama bermain, dan **saat aplikasi ditutup atau ditinggal ke latar belakang**. Yang terakhir itu paling penting di Android, karena pemain hampir tidak pernah keluar lewat tombol di menu — ia menekan Home atau menggeser aplikasinya pergi.

Yang bisa diatur di **Puzzle Runtime**:

- **Auto Save Seconds** — selang simpan berkala, bawaannya 20 detik. Isi 0 kalau Anda hanya mau menyimpan di kejadian penting. Penyimpanan berkala ditunda selama dialog atau layar puzzle terbuka, jadi tidak pernah menyimpan di tengah adegan.
- **Continue Place** — tempat pemain muncul saat menekan LANJUTKAN:
  - **Tempat Terakhir** (bawaan) — persis di tempat ia berhenti. Paling mulus, karena pemain melanjutkan dari pandangan yang sama seperti saat ia berhenti.
  - **Puzzle Terakhir** — di depan puzzle terakhir yang berhasil diselesaikan, dan nama puzzlenya muncul sebagai pesan singkat di layar. Pilih ini kalau penguji sering berhenti di tengah lorong dan bingung harus ke mana saat kembali.

Keduanya selalu disimpan bersamaan, jadi Anda bisa berganti pilihan kapan saja tanpa kehilangan salah satunya. Kalau pemain berhenti sebelum sempat menyelesaikan satu puzzle pun, pilihan **Puzzle Terakhir** otomatis memakai posisi terakhirnya — itu tetap jauh lebih baik daripada mengembalikannya ke pintu masuk.

Keadaan buka-tutup tiap pintu juga ikut disimpan, terpisah dari status "sudah tidak terkunci". Keduanya memang berbeda: pintu yang pernah dibuka lalu ditutup lagi oleh pemain harus kembali dalam keadaan tertutup, bukan menganga. Pintu yang disetel menutup sendiri juga tercatat tertutup setelah waktunya habis.

Saat dimuat, pemain diturunkan ke lantai terdekat di bawah titik simpannya, jadi ia tidak muncul melayang atau tertanam setengah badan kalau sejak itu Anda menggeser-geser lantai di scene.

Setelah permainan tamat, simpanan dihapus dan tombol LANJUTKAN mati sendiri — melanjutkan permainan yang sudah selesai hanya memunculkan rumah kosong tanpa satu pun teka-teki tersisa.

Mau menghapus simpanan saat menguji? Tekan MULAI BARU; itu selalu menghapus simpanan lama lebih dulu.

---

## 7. Menu & Tampilan

Satu tombol membuat semuanya:

- **Menu Utama** — judul besar di kolom kiri dengan gambar latar pilihan Anda, lalu MULAI BARU, LANJUTKAN, PAPAN SKOR, GALERI, PENGATURAN, TENTANG, KELUAR. GALERI hanya muncul kalau galeri berisi gambar. Tombol LANJUTKAN mati sendiri kalau belum ada progres.
- **Pengaturan** — Volume Utama, Musik, Efek Suara, Kecerahan, Sensitivitas Kamera. Tersimpan otomatis.
- **Tentang** — teks penjelasan game, bisa digeser naik-turun kalau panjang.
- **Jeda** — tombol bundar berlambang jeda di pojok kanan atas layar, terpisah dari tombol SENTER dan JONGKOK. Tombol itu menghilang sendiri saat dialog atau layar puzzle sedang terbuka.

Latar Menu Utama, Pengaturan, dan Tentang menutup rapat scene 3D di belakangnya, jadi yang terlihat hanya hitam atau gambar latar pilihan Anda. Hanya panel Jeda yang sengaja dibuat tembus pandang, supaya pemain tetap melihat permainannya sedang berhenti.

Halaman Pengaturan dan Tentang memakai tombol kembali yang sama: panah di kiri atas halaman, bukan tombol KEMBALI di bawah. Jadi pemain hanya perlu menghafal satu tempat.

### Prolog, epilog, dan layar cutscene

Prolog dibacakan di atas layar cutscene, lalu layar memudar ke permainan setelah baris terakhir. Epilog kebalikannya: layar memudar dulu, baru epilog dibacakan, lalu muncul layar GOOD ENDING atau BAD ENDING, layar tulis nama, dan papan skor. Setelah itu permainan kembali ke Menu Utama dengan sendirinya. Lihat bagian 11.

Latarnya bukan hitam kosong, tapi juga bukan tumpukan efek. Yang dipakai adalah bingkai adegan yang disusun sengaja, semuanya dari kode — tidak ada satu file gambar pun, jadi ukuran APK tidak bertambah:

1. Warna dasar ungu-abu sangat gelap, bukan hitam, supaya ada kesan ruang.
2. Gradasi lembut dari bawah: lantai gelap, bagian atas sedikit lebih terang.
3. **Satu** cahaya hangat besar di tengah atas, seperti lampu jalan yang jauh, bergeser sangat pelan. Satu sumber cahaya terlihat jauh lebih tenang daripada dua atau tiga.
4. Butiran debu kecil melayang naik di bagian tengah layar, muncul dan hilang pelan di ujung lintasannya.
5. Sudut yang meredup, lalu bintik film yang sangat halus.

Latarnya menutup satu layar penuh, tanpa bilah hitam di atas dan bawah, jadi ukurannya persis sama dengan tampilan permainan dan tidak ada perubahan bingkai saat cutscene berganti ke permainan.

Semuanya bergerak: cahaya bergeser mendatar dan tegak sekaligus sambil terang-redup pelan, satu putaran penuh sekitar 14 detik, dan butiran debu naik 23-69 piksel per detik. Kecepatannya sengaja dipilih supaya terbaca sebagai "hidup" tapi tidak menarik perhatian dari teks dialog.

Yang bisa diatur di komponen **Puzzle Runtime**, bagian Layar cutscene:

- **Blackout Prologue** — matikan kalau Anda ingin prolog tampil di atas permainan, bukan di atas layar cutscene.
- **Cutscene Backdrop** — seret satu gambar ke sini kalau Anda punya ilustrasi pembuka sendiri. Gambarnya bergerak pelan (efek Ken Burns) dan tetap mendapat bingkai, debu, serta bintik film di atasnya. Kosongkan untuk memakai latar buatan toolkit.
- **Cutscene Color** — warna dasar latar. Jangan hitam pekat.
- **Cutscene Glow** — kuatnya cahaya. Bawaannya 0,55; di atas 0,8 mulai terlalu terang.
- **Cutscene Drift** — kecepatan cahaya bergeser dan terang-redup. Bawaannya 0,022, satu putaran penuh sekitar 14 detik. 0 berarti cahayanya diam, tapi debu tetap melayang.
- **Cutscene Dust** — jumlah butiran debu, bawaannya 10. Di atas 16 mulai terlihat seperti titik-titik, bukan debu.
- **Cutscene Grain** — kuatnya bintik film, bawaannya 0,18. Sengaja dibuat samar: bintik film yang bagus baru terasa kalau dimatikan.
- **Fade In Seconds** — lama layar memudar ke permainan. Bawaannya 1,6 detik.
- **Fade Out Seconds** — lama layar memudar sebelum epilog.
- **Return To Menu On End** — matikan kalau Anda ingin pemain tetap berada di dalam scene setelah tamat.

Tombol LANJUTKAN tidak memutar prolog dan tidak memakai layar cutscene, karena pemain sudah pernah menontonnya.

Dari kode, layar cutscene bisa dipanggil sendiri untuk pergantian adegan:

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
### Tampilan Menu Utama

Susunannya dibuat sebagai satu kesatuan dari atas ke bawah: huruf awal judul yang sangat samar dan sangat besar di belakang, garis tegak tipis sepanjang kolom kiri yang mengikat judul dengan daftar tombol, lalu tombol-tombol bertanda panah kecil di tepi kanan. Tombol MULAI BARU diberi warna aksen penuh dan batang tebal, jadi mata jatuh ke sana lebih dulu.

Saat Menu Utama terbuka, isinya muncul bergantian: judul menggeser masuk, garis tegak tertarik dari atas ke bawah, lalu tombol menyala satu per satu. Gerakannya pendek dan hanya sekali di awal, bukan animasi berulang yang lama-lama menjengkelkan buat pemain yang sering bolak-balik ke menu. Selama belum terlihat, tombolnya juga belum bisa diketuk, jadi tidak ada ketukan yang masuk ke tombol yang belum muncul.

Matikan lewat **Menu Intro** di komponen Game Menu UI kalau Anda ingin menu langsung tampil utuh.

### Judul dan font

Seluruh teks permainan memakai **font serif** yang ikut di dalam toolkit (`Runtime/Resources/VanceSerif.ttf`, yaitu DejaVu Serif, lisensinya bebas termasuk untuk game komersial). Tidak ada yang perlu disetel: menu, dialog, HUD, dan semua layar puzzle otomatis memakainya.

Kalau Anda punya font serif sendiri yang lebih cocok, seret font itu ke kolom **Font** di aset `PuzzleSettings.asset`. Font di situ selalu menang atas font bawaan toolkit. Perhatikan: kalau kolom itu sudah telanjur diisi font sans-serif, teksnya tidak akan berubah jadi serif sampai kolomnya dikosongkan.

Judul di Menu Utama punya pengaturannya sendiri di **Vance > 7. Menu & Tampilan**:

- **Font judul** — kosongkan untuk memakai serif tebal bawaan toolkit.
- **Jarak antar huruf** — bawaannya 0,8. Jarak yang renggang membuat judul terasa seperti judul film, bukan sekadar tulisan besar. Subjudul otomatis dirapatkan setengahnya, karena teks kecil yang serenggang judul susah dibaca di layar HP.
- **Bayangan judul** — bayangan dan garis tepi tipis, supaya judul tetap terbaca di atas gambar latar yang ramai. Matikan kalau latar Anda polos.

Tulisan judulnya sendiri diambil dari **Game Title** dan **Game Subtitle** di aset `PuzzleSettings.asset`, bukan dari jendela ini.

### Konfirmasi keluar

Tombol KELUAR tidak langsung menutup permainan, melainkan memunculkan layar **"KELUAR DARI GAME?"** dengan dua pilihan. Tombol **TIDAK, KEMBALI** sengaja diletakkan di atas dan diberi warna utama, supaya ketukan asal justru membatalkan, bukan membuang permainan yang sedang berjalan.

Tombol kembali di HP Android juga membatalkan layar ini. Dan sebelum benar-benar keluar, kemajuan permainan disimpan dulu.

Tombol KELUAR sendiri bawaannya mati — nyalakan lewat **Tombol KELUAR** di jendela yang sama kalau Anda ingin menampilkannya.

### Halaman Tentang

Susunannya tetap: panah kembali di kiri atas, judul di tengah atas, isi teks di tengah, nama-nama di kiri bawah, logo di kanan bawah. Yang Anda isi sendiri lewat **Vance > 7. Menu & Tampilan**:

- **Judul halaman** — tulisan besar di atas, bawaannya "About".
- **Isi teks di tengah** — penjelasan game. Bisa digeser naik-turun dengan jari kalau panjang. Kalau dikosongkan, teks diambil dari `PuzzleSettings.asset`.
- **Nama-nama di kiri bawah** — satu baris satu orang, misalnya `Developer : Nama` lalu `Dosen Pembimbing 1 : Nama + Gelar`.
- **Logo 1 dan Logo 2** — dua logo berjajar di kanan bawah, misalnya logo kampus dan logo FTI UNTAR. Logo 1 menempel ke tepi kanan, Logo 2 otomatis berjajar di sebelah kirinya tanpa saling menimpa. Isi satu saja kalau cukup satu; kalau hanya Logo 2 yang diisi, posisinya tetap di tepi kanan. Keduanya harus bertipe Sprite (2D and UI) seperti gambar latar, dan slider **Besar logo** berlaku untuk keduanya. Rasio gambar tetap terjaga, jadi logo yang tidak persegi tidak gepeng. Tulisan nama di kiri bawah otomatis mundur supaya tidak menabrak logonya.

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

### Lampu berkedip

Pasang komponen **Flicker Light** ke objek yang punya Light, atau tekan **Lampu Berkedip** di jendela **Vance > 5. Item & Catatan** — kalau tidak ada objek terpilih, dibuatkan Point Light hangat sekaligus.

Terang aslinya dibaca sendiri saat permainan mulai, jadi setel saja lampunya seperti biasa dulu; nilai itu yang jadi terang maksimumnya. Ada empat watak:

- **Lilin** — naik-turun lembut dan tidak pernah padam. Untuk perapian, obor, lilin di meja.
- **Neon** — tenang beberapa detik, lalu kedap-kedip cepat sesaat. Justru jeda panjangnya yang membuat rentetan kedipnya mengagetkan. Untuk lorong dan ruang bawah tanah.
- **Bohlam Rusak** — padam mendadak sebentar-sebentar, tidak beraturan.
- **Nafas** — terang-redup pelan dan teratur. Untuk cahaya yang terasa ganjil, bukan rusak.

Yang bisa diatur: **Amount** (seberapa dalam redupnya, 1 = sampai padam), **Speed**, dan **Minimum** — naikkan Minimum sedikit kalau ruangan jadi terlalu gelap saat lampu padam. Tiga kolom tambahan yang opsional: **Affect Range** supaya jangkauan cahaya ikut mengecil, **Sway** supaya lampunya ikut bergoyang (cocok untuk lilin), dan **Emissive Target** untuk objek bohlam atau tabung neonnya — isi dengan Renderer-nya supaya bahannya ikut menyala-padam, dan pastikan bahan itu mencentang **Emission**. Kolom **Buzz** bisa diisi Audio Source berisi dengung listrik; volumenya ikut naik-turun bersama cahaya.

**Active Distance** bawaannya 25 meter: lampu hanya berkedip kalau pemain cukup dekat. Lampu yang berkedip di ujung peta tidak dilihat siapa pun tapi tetap dihitung tiap frame, dan di HP itu sia-sia. Isi 0 kalau lampunya harus selalu berkedip, misalnya karena terlihat dari jauh lewat jendela.

Tiap lampu diberi titik awal acak sendiri, jadi beberapa lampu di satu ruangan tidak berkedip serentak seperti disambung satu saklar.

Satu catatan penting untuk lampu berkedip: lampunya harus **Realtime** atau **Mixed**, bukan Baked. Lampu Baked sudah dipanggang ke lightmap dan tidak bisa berubah saat permainan berjalan.

### Senter dan baterainya

Senter tidak bisa menyala terus-menerus. Baterainya terkuras saat menyala dan terisi lagi saat dimatikan, jadi pemain harus memilih kapan perlu cahaya — itu yang membuat ruangan gelap tetap menegangkan sampai akhir.

Sisa baterai terlihat di tombol SENTER: angka persen dan garis tipis di bawah tulisannya. Pada seperempat terakhir, cahayanya ikut meredup, jadi pemain tahu waktunya hampir habis tanpa harus melihat angka. Begitu benar-benar habis, senter mati sendiri dan baru bisa dinyalakan lagi setelah terisi sampai batas yang Anda tentukan — bukan langsung, supaya tidak jadi kedap-kedip satu detik sekali.

Yang bisa diatur di komponen **Puzzle Interactor** (ada di kamera pemain), bagian Baterai senter:

- **Use Battery** — matikan kalau senter boleh menyala terus. Semua isian di bawahnya jadi tidak berpengaruh.
- **Battery Seconds** — lama senter bisa menyala terus-menerus. Bawaannya 30 detik.
- **Recharge Seconds** — lama baterai terisi penuh dari kosong. Bawaannya 18 detik.
- **Min Charge To Use** — batas minimum sebelum senter boleh dinyalakan lagi setelah habis. Bawaannya 25 persen, jadi pemain menunggu sekitar 4-5 detik.
- **Dim On Low Battery** — matikan kalau Anda ingin cahayanya tetap terang sampai detik terakhir.

Angka bawaan itu sengaja dipilih supaya satu kali nyala cukup untuk menyeberangi satu ruangan dan membaca satu petunjuk, tapi tidak cukup untuk menyisir seluruh lantai sekaligus. Kalau salah satu ruangan Anda luas sekali, naikkan **Battery Seconds** sedikit demi sedikit, jangan langsung besar.

Dari kode, sisa baterai bisa dibaca untuk HUD Anda sendiri:

```csharp
var it = Vance.PuzzleToolkit.PuzzleInteractor.Instance;
float sisa = it.FlashlightCharge;      // 0..1
bool nunggu = it.FlashlightRecharging; // true saat baterai habis
```

---

## Tinggi mata pemain

Kalau pemain terasa pendek, buka **Vance > 1. Siapkan Scene** dan lihat bagian **Tinggi mata pemain**. Ada dua slider, Berdiri dan Jongkok, dan perubahannya langsung terlihat saat Play sedang berjalan. Tinggi mata orang dewasa sekitar **1,60-1,75 meter** — itu tinggi matanya, bukan tinggi badannya.

Tapi sebelum mengubah angkanya, pakai dulu **alat ukur** di bawahnya. Pilih sebuah objek di Hierarchy, misalnya daun pintu, dan jendela itu akan menyebutkan tingginya dalam meter. Pintu sungguhan sekitar 2 meter. Kalau pintu Anda jauh lebih tinggi dari itu, yang kekecilan bukan pemainnya melainkan ruangannya yang dimodelkan kebesaran — dan jendela itu sekaligus menghitung berapa kali lipat skalanya.

Dalam kasus itu, mengecilkan model ruangannya jauh lebih baik daripada meninggikan pemain, karena semua jarak, kecepatan jalan, dan jangkauan interaksi ikut menjadi benar sekaligus. Meninggikan pemain hanya memperbaiki satu hal dan membuat sisanya makin meleset.

Satu penyebab lain yang sering luput: **titik nol objek pemain tidak berada di telapak kakinya**. Tinggi mata dihitung dari titik nol itu, jadi kalau meleset, pandangan ikut meleset sebanyak itu juga. Jendela ini memeriksanya sendiri dari Character Controller dan menyediakan tombol untuk membetulkannya.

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
