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

namespace North_America
{
    public partial class Form1 : Form
    {
        // 建構式：初始化表單與元件。
        public Form1()
        {
            InitializeComponent();
        }

        // 取得檔名的方法：由使用者選擇檔案，
        // 並將檔名指派給傳入的參數。

        // 取得國家資料的方法：接收檔名，
        // 開啟指定檔案並將內容顯示在 countriesListBox 控制項。
        

        private void getCountriesButton_Click(object sender, EventArgs e)
        {
            string filename; // 宣告變數以儲存檔名。

            // 呼叫 GetFileName 方法以取得檔名。
            GetFileName(out filename);

            // 呼叫 GetCountries 方法以取得國家資料。
            GetCountries(filename);
        }

        private void GetFileName(out string filename)
        {
            if (openFile.ShowDialog() == DialogResult.OK)
            {
                filename = openFile.FileName; // 取得使用者選擇的檔名。
            }
            else
            {
                filename = string.Empty; // 若使用者取消，將檔名設為空字串。
            }
        }

        private void GetCountries(string fileName)
        {
            try
            {
                string countryName; // 宣告變數以儲存國家名稱。
                StreamReader inputFile = File.OpenText(fileName); // 宣告 StreamReader 物件以讀取檔案。
                
                countriesListBox.Items.Clear(); // 清空 ListBox 內容。

                while (!inputFile.EndOfStream) // 迴圈讀取檔案直到結尾。
                {
                    countryName = inputFile.ReadLine(); // 讀取一行文字。
                    countriesListBox.Items.Add(countryName); // 將國家名稱加入 ListBox。
                }
                
                inputFile.Close(); // 關閉檔案。

            }
            catch (Exception ex)
            {
                MessageBox.Show($"發生錯誤: {ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

    }
}
