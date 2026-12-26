using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SpaceRobot
{
    partial class Form1
    {
        private Label titleLabel;
        private Label energyCaptionLabel;
        private Label energyLabel;
        private Label crystalsCaptionLabel;
        private Label crystalsLabel;
        private Label scannerLabel;
        private Label goalLabel;
        private PictureBox readyPictureBox;
        private PictureBox safePictureBox;
        private PictureBox challengePictureBox;
        private Button safeButton;
        private Button challengeButton;
        private Button restartButton;
        private Label messageLabel;

        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(Form1));
            titleLabel = new Label();
            energyCaptionLabel = new Label();
            energyLabel = new Label();
            crystalsCaptionLabel = new Label();
            crystalsLabel = new Label();
            scannerLabel = new Label();
            goalLabel = new Label();
            readyPictureBox = new PictureBox();
            safePictureBox = new PictureBox();
            challengePictureBox = new PictureBox();
            safeButton = new Button();
            challengeButton = new Button();
            restartButton = new Button();
            messageLabel = new Label();

            ((ISupportInitialize)readyPictureBox).BeginInit();
            ((ISupportInitialize)safePictureBox).BeginInit();
            ((ISupportInitialize)challengePictureBox).BeginInit();
            SuspendLayout();

            titleLabel.Name = "titleLabel";
            titleLabel.Text = "太空機器人闖關";
            titleLabel.Font = new Font("Microsoft JhengHei UI", 22F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(244, 248, 251);
            titleLabel.Location = new Point(24, 15);
            titleLabel.Size = new Size(592, 46);

            energyCaptionLabel.Name = "energyCaptionLabel";
            energyCaptionLabel.Text = "能量";
            energyCaptionLabel.ForeColor = Color.FromArgb(203, 220, 232);
            energyCaptionLabel.Location = new Point(24, 77);
            energyCaptionLabel.Size = new Size(61, 32);
            energyCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;

            energyLabel.Name = "energyLabel";
            energyLabel.Text = "12";
            energyLabel.Font = new Font("Microsoft JhengHei UI", 18F, FontStyle.Bold);
            energyLabel.ForeColor = Color.FromArgb(255, 211, 151);
            energyLabel.Location = new Point(82, 74);
            energyLabel.Size = new Size(69, 36);
            energyLabel.TextAlign = ContentAlignment.MiddleLeft;

            crystalsCaptionLabel.Name = "crystalsCaptionLabel";
            crystalsCaptionLabel.Text = "水晶";
            crystalsCaptionLabel.ForeColor = Color.FromArgb(203, 220, 232);
            crystalsCaptionLabel.Location = new Point(174, 77);
            crystalsCaptionLabel.Size = new Size(61, 32);
            crystalsCaptionLabel.TextAlign = ContentAlignment.MiddleLeft;

            crystalsLabel.Name = "crystalsLabel";
            crystalsLabel.Text = "0";
            crystalsLabel.Font = new Font("Microsoft JhengHei UI", 18F, FontStyle.Bold);
            crystalsLabel.ForeColor = Color.FromArgb(143, 234, 211);
            crystalsLabel.Location = new Point(232, 74);
            crystalsLabel.Size = new Size(69, 36);
            crystalsLabel.TextAlign = ContentAlignment.MiddleLeft;

            scannerLabel.Name = "scannerLabel";
            scannerLabel.Text = "掃描器：未充能";
            scannerLabel.ForeColor = Color.FromArgb(203, 220, 232);
            scannerLabel.Location = new Point(307, 77);
            scannerLabel.Size = new Size(156, 32);
            scannerLabel.TextAlign = ContentAlignment.MiddleLeft;

            goalLabel.Name = "goalLabel";
            goalLabel.Text = "過關目標 44 顆";
            goalLabel.ForeColor = Color.FromArgb(203, 220, 232);
            goalLabel.Location = new Point(454, 77);
            goalLabel.Size = new Size(162, 32);
            goalLabel.TextAlign = ContentAlignment.MiddleRight;

            readyPictureBox.Name = "readyPictureBox";
            readyPictureBox.AccessibleName = "機器人待機";
            readyPictureBox.BackColor = Color.FromArgb(16, 31, 45);
            readyPictureBox.Image = (Image)resources.GetObject("readyPictureBox.Image");
            readyPictureBox.Location = new Point(24, 120);
            readyPictureBox.Size = new Size(592, 350);
            readyPictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            readyPictureBox.TabStop = false;

            safePictureBox.Name = "safePictureBox";
            safePictureBox.AccessibleName = "安全路線";
            safePictureBox.BackColor = Color.FromArgb(16, 31, 45);
            safePictureBox.Image = (Image)resources.GetObject("safePictureBox.Image");
            safePictureBox.Location = new Point(24, 120);
            safePictureBox.Size = new Size(592, 350);
            safePictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            safePictureBox.TabStop = false;
            safePictureBox.Visible = false;

            challengePictureBox.Name = "challengePictureBox";
            challengePictureBox.AccessibleName = "挑戰路線";
            challengePictureBox.BackColor = Color.FromArgb(16, 31, 45);
            challengePictureBox.Image = (Image)resources.GetObject("challengePictureBox.Image");
            challengePictureBox.Location = new Point(24, 120);
            challengePictureBox.Size = new Size(592, 350);
            challengePictureBox.SizeMode = PictureBoxSizeMode.Zoom;
            challengePictureBox.TabStop = false;
            challengePictureBox.Visible = false;

            safeButton.Name = "safeButton";
            safeButton.Text = "安全路線（−2 能量）";
            safeButton.Location = new Point(24, 529);
            safeButton.Size = new Size(184, 38);
            safeButton.TabIndex = 0;
            safeButton.BackColor = Color.FromArgb(123, 214, 191);
            safeButton.ForeColor = Color.FromArgb(17, 39, 43);
            safeButton.FlatStyle = FlatStyle.Flat;
            safeButton.FlatAppearance.BorderSize = 0;
            safeButton.UseVisualStyleBackColor = false;
            safeButton.Click += safeButton_Click;

            challengeButton.Name = "challengeButton";
            challengeButton.Text = "挑戰路線（−3／−4）";
            challengeButton.Location = new Point(220, 529);
            challengeButton.Size = new Size(184, 38);
            challengeButton.TabIndex = 1;
            challengeButton.BackColor = Color.FromArgb(255, 195, 125);
            challengeButton.ForeColor = Color.FromArgb(63, 36, 20);
            challengeButton.FlatStyle = FlatStyle.Flat;
            challengeButton.FlatAppearance.BorderSize = 0;
            challengeButton.UseVisualStyleBackColor = false;
            challengeButton.Click += challengeButton_Click;

            messageLabel.Name = "messageLabel";
            messageLabel.Text = "請選擇一條路線。";
            messageLabel.ForeColor = Color.FromArgb(244, 248, 251);
            messageLabel.Location = new Point(24, 479);
            messageLabel.Size = new Size(592, 33);
            messageLabel.TextAlign = ContentAlignment.MiddleLeft;

            restartButton.Name = "restartButton";
            restartButton.Text = "重新開始";
            restartButton.Location = new Point(468, 529);
            restartButton.Size = new Size(148, 38);
            restartButton.TabIndex = 2;
            restartButton.BackColor = Color.FromArgb(51, 72, 90);
            restartButton.ForeColor = Color.FromArgb(244, 248, 251);
            restartButton.FlatStyle = FlatStyle.Flat;
            restartButton.FlatAppearance.BorderSize = 0;
            restartButton.UseVisualStyleBackColor = false;
            restartButton.Click += restartButton_Click;

            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            BackColor = Color.FromArgb(22, 38, 54);
            ClientSize = new Size(640, 592);
            Font = new Font("Microsoft JhengHei UI", 11F);
            ForeColor = Color.FromArgb(244, 248, 251);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "太空機器人闖關";
            Controls.Add(titleLabel);
            Controls.Add(energyCaptionLabel);
            Controls.Add(energyLabel);
            Controls.Add(crystalsCaptionLabel);
            Controls.Add(crystalsLabel);
            Controls.Add(scannerLabel);
            Controls.Add(goalLabel);
            Controls.Add(readyPictureBox);
            Controls.Add(safePictureBox);
            Controls.Add(challengePictureBox);
            Controls.Add(safeButton);
            Controls.Add(challengeButton);
            Controls.Add(restartButton);
            Controls.Add(messageLabel);

            ((ISupportInitialize)readyPictureBox).EndInit();
            ((ISupportInitialize)safePictureBox).EndInit();
            ((ISupportInitialize)challengePictureBox).EndInit();
            ResumeLayout(false);
        }
    }
}

