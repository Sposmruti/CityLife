# Dusk District: Unity setup guide

Realistic mobile city sim: walk, drive, firefighter missions, XP and levels, character and car customization.

## 0. One change to your plan
Ready Player Me shut down on 31 Jan 2026, so it cannot be used. Pick one of these for characters instead:
- **Mixamo + CharacterCustomizer.cs (recommended to start).** Free, works offline, no vendor risk.
- **Modular character packs** from the Asset Store (separate hair, tops, pants meshes). Best for real outfits and hairstyles.
- **Avatar SDK MetaPerson or Avaturn** for selfie-to-avatar (paid at scale). **Genies SDK** is a free stylized option for Unity.
Check each license and pricing page yourself before committing.

## 1. Install
1. Install **Unity Hub**, then **Unity 6 LTS (6000.x)**.
2. Add modules: **Android Build Support** (with OpenJDK, Android SDK and NDK).
3. New project: **Universal 3D (URP)** template. Name it `DuskDistrict`.
4. Copy `Assets/Scripts` from this zip into your project's `Assets` folder.

## 2. Project Settings (do these first)
- Player > Other Settings > **Active Input Handling = Both** (scripts use the Input Manager for keyboard testing).
- Player > Other Settings: Scripting Backend **IL2CPP**, Target Architectures **ARM64**, Minimum API **24+**, Target API: latest.
- Player > Resolution: Default Orientation **Landscape Left/Right**.
- Edit > Project Settings > Quality: set mobile level shadow distance about 60, soft shadows, MSAA 2x or 4x.
- Window > TextMeshPro > **Import TMP Essential Resources** when prompted.
- Tags/Layers: create layers `Ground`, `Buildings`. Set CameraFollow.obstacleMask to `Buildings`.

## 3. Assets to download (check each license)
| Need | Where |
|---|---|
| City, roads, houses | Unity Asset Store or Fab.com (search "modern city", "houses", "street props"). Free low-poly: Kenney, Quaternius |
| Cars | Asset Store / Fab (cars with separate wheel meshes). Sketchfab downloadable models, check license |
| Fire and water | Asset Store (free particle packs) or Unity's built-in Particle System |
| Character and animations | **mixamo.com**: pick a character, download as FBX for Unity (With Skin). Then download Idle, Walking, Running as "Without Skin" |
| Sky and lighting | HDRI skies from Poly Haven (free CC0) |

### Mixamo steps
1. Sign in at mixamo.com, choose a character, download **FBX for Unity**.
2. In Unity select the FBX > Rig tab > Animation Type **Humanoid** > Apply.
3. Create an **Animator Controller**: add a float parameter `Speed`, build a Blend Tree (Idle at 0, Walk at about 0.5, Run at 1).
4. Put the character under the `Player` object as the `visual` child.

## 4. Scene wiring

### Managers
- Empty `GameManager` with **GameManager.cs**.
- Empty `Missions` with **MissionManager.cs**: assign player, car, prefabs (beacon, fire, coin), and drop 20 to 40 empty objects around streets into `spawnPoints`.

### Player
`Player` (empty root) + CharacterController (height 1.8, center y 0.9) + **PlayerController** + **WaterSpray**.
- cameraTransform = Main Camera, camFollow = Main Camera's CameraFollow, car = your car, visual = the model child.
- WaterSpray: water = hose ParticleSystem on the hand, nozzle = child pointing forward.

### Camera
Main Camera + **CameraFollow**. Obstacle mask = Buildings.

### Car
1. Car model root + **Rigidbody** (mass 1400, drag 0.05, angular drag 1) + **CarController**.
2. Add 4 child **WheelColliders** (radius about 0.35, suspension distance 0.2, spring 35000, damper 4500) placed at the wheel positions.
3. Assign wheel meshes, a low `centerOfMass` empty, and `exitPoint` empty at the driver door.

### Prefabs
- **Beacon**: a tall transparent cylinder, unlit mint material.
- **Fire**: ParticleSystem(s) + point Light + trigger SphereCollider + **FireSpot** (assign flames and light).
- **Coin**: small cylinder, trigger collider, **Coin** script.

### UI (Canvas, Scale With Screen Size 1920x1080)
- Joystick: Image (raycast on, pivot 0.5) + **VirtualJoystick**, child `handle` Image.
- Right half invisible Image with **LookPad**.
- Buttons: Gas, Brake, Nitro, Spray with **HoldButton** (set kind). Drive/Exit button's OnClick calls `PlayerController.ToggleCar`.
- Minimap: second Camera (orthographic size 80, looks down) + **MinimapCamera**, renders to a RenderTexture shown in a circular RawImage (use a Mask).
- HUD object with **HUD.cs**, assign every field. Make `xpFill` and `healthFill` Images use Image Type: Filled, Horizontal.
- Customization panel buttons: OnClick to `CharacterCustomizer.SetHair(2)`, `SetCar(3)` etc. Locked items stay inactive until the level is reached.

## 5. Make it look good (URP)
- Add a **Global Volume** with Post-processing: Bloom, Tonemapping (ACES), Color Adjustments, Vignette, SSAO (Renderer Feature), light Motion Blur.
- Lighting: one Directional Light (sunset), baked GI for static buildings, Light Probes around streets, Reflection Probe.
- Wet roads: smoothness 0.8 asphalt material at dusk.
- Use LODs on buildings and cars, GPU instancing on props, occlusion culling for the city.

## 6. Build for Android
1. File > Build Profiles > Android > **Switch Platform**.
2. **APK** for testing: enable "Development Build" off, Build and Run on a USB phone with USB debugging on.
3. **AAB** for Google Play: tick "Build App Bundle (Google Play)". Create a keystore in Player > Publishing Settings and **back it up**.
4. Texture compression **ASTC**, target 60 FPS, test on a mid-range phone, not only your best one.

## 7. Test order
1. Walk around with the joystick. 2. Enter and drive the car. 3. Run a Walk mission. 4. Fire mission (spray with F on PC). 5. Coins mission. 6. Customize and relaunch to confirm it saves.
