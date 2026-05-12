# 多媒體播放器

## 專案簡介

本專案為「視窗程式設計 (II)」上課練習(5)－多媒體播放器。

程式使用 C# Windows Forms 製作，並引用 Visual Studio 提供的 **Windows Media Player 元件** 製作多媒體播放程式。使用者可以透過「瀏覽」按鈕選擇影片檔，再使用「播放」、「暫停」、「停止」按鈕控制影片播放。

本專案主要練習內容包含：

- 在 Windows Forms 中加入 Windows Media Player 控制項
- 使用 `OpenFileDialog` 選擇多媒體檔案
- 使用 `wmpVideo.URL` 指定影片檔案路徑
- 使用 `wmpVideo.Ctlcontrols.play()` 播放影片
- 使用 `wmpVideo.Ctlcontrols.pause()` 暫停影片
- 使用 `wmpVideo.Ctlcontrols.stop()` 停止影片

## 功能說明

| 功能 | 說明 |
|---|---|
| 瀏覽檔案 | 開啟檔案選擇視窗，選取要播放的影片檔 |
| 播放 | 播放目前選取的多媒體檔案 |
| 暫停 | 暫停目前正在播放的影片 |
| 停止 | 停止播放目前影片 |
| 顯示路徑 | 將選取的影片完整路徑顯示在文字方塊中 |
| 關閉確認 | 關閉程式前跳出確認視窗，避免誤關 |

## 支援檔案格式

程式的檔案篩選器支援下列格式：

- `.wmv`
- `.mp4`
- `.avi`
- 其他所有檔案 `*.*`

## 開發環境

- Visual Studio
- C#
- Windows Forms
- .NET Framework 4.7.2
- Windows Media Player 元件

## 專案結構

```text
1121427_石秉璿/
├── MediaPlayer.sln
├── README.md
├── .gitignore
├── 1121427_石秉璿.txt
└── MediaPlayer/
    ├── Program.cs
    ├── frmMediaPlayer.cs
    ├── frmMediaPlayer.Designer.cs
    ├── MediaPlayer.csproj
    ├── SampleMedia/
    │   └── Dog.wmv
    └── docs/
        └── screenshot.png
```

## 執行方式

1. 使用 Visual Studio 開啟 `MediaPlayer.sln`
2. 確認電腦已安裝 Windows Media Player 或相關播放元件
3. 按下 `F5` 執行程式
4. 點選「瀏覽」選擇影片檔案
5. 點選「播放」開始播放
6. 需要暫停時點選「暫停」
7. 需要停止時點選「停止」

## 操作流程

1. 啟動程式後會看到多媒體播放器主視窗
2. 按下「瀏覽」按鈕
3. 選擇 `.wmv`、`.mp4` 或 `.avi` 影片檔
4. 程式會將檔案路徑顯示在文字方塊中
5. 按下「播放」開始播放影片
6. 可使用「暫停」暫停影片，也可使用「停止」停止影片

## 程式截圖

![多媒體播放器截圖](MediaPlayer/docs/screenshot.png)

## 主要程式碼說明

### 選擇影片檔案

```csharp
OpenFileDialog ofd = new OpenFileDialog();
ofd.Filter = "WMV files (*.wmv)|*.wmv|MP4 files (*.mp4)|*.mp4|AVI files (*.avi)|*.avi|All files (*.*)|*.*";

if (ofd.ShowDialog() == DialogResult.OK)
{
    txtPath.Text = ofd.FileName;
    wmpVideo.URL = ofd.FileName;
    wmpVideo.Ctlcontrols.stop();
}
```

### 播放影片

```csharp
wmpVideo.Ctlcontrols.play();
```

### 暫停影片

```csharp
wmpVideo.Ctlcontrols.pause();
```

### 停止影片

```csharp
wmpVideo.Ctlcontrols.stop();
```

## GitHub 上傳注意事項

本專案已加入 `.gitignore`，避免將 Visual Studio 產生的編譯檔與暫存檔上傳到 GitHub。

不應上傳的資料夾包含：

```text
bin/
obj/
.vs/
.git/
```

建議使用以下指令進行第一次上傳：

```bash
git init
git add .
git commit -m "Initial commit: add media player project"
git branch -M main
git remote add origin https://github.com/AustinProgrammer27/MediaPlayer_1121427.git
git push -u origin main
```

## 作者

- 學號：1121427
- 姓名：石秉璿
