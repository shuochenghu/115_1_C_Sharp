using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cups_To_Ounces
{
    // 主視窗：負責杯數與液體盎司的換算介面
    public partial class Form1 : Form
    {
        // 建構式：初始化表單與元件
        public Form1()
        {
            InitializeComponent();
        }

        // 換算按鈕事件：處理杯數換算邏輯
     

        private void convertButton_Click(object sender, EventArgs e)
        {
            double cups;      // To hold the number of cups
        }

        // 離開按鈕事件：關閉目前視窗
        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單
            this.Close();
        }
    }
}
