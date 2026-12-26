# MARIO BOS

**MARIO BOS** adalah game **2D Platformer Adventure** bergaya klasik Mario Bros yang dibangun menggunakan **Unity 2021.3.24f1** dan **C#**. Jelajahi **3 World** dengan tema visual dan musik latar berbeda, kumpulkan koin serta power-up, hindari rintangan dan musuh, hingga hadapi pertarungan melawan Mini-Boss **King Goomba** di penghujung malam kastil!

---

## Fitur Utama

- **3 World Bertema Unik** — Petualangan berjenjang mulai dari *Padang Rumput*, *Senja Berkilau*, hingga *Malam Kastil*, lengkap dengan latar *Parallax Background* dan transisi **World Map**.
- **Kontrol Platformer Responsif** — Dilengkapi *Coyote Time*, *Jump Buffer*, animasi sprite karakter, efek visual *squash & stretch*, serta partikel debu saat berbalik arah (*skid dust*) dan mendarat (*landing dust*).
- **Power-Up & Sistem Nyawa** — Ambil **Power-Up Mushroom** untuk berubah menjadi *Super Mario* dengan perlindungan ekstra (*invincibility frames*) serta sistem 3 nyawa hati dan **Checkpoint** di tengah level.
- **Objek & Rintangan Interaktif** — *Brick Block* (dapat dihancurkan), *Question Block*, *Hidden Block*, *Coin*, *Pipe*, *Moving Platform*, hingga *Flagpole* di garis finis.
- **Musuh & Pertarungan Mini-Boss** — Hadapi **Goomba**, **Piranha Plant**, dan pertarungan klimaks melawan **King Goomba** (3 HP, pola lompatan progresif, musik boss khusus, serta gerbang arena yang terbuka setelah boss dikalahkan).
- **Timer, Skor & Rating 3 Bintang** — Batas waktu 180 detik dengan peringatan **Hurry Up!** (tempo musik dipercepat saat waktu ≤ 30 detik), kartu rincian skor akhir (*Score Breakdown* + *count-up*), penyimpanan **High Score**, dan sistem **3 Bintang** per level (`PlayerPrefs`).
- **UI & Menu Lengkap** — *Main Menu* beranimasi, *Level Select* dengan progres bintang, *Pause Menu*, pengaturan volume **BGM & SFX** (baik di menu utama maupun in-game), serta layar **Credits** bergulir.
- **Audio & Efek Visual** — BGM berbeda untuk menu, setiap tema level, dan pertarungan boss; 15+ efek suara (SFX); *Floating Score Text*; efek partikel (`VFXManager`); serta kamera **Cinemachine** dengan efek *Screen Shake*.

---

## Daftar 3 Tema Level

| Level | Nama World | Tema | Scene | Deskripsi & Tantangan |
| :---: | :--- | :--- | :--- | :--- |
| **1** | **World 1-1** | **Padang Rumput** | `Assets/Scenes/MainScene.unity` | Latar siang cerah dengan perbukitan hijau dan awan; pengenalan mekanik lompat, blok interaktif, koin, power-up, dan Goomba (`bgm_day`). |
| **2** | **World 1-2** | **Senja Berkilau** | `Assets/Scenes/Level2.unity` | Nuansa matahari terbenam jingga-ungu dengan rintangan lebih menantang seperti *Moving Platform*, *Piranha Plant*, dan *Hidden Block* (`bgm_sunset`). |
| **3** | **World 1-3** | **Malam Kastil** | `Assets/Scenes/Level3.unity` | Suasana malam berbintang dengan bulan purnama, siluet kastil, dan lampu jalan; diakhiri duel Mini-Boss **King Goomba** sebelum mencapai *Flagpole* (`bgm_night` → `bgm_boss`). |

---

## Kontrol Permainan

| Tombol | Aksi |
| :--- | :--- |
| `A` / `D` atau `←` / `→` | Bergerak ke kiri / kanan |
| `Space` | Lompat (*Coyote Time* & *Jump Buffer* aktif) |
| `Esc` atau `P` | Pause / Resume permainan & menutup popup menu |

---

## Screenshots

### Main Menu
![Main Menu - MARIO BOS](docs/screenshots/main-menu.png)

### World 1-1 — Padang Rumput
![World 1-1 Padang Rumput](docs/screenshots/world-1-1-padang-rumput.png)

### World 1-2 — Senja Berkilau
![World 1-2 Senja Berkilau](docs/screenshots/world-1-2-senja-berkilau.png)

### World 1-3 — Malam Kastil
![World 1-3 Malam Kastil](docs/screenshots/world-1-3-malam-kastil.png)

### Pertarungan Mini-Boss — King Goomba
![Boss Fight King Goomba](docs/screenshots/boss-king-goomba.png)

### Layar Level Selesai & Rincian Skor
![Level Complete Screen](docs/screenshots/level-complete.png)

---

## Teknologi yang Digunakan

- **Game Engine:** Unity `2021.3.24f1` (Built-in 2D Render Pipeline)
- **Bahasa Pemrograman:** C# (.NET)
- **Unity Packages:**
  - `com.unity.2d.sprite` (`1.0.0`) & `com.unity.2d.tilemap` (`1.0.0`)
  - `com.unity.cinemachine` (`2.8.9`) — Kamera dinamis & *Screen Shake*
  - `com.unity.textmeshpro` (`3.0.6`) — Tipografi HUD, menu, dan *floating text*
  - `com.unity.ugui` (`1.0.0`) — Sistem antarmuka (HUD, Pause, Settings, World Map, Credits)
- **Penyimpanan Data:** Unity `PlayerPrefs` (High Score, perolehan 3 Bintang per level, preferensi volume BGM/SFX)

---

## Cara Menjalankan Proyek di Unity Hub

1. **Clone repository ini:**
   ```bash
   git clone https://github.com/kttsumantre/project-game-MarioBOS-unityHub.git
   ```
2. **Buka Unity Hub**, masuk ke tab **Projects**, lalu klik **Add** → **Add project from disk**.
3. Pilih folder hasil clone (`project-game-MarioBOS-unityHub` / `MarioLikeGame`).
4. Pastikan versi Unity Editor **2021.3.24f1** (atau versi 2021.3 LTS yang kompatibel) sudah terpasang, lalu buka proyeknya.
   > *Catatan: Pembukaan pertama kali membutuhkan waktu beberapa saat karena Unity akan membuat ulang folder `Library/` secara otomatis.*
5. Setelah Editor terbuka, buka scene utama melalui jendela **Project**:
   ```
   Assets/Scenes/MainMenu.unity
   ```
6. Pastikan urutan scene di **File → Build Settings** sudah sesuai:
   - `0` — `Assets/Scenes/MainMenu.unity`
   - `1` — `Assets/Scenes/MainScene.unity`
   - `2` — `Assets/Scenes/Level2.unity`
   - `3` — `Assets/Scenes/Level3.unity`
7. Klik tombol **Play (▶)** di toolbar Unity Editor untuk mulai bermain!

---

## Struktur Folder

```text
MarioLikeGame/
├── Assets/
│   ├── Editor/                 # Script editor helper (MarioProjectBuilder.cs)
│   ├── Prefabs/                # Prefab objek game (Coin, Mushroom)
│   ├── Resources/
│   │   └── Audio/              # BGM per tema, musik menu/boss, dan efek suara (SFX)
│   ├── Scenes/                 # Scene game (MainMenu, MainScene, Level2, Level3)
│   ├── Scripts/                # Seluruh skrip C# gameplay, musuh, boss, HUD, VFX & audio
│   ├── Sprites/                # Aset pixel-art (Player, Blocks, Items, Themes, UI, Backgrounds)
│   └── TextMesh Pro/           # Aset dan shader TextMeshPro
├── docs/
│   └── screenshots/            # Tangkapan layar game untuk dokumentasi README
├── Packages/                   # Daftar package Unity (manifest.json & packages-lock.json)
├── ProjectSettings/            # Konfigurasi proyek Unity (Build Settings, Tags, Layers, Physics2D)
├── .gitignore                  # Konfigurasi ignore standar proyek Unity
└── README.md                   # Dokumentasi proyek
```

---

## Lisensi & Catatan

Proyek ini dikembangkan sebagai proyek game platformer 2D menggunakan Unity Hub. Folder build dan cache lokal (`Library/`, `Temp/`, `Obj/`, `Build/`, `Builds/`, `Logs/`, `UserSettings/`, serta file `.csproj`/`.sln`) sengaja diabaikan melalui `.gitignore` agar ukuran repository tetap ringan dan bersih.
