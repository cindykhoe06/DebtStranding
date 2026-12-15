# Debt Stranding

> **A 3D First-Person Atmospheric Survival-Horror & Financial Literacy Game**

Game *survival-horror* orang pertama (3D First-Person) bertema literasi finansial yang dikembangkan sebagai proyek **UTS Game Development (`IF581-ELEN` / `IF581-LAB_E-EN`)** menggunakan **Unity 6 (`6000.5.10f1`)**. Pemain terjebak di dalam sebuah museum pada malam hari dan harus mengumpulkan koin untuk melunasi tagihan hutang berbunga majemuk sebelum ditagih secara paksa oleh petugas museum (*The Usher / Candleman*).

- **Engine**: Unity 6 (`6000.5.10f1`)
- **Link Proyek UTS (Google Drive)**: [Google Drive — Debt Stranding UTS](https://drive.google.com/drive/folders/1VyoEi6jNjLWzJKASKwXgr8nmFngJY-CO?usp=sharing)

---

## Anggota Tim

| Nama | NIM |
| :--- | :--- |
| Abthal Akbar | `00000121788` |
| Ceryne | `00000135652` |
| Cindy Permatasari Khoeniawan | `00000116433` |
| Francent Jienarta | `00000115728` |

---

## Konsep & Mekanisme Gameplay

### 1. Eksplorasi Awal (*Free Exploration / Wave 0*)
- Permainan dimulai dengan periode bebas tanpa hutang (`Debt: 0`).
- Selama hutang bernilai `0`, **Candleman** hanya berpatroli di koridor museum secara pasif dan tidak berbahaya, memberi waktu pemain untuk menjelajahi ruangan, membaca petunjuk, membuka pintu terkunci, dan mengumpulkan koin awal.
- *(Catatan: Laporan UTS merancang durasi siklus 5 menit, sementara konfigurasi default `waveDuration` pada `Assets/Scripts/GameManager.cs` dan teks `instructions.txt` di repo berjalan pada `180` detik / 3 menit per wave).*

### 2. Siklus Hutang & Bunga Majemuk 20% (*Compounding Interest*)
- **Wave 1**: Saat timer eksplorasi awal habis, tagihan pertama muncul sebesar **`20 Coins`**.
- **Wave berikutnya**: Setiap kali siklus waktu berakhir sebelum hutang dibayar, sistem menerapkan **bunga majemuk 20%** terhadap sisa hutang ditambah **`20 Coins`** tagihan baru:
  ```text
  Total Debt = Debt Lama + (Debt Lama × 20%) + 20
  ```
- **Peringatan Lonceng & Blackout**: Menjelang pergantian wave (`10` detik terakhir), lonceng museum berbunyi 3 kali. Saat timer habis, `BlackoutManager` memadamkan lampu museum sementara (`3–5` detik) dan `CoinManager` merelokasi koin yang tersisa ke titik acak baru di seluruh peta.

### 3. Petugas Museum (*The Usher / Candleman*)
`EnemyAI` menggunakan `NavMeshAgent` dengan 5 state (`Patrol`, `Chase`, `Search`, `Cooldown`, `Investigate`) dan mekanik menunduk otomatis (`CrouchZone` / deteksi kusen pintu) saat melewati pintu rendah:
- **Saat `Debt == 0`**: Candleman berpatroli sesuai *waypoint* dan dapat dipancing untuk memeriksa sumber suara **Gramophone** (*Daisy Bell*) di *Office Room*.
- **Saat `Debt > 0`**: Candleman menjadi agresif (*Chase*) dan memburu pemain berdasarkan jarak pandang (`viewDistance`), sudut pandang (`viewAngle`), serta suara langkah lari (`hearDistance`).
- **Saat Tertangkap**:
  - **Koin Cukup (`Coins >= Debt`)**: Tagihan langsung terbayar lunas (`PAID`), koin dipotong sejumlah hutang, `Debt` kembali ke `0`, dan `Settled Payment` bertambah `+1`.
  - **Koin Kurang (`Coins < Debt`)**: Terjadi *jumpscare* dan animasi serangan kamera (`FailedCaptureSequence`), pemain kehilangan **`1 Life`** (dari `3`), progres `Settled Payment` di-reset ke `0/3`, lalu pemain dikembalikan ke titik awal (*Lobby*).

### 4. Kondisi Menang & Kalah
- **Menang (`LUNAS`)**: Lunasi tagihan sebanyak **3 kali** (`Settled Payment: 3/3`) untuk membuka penghalang *Escape Way* di *Starting Room*, lalu capai `ExitTrigger` untuk menyelesaikan permainan.
- **Kalah (`GAGAL BAYAR`)**: Gagal membayar hingga kehilangan seluruh nyawa (`Lives: 0`), mengakibatkan kebangkrutan (*Game Over*).
- Kedua layar akhir (`EndScreenUI`) menampilkan ringkasan permainan serta tombol **`RETRY`** dan **`MAIN MENU`**.

---

## Antarmuka & HUD

### Main Menu
Diatur oleh `MainMenuController.cs` pada scene `Assets/Scenes/MainMenu.unity` dengan latar museum atmosferik (`BackgroundDrift`, `FogScroller`, `MenuCameraDrift`, `LightFlicker`, `UIGlitch`), animasi struk tombol (`ReceiptMenuButton`), `MoneyTicker`, serta panel **Rules** dan **Settings** (`SettingsManager` & `SettingsPanelUI`).

### In-Game HUD
- **Kiri Atas**: Jumlah **`Coins`** yang dimiliki dan **`Debt`** (tagihan aktif).
- **Kanan Atas**: Hitung mundur **`Next Bill In`** (berubah merah saat `<= 15` detik) dan status **Wave / Objective** (`Free Exploration`, `Wave X`, atau `Exit is open!`).
- **Kiri Bawah**: Sisa nyawa (**`♥ ♥ ♥`**), progres **`Settled Payment: X/3`**, dan status kepemilikan kunci (`Key: None`, `Office Key`, `Repair Key`).

---

## Kontrol

| Input | Aksi |
| :--- | :--- |
| **`W` `A` `S` `D`** | Bergerak (*Move*) |
| **`Mouse`** | Mengarahkan pandangan (*Look*) |
| **`Left Shift` / `Right Shift`** | Berlari (*Sprint*) |
| **`E`** | Interaksi dengan objek (koin, pintu, laci, catatan, lukisan, gramophone) |
| **`F`** | Menyalakan / mematikan senter *(jika `flashlight` terpasang di `PlayerController`)* |
| **`Tab` / `I`** | Membuka panduan / aturan permainan (*Visitor Rules*) |
| **`Esc`** | Membuka menu pause |

### Debug Shortcuts *(Khusus Unity Editor — `DebugManager.cs`)*
| Input | Fungsi |
| :--- | :--- |
| **`F1`** | Mengaktifkan / menonaktifkan pergerakan Candleman |
| **`F2`** | Menambah `+10 Coins` |
| **`F3`** | Mengaktifkan / menonaktifkan mode kebal (*Invincible*) |

---

## Objek Animasi & Interaksi (`IInteractable`)

1. **Candleman (`Assets/Enemy/`)**: Model 3D, tekstur PBR, material, dan animasi keyframe dibuat khusus di **Blender** (`johnnycandleman.fbx`, `Candleman.controller`) dengan state `Idle`, `Walk`, `Run`, `Nunduk`, dan `Attack` (`bacok.001`).
2. **Koin (`CoinItem.cs`)**: Berputar terus-menerus pada sumbu vertikal dan bergerak naik-turun (*bobbing*) sebelum diambil dengan tombol `E`.
3. **Pintu & Kunci (`DoorController.cs`, `KeyPickup.cs`, `KeyInventory.cs`)**: Animasi pintu berayun halus disertai pengecekan kunci (`OfficeKey` dan `RepairKey`).
4. **Teka-teki Lukisan & Catatan (`PaintingKeyDrop.cs`, `ReadableNote.cs`)**: Lukisan di *Main Gallery* dapat diperiksa untuk memiringkan bingkai dan menjatuhkan kunci tersembunyi ke lantai dengan simulasi fisika `Rigidbody`.
5. **Laci (`SlidingDrawer.cs`)**: Animasi geser buka-tutup secara halus untuk mengecek isi laci.
6. **Lampu & Blackout (`BlackoutManager.cs`)**: Efek lampu berkedip hingga padam total selama beberapa detik setiap pergantian wave.
7. **Gramophone (`Gramophone.cs`)**: Piringan hitam berputar sambil memutar musik spasial *Daisy Bell* untuk memancing Candleman menuju *Office Room* ketika `Debt == 0`.

---

## Struktur Proyek

```text
DebtStranding/
├── .gitattributes                  # Konfigurasi Unity YAML & Git LFS untuk aset biner
├── .gitignore
├── README.md
└── Assets/
    ├── Art/                        # Aset UI, latar menu, fog, receipt paper, layar Win/Lose
    ├── Audio/                      # Ambience, musik menu, chase track, SFX, & MainMixer
    ├── Coins/                      # Pack model & prefab koin (Stylized Coin Pack)
    ├── Enemy/                      # Model FBX Candleman, tekstur, material, & Animator Controller
    ├── Fonts/                      # Font VT323 & TextMeshPro SDF asset
    ├── Keys/                       # Model, material, & prefab kunci 3D
    ├── Map Assets/                 # Aset lingkungan museum & properti 3D:
    │   ├── Customizable Lights and Candles/
    │   ├── Fountain/
    │   ├── Furniture Mega Pack/
    │   ├── Materials/
    │   ├── Paintings/
    │   ├── Persian_Carpet_URP/
    │   ├── Stylized Retro Room/
    │   └── ZNS3D/
    ├── Materials/                  # Material tambahan
    ├── N2Studio/                   # Aset pendukung ruangan/map
    ├── Resources/Text/             # Teks instruksi (instructions.txt) & petunjuk (clue_key.txt)
    ├── Scenes/
    │   ├── MainMenu.unity          # Scene menu utama
    │   ├── SampleScene.unity
    │   ├── Test_Candleman.unity    # Scene uji animasi & AI Candleman
    │   └── Main Scene/             # Data NavMesh (NavMesh-Navigation.asset)
    └── Scripts/
        ├── GameManager.cs          # Pengelola wave, bunga majemuk 20%, nyawa, HUD, & win/lose
        ├── EndScreenUI.cs          # Panel hasil akhir LUNAS & GAGAL BAYAR
        ├── DebugManager.cs         # Shortcut debug khusus Unity Editor
        ├── Gramophone.cs           # Pemutar musik pancingan AI & animasi piringan hitam
        ├── MainMenu.cs
        ├── OfficeAudioTrigger.cs
        ├── GameMechanics/
        │   ├── BlackoutManager.cs  # Efek lampu berkedip/padam & respawn koin
        │   ├── CoinItem.cs         # Animasi & pengambilan koin
        │   ├── CoinManager.cs      # Pool & spawn acak koin per wave
        │   ├── ExitTrigger.cs      # Pemicu kemenangan saat menyentuh pintu keluar
        │   ├── IInteractable.cs    # Antarmuka objek interaksi [E]
        │   ├── ReadableNote.cs     # Catatan petunjuk interaktif
        │   ├── RoomKey.cs
        │   ├── SlidingDrawer.cs    # Animasi laci geser
        │   ├── Door Key/           # DoorController, KeyInventory, KeyPickup, PaintingKeyDrop
        │   ├── Enemy/              # EnemyAI & CrouchZone
        │   └── Player/             # PlayerController & PlayerInteraction
        └── Menu/                   # MainMenuController, SettingsManager, animasi UI & kamera menu
```

---

## Cara Membuka Proyek

1. **Install Git LFS** (wajib agar aset biner seperti `.fbx`, `.png`, `.jpg`, `.mp3`, dan `.ttf` terunduh utuh sesuai `.gitattributes`):
   ```bash
   git lfs install
   git clone https://github.com/cindykhoe06/DebtStranding.git
   cd DebtStranding
   git lfs pull
   ```
2. **Buka di Unity Hub** menggunakan **Unity `6000.5.10f1` (Unity 6)**.
3. **Catatan Scene**: Pada repositori Git ini tersedia `Assets/Scenes/MainMenu.unity`, `SampleScene.unity`, `Test_Candleman.unity`, serta `Assets/Scenes/Main Scene/NavMesh-Navigation.asset` (berkas `Main Scene.unity`
