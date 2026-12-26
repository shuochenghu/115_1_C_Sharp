using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace RaceResults
{
    partial class Form1
    {
        private IContainer components;
        private Label titleLabel;
        private Label instructionsLabel;
        private Button openButton;
        private Button saveButton;
        private Label statusLabel;
        private Label listCaptionLabel;
        private ListBox resultsListBox;
        private GroupBox statisticsGroupBox;
        private Label validCountCaptionLabel;
        private Label validCountLabel;
        private Label invalidCountCaptionLabel;
        private Label invalidCountLabel;
        private Label fastestCaptionLabel;
        private Label fastestLabel;
        private Label slowestCaptionLabel;
        private Label slowestLabel;
        private Label averageCaptionLabel;
        private Label averageLabel;
        private Label qualifiedCaptionLabel;
        private Label qualifiedLabel;
        private OpenFileDialog openFileDialog;
        private SaveFileDialog saveFileDialog;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            titleLabel = new Label();
            instructionsLabel = new Label();
            openButton = new Button();
            saveButton = new Button();
            statusLabel = new Label();
            listCaptionLabel = new Label();
            resultsListBox = new ListBox();
            statisticsGroupBox = new GroupBox();
            validCountCaptionLabel = new Label();
            validCountLabel = new Label();
            invalidCountCaptionLabel = new Label();
            invalidCountLabel = new Label();
            fastestCaptionLabel = new Label();
            fastestLabel = new Label();
            slowestCaptionLabel = new Label();
            slowestLabel = new Label();
            averageCaptionLabel = new Label();
            averageLabel = new Label();
            qualifiedCaptionLabel = new Label();
            qualifiedLabel = new Label();
            openFileDialog = new OpenFileDialog();
            saveFileDialog = new SaveFileDialog();
            components.Add(openFileDialog);
            components.Add(saveFileDialog);

            SuspendLayout();
            statisticsGroupBox.SuspendLayout();

            titleLabel.Name = "titleLabel";
            titleLabel.Text = "校園路跑成績分析";
            titleLabel.Font = new Font("Microsoft JhengHei UI", 22F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(24, 63, 67);
            titleLabel.Location = new Point(25, 18);
            titleLabel.Size = new Size(666, 43);

            instructionsLabel.Name = "instructionsLabel";
            instructionsLabel.Text = "每行一筆完賽秒數，1800 秒內完賽即達標。";
            instructionsLabel.ForeColor = Color.FromArgb(60, 80, 90);
            instructionsLabel.Location = new Point(25, 66);
            instructionsLabel.Size = new Size(666, 27);

            openButton.Name = "openButton";
            openButton.Text = "開啟成績檔";
            openButton.Location = new Point(25, 103);
            openButton.Size = new Size(149, 38);
            openButton.TabIndex = 0;
            openButton.BackColor = Color.FromArgb(20, 102, 91);
            openButton.ForeColor = Color.White;
            openButton.FlatStyle = FlatStyle.Flat;
            openButton.FlatAppearance.BorderSize = 0;
            openButton.UseVisualStyleBackColor = false;
            openButton.Click += openButton_Click;

            saveButton.Name = "saveButton";
            saveButton.Text = "儲存報表";
            saveButton.Enabled = false;
            saveButton.Location = new Point(187, 103);
            saveButton.Size = new Size(149, 38);
            saveButton.TabIndex = 1;
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += saveButton_Click;

            statusLabel.Name = "statusLabel";
            statusLabel.ForeColor = Color.FromArgb(30, 82, 76);
            statusLabel.Location = new Point(25, 151);
            statusLabel.Size = new Size(666, 32);
            statusLabel.TextAlign = ContentAlignment.MiddleLeft;

            listCaptionLabel.Name = "listCaptionLabel";
            listCaptionLabel.Text = "有效完賽成績";
            listCaptionLabel.Font = new Font("Microsoft JhengHei UI", 12F, FontStyle.Bold);
            listCaptionLabel.Location = new Point(25, 190);
            listCaptionLabel.Size = new Size(310, 30);
            listCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;

            resultsListBox.Name = "resultsListBox";
            resultsListBox.AccessibleName = "有效完賽成績";
            resultsListBox.BackColor = Color.White;
            resultsListBox.ForeColor = Color.FromArgb(25, 47, 58);
            resultsListBox.FormattingEnabled = true;
            resultsListBox.IntegralHeight = false;
            resultsListBox.Location = new Point(25, 223);
            resultsListBox.Size = new Size(311, 251);
            resultsListBox.TabIndex = 2;

            statisticsGroupBox.Name = "statisticsGroupBox";
            statisticsGroupBox.Text = "統計摘要";
            statisticsGroupBox.Location = new Point(355, 193);
            statisticsGroupBox.Size = new Size(336, 281);
            statisticsGroupBox.TabStop = false;
            statisticsGroupBox.Controls.Add(validCountCaptionLabel);
            statisticsGroupBox.Controls.Add(validCountLabel);
            statisticsGroupBox.Controls.Add(invalidCountCaptionLabel);
            statisticsGroupBox.Controls.Add(invalidCountLabel);
            statisticsGroupBox.Controls.Add(fastestCaptionLabel);
            statisticsGroupBox.Controls.Add(fastestLabel);
            statisticsGroupBox.Controls.Add(slowestCaptionLabel);
            statisticsGroupBox.Controls.Add(slowestLabel);
            statisticsGroupBox.Controls.Add(averageCaptionLabel);
            statisticsGroupBox.Controls.Add(averageLabel);
            statisticsGroupBox.Controls.Add(qualifiedCaptionLabel);
            statisticsGroupBox.Controls.Add(qualifiedLabel);

            validCountCaptionLabel.Name = "validCountCaptionLabel";
            validCountCaptionLabel.Text = "有效筆數";
            validCountCaptionLabel.Location = new Point(18, 30);
            validCountCaptionLabel.Size = new Size(198, 29);
            validCountCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;

            validCountLabel.Name = "validCountLabel";
            validCountLabel.Text = "—";
            validCountLabel.Location = new Point(218, 30);
            validCountLabel.Size = new Size(99, 29);
            validCountLabel.TextAlign = ContentAlignment.MiddleRight;

            invalidCountCaptionLabel.Name = "invalidCountCaptionLabel";
            invalidCountCaptionLabel.Text = "無效筆數";
            invalidCountCaptionLabel.Location = new Point(18, 68);
            invalidCountCaptionLabel.Size = new Size(198, 29);
            invalidCountCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;

            invalidCountLabel.Name = "invalidCountLabel";
            invalidCountLabel.Text = "—";
            invalidCountLabel.Location = new Point(218, 68);
            invalidCountLabel.Size = new Size(99, 29);
            invalidCountLabel.TextAlign = ContentAlignment.MiddleRight;

            fastestCaptionLabel.Name = "fastestCaptionLabel";
            fastestCaptionLabel.Text = "最快完賽秒數";
            fastestCaptionLabel.Location = new Point(18, 106);
            fastestCaptionLabel.Size = new Size(198, 29);
            fastestCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;

            fastestLabel.Name = "fastestLabel";
            fastestLabel.Text = "—";
            fastestLabel.Location = new Point(218, 106);
            fastestLabel.Size = new Size(99, 29);
            fastestLabel.TextAlign = ContentAlignment.MiddleRight;

            slowestCaptionLabel.Name = "slowestCaptionLabel";
            slowestCaptionLabel.Text = "最慢完賽秒數";
            slowestCaptionLabel.Location = new Point(18, 144);
            slowestCaptionLabel.Size = new Size(198, 29);
            slowestCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;

            slowestLabel.Name = "slowestLabel";
            slowestLabel.Text = "—";
            slowestLabel.Location = new Point(218, 144);
            slowestLabel.Size = new Size(99, 29);
            slowestLabel.TextAlign = ContentAlignment.MiddleRight;

            averageCaptionLabel.Name = "averageCaptionLabel";
            averageCaptionLabel.Text = "平均完賽秒數";
            averageCaptionLabel.Location = new Point(18, 182);
            averageCaptionLabel.Size = new Size(198, 29);
            averageCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;

            averageLabel.Name = "averageLabel";
            averageLabel.Text = "—";
            averageLabel.Location = new Point(218, 182);
            averageLabel.Size = new Size(99, 29);
            averageLabel.TextAlign = ContentAlignment.MiddleRight;

            qualifiedCaptionLabel.Name = "qualifiedCaptionLabel";
            qualifiedCaptionLabel.Text = "30 分鐘內完賽人數";
            qualifiedCaptionLabel.Font = new Font("Microsoft JhengHei UI", 11F, FontStyle.Bold);
            qualifiedCaptionLabel.ForeColor = Color.FromArgb(20, 102, 91);
            qualifiedCaptionLabel.Location = new Point(18, 226);
            qualifiedCaptionLabel.Size = new Size(198, 32);
            qualifiedCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;

            qualifiedLabel.Name = "qualifiedLabel";
            qualifiedLabel.Text = "—";
            qualifiedLabel.Font = new Font("Microsoft JhengHei UI", 15F, FontStyle.Bold);
            qualifiedLabel.ForeColor = Color.FromArgb(20, 102, 91);
            qualifiedLabel.Location = new Point(218, 226);
            qualifiedLabel.Size = new Size(99, 32);
            qualifiedLabel.TextAlign = ContentAlignment.MiddleRight;

            openFileDialog.Title = "開啟路跑成績檔";
            openFileDialog.Filter = "文字檔 (*.txt)|*.txt";
            openFileDialog.RestoreDirectory = true;

            saveFileDialog.Title = "儲存路跑成績報表";
            saveFileDialog.Filter = "文字檔 (*.txt)|*.txt";
            saveFileDialog.DefaultExt = "txt";
            saveFileDialog.FileName = "RaceReport.txt";
            saveFileDialog.RestoreDirectory = true;

            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            BackColor = Color.FromArgb(247, 251, 250);
            ClientSize = new Size(716, 505);
            Font = new Font("Microsoft JhengHei UI", 11F);
            ForeColor = Color.FromArgb(25, 47, 58);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "校園路跑成績分析";
            Controls.Add(titleLabel);
            Controls.Add(instructionsLabel);
            Controls.Add(openButton);
            Controls.Add(saveButton);
            Controls.Add(statusLabel);
            Controls.Add(listCaptionLabel);
            Controls.Add(resultsListBox);
            Controls.Add(statisticsGroupBox);

            statisticsGroupBox.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
