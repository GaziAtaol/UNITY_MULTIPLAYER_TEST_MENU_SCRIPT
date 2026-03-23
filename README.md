# Unity Multiplayer Test Menu Scripts

A pair of Unity C# scripts that provide a simple, ready-to-use UI flow for a multiplayer game built with **Unity Netcode for GameObjects (NGO)**.

---

## Overview

| Script | Scene | Purpose |
|---|---|---|
| `MainMenuManager.cs` | `MainMenu` | Play / Quit buttons on the title screen |
| `NetworkManagerUI.cs` | `Bootstrap` | Host / Client / Server / Disconnect UI with live status feedback |

---

## Requirements

- **Unity** 2021.3 LTS or later (any version that supports Netcode for GameObjects)
- **Unity Netcode for GameObjects** package (`com.unity.netcode.gameobjects`) installed via Package Manager

---

## Scene Setup

### 1 — MainMenu Scene

1. Create a new scene called `MainMenu` (or rename an existing one).
2. Add a **Canvas** with:
   - A **Button** labelled *Play*
   - A **Button** labelled *Quit* (optional)
3. Create an empty **GameObject** (e.g. `MainMenuManager`) and attach `MainMenuManager.cs`.
4. In the Inspector, assign:
   - **Play Button** → the Play `Button` component
   - **Quit Button** → the Quit `Button` component *(optional)*
   - **Game Scene Name** → the exact name of your Bootstrap scene (default: `Bootstrap`)

> The script automatically registers `onClick` listeners at runtime, so you do **not** need to wire up the buttons via the Inspector's `OnClick()` event list.

---

### 2 — Bootstrap Scene

1. Create a scene called `Bootstrap` (must match the **Game Scene Name** in `MainMenuManager`).
2. Add a **NetworkManager** GameObject with the **NetworkManager** component from NGO and configure your transport (e.g. `UnityTransport`).
3. Add a **Canvas** with:
   - A **Button** labelled *Host*
   - A **Button** labelled *Client*
   - A **Button** labelled *Server*
   - A **Button** labelled *Disconnect* (shown only after a role is chosen)
   - A **Text** element for live status messages *(optional)*
   - A parent **Panel** GameObject that groups the above UI (optional but recommended)
4. Create an empty **GameObject** (e.g. `NetworkManagerUI`) and attach `NetworkManagerUI.cs`.
5. In the Inspector, assign:

   | Inspector Field | UI Element |
   |---|---|
   | **Host Button** | Host `Button` |
   | **Client Button** | Client `Button` |
   | **Server Button** | Server `Button` |
   | **Disconnect Button** | Disconnect `Button` |
   | **Menu Panel** | Parent `Panel` GameObject *(optional)* |
   | **Status Text** | Status `Text` component *(optional)* |

---

## How It Works

### MainMenuManager

```
Start()
 └─ Registers onClick listeners for Play and Quit buttons
 └─ Unlocks and shows the cursor

OnPlayButtonClicked()
 └─ Validates the scene name
 └─ Calls SceneManager.LoadScene(gameSceneName)

OnQuitButtonClicked()
 └─ In Editor  → stops Play mode
 └─ In Build   → calls Application.Quit()
```

### NetworkManagerUI

```
Start()
 └─ Registers onClick listeners
 └─ Hides the Disconnect button
 └─ Shows initial status text

OnEnable() / OnDisable()
 └─ Subscribes / unsubscribes to NGO events:
    • OnServerStarted
    • OnClientConnectedCallback
    • OnClientDisconnectCallback

OnHostClicked()   → NetworkManager.Singleton.StartHost()   + hides menu
OnClientClicked() → NetworkManager.Singleton.StartClient() + hides menu
OnServerClicked() → NetworkManager.Singleton.StartServer() + hides menu
OnDisconnectClicked() → NetworkManager.Singleton.Shutdown() + shows menu

Network events update the optional status Text in real time.
```

---

## Build Settings

Add both scenes to **File → Build Settings** in the correct order:

| Index | Scene |
|---|---|
| 0 | `MainMenu` |
| 1 | `Bootstrap` |

The game will start on the `MainMenu` scene (index 0) by default.

---

## Customisation Tips

- **Change the target scene**: Set **Game Scene Name** in `MainMenuManager`'s Inspector field.
- **Custom transport / relay**: Configure your transport on the `NetworkManager` component; the UI scripts are transport-agnostic.
- **Lobby / matchmaking**: Extend `OnHostClicked` / `OnClientClicked` to call a relay or lobby service before starting NGO.
- **TextMeshPro**: Replace the `UnityEngine.UI.Text` field in `NetworkManagerUI` with `TMPro.TMP_Text` for richer text rendering.

---

## License

This project is provided as-is for educational and prototyping purposes. Feel free to adapt it for your own projects.
