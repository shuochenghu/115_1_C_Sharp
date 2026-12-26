using System;
using System.Windows.Forms;

namespace PrintShop
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            int sheets;

            if (int.TryParse(sheetsTextBox.Text, out sheets) && sheets >= 1 && sheets <= 100)
            {
                int unitPrice;
                int bindingFee;

                if (blackAndWhiteRadioButton.Checked)
                {
                    if (sheets >= 30)
                    {
                        unitPrice = 1;
                    }
                    else
                    {
                        unitPrice = 2;
                    }
                }
                else
                {
                    unitPrice = 5;
                }

                if (bindingCheckBox.Checked)
                {
                    bindingFee = 10;
                }
                else
                {
                    bindingFee = 0;
                }

                int total = sheets * unitPrice + bindingFee;

                unitPriceLabel.Text = unitPrice.ToString() + " 元";
                bindingFeeLabel.Text = bindingFee.ToString() + " 元";
                totalLabel.Text = total.ToString() + " 元";
                feedbackLabel.Text = "";
            }
            else
            {
                unitPriceLabel.Text = "—";
                bindingFeeLabel.Text = "—";
                totalLabel.Text = "—";
                feedbackLabel.Text = "請輸入 1 到 100 之間的整數。";
            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            sheetsTextBox.Text = "";
            blackAndWhiteRadioButton.Checked = true;
            bindingCheckBox.Checked = false;
            unitPriceLabel.Text = "—";
            bindingFeeLabel.Text = "—";
            totalLabel.Text = "—";
            feedbackLabel.Text = "";
        }
    }
}
