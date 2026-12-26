using System.Drawing;
using System.Windows.Forms;

namespace PrintShop
{
    partial class Form1
    {
        private Label titleLabel;
        private Label sheetsCaptionLabel;
        private TextBox sheetsTextBox;
        private GroupBox printTypeGroupBox;
        private RadioButton blackAndWhiteRadioButton;
        private RadioButton colorRadioButton;
        private CheckBox bindingCheckBox;
        private Button calculateButton;
        private Button clearButton;
        private Label feedbackLabel;
        private GroupBox resultsGroupBox;
        private Label unitPriceCaptionLabel;
        private Label unitPriceLabel;
        private Label bindingFeeCaptionLabel;
        private Label bindingFeeLabel;
        private Label totalCaptionLabel;
        private Label totalLabel;

        private void InitializeComponent()
        {
            titleLabel = new Label();
            sheetsCaptionLabel = new Label();
            sheetsTextBox = new TextBox();
            printTypeGroupBox = new GroupBox();
            blackAndWhiteRadioButton = new RadioButton();
            colorRadioButton = new RadioButton();
            bindingCheckBox = new CheckBox();
            calculateButton = new Button();
            clearButton = new Button();
            feedbackLabel = new Label();
            resultsGroupBox = new GroupBox();
            unitPriceCaptionLabel = new Label();
            unitPriceLabel = new Label();
            bindingFeeCaptionLabel = new Label();
            bindingFeeLabel = new Label();
            totalCaptionLabel = new Label();
            totalLabel = new Label();

            SuspendLayout();
            printTypeGroupBox.SuspendLayout();
            resultsGroupBox.SuspendLayout();

            titleLabel.Name = "titleLabel";
            titleLabel.Text = "校園影印店費用試算";
            titleLabel.Font = new Font("Microsoft JhengHei UI", 20F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(23, 48, 71);
            titleLabel.Location = new Point(28, 21);
            titleLabel.Size = new Size(556, 43);

            sheetsCaptionLabel.Name = "sheetsCaptionLabel";
            sheetsCaptionLabel.Text = "列印張數（1～100）";
            sheetsCaptionLabel.Location = new Point(28, 83);
            sheetsCaptionLabel.Size = new Size(175, 28);
            sheetsCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;

            sheetsTextBox.Name = "sheetsTextBox";
            sheetsTextBox.AccessibleName = "列印張數";
            sheetsTextBox.Location = new Point(206, 83);
            sheetsTextBox.Size = new Size(106, 26);
            sheetsTextBox.TabIndex = 0;

            printTypeGroupBox.Name = "printTypeGroupBox";
            printTypeGroupBox.Text = "列印類型";
            printTypeGroupBox.Location = new Point(28, 129);
            printTypeGroupBox.Size = new Size(556, 70);
            printTypeGroupBox.TabIndex = 1;
            printTypeGroupBox.TabStop = false;
            printTypeGroupBox.Controls.Add(blackAndWhiteRadioButton);
            printTypeGroupBox.Controls.Add(colorRadioButton);

            blackAndWhiteRadioButton.Name = "blackAndWhiteRadioButton";
            blackAndWhiteRadioButton.Text = "黑白";
            blackAndWhiteRadioButton.Location = new Point(17, 29);
            blackAndWhiteRadioButton.Size = new Size(83, 25);
            blackAndWhiteRadioButton.Checked = true;
            blackAndWhiteRadioButton.TabIndex = 0;
            blackAndWhiteRadioButton.TabStop = true;
            blackAndWhiteRadioButton.UseVisualStyleBackColor = true;

            colorRadioButton.Name = "colorRadioButton";
            colorRadioButton.Text = "彩色";
            colorRadioButton.Location = new Point(115, 29);
            colorRadioButton.Size = new Size(83, 25);
            colorRadioButton.TabIndex = 1;
            colorRadioButton.UseVisualStyleBackColor = true;

            bindingCheckBox.Name = "bindingCheckBox";
            bindingCheckBox.Text = "加購裝訂（每筆 10 元）";
            bindingCheckBox.Location = new Point(28, 213);
            bindingCheckBox.Size = new Size(242, 28);
            bindingCheckBox.TabIndex = 2;
            bindingCheckBox.UseVisualStyleBackColor = true;

            calculateButton.Name = "calculateButton";
            calculateButton.Text = "試算";
            calculateButton.Location = new Point(28, 259);
            calculateButton.Size = new Size(105, 36);
            calculateButton.TabIndex = 3;
            calculateButton.BackColor = Color.FromArgb(17, 76, 123);
            calculateButton.ForeColor = Color.White;
            calculateButton.FlatStyle = FlatStyle.Flat;
            calculateButton.FlatAppearance.BorderSize = 0;
            calculateButton.UseVisualStyleBackColor = false;
            calculateButton.Click += calculateButton_Click;

            clearButton.Name = "clearButton";
            clearButton.Text = "清除";
            clearButton.Location = new Point(144, 259);
            clearButton.Size = new Size(105, 36);
            clearButton.TabIndex = 4;
            clearButton.UseVisualStyleBackColor = true;
            clearButton.Click += clearButton_Click;

            feedbackLabel.Name = "feedbackLabel";
            feedbackLabel.ForeColor = Color.FromArgb(151, 29, 34);
            feedbackLabel.Location = new Point(28, 301);
            feedbackLabel.Size = new Size(556, 26);
            feedbackLabel.TextAlign = ContentAlignment.MiddleLeft;

            resultsGroupBox.Name = "resultsGroupBox";
            resultsGroupBox.Text = "試算結果";
            resultsGroupBox.Location = new Point(28, 337);
            resultsGroupBox.Size = new Size(556, 146);
            resultsGroupBox.TabStop = false;
            resultsGroupBox.Controls.Add(unitPriceCaptionLabel);
            resultsGroupBox.Controls.Add(unitPriceLabel);
            resultsGroupBox.Controls.Add(bindingFeeCaptionLabel);
            resultsGroupBox.Controls.Add(bindingFeeLabel);
            resultsGroupBox.Controls.Add(totalCaptionLabel);
            resultsGroupBox.Controls.Add(totalLabel);

            unitPriceCaptionLabel.Name = "unitPriceCaptionLabel";
            unitPriceCaptionLabel.Text = "每張單價";
            unitPriceCaptionLabel.Location = new Point(17, 28);
            unitPriceCaptionLabel.Size = new Size(154, 26);
            unitPriceCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;

            unitPriceLabel.Name = "unitPriceLabel";
            unitPriceLabel.Text = "—";
            unitPriceLabel.Location = new Point(375, 28);
            unitPriceLabel.Size = new Size(161, 26);
            unitPriceLabel.TextAlign = ContentAlignment.MiddleRight;

            bindingFeeCaptionLabel.Name = "bindingFeeCaptionLabel";
            bindingFeeCaptionLabel.Text = "裝訂費";
            bindingFeeCaptionLabel.Location = new Point(17, 61);
            bindingFeeCaptionLabel.Size = new Size(154, 26);
            bindingFeeCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;

            bindingFeeLabel.Name = "bindingFeeLabel";
            bindingFeeLabel.Text = "—";
            bindingFeeLabel.Location = new Point(375, 61);
            bindingFeeLabel.Size = new Size(161, 26);
            bindingFeeLabel.TextAlign = ContentAlignment.MiddleRight;

            totalCaptionLabel.Name = "totalCaptionLabel";
            totalCaptionLabel.Text = "應付金額";
            totalCaptionLabel.Font = new Font("Microsoft JhengHei UI", 13F, FontStyle.Bold);
            totalCaptionLabel.ForeColor = Color.FromArgb(17, 76, 123);
            totalCaptionLabel.Location = new Point(17, 96);
            totalCaptionLabel.Size = new Size(154, 32);
            totalCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;

            totalLabel.Name = "totalLabel";
            totalLabel.Text = "—";
            totalLabel.Font = new Font("Microsoft JhengHei UI", 16F, FontStyle.Bold);
            totalLabel.ForeColor = Color.FromArgb(17, 76, 123);
            totalLabel.Location = new Point(375, 96);
            totalLabel.Size = new Size(161, 32);
            totalLabel.TextAlign = ContentAlignment.MiddleRight;

            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(612, 510);
            Font = new Font("Microsoft JhengHei UI", 11F);
            ForeColor = Color.FromArgb(31, 49, 66);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "校園影印店";
            AcceptButton = calculateButton;
            Controls.Add(titleLabel);
            Controls.Add(sheetsCaptionLabel);
            Controls.Add(sheetsTextBox);
            Controls.Add(printTypeGroupBox);
            Controls.Add(bindingCheckBox);
            Controls.Add(calculateButton);
            Controls.Add(clearButton);
            Controls.Add(feedbackLabel);
            Controls.Add(resultsGroupBox);

            printTypeGroupBox.ResumeLayout(false);
            resultsGroupBox.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
