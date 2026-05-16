using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Windows.Forms;
using ValidationLibrary;

namespace ValidatorTests
{
    [TestClass]
    public class ValidatorTests
    {
        [TestMethod]
        public void IsDecimal_ValidValue()
        {
            TextBox txtBox = new TextBox();
            txtBox.Text = "3.14";

            bool expected = true; // arrange
            var result = Validator.IsDecimal(txtBox); // act
            Assert.AreEqual(expected, result); // assert
        }

        [TestMethod]
        public void IsPresentTextBox_InvalidValue()
        {
            TextBox txtBox = new TextBox();
            txtBox.Text = "";

            bool expected = false; // arrange
            var result = Validator.IsPresent(txtBox); // act
            Assert.AreEqual(expected, result); // assert
        }

        [TestMethod]

        public void IsPresentRichTextBox_InvalidValue()
        {
            RichTextBox richTextBox = new RichTextBox();
            richTextBox.Text = "";

            bool expected = false;
            var result = Validator.IsPresent(richTextBox);
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void IsInt32_ValidValue()
        {
            TextBox textBox = new TextBox();
            textBox.Text = "1";
            bool expected = true;
            var result = Validator.IsInt32(textBox);
            Assert.AreEqual(expected, result);
        }

        [TestMethod]
        public void IsValidCombobox_ValidValue()
        {
            ComboBox comboBox = new ComboBox();
            comboBox.Items.Add("Test");
            comboBox.SelectedIndex = 0;
            bool expected = true;
            var result = Validator.IsValidComboBoxSelection(comboBox);
            Assert.AreEqual(expected, result);
        }
    }
}
