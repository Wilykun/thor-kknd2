<p align="center">
  <img src="thor/icon-512.png" alt="Ikon KKND2 Thor" width="128" height="128">
</p>

<h1 align="center">⚔️ KKND2 Thor ⚔️</h1>

<p align="center">
  <b><i>Krush Kill 'N Destroy 2: Krossfire</i> di Android — port asli, bukan emulasi.</b><br>
  Mode <b>AI vs AI</b>: kamu menonton, bot bertarung sendiri. 🤖🔥
</p>

<p align="center">
  <a href="https://github.com/Wilykun/thor-kknd2/releases/latest"><img alt="Release terbaru" src="https://img.shields.io/github/v/release/Wilykun/thor-kknd2?style=for-the-badge&color=ff6b35"></a>
  <a href="https://github.com/Wilykun/thor-kknd2/releases/latest/download/ThorKKND2.apk"><img alt="Ukuran APK (realtime)" src="https://img.shields.io/badge/dynamic/json?url=https%3A%2F%2Fapi.github.com%2Frepos%2FWilykun%2Fthor-kknd2%2Freleases%2Flatest&query=%24.assets%5B0%5D.size&label=Ukuran%20APK&suffix=%20byte&style=for-the-badge&color=007ec6"></a>
  <a href="https://github.com/Wilykun/thor-kknd2/releases"><img alt="Jumlah download" src="https://img.shields.io/github/downloads/Wilykun/thor-kknd2/total?style=for-the-badge&color=2ea44f"></a>
  <img alt="Android arm64" src="https://img.shields.io/badge/Android-arm64-3DDC84?style=for-the-badge&logo=android&logoColor=white">
  <img alt="Mode AI vs AI" src="https://img.shields.io/badge/Mode-AI_vs_AI-ff6b35?style=for-the-badge">
</p>

<p align="center">
  <a href="https://github.com/Wilykun/thor-kknd2/releases/latest/download/ThorKKND2.apk">
    <img alt="⬇️ Download APK" src="https://img.shields.io/badge/%E2%AC%87%EF%B8%8F%20DOWNLOAD%20APK-ThorKKND2.apk-2ea44f?style=for-the-badge">
  </a>
</p>

<p align="center">
  <sub>Badge <b>Ukuran APK</b> di atas realtime — angkanya diambil langsung dari file
  <code>ThorKKND2.apk</code> di release terbaru, jadi otomatis berubah kalau ada release baru.
  Cara install lengkap: <a href="#cara-install">di bawah</a>.</sub>
</p>

---

Port **tidak resmi** *Krush Kill 'N Destroy 2: Krossfire* untuk handheld AYN Thor (dua layar), dibuat dengan
[OpenRA](https://github.com/OpenRA/OpenRA) dan [OpenKrush](https://github.com/IceReaper/OpenKrush).
Aplikasi Android arm64 asli (.NET + SDL2 + OpenGL ES 3), bukan emulasi Windows.
Bahasa Jerman: [di bawah](#deutsch).

> Kamu wajib punya **salinan game sendiri** KKND2 Krossfire (Steam). Aplikasi ini **tidak berisi data game**;
> gambar, suara, musik, video, dan map dibaca saat aplikasi berjalan dari file yang kamu impor.

![Markas dan menu bangun](docs/images/01-base-and-build-menu.jpg)

Video: [update 0.2.0](https://youtu.be/bI8RbqBXaN0) · [showcase](https://youtu.be/qjxeIWKOAXM) · [panduan install](https://youtu.be/-_eO1crVv4I)

- **Layar atas:** medan perang layar penuh. Sentuh: **seret 1 jari = geser kamera** ke semua arah,
  ketuk = pilih / perintah, tahan lama lalu seret = kotak seleksi, cubit 2 jari = zoom + geser,
  ketuk 2 jari = klik kanan / batal pilih.
- **Layar bawah (deck):** tampilannya mengikuti fraksimu — plat tombol sidebar, simbol, dan font bitmap
  asli game dibaca dari file yang kamu impor (logam Survivors, batu Evolved, baja Series 9).
  - **Menu bangun** Infanteri / Kendaraan / Bangunan / Pertahanan di balik tombol menu asli game, satu
    antrean per pabrik, gambar unit dan bangunan asli game, harga dalam minyak, progres dan jumlah antrean.
    Ketuk = bangun atau antre (bangunan: ketuk, lalu letakkan di layar atas), tekan lama = tahan,
    ketuk lagi = batal.
  - **Riset:** semua bangunan dengan level teknologinya; ketuk untuk mengirim lab riset yang bebas
    menaikkan levelnya, ketuk kedua untuk berhenti.
  - **Minyak:** stok, rig bor, tanker, pembangkit listrik, dan minyak yang tersisa di bawah rig; jam game.
  - **Minimap** (ketuk/seret = lompat kamera) dengan peringatan serangan berkedip, pilihan unit dengan
    gambar dan darah.
  - **Grup kontrol 1–0:** tahan = simpan pilihan, ketuk = pilih grup, ketuk lagi = lihat grupnya; tiap
    kotak menunjukkan gambar dan jumlah unit grup itu.
  - **Perintah:** Deploy, Stop, Attack-move, Move, Waypoint, Scatter, Stance, Sell, Repair, All army,
    Same type, Base, Alert (serangan terakhir), Pause, Speed (1× / 1,5× / 2× / 0,5×), Find (pilihan),
    Save, Menu.
- **Controller:** stick kiri = kursor, stick kanan = geser kamera, A = klik kiri, B = klik kanan / batal
  pilih, X = stop, Y = attack-move, L3 = deploy, L1/R1 = ring fokus di kartu bangun dan riset
  (A mengaktifkan), L2/R2 = tab deck, D-pad = grup 1–4, Select = menu, Start = Enter.
- **Isi game:** Survivors, Evolved, dan Series 9 di skirmish melawan AI di 15 map multiplayer asli
  (dikonversi di perangkat; tanahnya digambar langsung dari file level asli).
  Pengumuman, suara unit, efek suara, dan musik asli; video intro bisa diputar. Save bisa
  (load: lihat batasan di bawah). 60 fps di Thor.
- **Mode AI vs AI:** kamu hanya menonton, semua slot pemain diisi komputer/bot yang saling bertarung.
  Cara pakai: lihat bagian [Mode AI vs AI](#mode-ai-vs-ai) di bawah.

| Serangan | Kemenangan | Evolved | Series 9 |
|---|---|---|---|
| ![](docs/images/02-attack.jpg) | ![](docs/images/03-victory.jpg) | ![](docs/images/04-evolved.jpg) | ![](docs/images/05-series9.jpg) |

![Semua 15 map](docs/images/07-all-15-maps.jpg)

Screenshot: AYN Thor, dirender dari salinan Steam milik penulisnya sendiri.

## Cara install

1. **Punya game-nya dulu:** *Krush Kill 'N Destroy 2: Krossfire* di Steam (App 1292180).
2. **Copy folder game ke Thor**, minimal folder `levels`, `music`, dan `fmv`:
   - **Dari PC:** Steam → klik kanan game-nya → Manage → Browse local files → copy folder
     `KKND 2 Krossfire` lewat USB ke Thor (penyimpanan internal atau kartu SD, misalnya folder `Download`).
   - **Pakai DroidDeck di Thor:** install game-nya di Steam milik DroidDeck. Android tidak mengizinkan
     aplikasi lain membaca folder DroidDeck, jadi copy dulu
     `Android/data/com.droiddeck.launcher/files/steam/steamapps/common/KKND 2 Krossfire`
     memakai PC lewat USB ke folder biasa.
3. **Install APK** dari [release terbaru](../../releases/latest).
   Mulai **v0.2.3** semua APK ditandatangani keystore tetap yang sama, jadi update berikutnya
   bisa **install menimpa** versi lama tanpa uninstall. Khusus pindah dari v0.2.2 ke bawah
   (tanda tangan build lama beda-beda) uninstall dulu **sekali**; folder game hasil ekstrak
   di HP tidak ikut terhapus, tinggal pilih lagi lewat **Choose Steam folder**.
4. **Pertama kali dibuka:** ketuk **Choose Steam folder**, pilih `KKND 2 Krossfire` → *Use this folder* →
   *Allow*. Sekitar 560 MB disalin ke folder aplikasi (kartu SD kalau ada) dan 15 map dibuat.
5. **Main:** Singleplayer → Skirmish, tambahkan pemain komputer, Start Game. Ketuk **Deploy** di deck
   untuk mendirikan Outpost-mu.

File save ada di `Android/data/de.harmssi.thorkknd2/files/support/Saves`.

## Mode AI vs AI

Mode penonton: kamu tidak ikut main, semua slot pemain diisi bot, dan bot-bot itu bertarung sendiri
(free-for-all, tanpa tim). Cocok buat nonton pertandingan AI lawan AI.

Cara pakainya:

1. Dari menu utama pilih **Singleplayer → AI vs AI**.
2. Lobby skirmish terbuka dan langsung diatur otomatis: kamu jadi **Spectator** (penonton) dan semua
   slot yang bisa diisi bot langsung diisi bot.
3. Kalau mau, ganti map lewat tombol ganti map, atau ubah bot-nya di daftar pemain
   (tambah/hapus bot, ganti fraksi, warna, tim, dan spawn point seperti lobby biasa).
   Catatan: kalau map diganti, bot yang tidak kebagian slot akan dibuang — tambahkan lagi bot lewat
   dropdown slot / daftar pemain sampai minimal ada 2 bot.
4. Tekan **Start Game** (atau centang Ready sebagai penonton) untuk mulai. Pertandingan jalan sendiri;
   kamu bisa geser kamera, pause, dan ubah kecepatan game dari deck bawah (Pause / Speed).
5. Deck bawah menampilkan tulisan **AI VS AI**, minimap semua unit, dan nama bot pemenang saat
   pertandingan selesai.

Syaratnya sama seperti skirmish biasa: folder game Steam sudah diimpor (lihat Cara install).
Mode ini memakai spectator dan bot bawaan engine OpenRA, jadi tidak perlu file tambahan.
Sebagai penonton seluruh map terlihat (fog dimatikan) dan zoom-out dibuka; seret 1 jari untuk
mengikuti pertempuran.

## Perbaikan v0.3.7

- **Super Cepat (10x)**: pilihan baru di Pengaturan HP/Android dan tab Options
  lobby (Kecepatan bangun/latih: Normal / Cepat (2x) / Sangat Cepat (4x) /
  Super Cepat (10x)). Bangun gedung, latih pasukan, dan upgrade/riset jadi
  hitungan detik, berlaku adil untuk semua pemain termasuk AI.
- **Upgrade tidak lambat lagi**: rumus waktu riset dulu hanya menskalakan
  bagian per-level, basis waktunya tidak ikut pengali Cepat, jadi upgrade
  tetap lama walau sudah Sangat Cepat. Sekarang seluruh durasi riset ikut
  pengali (mode Normal tidak berubah).
- **Suara anti-spam sesuai zona**: pengumuman faksi (bangunan siap, riset,
  serangan) dibatasi maks satu per detik dan yang sama maks sekali per
  4 detik, jadi penonton AI vs AI tidak lagi mendengar bunyi terus dari
  semua base sekaligus. Suara tembakan dan karakter tetap mengikuti zona
  kamera seperti v0.3.6, dan unit sendiri tetap bersuara saat dipilih/
  diperintah. Belum teruji di HP — kabari kalau masih ada yang spam/hilang.

## Perbaikan v0.3.6

- **AI menghancurkan bangunan musuh**: unit bot yang sudah dekat bangunan musuh
  langsung menyerangnya sampai hancur, tidak diam menunggu di sampingnya.
  Gelombang serangan juga menarget bangunan musuh langsung.
- **AI membagi pasukan sesuai konteks dan kesulitan**: musuh datang, sebagian
  pasukan menembak musuh yang datang dan sebagian tetap menghancurkan
  bangunan. Mudah sederhana, Normal sepertiga bertahan, Sulit separuh
  bertahan dan separuh menyerang bangunan.
- **Suara sesuai zona kamera**: suara tembakan dan karakter per faksi hanya
  terdengar dari area di sekitar kamera (penuh di layar, meredam di luar
  layar, hilang jauh di luar zona). Pengumuman faksi dan musik tetap jelas.
- **Mode Cepat + Uang Tak Terbatas benar-benar hidup**: opsi dari Pengaturan
  diterapkan ulang sampai terkonfirmasi di lobby (sebelumnya bisa hilang
  sebelum server siap, jadi hitungan detik bangunan/upgrade tidak berubah
  dan kas tidak penuh). Cepat = waktu separuh, Sangat Cepat = seperempat.
- **Scroll AI vs AI tanpa kotak seleksi**: geser kamera di penonton tidak
  memunculkan kotak putih sama sekali (deteksi penonton diperbaiki),
  kamera mengikuti jari realtime.
- **Minimap 1 jari**: ketuk minimap di pojok sekali, kamera langsung pindah
  ke titik itu; seret di minimap, kamera mengikuti. Berlaku saat menonton
  AI vs AI dan saat bermain.
- **UI pas layar Android landscape 2340×1080**: menu, lobby, Pengaturan,
  panel pilihan, minimap, dan sidebar besar jelas, tidak kepotong dan tidak
  tumpang tindih (skala minimap menyesuaikan ukuran map). Tombol besar,
  label terbaca, kontras jelas, mudah disentuh satu tangan (Start Game,
  Leave Game, Change Map, Slot Admin diperbesar).

## Perbaikan v0.3.5

- **Crash saat membuka game diperbaiki**: baris Uang Tak Terbatas di halaman
  Pengaturan HP/Android indentasinya salah satu tab, sehingga game gagal
  memuat tampilan dan langsung tertutup sebelum menu utama. Sekarang game
  membuka sampai menu utama seperti biasa, semua fitur v0.3.4 tetap ada.
- **Bukti crash startup**: tiap tahap boot dicatat ke crash.log dan exception
  startup ditangkap, jadi kalau suatu saat crash lagi, teks merah di pojok
  menunjukkan tahap terakhirnya.

## Perbaikan v0.3.4

- **Suara tidak hilang lagi**: penonton AI vs AI sekarang mendengar suara unit dan
  pengumuman sesuai faksi bot (sebelumnya dibuang karena bukan pemain lokal),
  pool suara tidak lagi menolak musik/suara baru saat penuh suara loop, lagu yang
  masih dimuat tidak dilewati diam-diam, dan game tidak mulai dalam keadaan mute.
- **Geser kamera tanpa kotak-kotak**: di AI vs AI (penonton) seret 1 jari murni
  geser kamera, tahan lama pun tidak membuat kotak seleksi. Kotak seleksi hanya
  di mode bermain, lewat tahan lama diam.
- **Bot default Computer Sulit dan ekstra aktif**: bot tidak diam lama — kalau
  bangunan musuh habis, sasaran berikutnya unit musuh/sektor musuh; gelombang
  kecil tetap menyerang; mobile base deploy di tempat bila semua sektor terisi;
  antrean ter-pause dibuka lagi. Tetap bisa diganti di lobby/Settings.
- **Mode Cepat benar-benar bekerja**: pilihan Cepat/Sangat Cepat di Settings
  sekarang diterapkan ke semua lobby skirmish (sebelumnya hanya mode AI), jadi
  waktu bangun bangunan, latih unit, dan upgrade/riset benar-benar terpotong
  untuk semua pemain termasuk AI. Juga bisa diganti di tab Options lobby.
- **Panel pilihan satu kolom bersih** (tanpa kotak kosong di samping) dan
  **UI lebih besar** pas layar landscape HP, tidak kepotong.
- **Map semua kelihatan + minimap pojok**: penonton AI vs AI melihat seluruh
  map (shroud mati), minimap pojok tampil akurat di mode penonton dan bermain,
  tidak tertutup tombol Keluar/FPS.
- **Uang Tak Terbatas**: pilihan baru di Settings tab HP/Android dan tab Options
  lobby (Mati/Hidup), tersimpan, berlaku adil semua pemain termasuk AI.

## Perbaikan v0.3.3

- **Panel pilihan benar-benar muncul di layar**: di v0.3.2 panel pilihan lobby
  (slot Computer, Resources di tab Options, dan semua pilihan lain) tidak
  muncul sama sekali karena ukuran layar dibaca dari widget root yang kosong,
  sehingga panel dibuat berukuran negatif. Sekarang ukuran layar logis dibaca
  dari resolusi renderer: ketuk pilihan apa pun membuka panel di tengah layar
  landscape, pilihan besar, yang terpilih ditandai ✓, ketuk untuk memilih,
  tombol **Tutup**/ketuk luar untuk batal.
- **Bot kawan Saya + AI vs AI aktif membantu**: sektor pemain manusia
  sebelumnya terbaca "kosong" bagi bot kawan, mobile base-nya dikirim ke
  sektor pemain lalu diam. Sekarang sektor kawan ditandai terisi, bot kawan
  membangun di sektornya sendiri, memproduksi pasukan, upgrade, dan menyerang
  musuh — sama aktifnya dengan bot lawan.

## Perbaikan v0.3.2

- **Panel pilihan muncul di layar**: ketuk pilihan apa pun (slot, warna, faction,
  team, handicap, spawn, Map Options, Settings, observer shroud) membuka panel
  sederhana di tengah layar landscape — pilihan besar-besar mudah disentuh satu
  tangan, yang sedang terpilih ditandai ✓, ketuk pilihan untuk menerapkan,
  ketuk di luar atau tombol **Tutup** untuk batal. Panel ini modal milik layar
  utama, bukan menempel di tombol, jadi tidak auto-tutup dan tidak force close
  saat lobby dibangun ulang.
- **Scroll 1 jari**: seret 1 jari saat main selalu menggeser kamera, apa pun
  pengaturan lama. Kotak seleksi lewat tahan lama lalu seret.
- **AI benar-benar bermain**: bot sekarang memproduksi pasukan, riset/upgrade,
  dan menyerang dalam gelombang (sebelumnya AI hanya membangun lalu diam).
  Kesulitan dipilih di Settings game tab HP/Android atau per slot di lobby:
  Computer Mudah / Computer / Computer Sulit.
- **Mode Saya + AI vs AI** (Singleplayer): kamu satu tim dengan bot melawan
  tim bot; lobby mengisi bot dan membagi tim otomatis, map/jumlah bot bisa
  diatur seperti biasa sebelum Start Game.
- **Slot Commander bisa diganti**: ketuk slotmu di lobby untuk pindah slot,
  jadi penonton, atau diganti Computer.
- **Mode Cepat**: di Settings game tab HP/Android pilih Normal / Cepat (2x) /
  Sangat Cepat (4x) untuk bangun, latih, dan upgrade — berlaku adil untuk
  semua pemain termasuk AI, dan bisa diganti juga di tab Options lobby
  (Kecepatan bangun/latih).
- **Crash AI vs AI beberapa menit**: snapshot deck di HP satu layar diringankan
  (tidak lagi memproses semua aktor tiap 25 tick), cache ikon dibatasi, dan
  breadcrumb berkala + exception tercatat di `crash.log` — teks merah di pojok
  saat aplikasi dibuka lagi menunjukkan jejak terakhir sebelum crash.

## Perbaikan v0.3.1

- **Semua dropdown di seluruh game diganti tombol siklus** — panel dropdown terbukti
  auto-tutup lalu force close di HP (tab Options lobby: Resources, Game Speed, Units,
  Oil Amount, Oil Burn). Sekarang **ketuk = pilihan berikutnya** di semua tempat:
  Map Options, Slot Admin, kick pemain, observer shroud in-game, Settings (Display,
  Audio, Input, Hotkeys), Change Map (filter mode/urutan), misi (difficulty/game
  speed), replay, dan warna pemain (ketuk = warna preset berikutnya). Tidak ada panel
  yang auto-tutup, tidak ada force close. Nilai yang sedang aktif tetap tampil di
  tombolnya, ketuk lagi untuk lanjut ke pilihan berikutnya sampai berputar kembali.

## Perbaikan v0.3.0

- **Dropdown lobby diganti tombol siklus** — panel dropdown slot pemain crash native berulang kali di HP, jadi sekarang tidak ada panel dropdown sama sekali di lobby. **Ketuk slot pemain untuk ganti**: Open → Closed → Computer → Open. Ketuk juga berlaku untuk warna, faction, team, handicap, dan spawn (ketuk = pilihan berikutnya).
- Nyaman satu tangan di Android horizontal (landscape): target sentuh slot lebar, label jelas, tanpa panel yang harus dijangkau.
- Perintah slot tetap ditunda ke frame berikutnya dan dicatat di crash log.

## Perbaikan v0.2.9

- **Kursor panah PC tidak muncul lagi di HP satu layar.** Penyebabnya: deteksi layar
  kedua menganggap display virtual HP sebagai layar kedua, sehingga mode Otomatis masuk
  Console dan kursor tidak disembunyikan. Sekarang layar kedua harus kategori
  Presentation sungguhan, dan di HP satu layar kursor dipaksa mati di engine — hanya
  tampil bila gamepad sungguhan baru saja dipakai.
- **Pemilihan mode sebelum main satu tangan:** ketuk = klik (toleransi geser jari
  diperbesar supaya ketukan tombol mode tidak hilang), seret daftar map/pemain =
  scroll, dropdown buka/pilih/tutup aman. Ketuk 2 jari tidak lagi jadi klik kanan di
  menu/lobby (sebelumnya bisa menutup dropdown yang sedang dipilih).
- **Saat main dua tangan:** seret 1 jari = geser kamera (tanpa lompat di awal),
  tahan lama lalu seret = kotak seleksi, jari kedua membatalkan kotak seleksi dan
  mulai cubit 2 jari = zoom + geser, ketuk 2 jari = klik kanan / batal pilih.
  Pola ini mengikuti port RTS sentuh di GitHub (OpenRA Android tarek369,
  Generals-Android): ketuk klik kiri, seret kotak seleksi, dua jari pan/cubit zoom.

## Perbaikan v0.2.8

- Crash dropdown slot lobby: panel dropdown kini ditutup dulu dan perintah slot dijalankan
  di frame berikutnya (sync server lokal membangun ulang baris lobby; menjalankannya selagi
  panel terbuka adalah reentrancy yang berakhir crash native di HP). Memilih slot yang
  sudah Computer sekarang no-op aman, dan pengisian bot AI vs AI hanya sekali.
- Pencatat crash: aksi terakhir (mis. perintah slot) dan error tak tertangani ditulis ke
  `Android/data/de.harmssi.thorkknd2/files/crash.log`; ringkasan terakhir tampil kecil di
  pojok layar saat aplikasi dibuka lagi.

## Perbaikan v0.2.7

- Tab **Settings HP/Android** tidak lagi berdesakan: layout ScrollPanel kini dihitung ulang
  sesudah panel dimuat (seperti panel Settings bawaan), semua baris tampil rapi berurutan.
- Klik item dropdown (slot pemain, warna, faction, team, handicap, spawn) dan ketuk di luar
  dropdown tidak lagi bisa membuat game crash ke home; error handler dicatat di log saja.
- Alias koleksi chrome yang hilang ditambah (`panel-black`, `strategic`, varian scrollitem).

## HP satu layar, pengaturan, performa, dan FPS debug (v0.2.6)

v0.2.6 memindahkan input sentuh ke kode asli engine: event jari SDL diterjemahkan langsung
di `Sdl2Input` (jalur input bawaan OpenRA), bukan lagi polling + event mouse sintetis dari
lapisan Android. Overlay Android kini tipis saja (tombol Keluar + teks FPS/debug di pojok,
tidak menutupi layar), pengaturan utama hanya di **Settings di dalam game, tab HP/Android**.
Render Otomatis/60 FPS memakai resolusi asli supaya koordinat sentuh = piksel fisik dan klik
menu pasti kena; hanya Hemat yang render lebih ringan (0,67x). Ada indikator debug sentuh
(koordinat ketukan terakhir di pojok, default mati) di tab HP/Android.

APK ini juga jalan di HP Android biasa (satu layar, arm64), bukan cuma AYN Thor dual-screen.
Pengaturan di bawah ini ada di **Settings di dalam game, tab HP/Android**:

- **Mode tampilan: Otomatis / HP / Console.** Otomatis memakai deck layar bawah hanya bila ada
  layar kedua. **HP** = satu layar, menu bangun tampil di sidebar kanan bawaan game.
  **Console** = dual-screen, menu bangun di deck layar bawah. Perubahan mode tampilan berlaku
  setelah game dibuka ulang.
- **Seret 1 jari: Geser kamera / Kotak seleksi** (berlaku realtime, default Geser kamera).
  Map mengikuti jari 1:1 ke kanan/kiri/atas/bawah. Tahan lama nyaris tanpa bergerak lalu
  seret membuat kotak seleksi. Di HP satu layar kursor panah PC disembunyikan.
- **Sensitivitas geser kamera** 0,5×–2,5× (realtime).
- **Ukuran UI: Otomatis / Kecil / Sedang / Besar** untuk semua halaman (menu utama, lobby,
  pengaturan, pilihan map, sidebar in-game). Otomatis mendeteksi ukuran layar dan kerapatan HP
  lalu menskala UI agar tombol cukup besar disentuh dan teks terbaca, tanpa memotong panel.
  Tombol menu utama juga diperbesar. Dari Settings game perubahan ukuran UI langsung terasa;
  dari tombol ⚙ berlaku setelah game dibuka ulang.
- **Performa: Otomatis / 60 FPS / Hemat.** Render tidak terikat tick logika 40ms;
  60 FPS mematikan VSync dengan cap 60 dan render resolusi asli, Hemat maks 30 FPS dengan
  render 0,67x (berlaku setelah game dibuka ulang). 60 FPS stabil tetap tergantung HP dan
  jumlah unit; menu shellmap di HP kelas menengah bisa tetap di kisaran 25-30 FPS.
- **Debug: FPS + indikator sentuh nyala/mati** — teks kecil di pojok kiri atas, default mati.
- **Tombol Keluar** di pojok kiri atas muncul saat pertandingan berjalan (solo maupun AI vs AI);
  ketuk untuk kembali ke lobby/menu utama, ada konfirmasi dulu biar tidak kepencet.

Game berjalan fullscreen pas ukuran layar asli HP. Bantuan kontrol sentuh lengkap ada di tombol **?**.

## Batasan yang diketahui

- **Belum ada campaign** (17 misi per fraksi butuh script misinya sendiri). Hanya skirmish
  (termasuk mode AI vs AI di atas).
- Tidak ada pesawat; keseimbangan mengikuti aturan KKND2 OpenKrush 2020 yang belum selesai,
  belum disesuaikan dengan game aslinya.
- Hanya set suara bahasa Inggris dan trek suara video bahasa Inggris yang dipakai.
- Multiplayer lewat jaringan belum dites.
- Load save game bisa kembali "out of sync" dan ter-pause setelah unit dilatih atau riset dilakukan
  sebelum save. Karena itu deck hanya punya tombol Save, tidak ada tombol Load.
- Dites di AYN Thor (Android 13) dengan versi Steam; mode HP satu layar (v0.2.2) masih perlu
  konfirmasi hasil di HP masing-masing.

## Build dari source

`thor/build.sh [--install]` membangun `dist/ThorKKND2.apk` di Docker pada host Linux
(`thor/docker/Dockerfile`; pengaturan di `~/.config/thorkknd2/env`: `THOR_BUILD_HOST`, `THOR_BUILD_DIR`,
`ANDROID_SERIAL`). Engine OpenRA diambil oleh `fetch-engine.sh` lalu dipatch dengan
`thor/apply-engine-patches.sh` (assembly yang dibundel di APK, frame hook untuk input controller,
perbaikan MonoVM, dan mode AI vs AI). Library native (SDL2, OpenAL Soft, FreeType, Lua 5.1) dibangun
dari source (`thor/native/build-native.sh`). `thor/dev/check.sh` menjalankan pemeriksaan utility OpenRA.
Gambar UI: `thor/gen_uibits.py`, `thor/make_glyphs.py`, ikon `thor/make_icon.py`.

## Kredit dan lisensi

- [OpenRA](https://github.com/OpenRA/OpenRA) — engine, GPLv3.
- [IceReaper/OpenKrush](https://github.com/IceReaper/OpenKrush) — format file KKND, mekanik, dan aturan
  KKND2 asli (branch `old_defective_kknd2`), GPLv3.
- [Dzierzan](https://github.com/Dzierzan) — pekerjaan KKnD/OpenKrush dan fork KKnD yang memulai ini.
- SDL2 (zlib), OpenAL Soft (LGPL-2.1), FreeType (FTL), Lua 5.1 (MIT), Inter dan JetBrains Mono (OFL-1.1).
- Gambar UI di `mods/openkrush_gen2/uibits` dan ikon aplikasi adalah karya asli, CC0.

Port ini perangkat lunak bebas di bawah GNU GPL v3 (lihat `COPYING`). *Krush Kill 'N Destroy* dan *KKND*
adalah merek dagang pemiliknya masing-masing. Ini proyek penggemar tidak resmi, tidak terafiliasi dan
tidak didukung oleh mereka. Kamu wajib punya file game sendiri.

---

## Deutsch

**Inoffizieller** Dual-Screen-Port von *Krush Kill 'N Destroy 2: Krossfire* für den AYN Thor, auf Basis von
OpenRA und OpenKrush. Native arm64-Android-App, keine Windows-Emulation.

> Du brauchst deine **eigene Kopie** von KKND2 Krossfire (Steam). Die App enthält **keine Spieldaten**.

**Videos:** [Update 0.2.0](https://youtu.be/bI8RbqBXaN0) · [Showcase](https://youtu.be/qjxeIWKOAXM) · [Installationsanleitung](https://youtu.be/-_eO1crVv4I)

- **Oben:** Spielfeld im Vollbild ohne Seitenleiste. Touch: Tippen = auswählen/befehlen, Ziehen =
  Auswahlrahmen, zwei Finger = scrollen, Zwei-Finger-Tipp = abwählen.
- **Unten (Deck):** im Aussehen deiner Fraktion – Knopfplatten, Symbole und Schrift des Spiels kommen zur
  Laufzeit aus deinen importierten Dateien. Baumenüs (Infanterie / Fahrzeuge / Gebäude / Abwehr, je Fabrik
  eine Warteschlange; Tippen = bauen, lange drücken = anhalten, nochmal = abbrechen), **Forschung** (Gebäude
  mit Technikstufe, Tippen = erforschen), Öl-Übersicht (Bohrtürme, Tanker, Kraftwerke, Öl im Boden), Minikarte
  mit Angriffsalarm, Auswahl, **Kontrollgruppen 1–0** (halten = speichern, tippen = wählen, nochmal = hinsehen)
  und Aufbauen, Stopp, Angriff, Bewegen, Wegpunkt, Streuen, Haltung, Verkaufen, Reparieren, Armee, Gleiche,
  Basis, Alarm, Pause, Tempo, Finden, Speichern, Menü.
- **Controller:** linker Stick = Cursor, rechter Stick = Scrollen, A = Linksklick, B = Rechtsklick,
  X = Stopp, Y = Angriffsbewegung, L3 = Aufbauen, L1/R1 = Fokus über die Bau- und Forschungskarten (A löst aus),
  L2/R2 = Deck-Reiter, Steuerkreuz = Gruppen 1–4, Select = Menü, Start = Enter.
- **Inhalt:** Survivors, Evolved und Series 9 im Gefecht gegen die KI auf den 15 Original-Mehrspielerkarten,
  Original-Ansagen, Stimmen, Effekte und Musik, Intro-Videos, Speichern/Laden, 60 fps.
- **KI gegen KI:** Einzelspieler → **AI vs AI** öffnet die Gefechts-Lobby als Zuschauer, alle Bot-Plätze
  werden mit Bots gefüllt (jeder gegen jeden); dann Spiel starten und zusehen (Pause/Tempo unten im Deck).

**Installation:** Spielordner `KKND 2 Krossfire` (mindestens `levels`, `music`, `fmv`) aufs Gerät kopieren –
vom PC (Steam → Verwalten → Lokale Dateien durchsuchen) oder aus DroidDecks Steam-Ordner per PC in einen
normalen Ordner. APK aus dem [Release](../../releases/latest) installieren, **Steam-Ordner wählen** antippen,
`KKND 2 Krossfire` auswählen. Dann Einzelspieler → Gefecht, Computer-Gegner hinzufügen, starten und unten
**Aufbauen** tippen.

**Grenzen von v0.2.0:** keine Kampagnen, keine Flugzeuge, Werte nicht ans Original angeglichen, nur
englischer Tonsatz, Netzwerkspiel ungetestet.

Dank an OpenRA, IceReaper/OpenKrush und Dzierzan. Lizenz: GNU GPL v3. Inoffiziell, nicht mit den
Rechteinhabern verbunden; eigene Spieldaten nötig.
