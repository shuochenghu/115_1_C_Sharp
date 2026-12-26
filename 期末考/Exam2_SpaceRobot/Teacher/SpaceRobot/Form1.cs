using System;
using System.Windows.Forms;

namespace SpaceRobot
{
    public partial class Form1 : Form
    {
        private int energy = 12;
        private int crystals = 0;
        private bool scannerCharged = false;
        private Random random = new Random();

        public Form1()
        {
            InitializeComponent();
            UpdateStatus();
        }

        private void safeButton_Click(object sender, EventArgs e)
        {
            PlayTurn(1);
        }

        private void challengeButton_Click(object sender, EventArgs e)
        {
            PlayTurn(2);
        }

        private void PlayTurn(int route)
        {
            int cost;
            if (route == 1)
            {
                cost = 2;
            }
            else if (scannerCharged)
            {
                cost = 3;
            }
            else
            {
                cost = 4;
            }

            if (energy < cost)
            {
                messageLabel.Text = "能量不足，請改選其他路線。";
                return;
            }

            int roll = 0;
            if (route == 2)
            {
                roll = random.Next(1, 7);
            }

            int reward = GetReward(route, scannerCharged, roll);
            ApplyTurn(cost, reward, ref energy, ref crystals);
            scannerCharged = route == 1;

            UpdateStatus();
            readyPictureBox.Visible = false;
            safePictureBox.Visible = route == 1;
            challengePictureBox.Visible = route == 2;

            if (route == 2)
            {
                messageLabel.Text = "擲出 " + roll.ToString() + " 點，獲得 " + reward.ToString() + " 顆水晶。";
            }
            else
            {
                messageLabel.Text = "取得 " + reward.ToString() + " 顆水晶。";
            }

            if (crystals >= 44)
            {
                messageLabel.Text += " 闖關成功！";
                SetRouteButtonsEnabled(false);
            }
            else if (energy < 2)
            {
                messageLabel.Text += " 能量不足以走任何路線，闖關失敗。";
                SetRouteButtonsEnabled(false);
            }
        }

        private int GetReward(int route, bool wasCharged, int roll)
        {
            if (route == 1)
            {
                return 4;
            }

            int reward;
            if (wasCharged)
            {
                reward = 18;
            }
            else
            {
                reward = 9;
            }

            if (roll <= 2)
            {
                reward = reward - 3;
            }
            else if (roll == 6)
            {
                reward = reward + 4;
            }

            return reward;
        }

        private void ApplyTurn(int cost, int reward, ref int energy, ref int crystals)
        {
            energy = energy - cost;
            crystals = crystals + reward;
        }

        private void UpdateStatus()
        {
            energyLabel.Text = energy.ToString();
            crystalsLabel.Text = crystals.ToString();
            if (scannerCharged)
            {
                scannerLabel.Text = "掃描器：已充能";
            }
            else
            {
                scannerLabel.Text = "掃描器：未充能";
            }
        }

        private void SetRouteButtonsEnabled(bool enabled)
        {
            safeButton.Enabled = enabled;
            challengeButton.Enabled = enabled;
        }

        private void restartButton_Click(object sender, EventArgs e)
        {
            energy = 12;
            crystals = 0;
            scannerCharged = false;
            UpdateStatus();

            readyPictureBox.Visible = true;
            safePictureBox.Visible = false;
            challengePictureBox.Visible = false;
            SetRouteButtonsEnabled(true);
            messageLabel.Text = "請選擇一條路線。";
        }
    }
}
