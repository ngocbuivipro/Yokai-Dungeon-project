# AGENTS.md — YokaiDungeon

Hướng dẫn kỹ thuật & quy ước làm việc cho AI Agent và Developer trong dự án **YokaiDungeon**.

---

## 1. Tổng quan & Tech Stack

- **Tên dự án:** YokaiDungeon
- **Thể loại:** Top-down 2D Pixel Action Roguelite (chủ đề Nhật Bản / Yokai)
- **Mục tiêu:** Portfolio / CV Intern Unity Developer (ưu tiên kiến trúc sạch, dễ đọc, có Unit/PlayMode Test và tối ưu hiệu năng)
- **Unity Version:** `6000.6.10f1` (Unity 6 — **không** tự ý nâng/hạ version nếu không được yêu cầu)
- **Render Pipeline:** Universal Render Pipeline (URP 2D, `com.unity.render-pipelines.universal` `17.6.0`)
- **Packages cốt lõi đang dùng:**
  - `com.unity.inputsystem` (`1.20.1`) — New Input System
  - `com.unity.ugui` (`2.6.0`) — uGUI + TextMeshPro
  - `com.unity.2d.tilemap` & `com.unity.2d.tilemap.extras` (`9.0.1`) — Tilemap & Rule Tiles
  - `com.unity.2d.aseprite` (`6.0.0`) & `com.unity.2d.animation` (`16.0.1`)
  - `com.unity.test-framework` (`1.8.0`) — EditMode & PlayMode Tests

---

## 2. Cấu trúc thư mục (`Assets/_Project/`)

Tất cả tài nguyên và mã nguồn của game **phải** nằm trong `Assets/_Project/`. Không đặt script hoặc asset gameplay vào `Assets/Scenes/`, `Assets/Welcome/`, hay thư mục gốc `Assets/`.

```text
Assets/_Project/
├── Art/            # Sprites, Animations, Materials, Tilesets (Filter Mode = Point)
├── Audio/          # BGM, SFX, AudioMixer
├── Data/           # ScriptableObject assets (Player, Enemies, Rooms, Upgrades)
├── Prefabs/        # Prefab phân theo nhóm (Characters, Enemies, Environment, Projectiles, UI, VFX)
├── Scenes/         # Boot, MainMenu, Gameplay, GreyboxTest...
├── Scripts/
│   ├── Runtime/    # Core, Player, Combat, Enemies, Dungeon, Camera, UI
│   ├── Editor/     # Custom Inspectors, Editor tools
│   └── Tests/      # EditMode & PlayMode tests
└── Settings/       # URP / Input / Physics presets riêng của game
```

---

## 3. Quy ước Code C# & Kiến trúc

- **Namespace:** Dùng `YokaiDungeon.<Module>` (ví dụ: `YokaiDungeon.Player`, `YokaiDungeon.Combat`, `YokaiDungeon.Enemies`, `YokaiDungeon.Core`).
- **Naming Convention:**
  - Class, Struct, Enum, Method, Property, Event: `PascalCase`
  - Private / Serialized field: `_camelCase` (ưu tiên `[SerializeField] private` thay vì `public` field)
  - Local variable, parameter: `camelCase`
  - Constant: `UPPER_SNAKE_CASE` hoặc `PascalCase` (nhất quán trong từng file)
  - Interface: `IPascalCase` (ví dụ: `IDamageable`, `IPoolable`)
- **Kiến trúc & Best Practices:**
  - **Decoupling:** Dùng C# `event` / `Action` hoặc `ScriptableObject` Event Channel để giao tiếp giữa Gameplay và UI/Audio; tránh tham chiếu chéo cứng.
  - **Data-Driven:** Chỉ số Player, Enemy, Weapon, Omamori/Upgrade lưu trong `ScriptableObject` đặt tại `Assets/_Project/Data/`.
  - **Performance:** Không gọi `GetComponent`, `FindObjectOfType` / `FindFirstObjectByType`, hoặc cấp phát bộ nhớ lớn trong `Update` / `FixedUpdate`. Dùng Object Pooling cho đạn (projectiles), hit VFX, damage popup và enemy nếu spawn nhiều.
  - **Physics 2D:** Di chuyển vật lý (`Rigidbody2D.linearVelocity`) xử lý trong `FixedUpdate`, đọc input và animation/VFX xử lý trong `Update`. Dùng `LayerMask` rõ ràng cho Player, Enemy, Projectile, Wall/Obstacle.
- **Input System:** Chỉ dùng `com.unity.inputsystem` (Input Actions asset). **Cấm** dùng legacy `UnityEngine.Input` (`Input.GetAxis`, `Input.GetKeyDown`, v.v.).

---

## 4. Quy ước URP 2D & Pixel Art

- **Pixel Perfect Camera:** Dùng component `UnityEngine.Rendering.Universal.PixelPerfectCamera` tích hợp sẵn trong URP. **Không** cài package `com.unity.2d.pixel-perfect` (chỉ dành cho Built-in RP và gây xung đột với URP).
- **Import Sprite Pixel Art:**
  - `Filter Mode`: `Point (no filter)`
  - `Compression`: `None`
  - `Pixels Per Unit (PPU)`: Thống nhất một chuẩn cho toàn dự án (khuyến nghị `16` hoặc `32`, mặc định `16` cho tile 16x16).
  - Tắt Anti-Aliasing (MSAA = Disabled) trên URP Asset và Camera để giữ cạnh pixel sắc nét.

---

## 5. Git & Quản lý Asset

- Luôn commit file `.meta` đi kèm khi thêm/sửa/di chuyển/xóa file hoặc thư mục trong `Assets/`.
- Không sửa tay `Packages/manifest.json` nếu có thể cài qua Unity Package Manager (UPM) hoặc `unity command package`.
- Không chỉnh sửa `ProjectSettings/` hoặc `Assets/Settings/` ngoài phạm vi task nếu chưa thống nhất.

---

## 6. Kiểm thử & Definition of Done

- Logic thuần (tính damage, stat modifier, RNG/loot table, room graph, state machine thuần) nên tách khỏi `MonoBehaviour` để viết được **EditMode Unit Tests** trong `Assets/_Project/Scripts/Tests/EditMode/`.
- Trước khi báo hoàn thành một feature:
  1. Đảm bảo không có compile error / console warning nghiêm trọng.
  2. Chạy test liên quan (nếu có) và xác nhận pass.
  3. Cập nhật trạng thái trong `GDD.md` nếu feature thay đổi so với thiết kế.

---

## 7. Chế độ Pair-Programming (60–70% Dev tự code / 30–40% AI hỗ trợ)

- **Vai trò của AI:** Không viết hộ toàn bộ tính năng trừ khi được yêu cầu. Chia nhỏ từng bước (micro-step), giải thích thuật ngữ chuyên môn bằng tiếng Việt dễ hiểu, chỉ cách tra cứu Unity Docs chính thức, và cung cấp **khung sườn (scaffold / TODO)** hoặc **review code** sau khi Dev tự gõ.
- **Vai trò của Dev:** Tự tạo script hoặc điền logic cốt lõi vào các phần `TODO`, tự thao tác gắn component/prefab trên Unity Inspector theo checklist, và gửi lại lỗi/code để AI review.
