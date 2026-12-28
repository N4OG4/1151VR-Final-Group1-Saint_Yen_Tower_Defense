# 原始 Web 遊戲 vs Unity 6 展示原型對照表

> 本文件嚴格區分「原 Web 遊戲實際功能」、「Unity 展示對應物件」、「展示新增內容」與「技術差異」，避免簡報或口頭報告混淆兩者。

---

## 一、核心功能對照表

| 遊戲系統／特色 | 原始 Web 專案實際實作 (`React 19 / TS / Three.js`) | Unity 展示原型對應位置 | 類型標註 |
| :--- | :--- | :--- | :--- |
| 遊戲流程狀態機 | `src/App.tsx` 內 9 狀態 `GameScreenState` | `GameManager.cs` + `EditorBuildSettings` 8 場景 | 結構對應 |
| 開場錄取通知過場 | `IntroSequence.tsx`（`waiting → loading → admitted`） | `Admission.unity` + `AdmitStamp.png` / `IntroDeskPOV.jpg` | 靜態 UI 展示 |
| 角色建立與捏臉 | `CharacterCreatorView.tsx` + `avatarData.ts`（獨立 Three.js 預覽） | `CharacterCreation.unity`（`PlayerModel` 轉盤＋面板） | 靜態 UI 展示 |
| 主選單 | `App.tsx` TITLE_MENU 介面＋`FurenTitleArt` | `MainMenu.unity`（6 個功能入口按鈕） | 靜態 UI 展示 |
| 校園建築與三路戰場 | `threeBattleRenderer.ts`（`WORLD_WIDTH=1900`, `WORLD_TO_3D=0.03`, `Z=-3.85/0/+3.85`） | `Battlefield.unity`：`CampusBuilding`、`UpperLane`、`MiddleLane`、`LowerLane` | 視覺化重現 |
| 主角直控與造型 | `battleEngine.ts` + 5 種 `HERO_SKIN_DEFS` | `Player.prefab` + `PlayerController.cs` | 展示對應 |
| 友方單位（22 位） | `STUDENT_DEFS`（10 基本 + 12 抽卡；普通學生、小胖、學霸等） | `AllyUnit.prefab`（普通學生）+ 場景內 `AllyUnit_02`（小胖）、`AllyUnit_03`（學霸） | 代表抽樣展示 |
| 敵軍與 Boss（27 種 / 5 Boss） | `ENEMY_DEFS`（AND Gate、無窮級數魔方、廖教授等） | `EnemyUnit.prefab`（AND Gate）+ `EnemyUnit_02`（無窮級數魔方）+ `Boss.prefab`（5F 廖教授） | 代表抽樣展示 |
| 攻擊／血量／防偷塔結界 | `resolveMeleeHit`、`hasAlliedSiegeTroops`（360 單位 = 10.8m、主角對塔 20%） | `CombatSystem.cs`、`HealthSystem.cs`、`EnemyBase/AntiBackdoorBarrierZone` | 概念對應 |
| 主角技能（12 招）與鐘聲砲 | `HERO_SKILL_DEFS`（K/L/U 三格＋E 鐘聲砲 24s） | `SkillSystem.cs`（預載 3 格技能＋鐘聲砲欄位）+ `SkillEffect.prefab` | 概念對應 |
| 抽卡／圖鑑／編隊／升級 | `GachaModal.tsx` + `UpgradeModal.tsx`（10 格編隊、單位 Lv.20、技能 Lv.10） | `GachaAndFormation.unity` + `UnitDeploymentCard.prefab` | 靜態 UI 展示 |
| 主線 3 章 15 關 | `STAGES`（計算機概論／程式設計／資料結構各 5 關） | `LevelManager.cs`（含 15 關章節列舉與血量／獎勵欄位） | 資料結構對應 |
| 無盡生存模式 | `EndlessModeView.tsx` + `endlessEngine.ts`（9 地標、12 武器 EVO） | `EndlessMode.unity` + `EnemySpawner.cs`（`EndlessSurvival` 模式） | 靜態場景展示 |
| 學科成績單與書卷獎 | `EndingSequence.tsx`（保底 60、170s–520s 計分、≥90 書卷獎） | `Results.unity` + `LevelManager.CalculateSubjectGrade()` | 靜態 UI 展示（分數為範例占位） |
| 動畫與粒子 VFX | `ActorRig` 程序化骨架動畫 + `InstancedMesh`（220 粒子） | `Animations/*.anim`（6 支）+ `UnitAnimatorController.controller` + `SkillEffect.prefab`（ParticleSystem） | 展示用簡化版 |

---

## 二、Unity 展示原型「新增的展示性內容」

以下項目在原 Web 專案中**並不存在**，是專為 Unity Editor 技術報告截圖新增的展示資產：

1. **`PrefabShowcase.unity`**：將 8 個核心 Prefab 並排置於深藍攝影棚舞台並附上 3D 用途／元件文字牌。
2. **`CollisionDemo` 展示區**（位於 `Battlefield.unity` 前景 `Z = -9.8`）：並排展示 Solid `BoxCollider`、`CapsuleCollider`、Trigger `SphereCollider` 與 Trigger `BoxCollider`。
3. **`Assets/Models/ShengyanGateArch.obj`**：簡化低多邊形校門牌樓 3D 模型展示檔。
4. **`Assets/Editor/PresentationValidator.cs`**：提供 `Tools/Furen Presentation/` 選單快速切場景與檢查 `Missing Script`。

---

## 三、無法直接對應的技術差異

| 項目 | 原 Web 遊戲實際作法 | Unity 展示原型作法 | 報告時建議說法 |
| :--- | :--- | :--- | :--- |
| 碰撞偵測 | TypeScript 數學區間判斷（`dist >= -30 && dist <= range + w*0.45`）與 `SAME_LANE_THRESHOLD = 0.65` | `BoxCollider`、`CapsuleCollider`、`SphereCollider` + `OverlapSphere` 概念示範 | 「此處展示若移轉至 Unity 物理系統時的元件規劃」 |
| 物理與擊退 | 手寫 Euler 積分（`vy=230, g=-920`）無物理引擎 | `Rigidbody`（關閉重力、凍結 Y 位移與旋轉）展示設定 | 「原專案未使用 PhysX，Unity 版以 Rigidbody 對應剛體運動」 |
| 物件模組化 | 靜態陣列定義 + Three.js 工廠函式（`buildRefinedStudentRig` 等） | 實體 `.prefab` 階層與 `PrefabInstance` | 「對應原程式碼的資料驅動與工廠模式」 |
| 資料存檔 | `localStorage['furen_shengyan_td_save_v2']` | 無實作存檔系統（僅 `GameManager` Inspector 範例值） | 「展示原型不包含存檔讀寫」 |
| 轉蛋 UI 文案 | 原 Web `GachaModal.tsx` 舊文案寫 8 招，實際程式為 **12 招（12/24/38/26%）** | `GachaAndFormation.unity` 依實際程式數值標示 | 建議後續修正原 Web UI 文字 |

---

## 四、Physics / Collider / Layer 設計說明

已於 `ProjectSettings/TagManager.asset` 與 `DynamicsManager.asset` 設定完整碰撞層與矩陣（Layer Collision Matrix）：

| Layer 編號 | 名稱 | 用途 | 碰撞對象 |
| :---: | :--- | :--- | :--- |
| 6 | `Player` | 主角本體 `CapsuleCollider`（Solid） | Enemy、Boss、Projectile、Detection、Environment |
| 7 | `Ally` | 友方單位 `BoxCollider`（Solid） | Enemy、Boss、Projectile、Detection、Environment |
| 8 | `Enemy` | 敵方單位 `BoxCollider`（Solid） | Player、Ally、Projectile、Detection、Environment |
| 9 | `Boss` | Boss 本體 `CapsuleCollider`（Solid） | Player、Ally、Projectile、Detection、Environment |
| 10 | `Projectile` | 投射物 `SphereCollider`（`Is Trigger = true`） | Player、Ally、Enemy、Boss、Environment |
| 11 | `Detection` | 偵測圈／攻擊判定區 `Hitbox`（`Is Trigger = true`） | Player、Ally、Enemy、Boss |
| 12 | `Environment` | 聖言樓建築、地面、三路戰線 | Default、Player、Ally、Enemy、Boss、Projectile |

- **為何 `Player` 與 `Boss` 的 `Rigidbody.isKinematic = true`？** 主角與 Boss 由腳本直接控制移動與前搖，不希望被小兵推擠偏離路線。
- **為何 `AllyUnit` 與 `EnemyUnit` 凍結 `Y` 位移與 `XYZ` 旋轉？** 鎖定在地面三路平面上移動（`Constraints = 116`），避免單位傾倒或浮空。
- **為何 `DetectionRange`、`Hitbox`、`Projectile` 設為 `Is Trigger = true`？** 用於偵測進入範圍與命中事件，不產生實體撞擊反彈。
