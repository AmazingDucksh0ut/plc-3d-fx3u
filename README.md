# PLC 3D 視覺前端 — 虛擬 FX3U 實習箱（換機種示範）

在虛擬 FX5U 實習箱的基礎上，將箱中主機外觀更換為三菱 FX3U，示範視覺前端的外貌可塑性可延伸至整機機種層級。核心邏輯、線圈契約與其餘元件皆不變，所替換者僅主機之三維模型。

本專案為碩士論文《基於開源架構之 PLC 模擬器建構方法》（張永傑，國立彰化師範大學電機與機械科技學系，2026）之成果，對應論文第 5.3 節（外貌可塑性之展示：更換 PLC 機種）。

## 主要內容

| 檔案 | 說明 |
| --- | --- |
| `Assets/Scripts/ModbusManager.cs` | 通訊管理元件：Modbus TCP 主站（與其他版本相同） |
| `Assets/Scripts/IndicatorLight.cs` | 輸出方塊（×16），綁定線圈 16–31 |
| `Assets/Scripts/ToggleSwitch.cs` | 抽象方塊輸入（與撥桿綁同一線圈） |
| `Assets/Scripts/LeverSwitch.cs` | 撥桿開關輸入 |
| `Assets/suit_case/SuitcaseToggle.cs` | 公事包箱體之開合動作 |
| `Assets/Scenes/SampleScene.unity` | 主場景（主機外觀為 FX3U） |

主機、面板、箱體之三維模型與材質分置於 `Assets/` 下的 `Model/`、`Models/`、`Materials/`、`Textures/`、`guitar-hardware-parts/`、`suit_case/`、`logo/` 等資料夾。

I/O 線圈對應（同論文 3.5.5）：**輸入 X = 線圈 0–15、輸出 Y = 線圈 16–31**；連線 `127.0.0.1:502`。

## 環境

- Unity 6（6000.0.73f1）或相容版本
- ⚠️ **EasyModbusTCP（GPLv3）未隨附**：依論文 3.1.5，本 repo 不含 `EasyModbus.dll`。開啟／執行前，請自行將 `EasyModbus.dll` 放入 `Assets/Plugins/`，否則無法編譯。可由其官方專案取得（GPLv3）。

## 執行

1. 將 `EasyModbus.dll` 放入 `Assets/Plugins/`。
2. 以 Unity 6 開啟本專案。
3. 啟動 OpenPLC Runtime v3，上傳並執行一支 ST 程式（可用 `il2st` 轉譯器產生）。
4. 開啟 `SampleScene` 並 Play。

## 授權

- 本專案作者撰寫之程式、場景與自製資產以 **MIT License** 釋出（見 `LICENSE`）。
- `EasyModbus.dll`（EasyModbusTCP，GPLv3）不在本範圍、未隨附，請依其授權自行取得。
- Unity 引擎與其範本套件依 Unity 各自授權，不在本聲明之列。
