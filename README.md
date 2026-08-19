# VR Weapon Mechanics & Reload System (Unity XR)

An interactive Virtual Reality (VR) interaction prototype developed in Unity, focusing on physics-based firearm handling, realistic magazine reloading mechanics, and XR controller haptic feedback.

---

## 🎯 Key Mechanics

- **Physics-Based Grabbing**: Two-handed weapon stabilization, slide racking, and realistic grip physics via Unity XR Interaction Toolkit.
- **Magazine Insertion & Ejection**: Socket interactor logic for seamless mag reload, chamber clearing, and empty slide-lock state.
- **Target Range System**: Dynamic hit registration, bullet trajectory raycasting, and particle impact effects.
- **Cross-Platform XR Support**: Built on the OpenXR standard, compatible with Meta Quest, SteamVR, and PCVR headsets.

---

## 🛠️ Tech Stack & Requirements

- **Engine**: Unity 2022.3 LTS (or later)
- **Framework**: Unity XR Interaction Toolkit, OpenXR Plugin, Unity New Input System
- **Render Pipeline**: Universal Render Pipeline (URP) optimized for VR framerates (90+ FPS)

---

## 🚀 Setup & Development

1. Open **Unity Hub** and click **Add project from disk**.
2. Select the cloned repository folder.
3. Ensure the project is set to **Universal Windows Platform** or **Android (Quest)** in Build Settings depending on target device.
4. Open the primary testing scene located in `Assets/Scenes/AMMO.unity`.
5. Enter **Play Mode** using an XR Link cable or Quest AirLink.

---

## 📄 License

MIT © [Brilliant Gibran](https://github.com/brilliantgibrann16)
