using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PassByValueDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            int inputValue;
            if (int.TryParse(txtOriginalValue.Text, out inputValue))
            {
                inputValue = modifyValue(inputValue);
                lblModifiedValue.Text = inputValue.ToString();
            }
            else
            {
                MessageBox.Show("請輸入有效的整數值。");
            }
        }

        private int modifyValue(int value)
        {
            value *= 10; // 嘗試修改傳入的值
            lblEditingValue.Text = value.ToString(); // 顯示修改中的值
            return value; // 返回修改後的值
        }
    }
}
