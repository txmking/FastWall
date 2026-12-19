<div align="center">
  <img src="icon.png" alt="FastWall Logo" width="128" height="128" />
  <h1>FastWall</h1>
  <p><strong>Ultra-Lightweight Native Windows Wallpaper Changer — 0% GPU/VRAM, Smooth VSync Crossfade, 9 Languages, Built for 10,000+ Images</strong></p>

  <p>
    <img src="https://img.shields.io/badge/Platform-Windows%2010%20%2F%2011-0078D6?style=flat-square&logo=windows" alt="Windows 10/11" />
    <img src="https://img.shields.io/badge/GPU%20%2F%20VRAM-0%25%20Usage-2EA44F?style=flat-square" alt="0% GPU Usage" />
    <img src="https://img.shields.io/badge/Memory-~10--20%20MB-blue?style=flat-square" alt="Low RAM" />
    <img src="https://img.shields.io/badge/UI%20Languages-9%20Built--in-teal?style=flat-square" alt="9 Languages" />
    <img src="https://img.shields.io/badge/Dependencies-Zero%20(Native%20Win32)-orange?style=flat-square" alt="Zero Dependencies" />
  </p>

  <p>
    <a href="#-why-fastwall">Comparison</a> •
    <a href="#-key-features">Features</a> •
    <a href="#-quick-start">Quick Start</a> •
    <a href="#-configuration">Configuration</a> •
    <a href="#-multilingual-overview-多语言简介">中文 / 日本語 / 한국어 / Español / Deutsch / Français / Русский</a>
  </p>
</div>

---

**FastWall** is a native, zero-dependency Windows desktop wallpaper slideshow tool engineered for massive local image collections (**10,000 to 100,000+ photos**). Unlike heavy live wallpaper engines that consume hundreds of megabytes of RAM and GPU VRAM, FastWall renders **VSync-synchronized cross-dissolve transitions** directly behind desktop icons with **0% GPU/VRAM overhead**, **zero disk cache thrashing**, **0% idle CPU**, and **built-in 9-language auto-detection**.

## ⚡ Why FastWall?

| Feature | **FastWall** | Wallpaper Engine / Lively | Windows Built-in Slideshow |
| :--- | :---: | :---: | :---: |
| **GPU / VRAM Usage** | **0%** (Native GDI) | High (DirectX / WebView) | 0% |
| **Memory Footprint (10k+ pics)** | **~10–20 MB** | 150–600+ MB | Medium |
| **Fast Switching (2s / 3s / 5s)** | **Yes (1s – 24h)** | Yes | No (Min ~20s–1min) |
| **Smooth Cross-Dissolve** | **Yes (DwmFlush VSync)** | Yes | Often hard-cuts on fast intervals |
| **True Non-Repeating Shuffle** | **Persistent across reboots** | Session-only | Resets frequently |
| **Disk Wear (Transcoded Cache)** | **Zero writes** | Low | Rewrites cache every switch |
| **Auto-Pause When Desktop Covered** | **Yes (Maximized & Fullscreen)** | Fullscreen only | No |
| **Built-in Multilingual UI** | **9 Languages (Auto-detect)** | Multi | OS Language |

## ✨ Key Features

- **0% GPU & VRAM Overhead**: Attaches cleanly to Windows' native desktop `WorkerW` layer behind icons and blends frames via `msimg32.dll` (`AlphaBlend`) + `DwmFlush` VSync—leaving 100% of your GPU free for gaming, AI generation, or video editing.
- **9-Language Native UI (Zero External Files)**: Automatically matches your Windows UI language on startup and lets you switch live from the tray menu: **English, 简体中文, 繁體中文, 日本語, 한국어, Español, Deutsch, Français, Русский**.
- **Built for 10,000+ Local Image Libraries**: Indexes only file paths in memory (no thumbnail caching, no RAM bloat) and recursively scans `.jpg`, `.jpeg`, `.png`, and `.bmp`.
- **Silky-Smooth Cross-Dissolve Transitions**: Pure overlapping fade with cosine easing and VSync synchronization. Tune speed on the fly (`0.7s` / `1.2s` / `1.8s` / `2.5s`).
- **True Non-Repeating Deck Shuffle**: Fisher-Yates shuffling backed by `played_history.log`. Every image displays once before a new cycle begins—even across reboots, kills, or folder reloads.
- **Real-Time Folder Monitoring**: Powered by `FileSystemWatcher`. Newly added images or folders are merged immediately into the live unplayed pool.
- **Smart Auto-Pause (0% Idle CPU)**: Automatically pauses whenever maximized windows, fullscreen games/videos, or the lock screen cover your desktop, and resumes instantly on `Win + D`.
- **Smart Aspect-Ratio & Multi-Monitor Support**: Fills matching ratios, applies soft blurred side-fill for portrait/ultrawide mismatches (no awkward cropping or black bars), and respects EXIF orientation.

## 🚀 Quick Start

### Option 1: Portable Release (Recommended)
1. Download `FastWall-Portable.zip` from the [**Releases**](../../releases) page and extract it anywhere.
2. Run `FastWall.exe`.
3. Select your wallpaper folder on first launch—FastWall starts smoothly cycling immediately.

### Option 2: Build from Source in 5 Seconds (Zero SDK Required)
Compiles directly using the `.NET Framework 4.x` compiler (`csc.exe`) pre-installed on every Windows 10/11 PC—**no Visual Studio, no .NET SDK, and no third-party packages required**:

```bat
git clone [https://github.com/txmking/FastWall.git](https://github.com/txmking/FastWall.git)
cd FastWall
build.bat
```

## ⚙️ Configuration

FastWall automatically creates a local `config.ini` alongside `FastWall.exe` (see `config.example.ini`):

| Key | Default | Description |
| :--- | :--- | :--- |
| `Folders` | *(empty)* | Wallpaper root directories separated by semicolons `;` (scans subfolders recursively). |
| `IntervalMs` | `3000` | Switch interval in milliseconds (`3000` = 3 seconds). |
| `TransitionMs` | `1200` | Cross-dissolve duration in milliseconds (`300` – `3500`). |
| `ScaleMode` | `Smart` | `Smart` (fill matching ratios, blurred side-fill for portraits), `Fill`, or `Fit`. |
| `PauseOnFullscreen` | `1` | `1` = automatically pause when maximized/fullscreen windows or lock screen cover the desktop. |
| `Language` | `auto` | `auto`, `en`, `zh-CN`, `zh-TW`, `ja`, `ko`, `es`, `de`, `fr`, `ru`. |

---

## 🌍 Multilingual Overview / 多语言简介

### 简体中文（Windows 零显存极速壁纸轮播工具）
**FastWall** 是一款专为 **10,000 张以上本地大图库** 打造的极致轻量 Windows 原生壁纸轮播工具：**0% 显存占用、约 10~20 MB 内存、零第三方依赖、不写系统盘缓存、内置 9 国语言界面**。支持秒级切换（默认 3 秒）、`DwmFlush` 垂直同步丝滑重叠淡入淡出、跨重启记忆进度（整套图库全部播完才重复）、实时监听新增图片、最大化窗口/全屏/锁屏自动暂停，以及右键托盘随时切换目录、轮播间隔、叠化速度与语言。

### 日本語（超軽量・VRAM 0% Windows 壁紙自動切替ツール）
**FastWall** は、10,000 枚以上のローカル画像ライブラリ向けに設計された超軽量・ネイティブ Windows 10/11 壁紙チェンジャーです。**GPU / VRAM 使用率 0%**、9 言語 UI 内蔵、外部ライブラリ不要で、`DwmFlush` 同期による滑らかなクロスフェード切り替え（2〜3 秒間隔対応）、再起動後も重複しないシャッフル履歴、フォルダのリアルタイム監視、画面被覆時の自動一時停止に対応しています。

### 한국어 (초경량 VRAM 0% 윈도우 배경화면 자동 변경 프로그램)
**FastWall**은 10,000장 이상의 대용량 로컬 이미지 폴더를 위해 설계된 초경량 Windows 10/11 네이티브 배경화면 슬라이드쇼 도구입니다. **GPU/VRAM 점유율 0%**, 9개 언어 UI 기본 내장, 부드러운 VSync 크로스페이드 전환(2~3초 빠른 간격 지원), 재부팅 후에도 중복 없는 랜덤 재생, 폴더 실시간 감지, 전체 화면/창 최대화 시 자동 일시정지를 지원합니다.

### Español (Cambiador de Fondos Ligero para Windows — 0% GPU)
**FastWall** es una herramienta nativa y ultracompacta para Windows 10/11 diseñada para colecciones de más de 10.000 imágenes. Consume **0% de GPU/VRAM**, incluye interfaz en 9 idiomas, transiciones suaves *crossfade* con VSync (desde 2–3 segundos), historial aleatorio persistente sin repeticiones, detección de nuevas imágenes en tiempo real y pausa automática cuando el escritorio está cubierto.

### Deutsch (Leichtgewichtiger Windows-Wallpaper-Wechsler — 0% GPU/VRAM)
**FastWall** ist ein extrem leichtgewichtiger, nativer Windows 10/11 Hintergrundbild-Wechsler für große Bildersammlungen (10.000+ Fotos). 0% GPU/VRAM-Auslastung, integrierte Oberfläche in 9 Sprachen, flüssige VSync-Überblendungen, dauerhafter Verlauf ohne Wiederholungen über Neustarts hinweg, Ordner-Überwachung in Echtzeit und automatische Pause bei verdecktem Desktop.

### Français (Changeur de Fond d'Écran Léger Windows — 0% GPU/VRAM)
**FastWall** est un outil natif ultra-léger pour Windows 10/11 conçu pour plus de 10 000 images locales : **0% GPU/VRAM**, interface intégrée en 9 langues, fondu enchaîné fluide synchronisé VSync, lecture aléatoire persistante sans répétition, surveillance de dossiers en temps réel et mise en pause automatique lorsque le bureau est recouvert.

### Русский (Лёгкая смена обоев Windows — 0% GPU/VRAM)
**FastWall** — сверхлёгкая нативная утилита для Windows 10/11 для коллекций от 10 000 изображений: **0% нагрузки на GPU/VRAM**, встроенный интерфейс на 9 языках, плавное наложение с VSync, сохранение истории без повторов после перезагрузки, отслеживание новых файлов в реальном времени и автопауза при перекрытии рабочего стола.

---

## 📄 License

MIT License — see [LICENSE](LICENSE) for details.