# Hướng dẫn Setup Unity Enemy AI

## Bước 1: Clone Repository

```bash
git clone https://github.com/DuckWuiz/unity-enemy-ai.git
cd unity-enemy-ai
```

## Bước 2: Mở Project trong Unity

1. Mở Unity Hub
2. Click "Add project from disk"
3. Chọn folder `unity-enemy-ai`
4. Chọn Unity 2021 LTS trở lên
5. Chờ project load xong

## Bước 3: Import và Setup Scene

1. Mở `Assets/Scenes/TestScene.unity`
2. Tất cả các GameObjects và scripts đã được cấu hình sẵn

## Bước 4: Chạy Game

1. Nhấn **Play** button
2. Bạn sẽ thấy Player ở giữa scene (Blue cube)
3. Enemy ở góc (Red cube)

## Điều khiển

### Player:
- **W/A/S/D**: Di chuyển
- **Left Mouse Click**: Tấn công
- **R**: Reset scene
- **ESC**: Thoát game

### Enemy AI:
- **Idle**: Enemy đứng yên
- **Run**: Khi phát hiện Player trong 15 units
- **Attack**: Khi gần Player (2 units)
- **Dead**: Khi máu hết, biến mất sau 5 giây

## Các tệp quan trọng

### Scripts
- `Enemy.cs` - Main Enemy script
- `EnemyIdleState.cs` - Trạng thái chờ
- `EnemyRunState.cs` - Trạng thái đuổi
- `EnemyAttackState.cs` - Trạng thái tấn công
- `EnemyDeadState.cs` - Trạng thái chết
- `Player.cs` - Player script
- `PlayerWeapon.cs` - Weapon script
- `GameManager.cs` - Game manager

### Scenes
- `TestScene.unity` - Scene test

### Prefabs
- `Player.prefab` - Player prefab
- `Enemy.prefab` - Enemy prefab

## Tùy chỉnh Cấu hình

Mở `Assets/Scenes/TestScene.unity` và select Enemy gameobject:

### Enemy Properties:
- **Detection Range**: Khoảng cách phát hiện Player (default: 15 units)
- **Attack Range**: Khoảng cách tấn công (default: 2 units)
- **Max Health**: HP tối đa (default: 100)

### State Settings:
- Chỉnh sửa trong các file state class:
  - `EnemyRunState.cs`: `runSpeed = 5f`
  - `EnemyAttackState.cs`: `attackCooldown = 1.5f`, `attackDamage = 10f`
  - `EnemyDeadState.cs`: `destroyDelay = 5f`

## Troubleshooting

### Enemy không chuyển động
- Kiểm tra Rigidbody: phải có gravity enabled, không freeze position

### Enemy không phát hiện Player
- Kiểm tra detectionRange trong Inspector
- Đảm bảo Player và Enemy cùng layer hoặc có layer mask phù hợp

### Collision không hoạt động
- Đảm bảo Enemy có Collider component
- Kiểm tra Is Trigger tắt cho Player và Enemy

## Kết quả mong đợi

Khi chạy game:
1. Enemy sẽ đứng Idle cho đến khi Player靠近
2. Khi Player vào detection range, Enemy sẽ chuyển sang Run state và đuổi theo
3. Khi Enemy gần Player (2 units), Enemy Attack
4. Tấn công chuột trái để damage Enemy
5. Khi Enemy HP hết, nó sẽ chết và biến mất sau 5 giây

---

**Good Luck!** 🎮

Nếu có vấn đề, kiểm tra Console (Ctrl+Shift+C) để xem debug logs.
