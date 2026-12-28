# Unity 6 Editor 技術截圖拍攝指南（15 張必拍畫面）

> 拍攝前建議將 Unity Editor 調整為 **1920×1080** 或高解析度最大化視窗，並先開啟 **Gizmos**（Scene View 右上角），才能清楚拍出 `Collider` 綠線與 `AttackRange` 黃／藍／紅線框！

---

## 拍攝前準備（1 分鐘）
1. 在 Unity Hub 開啟 `Unity_Editor_Demo`。
2. 點選上方選單 **`Tools → Furen Presentation → Validate Current Scene`**，確認顯示無 `Missing Script`。
3. 切換版面至 **Default** 或 **2 by 3**，確保能同時看見 `Hierarchy`、`Scene`、`Inspector`、`Project`。

---

## 15 張重點截圖操作步驟

### 1. Battlefield Scene 完整戰場
1. 開啟 `Assets/Scenes/Battlefield.unity`。
2. 在 `Scene` 視窗微調視角（建議正面偏高約 25°），讓後方**聖言樓建築**、**上中下三路**、**左右主塔＋敵塔紅色防禦結界**、**主角（金）**、**友軍（藍）**、**敵軍（磚紅）**與**Boss（深紅）**同時入鏡。
3. 拍攝 `Scene` 或 `Game` 視窗全圖（建議替換至簡報 **Slide 05**）。

### 2. Hierarchy 完整戰場物件階層
1. 保持在 `Battlefield.unity`。
2. 在 `Hierarchy` 展開 `Environment`、`PlayerBase`、`EnemyBase`、`Player`、`AlliedUnits`、`EnemyUnits`、`CombatSystem`、`SkillSystem`、`Effects`、`CollisionDemo`、`BattleUI`。
3. 拍攝清晰的 `Hierarchy` 視窗（可用於 **Slide 04 / Slide 06**）。

### 3. Player 的 Inspector
1. 在 `Battlefield` 的 `Hierarchy` 選取 **`Player`**。
2. 展開 `Transform`、`Rigidbody`、`Animator`、`HealthSystem`、`CombatSystem`、`SkillSystem`、`PlayerController`。
3. 拍攝 `Inspector` 面板，同時可開啟 `Scene` 視窗讓金黃色 `AttackRange` Gizmo 圓球入鏡。

### 4. AllyUnit 的 Inspector
1. 在 `Hierarchy` 選取 `AlliedUnits → AllyUnit_01`（或從 `Project` 選 `Assets/Prefabs/Units/AllyUnit.prefab`）。
2. 展示 `BoxCollider`、`Rigidbody`（`Constraints`）、`UnitController`（`普通學生`, HP 210, Cost 75）。
3. 拍攝 `Inspector` 視窗。

### 5. EnemyUnit 的 Inspector
1. 在 `Hierarchy` 選取 `EnemyUnits → EnemyUnit_01`。
2. 展開子物件 `BodyCollider` 與 `Hitbox`，分別展示 `Is Trigger` 勾選差異與 `UnitController`（`AND Gate 邏輯閘`, HP 680）。
3. 拍攝 `Inspector` 視窗。

### 6. Boss 的 Inspector
1. 在 `Hierarchy` 選取 `EnemyUnits → Boss_01`。
2. 展示 `CapsuleCollider`、子物件 `AttackRangeRing`、`UnitController`（`廖教授 (5F Boss)`, HP 18,500, `AttackRange: 7.8`）。
3. 拍攝 `Inspector` 視窗。

### 7. Collider 與 Rigidbody 物理設定（重點！）
1. 在 `Battlefield` 的 `Hierarchy` 選取 `Effects → CollisionDemo`。
2. 在 `Scene` 視窗放大對準前景 4 個展示幾何體（`BoxCollider_Solid`、`CapsuleCollider_Hero`、`SphereCollider_Detect`、`BoxCollider_Hitbox`），開啟 **Gizmos**。
3. 亦可選單開啟 **`Edit → Project Settings → Physics`** 拍攝 **Layer Collision Matrix**（建議替換至簡報 **Slide 07**）。

### 8. UnitController.cs 程式碼
1. 雙擊 `Assets/Scripts/Units/UnitController.cs` 以 VS Code / Rider 開啟。
2. 調整至 `UnitFaction`、`[SerializeField]` 數值欄位與 `OnDrawGizmosSelected()` 清楚可見。
3. 拍攝程式碼截圖。

### 9. HealthSystem.cs 程式碼
1. 雙擊 `Assets/Scripts/Combat/HealthSystem.cs`。
2. 聚焦 `ApplyDamage()`、`hasAntiBackdoorBarrier` 防偷塔結界與 `OnUnitDied` 事件。
3. 拍攝程式碼截圖。

### 10. Prefab 資料夾
1. 在 `Project` 視窗展開 `Assets/Prefabs/`（含 `Characters/`、`Units/`、`Boss/`、`Combat/`、`UI/`）。
2. 將右側滑桿切至中尺寸縮圖，讓 8 個 Prefab 清楚呈現藍圖預覽。
3. 拍攝 `Project` 視窗。

### 11. Prefab Showcase Scene（重點！）
1. 開啟 `Assets/Scenes/PrefabShowcase.unity`（可點 `Tools → Furen Presentation → Open Prefab Showcase`）。
2. 切換至 `Game` 視窗（16:9），可一次拍到 7 個 3D Prefab 並排於圓盤底座與 3D 說明標籤，及下方 `UnitDeploymentCard.prefab` UI 預覽（建議替換至簡報 **Slide 09**）。

### 12. Animator Controller 狀態機
1. 雙擊 `Assets/Animations/UnitAnimatorController.controller` 開啟 `Animator` 視窗。
2. 確認左側 Parameters（`Speed`、`Attack`、`Hit`、`Die`、`Skill`）與 6 個狀態（`Idle`、`Move`、`Attack`、`Hit`、`Death`、`SkillEffect`）連線完整呈現。
3. 拍攝 `Animator` 視窗（建議替換至簡報 **Slide 10**）。

### 13. MainMenu Scene
1. 開啟 `Assets/Scenes/MainMenu.unity` → 切換至 `Game` 視窗（16:9）。
2. 拍攝聖言樓主視覺與 6 個功能入口按鈕畫面。

### 14. CharacterCreation Scene
1. 開啟 `Assets/Scenes/CharacterCreation.unity` → 切換至 `Game` 視窗（16:9）。
2. 拍攝左側 3D 主角轉盤預覽與右側姓名／外觀／髮型／五官面板（建議替換至簡報 **Slide 03**）。

### 15. Results Scene
1. 開啟 `Assets/Scenes/Results.unity` → 切換至 `Game` 視窗（16:9）。
2. 拍攝期末學科成績單與通關進度範例介面（建議替換至簡報 **Slide 08**）。
