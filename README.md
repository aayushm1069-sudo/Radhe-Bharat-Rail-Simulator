# Radhe-Bharat-Rail-Simulator# 🚆 Radhe Bharat Rail Simulator (RBRS) — Made in India 🇮🇳

[![Made in India](https://shields.io)](https://github.com)
[![Engine](https://shields.io)](https://godotengine.org)
[![License](https://shields.io)](LICENSE)
[![Status](https://shields.io)](../../releases)

**Radhe Bharat Rail Simulator (RBRS)** is an open-source, lightweight, high-fidelity Indian Rail Simulation Engine built from the ground up in **Godot 4 (.NET / C#)**.

---

## 🇮🇳 The Story & Mission Behind RBRS (A Movement for Indian Creators)

> *"You do not need a computer science degree or a traditional coding background to build something meaningful for your country—when your goal is dedicated to serving your nation and its people, pure imagination and determination can turn ideas into working code."*

* **Purely Made to Serve India (Free & Open-Source):** RBRS was built from the heart with zero profit motive—strictly as a free, open-source gift for Indian gamers, railfans, and creators.
* **Breaking Foreign Dependency Monopolies:** For years, Indian route creators and players have been forced to buy expensive foreign simulators and heavy third-party dependencies just to experience Indian Railways. RBRS eliminates that barrier completely.
* **Empowering Small & Big Indian Artists:** This engine is designed to give 100% creative and financial freedom to Indian 3D artists and route builders—allowing both independent beginners and established creators to distribute or sell their `.rbrs` routes and rolling stock at fair, reasonable prices decided solely by the artists, while enabling Indian gamers to enjoy authentic routes at a fraction of foreign simulator costs.
* **Built by a BBA 2nd Semester Student + AI:** This simulator was **not** created by a big gaming studio or corporate company. It was conceptualized, architected, and brought to life by a **single BBA 2nd Semester student** with a massive imagination—translating that vision into **2,600+ lines of functional C# code** with the power of AI. It stands as proof that management students and non-coders can build real, standalone applications for the nation when driven by purpose.

---

## 🌟 Why RBRS? (Key Engine Highlights)

With **2,600+ lines of clean, modular C# architecture**, RBRS handles core physics, Indian railway safety systems, and modding pipelines out of the box:

* **🇮🇳 Authentic Indian Railway Systems:**
  * **KAVACH Safety System:** Built-in collision-avoidance logic, automatic track-switching points, and 5-meter safety stops at Level Crossing (LC) gates.
  * **Realistic Cab & Locomotive Physics:** Mouse-drag throttle and air-brakes, 15 camera views, OHE neutral section power cuts, pantograph sparking, and interactive 3D cab switches (low/high horns, wipers, cab lights, top/rear headlights, and marker lights).
  * **Autonomous AI Traffic:** Independent AI trains running on schedules without ghost-movement bugs.
  * **Immersive Indian Atmosphere:** Dynamic platform coach LED indicators, station announcements, male/female vendor audio loops, and day/night pointsman signal exchanges.
* **🛠️ Mesh-Free Inbuilt Route Creator:**
  * Lay straight and curved tracks directly inside the game using a **Free-Fly Camera (`WASD + Shift`)** and mouse clicks.
  * Exports long routes and 3D model placements into ultra-lightweight `.rbrs` files (only a few Kilobytes!).
* **🔓 100% Open Security & Route Cryptography:**
  * Both the **`.rbrs` Package Security/DRM Architecture** and **Creator Route Cryptography** modules are kept completely open-source in this repository so developers can audit, debug, and strengthen asset protection together.

---

## 🎮 Game Instructions & Controls

### 1. How to Run the Build (Windows)
1. Go to the **[Releases](../../releases)** tab on the right and download `RBRS_v1.0_Windows.zip` (or the latest alpha build).
2. Extract the ZIP archive. *(Important: Keep the `.exe` file and the `data_Radhe Bharat Rail Simulator_windows_x86_64` folder in the same directory).*
3. Double-click `radhe-bharat-rail-simulator-.exe` to launch the simulator.

### 2. Main Menu & `.rbrs` Route Loading
* **Select Route:** Opens the custom file picker (`*.rbrs`) to load external routes, rolling stock, and audio packs.
* **Dispatch & Briefing Box:** Displays route metadata (Route, Activity, Run, Locomotive, Coaches) and lets you choose dynamic weather (**Clear Sunny, Monsoon Rain, Winter Fog, Thunderstorm**).
* **Route Creator:** Launches the inbuilt 3D track & prop editor.

### 3. Inbuilt Route Creator Controls
* **`W, A, S, D`:** Fly forward, backward, left, and right across the terrain.
* **`E` / `Q`:** Fly higher or lower.
* **`Shift` (Hold):** 5x super-fast fly speed for building long-distance routes.
* **`Right-Click` (Hold + Move Mouse):** Free-look 360° camera rotation.
* **`Left-Click`:** Place track control points or 3D props on the ground.
* **`Tab`:** Switch between **Track Laying Mode** and **3D Model Placement Mode**.
* **`Z`:** Undo the last placed track point or prop.
* **`Export as .rbrs`:** Automatically packages your layout into a ready-to-share `.rbrs` file.

---

## 🔧 What Needs to Be Changed & Improved (Community Roadmap)

As this is an **Alpha Developer & Community Test Release (`v0.1.0-alpha`)**, the core C# framework is complete, and we invite experienced Godot developers and 3D artists to help with the following:

1. **Main Menu `Play` Button Unlock Flow (`MainMenu.cs`):**
   * Currently, after selecting an `.rbrs` file and confirming `OK` in the Dispatch Briefing popup, the main `Play` button signal binding needs a final fix to smoothly transition into `node_3d.tscn`.
2. **Starter 3D Assets & Sample `.rbrs` Route Pack:**
   * The engine currently loads into a clean sandbox. We need community-contributed `.glb` models (Indian locomotives like WAP-7/WDG-4, LHB/ICF coaches, Indian railway stations, OHE poles, signals, and trees) bundled into a default starter `.rbrs` route.
3. **3D Procedural Track Mesh Generation:**
   * Connecting the `Curve3D` control points in `RbrsRouteCreator.cs` to a `PathFollow3D` / `CSGPolygon3D` rail extruder so continuous 3D steel rails and sleepers render along curves.
4. **Cryptography & Security Hardening:**
   * Reviewing and optimizing the open `.rbrs` encryption/decryption routines (`MainMenu.cs` & `RbrsRouteCreator.cs`) to handle both encrypted creator packs and unencrypted community test packs seamlessly.
5. **Weather Shaders & Cab Gauges:**
   * Connecting the selected weather metadata (`SUNNY`, `RAINY`, `FOGGY`, `THUNDERSTORM`) to live particle systems and linking live speed/brake pressure needles inside the 3D cab.

---

## 🤝 How to Contribute

We welcome every developer, 3D artist, sound designer, and railfan!
1. **Fork** this repository.
2. Create a new branch (`git checkout -b feature/AmazingFeature`).
3. Open the project in **Godot 4.x (.NET / C# Edition)** and make your improvements.
4. Submit a **Pull Request** explaining your changes.

---

*Built with passion in India 🇮🇳 by a BBA 2nd Semester Student & AI — Dedicated to the Indian Rail Simulation Community.*
## 🛡️ Seeking Co-Maintainers & Technical Leads
As a BBA student and solo creator of this open-source vision, I am actively looking for experienced **C# / Godot 4 developers** to step up as **Co-Maintainers**. 

If you are passionate about Indian Railways and open-source game development, start by contributing a few PRs or reviewing issues—trusted contributors will be invited as core maintainers to help lead this project from Alpha to a full Gamers Release! 🚂🇮🇳
## 💻 System Requirements (Lightweight Engine)
Because RBRS has zero heavy pre-loaded assets, hardware usage depends entirely on the `.rbrs` route pack you load:
* **Minimum (For Light/Medium Routes):** Windows 10/11 (64-bit), 8 GB RAM, Integrated/Entry GPU, 500 MB Free Storage (SSD recommended).
* **Recommended (For Ultra Graphics & Heavy 3D Routes):** 16 GB RAM, Dedicated/Modern Integrated Graphics (e.g., Radeon Vega / GTX), 512 GB SSD.

