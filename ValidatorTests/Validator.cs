
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Forms;


namespace ValidationLibrary
{
    /// <summary>
    /// Provides static methods for validating data.
    /// </summary>
    public static class Validator
    {
        private static string title = "Entry Error";

        /// <summary>
        /// The character sequence to terminate each line
        /// in the validation message.
        /// </summary>
        public static string LineEnd { get; set; } = "\n";

        public static string Title
        {
            get => title;
            set => title = value;
        }

        public static bool IsPresent(TextBox textBox)
        {
            if (textBox.Text == "")
            {
                MessageBox.Show(textBox.Tag + " is a required field.", Title);
                textBox.Focus();
                return false;
            }
            return true;
        }

        public static bool IsPresent(RichTextBox textBox)
        {
            if (textBox.Text == "")
            {
                MessageBox.Show(textBox.Tag + " is a required field.", Title);
                textBox.Focus();
                return false;
            }
            return true;
        }

        public static bool IsPresent(ComboBox comboBox)
        {
            if (comboBox.Text == "")
            {
                MessageBox.Show(comboBox.Tag + " is a required field.", Title);
                comboBox.Focus();
                return false;
            }
            return true;
        }

        public static bool IsDecimal(TextBox textBox)
        {
            decimal number = 0m;
            if (Decimal.TryParse(textBox.Text, out number))
            {
                return true;
            }
            else
            {
                MessageBox.Show(textBox.Tag + " must be a decimal value.", Title);
                textBox.Focus();
                return false;
            }
        }

        public static bool IsInt32(TextBox textBox)
        {
            int number = 0;
            if (Int32.TryParse(textBox.Text, out number))
            {
                return true;
            }
            else
            {
                MessageBox.Show(textBox.Tag + " must be an integer.", Title);
                textBox.Focus();
                return false;
            }
        }

        public static bool IsValidComboBoxSelection(ComboBox comboBox)
        {
            if (comboBox.SelectedIndex == -1)
            {
                string message = comboBox.Tag.ToString() + " is a required field.";
                MessageBox.Show(message, title);
                return false;
            }
            return true;
        }
    }
}
