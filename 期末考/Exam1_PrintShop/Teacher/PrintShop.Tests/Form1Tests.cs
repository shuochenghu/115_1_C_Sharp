using System.Reflection;
using System.Windows.Forms;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using PrintShop;

namespace PrintShop.Tests
{
    [TestClass]
    public class Form1Tests
    {
        private const string Invalid = "請輸入 1 到 100 之間的整數。";

        private static T Get<T>(Form1 form, string name) where T : class
        {
            var field = typeof(Form1).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, name);
            return (T)field.GetValue(form);
        }

        private static void Invoke(Form1 form, string method)
        {
            var m = typeof(Form1).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(m, method);
            m.Invoke(form, new object[] { form, System.EventArgs.Empty });
        }

        private static void Calculate(Form1 form, string sheets, bool color, bool binding)
        {
            Get<TextBox>(form, "sheetsTextBox").Text = sheets;
            Get<RadioButton>(form, "colorRadioButton").Checked = color;
            Get<RadioButton>(form, "blackAndWhiteRadioButton").Checked = !color;
            Get<CheckBox>(form, "bindingCheckBox").Checked = binding;
            Invoke(form, "calculateButton_Click");
        }

        private static string Text(Form1 form, string name) => Get<Label>(form, name).Text;

        [TestMethod]
        [DataRow("1", 2, 0, 2)]
        [DataRow("29", 2, 0, 58)]
        [DataRow("30", 1, 0, 30)]
        [DataRow("100", 1, 10, 110)]
        [DataRow("10", 2, 10, 30)]
        public void Calculate_BlackAndWhite(string sheets, int unit, int fee, int total)
        {
            using var form = new Form1();
            Calculate(form, sheets, false, fee > 0);
            Assert.AreEqual(unit + " 元", Text(form, "unitPriceLabel"));
            Assert.AreEqual(fee + " 元", Text(form, "bindingFeeLabel"));
            Assert.AreEqual(total + " 元", Text(form, "totalLabel"));
            Assert.AreEqual("", Text(form, "feedbackLabel"));
        }

        [TestMethod]
        [DataRow("1", false, 5)]
        [DataRow("50", false, 250)]
        [DataRow("50", true, 260)]
        public void Calculate_Color(string sheets, bool binding, int total)
        {
            using var form = new Form1();
            Calculate(form, sheets, true, binding);
            Assert.AreEqual("5 元", Text(form, "unitPriceLabel"));
            Assert.AreEqual((binding ? 10 : 0) + " 元", Text(form, "bindingFeeLabel"));
            Assert.AreEqual(total + " 元", Text(form, "totalLabel"));
        }

        [TestMethod]
        [DataRow("")]
        [DataRow("abc")]
        [DataRow("0")]
        [DataRow("101")]
        [DataRow("-5")]
        [DataRow("1.5")]
        public void Calculate_InvalidInput_ShowsFeedback(string input)
        {
            using var form = new Form1();
            Calculate(form, input, false, true);
            Assert.AreEqual("—", Text(form, "unitPriceLabel"));
            Assert.AreEqual("—", Text(form, "bindingFeeLabel"));
            Assert.AreEqual("—", Text(form, "totalLabel"));
            Assert.AreEqual(Invalid, Text(form, "feedbackLabel"));
        }

        [TestMethod]
        public void Clear_ResetsAllControls()
        {
            using var form = new Form1();
            Calculate(form, "50", true, true);
            Invoke(form, "clearButton_Click");

            Assert.AreEqual("", Get<TextBox>(form, "sheetsTextBox").Text);
            Assert.IsTrue(Get<RadioButton>(form, "blackAndWhiteRadioButton").Checked);
            Assert.IsFalse(Get<CheckBox>(form, "bindingCheckBox").Checked);
            Assert.AreEqual("—", Text(form, "unitPriceLabel"));
            Assert.AreEqual("—", Text(form, "bindingFeeLabel"));
            Assert.AreEqual("—", Text(form, "totalLabel"));
            Assert.AreEqual("", Text(form, "feedbackLabel"));
        }
    }
}
