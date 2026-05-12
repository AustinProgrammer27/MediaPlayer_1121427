using System;
using System.IO;
using System.Windows.Forms;

namespace MediaPlayer
{
    public partial class frmMediaPlayer : Form
    {
        public frmMediaPlayer()
        {
            InitializeComponent();

            // 依照教學簡報設定 Windows Media Player 元件：
            // uiMode = none 表示只顯示播放畫面，操作按鈕由我們自己製作。
            wmpVideo.uiMode = "none";
            wmpVideo.stretchToFit = true;
            lblStatus.Text = "請先按「瀏覽」選擇影片檔";
        }

        private void btnBrowser_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();

            // 依照簡報範例設定可選擇的多媒體格式。
            ofd.Filter = "WMV files (*.wmv)|*.wmv|MP4 files (*.mp4)|*.mp4|AVI files (*.avi)|*.avi|All files (*.*)|*.*";
            ofd.Title = "選擇要播放的多媒體檔案";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                wmpVideo.URL = ofd.FileName;
                wmpVideo.Ctlcontrols.stop(); // 載入後先停止播放，等待使用者按播放。

                txtPath.Text = ofd.FileName;
                lblStatus.Text = "已選擇檔案：" + Path.GetFileName(ofd.FileName);
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (!HasSelectedFile())
            {
                return;
            }

            wmpVideo.Ctlcontrols.play(); // 播放
            lblStatus.Text = "播放中";
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            if (!HasSelectedFile())
            {
                return;
            }

            wmpVideo.Ctlcontrols.pause(); // 暫停
            lblStatus.Text = "已暫停";
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (!HasSelectedFile())
            {
                return;
            }

            wmpVideo.Ctlcontrols.stop(); // 停止
            lblStatus.Text = "已停止";
        }

        private bool HasSelectedFile()
        {
            if (string.IsNullOrWhiteSpace(wmpVideo.URL))
            {
                MessageBox.Show("請先按「瀏覽」選擇要播放的多媒體檔案。", "尚未選擇檔案", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }

            return true;
        }

        private void frmMediaPlayer_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                wmpVideo.Ctlcontrols.stop();
                wmpVideo.close();
            }
            catch
            {
                // 關閉程式時若播放器已釋放，忽略例外即可。
            }
        }
    }
}
