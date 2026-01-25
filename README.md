# 🎧 Echo Trail

**Audio-Only Adventure Game | Accessibility-First Design | Unity (C#)**

[![Unity](https://img.shields.io/badge/Unity-2021+-black.svg?style=flat&logo=unity)](https://unity.com/)
[![C#](https://img.shields.io/badge/C%23-239120?style=flat&logo=c-sharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)
[![License](https://img.shields.io/badge/License-Educational-blue.svg)](LICENSE)

---

## Run the Game (APK)

You can play the game directly on an Android device using the provided APK file.
Steps to Run the APK
1. Download the APK from the repository:
2. Go to the Releases section or open the apk/ folder in the repo.
3. Transfer the APK to your Android device (or download it directly on the device).
4. On your Android device:
	Go to Settings → Security
	Enable Install unknown apps (or Allow from this source).
5. Tap the APK file and install it.
6. Launch the game from your app drawer and start playing 🎮

⚠️ Note: This APK is safe and intended for educational/demo purposes only.

## ⚡ TL;DR

**What it is:**  
Echo Trail is an audio-only adventure game designed to be fully playable without visuals, using spatial audio, narration, and recovery-first interaction design.

**Why it matters:**  
Most accessibility features are added late. This project treats accessibility as the primary design constraint, resulting in clearer interaction, lower cognitive load, and better usability for all players.

**What I built:**  
- Spatial audio navigation system (direction + distance via sound)
- Narration queue to prevent audio overlap and manage priority
- HELP / REPEAT recovery commands for fail-safe gameplay
- Modular Unity architecture designed for scaling to new levels

**Who it's for:**  
Blind and low-vision players — also tested with sighted players using eyes-free gameplay.

**Skills demonstrated:**  
Unity (C#), accessibility-first UX, human factors engineering, spatial audio systems, usability testing, systems thinking.

---

## 📖 Overview

Echo Trail is an **audio-first, accessibility-centered game** that demonstrates how immersive gameplay can be built entirely through sound. Players navigate environments, locate objectives, and recover from errors using 3D spatial audio cues, narration, and interaction feedback—without relying on visuals or UI.

The project applies **human factors engineering principles** to audio design, interaction pacing, and error recovery, making it both inclusive and engaging.

---

## 🎯 Why This Project Matters

Accessibility is often treated as an enhancement. **Echo Trail treats it as the core design problem.**

- ✅ Fully playable by blind and low-vision users
- ✅ Designed using human factors and cognitive workload principles
- ✅ Demonstrates how inclusive design improves clarity for all users
- ✅ Built as a scalable foundation for future audio-only games

---

## ✨ Key Features

### 🎧 Spatial Audio Navigation
Direction and distance conveyed through 3D sound cues

### 🔁 Recovery-First Interaction Design
HELP / REPEAT commands allow re-orientation without penalty

### 🧠 Low Cognitive Load Design
Audio hierarchy, pacing, and redundancy reduce confusion

### ♿ Accessibility-First Architecture
No dependency on visual UI or text

### 🧩 Modular & Scalable Structure
Level 1 serves as a reference implementation

---

## 🛠️ Tech Stack

| Component | Technology |
|-----------|------------|
| **Engine** | Unity |
| **Language** | C# |
| **Audio** | Unity Spatial Audio, AudioSources, custom narration queue |
| **Version Control** | Git & GitHub |

---

## 🏗️ Architecture Highlights

### Narration Queue System
Prevents overlapping audio and manages priority between narration, hints, and effects

### Room & Interaction Controllers
Modular scripts for environment logic and feedback

### Audio Cue Grammar
Consistent patterns for direction, distance, and interaction feedback

### Fail-Safe Design
Players are never blocked by missed information

---

## 📁 Project Structure

```
EchoTrail/
│
├── Assets/
│   ├── Scripts/
│   │   ├── Gameplay/
│   │   ├── Audio/
│   │   └── Systems/
│   ├── Audio/
│   │   ├── SFX/
│   │   └── Narration/
│   ├── Scenes/
│   │   ├── MainMenu.unity
│   │   └── Cave_Floor1.unity
│
├── ProjectSettings/
├── Packages/
└── README.md
```

---

## 🧪 Usability Testing

### Participants
- Blind / low-vision user
- Sighted user (eyes-free play)

### Evaluated
- Spatial audio clarity (direction + distance)
- Navigation accuracy
- Recovery flows (HELP / REPEAT)
- Comfort, safety, and enjoyment

### Key Outcomes
- ✅ Recovery commands significantly reduced frustration
- ✅ Audio hierarchy improved confidence and learnability
- ✅ Onboarding was effective within ~1 minute

---

## 💡 Skills Demonstrated

- Accessibility-first interaction design
- Unity game development (C#)
- Spatial audio systems
- Human factors & usability testing
- Cognitive workload management
- Rapid prototyping and iteration

---

## 📚 Lessons Learned

- Accessibility constraints lead to stronger design decisions
- Audio systems require stricter control than visual UI
- Recovery mechanisms are essential in inclusive systems
- Small timing and volume changes can greatly affect usability

---

## 🚀 Future Development

- [ ] Expanded environments and soundscapes
- [ ] Customizable audio settings (pace, verbosity, comfort)
- [ ] Larger usability studies with blind and low-vision users
- [ ] Extraction into a reusable Audio-Only Game Framework

---

## 🎓 Academic Context

Developed for a graduate-level **Human Factors Engineering** course at **Tufts University**.

---

## 📄 License

Educational and portfolio use.

---

## 👋 About Me

Human Factors Engineering graduate student focused on accessible systems, interaction design, and applied UX engineering.

**LinkedIn:** [www.linkedin.com/in/priyansh-khatri-3262691a7](https://www.linkedin.com/in/priyansh-khatri-3262691a7)

---

⭐ **If you found this project interesting, please consider starring the repository!**