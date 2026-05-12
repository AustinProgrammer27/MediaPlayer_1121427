# 上課練習(5) - 多媒體播放器

## 專案簡介

本專案為「視窗程式設計 (II)」上課練習(5)的多媒體播放器，使用 Visual C# Windows Forms 製作。

功能設計依照教學簡報的「多媒體播放器」範例：

- 使用 Windows Media Player 元件播放多媒體檔案
- 使用「瀏覽」按鈕選擇檔案
- 提供「播放」、「暫停」、「停止」按鈕
- `wmpVideo.uiMode = "none"`，播放控制按鈕由程式介面自行設計

## 功能

1. 瀏覽並選擇影片檔案
2. 播放影片
3. 暫停影片
4. 停止影片
5. 顯示目前選擇的檔案路徑與播放狀態

## 支援格式

程式的開啟檔案對話方塊提供以下格式：

- WMV
- MP4
- AVI
- All files

## 執行方式

1. 使用 Visual Studio 開啟 `MediaPlayer.sln`
2. 確認電腦有安裝 Windows Media Player 元件
3. 按下 `F5` 或點選「開始偵錯」執行程式
4. 按「瀏覽」選擇影片檔案，例如 `MediaPlayer/SampleMedia/Dog.wmv`
5. 使用「播放」、「暫停」、「停止」控制影片

## 介面截圖

![多媒體播放器截圖](MediaPlayer/docs/screenshot.png)

## 專案結構

```text
1121427_石秉璿/
├── MediaPlayer.sln
├── MediaPlayer/
│   ├── Program.cs
│   ├── frmMediaPlayer.cs
│   ├── frmMediaPlayer.Designer.cs
│   ├── MediaPlayer.csproj
│   ├── App.config
│   ├── Properties/
│   ├── SampleMedia/
│   │   └── Dog.wmv
│   └── docs/
│       └── screenshot.png
├── README.md
├── .gitignore
└── 1121427_石秉璿.txt
```

## GitHub 上傳注意事項

請不要上傳下列編譯或暫存資料夾：

- `bin/`
- `obj/`
- `.vs/`
- `.git/`

本專案已附上 `.gitignore`，可避免將不必要的檔案上傳到 GitHub。
