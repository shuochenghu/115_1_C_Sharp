using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace North_America
{
    static class Program
    {
        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
        [STAThread]
        static void Main()
        {
            // 啟用 Windows 視覺樣式。
            Application.EnableVisualStyles();
            // 設定文字呈現相容模式。
            Application.SetCompatibleTextRenderingDefault(false);
            // 啟動主表單。
            Application.Run(new Form1());
        }
    }
}
