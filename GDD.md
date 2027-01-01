# YokaiDungeon — Game Design Document (Mini GDD)

**Version:** 0.4 · **Updated:** 2027-01-01 · [Features](#feature-index) · [Decisions](#decisions) · [Change log](#change-log)

---

## Summary
**YokaiDungeon** là game hành động Top-down 2D Pixel Action Roguelite lấy cảm hứng văn hóa Nhật Bản (Yokai, đền thờ Shinto, bùa chú Ofuda). Người chơi vào vai một kiếm sĩ / trừ tà sư tiến vào các tầng hầm ngục bị Yokai chiếm đóng, kết hợp đòn đánh cận chiến, bùa tầm xa và kỹ năng Dash né đòn để tiêu diệt quái vật, thu thập Omamori (bùa tăng sức mạnh) qua từng phòng và đánh bại Boss cuối tầng. Một run kết thúc khi người chơi hạ gục Boss hoặc hết máu và quay lại Đền (Hub) để nâng cấp vĩnh viễn.

| Hạng mục | Chi tiết |
|---|---|
| Genre & Camera | Top-down 2D Action Roguelite · Orthographic Pixel-Perfect |
| Audience | Core / Indie Action Roguelite players; nhà tuyển dụng (CV Intern Unity Dev) |
| Platforms & Input | PC (Windows) · Keyboard + Mouse (WASD di chuyển + Mouse Aim/Click tấn công) |
| Session | 10–15 phút / 1 run hoàn chỉnh `[ASSUMPTION]` |
| Engine | Unity `6000.6.10f1` (2D URP) |
| Scope | Vertical Slice / Portfolio Project (1 tầng: 5–6 phòng + 1 phòng Boss, 3–4 loại Yokai, ~8–12 Omamori) |
| References | Hades (dash-cancel & boon choice), Enter the Gungeon / Nuclear Throne (top-down readability), Skul / Katana Zero (pixel-art impact) |

---

## Pillars
1. **Combat nhanh, phản hồi tức thì.** Mọi đòn đánh và cú Dash phải có cảm giác sắc bén (input buffering, dash i-frame, hit-stop nhẹ, knockback); không làm animation khóa cứng quá lâu khiến người chơi mất kiểm soát.
2. **Đọc tình huống rõ ràng trên nền Pixel Art.** Đòn tấn công của Yokai luôn có dấu hiệu cảnh báo (telegraph) rõ về màu sắc và thời gian trước khi gây sát thương; loại bỏ nhiễu thị giác để người chơi né bằng kỹ năng.
3. **Lựa chọn tạo khác biệt trong mỗi Run.** Sau mỗi phòng chiến đấu, người chơi chọn hướng đi hoặc Omamori giúp thay đổi lối chơi (tăng tốc đánh, bùa nổ, dash gây sát thương), thay vì chỉ cộng +5% chỉ số thụ động.
4. **Kiến trúc sạch chuẩn Portfolio.** Code tách biệt dữ liệu (`ScriptableObject`), logic thuần (testable) và hiển thị/UI (event-driven), chứng minh năng lực kỹ thuật của một Intern Unity Dev.

---

## Core loop
```text
Di chuyển & Chiến đấu trong phòng → Hạ toàn bộ Yokai → Nhận Omamori / Tài nguyên → Chọn cửa sang phòng tiếp theo → Đánh Boss tầng → (Thắng / Thua) → Về Đền nâng cấp nhẹ & Run mới
```
- **Seconds:** Di chuyển 8 hướng, chém Katana / bắn bùa Ofuda, Dash qua đạn với i-frame.
- **Minutes:** Dọn sạch 1 phòng combat (~30–60 giây), chọn 1 trong 2–3 Omamori hoặc vào phòng Hồi phục / Cửa hàng.
- **Session & Meta:** Tích lũy Linh Hồn (Soul/Yen) khi kết thúc run để mở khóa nâng cấp cơ bản tại Đền.

---

## Feature index

| Feature | Status | Scope | Summary | Docs |
|---|---|---|---|---|
| Player Movement & Dash | implemented | MVP | Di chuyển 8 hướng, Dash có i-frame & cooldown, aim theo chuột (`moveSpeed=6`, `dashSpeed=16`, `dashDuration=0.15s`) | — |
| Combat & Hitbox | in progress | MVP | Đánh cận chiến (Katana) + bắn bùa (Ofuda), `IDamageable`, `HealthComponent` (còn knockback & hit-stop ở M2) | — |
| Yokai Enemies & AI | idea | MVP | 3 loại Yokai cơ bản (Melee rusher, Ranged shooter, Charger có telegraph) + 1 Boss | — |
| Dungeon Room Flow | idea | MVP | Sinh hoặc nối chuỗi phòng (Combat, Reward, Boss), khóa cửa khi chiến đấu, mở cửa khi clear | — |
| Omamori (Run Upgrades) | idea | MVP | Hệ thống buff/modifier gắn theo run, chọn 1 trong 3 sau khi clear phòng | — |
| HUD & Game Flow | idea | MVP | Thanh máu, cooldown Dash, minimap đơn giản, Pause, Game Over / Victory | — |
| Pixel Camera & Juice | idea | MVP | URP `PixelPerfectCamera`, Cinemachine follow + impulse shake, flash trắng khi trúng đòn | — |
| Meta-Progression (Shrine) | idea | later | Lưu tiền tệ & nâng cấp vĩnh viễn giữa các run (JSON/PlayerPrefs) | — |

---

## Milestones
1. **M1 — Greybox Core Loop [DONE]:** Player di chuyển + Dash + đánh cận chiến/tầm xa trên 1 phòng greybox, `HealthComponent` + `EnemyDummy` đánh trả cơ bản.
2. **M2 — Combat Feel & Yokai AI:** Hoàn thiện 3 loại Yokai với telegraph, Object Pool cho đạn/VFX, Camera shake + hit-stop, EditMode tests cho công thức damage/stat.
3. **M3 — Roguelite Run Loop:** Nối 4–6 phòng + 1 phòng Boss, hệ thống chọn Omamori, màn hình Victory/Game Over và nút Play Again.
4. **M4 — Pixel Art, Audio & Polish:** Thay sprite pixel art Nhật Bản, Tilemap hoàn chỉnh, SFX/BGM qua AudioMixer, build Windows `.exe` chạy ổn định 60 FPS.

---

## Decisions

| ID | Date | Decision | Alternatives considered | Why | Affects |
|---|---|---|---|---|---|
| D-001 | 2026-12-31 | Dùng Unity `6000.6.10f1` 2D URP và `PixelPerfectCamera` của URP | Built-in RP + `com.unity.2d.pixel-perfect` | Project đã tạo bằng 2D URP; dùng component tích hợp của URP tránh xung đột | Camera, Rendering |
| D-002 | 2026-12-31 | Dùng New Input System (`com.unity.inputsystem`) | Legacy `UnityEngine.Input` | Hỗ trợ tốt cả Keyboard+Mouse và Gamepad, chuẩn Unity hiện đại | Player, UI |
| D-003 | 2026-12-31 | Tổ chức toàn bộ code/asset trong `Assets/_Project/` theo module | Đặt rời rạc ở `Assets/Scripts`, `Assets/Prefabs` | Gọn gàng, tách bạch với package/template của Unity, chuẩn CV | Toàn bộ project |
| D-004 | 2026-12-31 | Tấn công theo hướng con trỏ chuột (Mouse-Aim) | 8-way facing theo hướng di chuyển | Phản hồi chính xác, tách biệt hướng di chuyển (WASD) và hướng đánh/bắn (Mouse) | Player, Combat |
| D-005 | 2026-12-31 | Vertical Slice gồm 1 tầng (5–6 phòng + 1 phòng Boss) | Nhiều tầng ngay từ đầu | Đủ thể hiện trọn vẹn vòng lặp roguelite mà vẫn kiểm soát được scope | Dungeon, Scope |
| D-006 | 2026-12-31 | Sinh map dạng Hybrid (Dungeon Graph ngẫu nhiên + Pre-built Room Prefabs) | Full Procedural Grid/BSP hoặc 100% map tĩnh | Cân bằng giữa tính thuật toán cho CV (Graph + Unit Test) và chất lượng thiết kế phòng | Dungeon |

---

## Open questions
- **Risks:**
  - *Scope creep:* Làm quá nhiều loại Yokai/Omamori trước khi combat cốt lõi thật sự "đã" tay → Giảm rủi ro bằng cách chốt M1 Greybox trước.

---

## Change log
- **0.4 (2027-01-01):** Hoàn thành Milestone 1 (Greybox Core Loop); cập nhật trạng thái `Player Movement & Dash` (`implemented`) và `Combat & Hitbox` (`in progress`).
- **0.3 (2026-12-31):** Chốt sinh map dạng Hybrid (D-006), hoàn tất các câu hỏi mở giai đoạn setup.
- **0.2 (2026-12-31):** Chốt Mouse-Aim (D-004) và cấu trúc 1 tầng 5–6 phòng + 1 Boss (D-005).
- **0.1 (2026-12-31):** Khởi tạo Mini GDD từ giai đoạn setup project; ghi nhận D-001, D-002, D-003.
