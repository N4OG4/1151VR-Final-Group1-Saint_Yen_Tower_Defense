# 《府仁大學 主宰聖言樓》Unity 6 Editor 技術展示原型

> **重要聲明**：本專案為 **Editor Presentation Prototype（編輯器技術展示原型）**，唯一目的是讓團隊能在 Unity 6 Editor 中正常開啟、瀏覽 Scene／Hierarchy／Inspector／Prefab／Animator／C# Script，以拍攝期末報告所需的技術截圖。  
> **原遊戲實際技術為 React 19 + TypeScript + Three.js**，本專案內的 C# 腳本、Prefab 與 Scene 均為「展示對應結構」，**並非原 Web 遊戲的實際執行碼，也不代表已完成 Unity 可玩移植版本**。

---

## 一、環境需求與開啟方式（Unity Hub）

- **建議版本**：**Unity 6 (`6000.0.32f1` 或任意 Unity 6000.0.x LTS)**
- **渲染管線**：Built-in Render Pipeline（無 URP/HDRP 相依，避免粉紅色缺失 Shader）
- **套件**：`com.unity.ugui 2.0.0` 與 Unity 內建 Physics／Animation／ParticleSystem 模組

### 開啟步驟
1. 若下載為壓縮檔 `Unity_Editor_Demo.zip`，請先**完整解壓縮**至純英文路徑（例如 `C:\Projects\Unity_Editor_Demo`）。
2. 開啟 **Unity Hub** → 點選 **Add（加入）** → **Add project from disk**。
3. 選擇包含 `Assets/`、`Packages/`、`ProjectSettings/` 的 `Unity_Editor_Demo` 資料夾。
4. 確認編輯器版本為 **Unity 6 (`6000.0.x`)**，點擊專案開啟。
5. 首次開啟時 Unity 會自動匯入素材並編譯腳本（約 20–60 秒）。
6. 開啟後可從上方選單 **`Tools → Furen Presentation`** 快速切換展示場景與驗證 `Missing Script`！

---

## 二、資料夾結構說明

```text
Unity_Editor_Demo/
├── Assets/
│   ├── Scenes/          # 8 個展示用場景（含主戰場與 Prefab Showcase）
│   ├── Scripts/         # 9 支展示對應 C# 腳本（依 Core/Player/Units/Combat/Skills/UI 分類）
│   ├── Editor/          # PresentationValidator.cs 編輯器快速驗證工具
│   ├── Prefabs/         # 8 個模組化 Prefab（Characters/Units/Boss/Combat/UI）
│   ├── Materials/       # 27 個一致配色低多邊形材質（友藍/敵磚紅/主金/Boss深紅）
│   ├── Models/          # ShengyanGateArch.obj 低多邊形校門展示模型
│   ├── Sprites/         # 取自原專案的校園主視覺、地圖與角色圖示（Sprite 匯入設定）
│   ├── Animations/      # 6 支展示動畫 Clip + UnitAnimatorController.controller
│   ├── Effects/         # 粒子特效專用材質
│   └── UI/              # 校徽、錄取章與技能圖示 Sprite
├── Packages/            # manifest.json
├── ProjectSettings/     # TagManager、Layer Collision Matrix、Build Settings 等
└── Documentation/       # 本說明、WebToUnity_Mapping.md、Screenshot_Guide.md
```

---

## 三、8 個場景（Scene）總覽

| 場景檔案 | 用途說明 | 主要內容 |
| :--- | :--- | :--- |
| `Admission.unity` | 開場放榜互動過場 | 聖言樓背景、`AcceptanceLetter`、`SchoolSeal`、`ContinueButton` |
| `CharacterCreation.unity` | 3D 角色建立與捏臉 | `PlayerModel` 轉盤展示、姓名輸入、髮型／五官／外觀面板 |
| `MainMenu.unity` | 主選單與各系統入口 | 主視覺底圖、主線／無盡／角色／編隊／抽卡／成績單按鈕 |
| **`Battlefield.unity`** | **核心三路戰場（重點）** | 聖言樓建築、上中下三路、雙方主塔與防禦結界、主角、3 友軍、2 敵軍、Boss、`CollisionDemo` 展示區、完整 BattleHUD |
| `GachaAndFormation.unity` | 抽卡、圖鑑與編隊 | 轉蛋池機率卡、角色圖鑑、詳細資訊、編隊欄位、升級面板 |
| `EndlessMode.unity` | 無盡生存模式 | 競技場地面、主角、刷怪器、敵群、存活時間、經驗與升級三選一 |
| `Results.unity` | 關卡結算與學科成績單 | 通關進度、三科成績（範例展示欄位）、書卷獎門檻與返回按鈕 |
| **`PrefabShowcase.unity`** | **Prefab 模組化並排展示** | 一次並排陳列 8 個核心 Prefab，附名稱／用途／元件 3D 標籤 |

---

## 四、快速驗證提醒

1. 本專案已完成 Python 靜態結構校驗（GUID 唯一性、`.meta` 完整性、雙向 `Transform` 階層、C# 語法結構、跨檔 `{fileID, guid}` 參照與 Animator 狀態連結）。
2. 由於建立環境未安裝 Unity Editor，首次在你的電腦以 Unity 6 開啟後，建議點擊 **`Tools → Furen Presentation → Validate Current Scene`** 並確認 Console 無紅色編譯錯誤即可開始截圖。
