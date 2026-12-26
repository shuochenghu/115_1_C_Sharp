using System;
using System.IO;
using System.Windows.Forms;

namespace RaceResults
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // TODO 宣告容量為 30 的 int[]，以及用來記錄有效筆數的 count。
        // TODO 宣告讀取與報表使用的其他欄位。

        private void openButton_Click(object sender, EventArgs e)
        {
            // TODO 開啟 OpenFileDialog。使用者確認後，讀取所選檔案。
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            // TODO 開啟 SaveFileDialog。使用者確認後，寫出統計與成績明細。
        }

        // 已提供，供讀取新檔案時重設畫面。
        private void ResetDisplay()
        {
            resultsListBox.Items.Clear();
            validCountLabel.Text = "—";
            invalidCountLabel.Text = "—";
            fastestLabel.Text = "—";
            slowestLabel.Text = "—";
            averageLabel.Text = "—";
            qualifiedLabel.Text = "—";
            statusLabel.Text = "";
            SetExportAvailable(false);
        }

        // 已提供，供有效筆數改變後切換儲存按鈕的狀態。
        private void SetExportAvailable(bool available)
        {
            saveButton.Enabled = available;
        }

        // 已提供。讀寫途中發生例外時，可呼叫本方法收尾。
        private void CloseAfterError(IDisposable file)
        {
            if (file != null)
            {
                try
                {
                    file.Dispose();
                }
                catch (Exception)
                {
                    // 保留原本的讀寫錯誤，由呼叫端顯示。
                }
            }
        }
    }
}
