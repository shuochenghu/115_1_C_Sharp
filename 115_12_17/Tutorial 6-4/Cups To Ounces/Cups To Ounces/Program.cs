using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace Cups_To_Ounces
{
    // 程式進入點類別
    static class Program
    {
        /// <summary>
        /// 應用程式主進入點。
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 啟用 Windows 視覺樣式
            Application.EnableVisualStyles();
            // 設定文字呈現相容性
            Application.SetCompatibleTextRenderingDefault(false);
            // 啟動主視窗
            Application.Run(new Form1());
        }
    }
}
