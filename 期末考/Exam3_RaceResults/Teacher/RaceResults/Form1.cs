using System;
using System.IO;
using System.Windows.Forms;

namespace RaceResults
{
    public partial class Form1 : Form
    {
        private const int MinimumSeconds = 600;
        private const int MaximumSeconds = 7200;
        private const int GoalSeconds = 1800;

        private int[] times = new int[30];
        private int count;
        private int invalidCount;
        private bool hasUnread;
        private int fastest;
        private int slowest;
        private double average;
        private int qualifiedCount;

        public Form1()
        {
            InitializeComponent();
        }

        private void openButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                LoadResults(openFileDialog.FileName);
            }
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            if (count > 0 && saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                SaveReport(saveFileDialog.FileName);
            }
        }

        private void LoadResults(string path)
        {
            count = 0;
            invalidCount = 0;
            hasUnread = false;
            ResetDisplay();

            StreamReader inputFile = null;
            try
            {
                inputFile = File.OpenText(path);
                while (count < times.Length && !inputFile.EndOfStream)
                {
                    string line = inputFile.ReadLine();
                    int seconds;

                    if (int.TryParse(line, out seconds)
                        && seconds >= MinimumSeconds && seconds <= MaximumSeconds)
                    {
                        times[count] = seconds;
                        count++;
                    }
                    else
                    {
                        invalidCount++;
                    }
                }

                hasUnread = !inputFile.EndOfStream;
                inputFile.Close();
            }
            catch (Exception)
            {
                CloseAfterError(inputFile);
                count = 0;
                invalidCount = 0;
                hasUnread = false;
                statusLabel.Text = "無法讀取成績檔。請確認檔案是否可開啟。";
                return;
            }

            validCountLabel.Text = count.ToString();
            invalidCountLabel.Text = invalidCount.ToString();

            if (count == 0)
            {
                statusLabel.Text = "沒有有效成績。";
                return;
            }

            ShowStatistics();
            SetExportAvailable(true);
            if (hasUnread)
            {
                statusLabel.Text = "已存入前 30 筆有效成績，檔案尚有未讀資料。";
            }
            else
            {
                statusLabel.Text = "匯入完成。";
            }
        }

        private void ShowStatistics()
        {
            fastest = times[0];
            slowest = times[0];
            qualifiedCount = 0;
            int total = 0;

            for (int index = 0; index < count; index++)
            {
                int seconds = times[index];
                total = total + seconds;
                if (seconds < fastest)
                {
                    fastest = seconds;
                }
                if (seconds > slowest)
                {
                    slowest = seconds;
                }
                if (seconds <= GoalSeconds)
                {
                    qualifiedCount++;
                }

                resultsListBox.Items.Add((index + 1).ToString() + ". " + seconds.ToString() + " 秒");
            }

            average = (double)total / count;
            fastestLabel.Text = fastest.ToString();
            slowestLabel.Text = slowest.ToString();
            averageLabel.Text = average.ToString("F2");
            qualifiedLabel.Text = qualifiedCount.ToString();
        }

        private void SaveReport(string path)
        {
            StreamWriter outputFile = null;
            try
            {
                outputFile = File.CreateText(path);
                outputFile.WriteLine("校園路跑成績報表");
                outputFile.WriteLine("有效筆數：" + count.ToString());
                outputFile.WriteLine("無效筆數：" + invalidCount.ToString());

                if (hasUnread)
                {
                    outputFile.WriteLine("尚有未讀資料：是");
                }
                else
                {
                    outputFile.WriteLine("尚有未讀資料：否");
                }

                outputFile.WriteLine("最快完賽秒數：" + fastest.ToString());
                outputFile.WriteLine("最慢完賽秒數：" + slowest.ToString());
                outputFile.WriteLine("平均完賽秒數：" + average.ToString("F2"));
                outputFile.WriteLine("30 分鐘內完賽人數：" + qualifiedCount.ToString());
                outputFile.WriteLine();
                outputFile.WriteLine("序號,完賽秒數,達標狀態");

                for (int index = 0; index < count; index++)
                {
                    string result;
                    if (times[index] <= GoalSeconds)
                    {
                        result = "達標";
                    }
                    else
                    {
                        result = "未達標";
                    }

                    outputFile.WriteLine((index + 1).ToString() + "," + times[index].ToString() + "," + result);
                }

                outputFile.Close();
                statusLabel.Text = "報表已儲存。";
            }
            catch (Exception)
            {
                CloseAfterError(outputFile);
                statusLabel.Text = "無法儲存報表。請確認儲存位置是否可寫入。";
            }
        }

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

        private void SetExportAvailable(bool available)
        {
            saveButton.Enabled = available;
        }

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
