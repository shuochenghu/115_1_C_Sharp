using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Test_Average
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // 初始化表單與元件。
            InitializeComponent();
        }

        // 接收整數陣列並回傳平均分數。
        private double Average(int[] scores)
        {
            int total = 0;
            foreach (int score in scores)
            {
                total += score;
            }
            return (double)total / scores.Length;
        }

        // 接收整數陣列並回傳最高分數。
        private int Highest(int[] scores)
        {
            int highest = scores[0];
            foreach (int score in scores)
            {
                if (score > highest)
                {
                    highest = score;
                }
            }
            return highest;
        }

        // 接收整數陣列並回傳最低分數。
        private int Lowest(int[] scores)
        {
            int lowest = scores[0];
            foreach (int score in scores)
            {
                if (score < lowest)
                {
                    lowest = score;
                }
            }
            return lowest;
        }

        private void getScoresButton_Click(object sender, EventArgs e)
        {
            try
            {
                // 宣告讀檔與成績計算所需變數。
                StreamReader inputFile;  // 宣告檔案讀取器。
                int[] scores = new int[10];  // 宣告整數陣列以儲存成績。
                int highestScore;  // 宣告整數變數以儲存最高分。
                int lowestScore;   // 宣告整數變數以儲存最低分。
                double averageScore;   // 宣告雙精度浮點數變數以儲存平均分。
                int index = 0;  // 宣告整數變數以追蹤陣列索引。

                // 開啟成績檔案。
                inputFile = File.OpenText("Scores.txt");

                // 逐行讀取檔案內容到陣列中。
                while (!inputFile.EndOfStream && index < scores.Length)  // 檔案中還有未讀取的資料 && 確保不超過陣列長度。
                {
                    scores[index] = int.Parse(inputFile.ReadLine());
                    index++;
                }

                // 關閉檔案。
                inputFile.Close();  
                
                // 清空清單並顯示本次讀取的成績。
                testScoresListBox.Items.Clear();

                // 將成績陣列中的每個分數加入清單框中。
                foreach (int score in scores)
                {
                    testScoresListBox.Items.Add(score);
                }

                // 計算最高分、最低分與平均分。
                highestScore = Highest(scores);
                lowestScore = Lowest(scores);
                averageScore = Average(scores);

                // 將結果顯示在畫面標籤上。
                highScoreLabel.Text = highestScore.ToString();
                lowScoreLabel.Text = lowestScore.ToString();
                averageScoreLabel.Text = averageScore.ToString("n2");
            }
            catch (Exception ex)
            {
                // 發生錯誤時顯示訊息。
                MessageBox.Show(ex.Message);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前視窗。
            this.Close();
        }
    }
}
