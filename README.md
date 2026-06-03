# Unity Enemy AI System

Hệ thống AI kẻ thù hoàn chỉnh cho Unity với các trạng thái: Idle, Run, Attack, và Dead.

## Tính năng

✅ **Idle State**: Enemy đứng yên chờ
✅ **Run State**: Đuổi theo Player khi phát hiện
✅ **Attack State**: Tấn công khi gần Player
✅ **Dead State**: Bị phá hủy sau 5 giây khi chạm vũ khí
✅ **Health System**: Hệ thống máu và sát thương
✅ **Detection System**: Hệ thống phát hiện Player

## Cấu trúc Project

```
Assets/
├── Scripts/
│   ├── Enemy/
│   │   ├── Enemy.cs (Main Enemy Script)
│   │   ├── EnemyState.cs (Base State Class)
│   │   ├── EnemyIdleState.cs
│   │   ├── EnemyRunState.cs
│   │   ├── EnemyAttackState.cs
│   │   └── EnemyDeadState.cs
│   ├── Player/
│   │   ├── Player.cs
│   │   └── PlayerWeapon.cs
│   └── Managers/
│       └── GameManager.cs
├── Scenes/
│   └── TestScene.unity
└── Prefabs/
    ├── Enemy.prefab
    └── Player.prefab
```

## Cách sử dụng

1. Clone repo: `git clone https://github.com/DuckWuiz/unity-enemy-ai.git`
2. Mở project trong Unity 2021+ 
3. Mở scene `Scenes/TestScene.unity`
4. Chạy game (Press Play)
5. Điều khiển Player bằng **W/A/S/D** để di chuyển
6. Enemy sẽ tự động:
   - Phát hiện Player từ cách xa
   - Chạy đuổi theo
   - Tấn công khi gần
   - Bị phá hủy nếu chạm vũ khí

## Thông số cấu hình

- **Detection Range**: 15 units
- **Attack Range**: 2 units
- **Run Speed**: 5 units/s
- **Attack Cooldown**: 1.5 giây
- **Attack Damage**: 10 HP
- **Enemy Health**: 100 HP
- **Dead Destroy Delay**: 5 giây

## Video Demo

Xem kết quả chạy thử tại folder `Assets/Demo/`

---

**Author**: AI Assistant
**Created**: 2026-06-03
