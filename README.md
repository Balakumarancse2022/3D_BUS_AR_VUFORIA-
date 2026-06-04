# 🚍 3D Bus AR Vuforia - Augmented Reality Wire Harness Diagnostics

A Unity-based Augmented Reality (AR) application powered by the **Vuforia Engine SDK** to conduct real-time diagnostics on large vehicle electrical wiring harnesses. By superimposing color-coded 3D schematics (`.fbx` files) onto a physical bus chassis, this system guides field technicians directly to faulty wires based on live IoT telemetry.

---

## 🏗️ System Overview & Integration Flow

This Unity project represents the AR client-side execution module of the large vehicle maintenance platform. It synchronizes with a central dashboard via HTTP API polling:

```mermaid
graph TD
    Web[Web Dashboard / IoT Sensors] -->|Click Wire / Trigger Alert| Backend[Local Express API: /api/last-click]
    
    subgraph Unity AR App
        API[APIManager.cs] -->|Polls every 0.5s| Backend
        API -->|Parse JSON| Colors[Extracted Active Wire Colors]
        Colors -->|Trigger Events| DH[DataHandler.cs]
        
        DH -->|Zoom Cam| Focus[Move ARCamera to target Wire Transform]
        DH -->|Scale Mesh| Scale[Enlarge target wire segment: _red, _green, _blue]
        DH -->|Update UI| Text[TextMeshPro: Color is Red - Stop]
        
        Vuforia[Vuforia Target Engine] -->|Tracks Physical Bus| Model[Align 3D djbus.fbx & wire mesh paths]
    end
```

### 🧠 Core Unity Scripts
- **`APIManager.cs`**: Periodically polls the server URL (configured via Inspector, defaults to `http://vimal-pc:3001/api/last-click`) every `0.5` seconds. It processes color-coded wire alerts (comma-separated strings like `red, green`) and invokes the corresponding handlers.
- **`DataHandler.cs`**: Listens to active wire events. Upon triggering, it:
  1. Zooms the main AR viewport (`_ARCamera`) into predefined transform coordinates representing the faulty harness segment (`redZoomTransform`, `greenZoomTransform`, etc.).
  2. Smoothly scales the target wire model (`_red`, `_green`, or `_blue` objects) using `Vector3.Lerp` to highlight it.
  3. Updates the on-screen heads-up display text (`TextMeshProUGUI`) with relevant warning alerts (e.g., `"Color is Red - Stop"`).

---

## 🛠️ Technology Stack
- **Game Engine**: [Unity 3D](https://unity.com/) (Unity 2021.3+ LTS recommended)
- **AR SDK**: [Vuforia Engine SDK](https://developer.vuforia.com/) (handles Target Database, QCAR camera alignment, and spatial tracking)
- **Input System**: Unity Input System
- **Text Rendering**: TextMesh Pro
- **Networking**: `UnityEngine.Networking` (`UnityWebRequest`)

---

## 📂 Project Directory Structure
```bash
├── My project/
│   ├── Assets/
│   │   ├── Editor/                    # Custom editor extensions
│   │   ├── materials/                 # Color shaders for red/green/blue wire highlighting
│   │   ├── QuickOutline/              # Shader assets to overlay glowing outlines on wire meshes
│   │   ├── Resources/                 # System UI and default configuration prefabs
│   │   ├── Scenes/                    # Unity scenes configuration folder
│   │   │   └── finalvr.unity          # Active 3D/AR diagnostic scene
│   │   ├── Scripts/                   # Custom C# behavioral scripts
│   │   │   ├── APIManager.cs          # HTTP JSON polling and event dispatcher
│   │   │   └── DataHandler.cs         # Mesh scaling, camera translation, and HUD controls
│   │   ├── StreamingAssets/           # Vuforia XML/DAT local target databases
│   │   ├── TextMesh Pro/              # TMPro UI fonts and styling libraries
│   │   ├── djbus.fbx                  # 3D CAD model of the vehicle chassis
│   │   ├── finalwires1.fbx            # 3D wire harness paths model (Set 1)
│   │   ├── finalwires2.fbx            # 3D wire harness paths model (Set 2)
│   │   ├── finalwires3.fbx            # 3D wire harness paths model (Set 3)
│   │   └── Readme.asset               # Default project assets readme
│   ├── Packages/                      # Unity Package Manager manifest dependencies
│   ├── ProjectSettings/               # Input, tag, physics, and compilation settings
│   └── QCAR/                          # Qualcomm Augmented Reality configuration directories
└── README.md                          # Repository documentation
```

---

## 🚀 Setting Up the Unity Project

Follow these steps to run and edit the project in your local development environment:

### 1. Open in Unity Editor
1. Install [Unity Hub](https://unity.com/download) and ensure you have Unity 2021.3 LTS or a newer compiler installed.
2. Launch Unity Hub, click **Add** -> **Add project from disk**.
3. Select the folder **`My project`** inside the cloned directory and open it.

### 2. Configure Vuforia Engine
1. Obtain a free license key from the [Vuforia Developer Portal](https://developer.vuforia.com/).
2. In Unity, go to **Window** -> **Vuforia Configuration** (or press `Ctrl+Shift+V`).
3. Paste your license key into the **App License Key** field.
4. Verify the database configurations under the **Databases** section. Ensure the target database files are loaded from `Assets/StreamingAssets/`.

### 3. Connect to the Telemetry API
1. Select the **APIManager** GameObject in the hierarchy window.
2. In the inspector pane, configure the **API URL** variable:
   ```properties
   http://YOUR_LOCAL_IP:3001/api/last-click
   ```
   *Replace `YOUR_LOCAL_IP` with the IP address of the machine running your web server backend (or keep `localhost` if running on the same computer).*

### 4. Play and Test
1. Press the **Play** button in the top center of the Unity Editor.
2. Print or display your Vuforia Image/Model Target in front of your webcam.
3. Once tracked, the 3D bus model and its wire paths will align on the screen.
4. Trigger a wire click in the dashboard web page. The Unity viewport camera will automatically rotate, focus, and zoom onto the corresponding highlighted wire in 3D.
