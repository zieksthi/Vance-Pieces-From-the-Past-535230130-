# VANCE: PIECES FROM THE PAST

Perancangan Game Escape Room 3D Narrative "Vance: Pieces From the Past" Pada Platform Mobile

---

## Informasi Umum

| | |
|---|---|
| **Judul Skripsi** | Perancangan Game Escape Room 3D Narrative "Vance: Pieces From the Past" Pada Platform Mobile |
| **Penulis** | Louis Chuannata (535230130) |
| **Universitas** | Universitas Tarumanagara |
| **Fakultas** | Fakultas Teknologi Informasi |
| **Program Studi** | Teknik Informatika |
| **Dosen Pembimbing** | Ibu Ir. Jeanny Pragantha, M.Eng. (Pembimbing I)<br>Bapak Darius Andana Haris, S.Kom., M.TI. (Pembimbing II) |

---

## Deskripsi

**Vance: Pieces From the Past** adalah game escape room dan puzzle 3D dengan sudut pandang orang pertama (first-person) yang dibangun menggunakan Unity dan bahasa pemrograman C# untuk platform Android. Pemain berperan sebagai Arthur Vance, seorang detektif yang dijebak oleh buronan bernama Varell di dalam Blackwood Manor, sebuah mansion tua yang telah lama ditinggalkan.

Untuk melarikan diri, pemain harus menjelajahi setiap ruangan, mulai dari Basement, Lantai 1, Lantai 2, hingga Loteng, untuk mengumpulkan kepingan bukti yang disembunyikan oleh mantan rekan Arthur sebelum ia dibunuh. Setiap puzzle yang berhasil dipecahkan membuka potongan cerita baru, dan seluruh kepingan bukti tersebut pada akhirnya membentuk kode sandi untuk membuka pintu keluar utama.

---

## Fitur Utama

- **11 variasi puzzle**: Vas Bunga, Jam Dinding, Rak Buku, Kotak Sekring, Dokumen Robek, Piringan Hitam, Kabel Monitor, Brankas Pribadi, Radio, Brankas Basement, dan Jigsaw Passkey.
- **Kontrol layar sentuh**: joystick untuk berjalan dan berlari, serta usapan layar untuk memutar pandangan.
- **Jongkok** untuk menjangkau area yang rendah.
- **Senter** dengan batas daya baterai yang terisi kembali saat senter dimatikan.
- **Inventory** untuk menyimpan dan menggabungkan item.
- **Petunjuk (clue)** yang tersebar di sekitar ruangan, serta tombol Petunjuk pada setiap puzzle.
- **Dialog** antarkarakter dengan tombol **Lewati** untuk melewati percakapan.
- **Penyimpanan otomatis** setiap kali pemain menyelesaikan puzzle.
- **Dua ending** (Good Ending dan Bad Ending) yang ditentukan oleh waktu bermain.
- **Papan skor (leaderboard)** yang mencatat waktu penyelesaian tercepat di perangkat.
- **Galeri** berisi gambar yang terbuka setelah pemain menamatkan permainan.

---

## Karakter

| Karakter | Peran |
|---|---|
| **Arthur Vance** | Karakter utama, seorang detektif yang dijebak di Blackwood Manor |
| **Jeffrey** | Kepala detektif Arthur Vance |
| **Varell** | Buronan dan dalang di balik kasus pembunuhan |

---

## Instalasi dan Menjalankan Game

### Aplikasi Game (APK)

File aplikasi game yang siap dimainkan tersedia di halaman Releases:

[Download APK Vance: Pieces From the Past](https://github.com/zieksthi/Vance-Pieces-From-the-Past-535230130-/releases/latest)

Cara memasang:

1. Unduh file APK ke perangkat Android.
2. Izinkan pemasangan aplikasi dari sumber tidak dikenal jika diminta oleh perangkat.
3. Buka file APK, lalu pilih **Install**.
4. Jalankan game dari menu aplikasi.

### Spesifikasi Minimum Perangkat

| Komponen | Spesifikasi |
|---|---|
| Sistem Operasi | Android 14 |
| RAM | 8 GB |
| Penyimpanan | 500 MB |
| Processor | Qualcomm Snapdragon 685 |

### Menjalankan dari Editor

Prasyarat:

- [Unity 2022.3.58f1](https://unity.com/releases/editor/archive) dengan modul Android Build Support
- Git

Langkah:

1. Clone repository ini:
   ```
   git clone https://github.com/zieksthi/Vance-Pieces-From-the-Past-535230130-.git
   ```
2. Buka Unity Hub, pilih **Add > Add project from disk**, lalu pilih folder `Source Code` di dalam repository ini.
3. Tunggu Unity selesai mengimpor project. Proses pertama memakan waktu lebih lama karena folder `Library` dibuat ulang.
4. Buka scene utama game dari jendela Project, lalu tekan **Play**.

Untuk membuat APK, buka **File > Build Settings**, pilih **Android**, lalu tekan **Build**.

---

## Manual Book

Panduan bermain tersedia di repository ini:

[Manual Book Vance: Pieces From the Past](Manual%20book.pdf)

---

## Trailer

Trailer game tersedia di halaman Releases:

[Tonton Trailer Vance: Pieces From the Past](https://github.com/zieksthi/Vance-Pieces-From-the-Past-535230130-/releases/latest)

---

## Struktur Repository

| Isi | Keterangan |
|---|---|
| `Source Code/` | Project Unity: folder `Assets`, `Packages`, dan `ProjectSettings` |
| `Manual book.pdf` | Panduan bermain |
| `README.md` | Dokumen ini |
| Releases | File aplikasi (APK) dan trailer game |

---

## Lingkungan Pengembangan

| Komponen | Versi |
|---|---|
| Engine | Unity 2022.3.58f1 |
| Bahasa Pemrograman | C# |
| Target Platform | Android (Mobile) |
| Pemodelan 3D | Blender |
| Desain Antarmuka | Canva |
| Pengolahan Audio | Adobe Audition CC |
| Code Editor | Visual Studio Code |
| Sistem Operasi | Windows 11 |

---

## Aset Eksternal

| Aset | Pembuat | Sumber dan Lisensi | Fungsi |
|---|---|---|---|
| [Detective (Mafia) PBR Game Ready](https://sketchfab.com/3d-models/detective-mafia-pbr-game-ready-4e5abd7f5bfc4be383a70c02a1bacec6) | lidiom4ri4 | Sketchfab, royalty free | Model karakter NPC Jeffrey |
| [Male Character in Suit](https://sketchfab.com/3d-models/male-character-in-suit-14d3dd2000cf46cca34a4f5fc621ce74) | sthaarpit | Sketchfab, CC Attribution 4.0 | Model karakter NPC Varell |
| [Detective mature woman](https://sketchfab.com/3d-models/detective-mature-woman-b48b6d4cfd03474ba26e3b53f22eed88) | Lucid Dreams (lucid_dreams_visuals) | Sketchfab, royalty free | Model karakter NPC Hale |
| [Horror Background Music](https://pixabay.com/music/orchestral-horror-background-music-589201/) | MondaMusic | Pixabay Content License | Musik latar saat bermain |
| [Scary Horror Music - Horror](https://pixabay.com/music/horror-scene-scary-horror-music-horror-576247/) | APALONBeats | Pixabay Content License | Musik latar Main Menu |
| [Radio hiss](https://pixabay.com/music/instrumental-radio-hiss-558853/) | Alex_pd | Pixabay Content License | Efek suara desis radio |
| [Ancient Basement](https://pixabay.com/music/mystery-ancient-basement-136671/) | Tim Kulig ([timkulig.com](https://timkulig.com)) | Pixabay Content License | Musik latar Basement dan Attic |

Seluruh aset pihak ketiga digunakan untuk kepentingan akademis dan tetap mengikuti ketentuan lisensi dari masing-masing pembuatnya.

---

Louis Chuannata — Universitas Tarumanagara, Fakultas Teknologi Informasi, 2026
