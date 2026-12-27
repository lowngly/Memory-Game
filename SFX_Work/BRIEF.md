# SFX BRIEF — Camei (Memory-Game) Cute & Cozy Tactile SFX

> Locked **ONE cohesive sonic DNA** across every game state (Main Menu, Card Spawn, Flip Open/Close, Match, Mismatch, Win Pop & Fanfare).

## 1. Visual Analysis & Interview Decisions
- **Game:** `Memory-Game` ("Camei" — Unity 6 URP 2D pixel-art card matching game)
- **Visual Style:** Pastel pink ribbon card backs, adorable chibi icons (`cabe`, `jeruk`, `pisank`, `pita`, `tas`, `muka`), retro `monogram` pixel font, bouncy scale pop animations (`0 -> 1.12 -> 1`).
- **YouTube Reference (Style/Acoustics ONLY — zero audio ripped/sampled):** `Cute & Cozy UI SFX Pack (200+ Sounds!)` by Case Portman Audio (`https://www.youtube.com/watch?v=DZHDPwzyyWg`)
  - Measured hit-zone acoustics: Centroid `1264 Hz`, `Sub 20–60 Hz: 0.2%`, `Low 60–200 Hz: 2.6%`, `LowMid 200–500 Hz: 29.9%`, `Mid 500–2k Hz: 55.4%`, `Presence 2k–6k Hz: 7.6%`, `Air 6k–16k Hz: 4.1%`, Stereo Width `0.13`, Crest `25.0 dB`.
- **Style Choice (User Approved):** Cute Cozy Tactile — real mouth/cork bubble pops, warm wood/kalimba/marimba, soft paper card flip, real glass/chime bells.
- **Background Bed (User Approved):** SFX only (clean, ready to pair with cozy BGM in Unity).
- **Target Use & Delivery (User Approved):** Unity game assets (`Assets/Audio/SFX/`, 48 kHz / 24-bit WAV) + automated C# audio manager integration in `Card.cs`, `CardController.cs`, and `MainMenuController.cs`.
- **Workflow / Tool (User Approved):** SoundCraft multi-track session (`.scraft`) + direct bounce from SoundCraft.

## 2. Single Sonic DNA (Shared Across ALL SFX)
- **Source Rule:** 100% verified real-world recorded foley ONLY. Zero code synthesis, zero AI audio, zero NC-flagged licenses if avoidable (CC0/CC-BY priority, every file logged in `SOURCES.md`).
- **3-Layer Cozy Tactile Anatomy:**
  1. **`POP / CLICK` (Tactile Onset):** Real mouth/finger cheek pops, real cork pop, real playing-card paper flick, light wooden tap.
  2. **`BODY` (Warm Pitch & Charm):** Real acoustic kalimba / marimba / xylophone / wooden block plucks (warm `250–1500 Hz` focus).
  3. **`SPARKLE / TAIL` (Cozy Reward):** Real small glass chime / glockenspiel / music box / celesta bell for `Start`, `Match`, and `Win`.
- **Spectral Rules (Cozy Indie Mode + Case Portman Ref Match):**
  - Generous HPF (`150–260 Hz` UI/pops/chimes, `220–320 Hz` paper card flips) — keep `Sub 20–60 Hz ≈ 0%`.
  - Soft LPF (`8.5–12 kHz`) so highs never sparkle harshly or cause listening fatigue.
  - Plump warm `LowMid 200–500 Hz` + sweet `Mid 500–2k Hz` centered around `900–2200 Hz` depending on SFX role.
- **Unified Space:** Warm cozy small room micro-reverb (`wet` kept subtle `0.08–0.18`, HF-damped) so every sound sits inside the same cozy tabletop room.
- **Dynamics & Loudness (Unity Game Assets):**
  - `UI_Start`: Peak `-4.0 dBFS`, True Peak `<= -1.2 dBTP`
  - `Card_Appear` (4 vars): Peak `-6.5 dBFS`, duration `0.09–0.13 s`
  - `Card_Flip_Open` (4 vars): Peak `-5.5 dBFS`, duration `0.18–0.22 s`
  - `Card_Flip_Close` (3 vars): Peak `-7.0 dBFS`, duration `0.16–0.20 s`
  - `Match_Found` (3 vars): Peak `-3.5 dBFS`, duration `0.48–0.55 s`
  - `Mismatch_Soft` (2 vars): Peak `-5.5 dBFS`, duration `0.34–0.38 s`
  - `Win_Disappear_Pop` (3 vars): Peak `-6.0 dBFS`, duration `0.11–0.14 s`
  - `Win_Fanfare`: Peak `-3.0 dBFS`, True Peak `<= -1.0 dBTP`, duration `~1.45 s` (**#1 happiest & brightest moment!**)

## 3. Anti-Regression Banned List
- Zero oscillators, zero noise generators, zero Python/numpy synthesized pops/chimes, zero AI audio.
- Zero Freesound files tagged `synth`, `digital`, `electronic`, `chiptune`, `8-bit`, `sfxr`, `bfxr`, `sine`, `oscillator`, `LMMS`, `Serum`, `Vital`.
- Never sample or rip audio from the YouTube reference video (`DZHDPwzyyWg`).
