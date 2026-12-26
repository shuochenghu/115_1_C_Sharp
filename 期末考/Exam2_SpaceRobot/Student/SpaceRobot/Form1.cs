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
            // TODO 呼叫 PlayTurn 並傳入安全路線代號。
        }

        private void challengeButton_Click(object sender, EventArgs e)
        {
            // TODO 呼叫 PlayTurn 並傳入挑戰路線代號。
        }

        private void PlayTurn(int route)
        {
            // TODO 先檢查能量，成功走挑戰路線時才使用 random.Next 擲骰。
            // TODO 傳入回合開始時的充能狀態與點數計分，再更新掃描器與畫面。
            // TODO 先判斷水晶是否達到目標，再判斷是否還有任何路線可走。
        }

        private int GetReward(int route, bool wasCharged, int roll)
        {
            // TODO 依路線、回合開始時的充能狀態與點數回傳水晶數。
            return 0;
        }

        private void ApplyTurn(int cost, int reward, ref int energy, ref int crystals)
        {
            // TODO 用參數扣除本回合消耗的能量，並加上獲得的水晶。
        }

        // 專案提供這個方法來顯示目前的能量、水晶及掃描器狀態。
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

        // 專案提供這個方法來切換兩個路線按鈕的可用狀態。
        private void SetRouteButtonsEnabled(bool enabled)
        {
            safeButton.Enabled = enabled;
            challengeButton.Enabled = enabled;
        }

        // TODO 在設計工具加入 restartButton 和 messageLabel，並建立重新開始的 Click 事件。
    }
}
