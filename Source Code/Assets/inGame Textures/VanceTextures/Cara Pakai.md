# Tekstur Vance: Pieces From the Past

Semua tekstur **1024x1024, seamless** (bisa diulang tanpa garis sambungan).
Warnanya mengikuti palet game yang sudah dibuat sebelumnya.

| File | Dipakai di |
|---|---|
| `Wallpaper_Lantai1.png` | Dinding Lantai 1 (hijau tua) - Ruang Tamu, Ruang Arsip, Perpustakaan |
| `Wallpaper_Lantai2.png` | Dinding Lantai 2 (merah marun) - Ruang Kerja, Kamar Tidur |
| `Lantai_Kayu.png` | Lantai kayu terang - Lantai 1 dan Lantai 2 |
| `Lantai_Kayu_Gelap.png` | Lantai kayu gelap - Loteng, lorong |
| `Lantai_Ubin_Marmer.png` | Lantai ubin hitam-putih - Ruang Tamu, lorong utama |
| `Dinding_Beton_Basement.png` | Dinding dan lantai Basement |

File berakhiran `_Normal.png` adalah **normal map** (opsional, membuat permukaan terlihat timbul).

---

## Cara memasang di Unity

**1. Masukkan file**
Salin semua PNG ke folder `Assets/Textures/` di project Anda.

**2. Atur import normal map**
Klik file yang berakhiran `_Normal`, lalu di Inspector ubah **Texture Type** menjadi **Normal map**, klik **Apply**.
File biasa (tanpa `_Normal`) biarkan apa adanya.

**3. Buat Material**
Klik kanan di Project > **Create > Material**. Beri nama, misalnya `Mat_Wallpaper_Lantai1`.
Di Inspector material:
- Seret `Wallpaper_Lantai1.png` ke kotak kecil di sebelah **Albedo**
- Seret `Wallpaper_Lantai1_Normal.png` ke kotak **Normal Map**
- Turunkan **Smoothness** ke sekitar **0.1** (dinding dan kayu tua tidak mengkilap; untuk ubin marmer boleh 0.4)

**4. Pasang ke objek**
Seret material dari Project ke objek dinding atau lantai di Scene.

---

## Pengaturan Tiling (penting)

Kalau tekstur terlihat terlalu besar atau meleleh, atur **Tiling** di bagian bawah Inspector material.
Patokan: 1 ubin tekstur = 1 meter.

| Objek | Ukuran | Tiling X / Y |
|---|---|---|
| Dinding 4 m x 3 m | - | 4 / 3 |
| Lantai ruangan 8 m x 6 m | - | 8 / 6 |

Jadi isi angka Tiling sesuai ukuran objek dalam meter. Untuk wallpaper biasanya 1 motif per 1 meter sudah pas.

---

## Catatan

- Wrap Mode biarkan **Repeat** (sudah default). Kalau diubah ke Clamp, tekstur tidak akan berulang.
- Kalau mansion terasa terlalu gelap, naikkan **Brightness** di menu Settings game, atau tambah lampu di scene.
- Tekstur ini dibuat secara prosedural, bukan foto, jadi bebas dipakai untuk skripsi tanpa masalah lisensi. Sebutkan saja dibuat sendiri secara prosedural.
