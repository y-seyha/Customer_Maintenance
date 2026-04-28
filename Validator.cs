using System;
using System.Windows.Forms;



namespace Customer_Maintenance
    {
        public static class Validator
        {
            private static string title = "Entry Error";

            public static string Title
            {
                get { return title; }
                set { title = value; }
            }

        //public static bool IsPresent(TextBox textBox)
        //{
        //    if (textBox.Text == "")
        //    {
        //        MessageBox.Show(textBox.Tag + " is a required field.", title);
        //        textBox.Focus();
        //        return false;
        //    }
        //    return true;
        //}
        public static bool IsPresent(Control control)
        {
            if (control.Text == "")
            {
                MessageBox.Show(control.Tag + " is a required field.", title);
                control.Focus();
                return false;
            }
            return true;
        }

        public static bool IsInt(TextBox textBox)
            {
                try
                {
                    Convert.ToInt32(textBox.Text);
                    return true;
                }
                catch (FormatException)
                {
                    MessageBox.Show(textBox.Tag + " must be an integer value.", title);
                    textBox.Focus();
                    return false;
                }
            }

            public static bool IsWithinLength(TextBox textBox, int length)
            {
                if (textBox.Text.Length > length)
                {
                    MessageBox.Show(textBox.Tag + " must be " + length + " characters or less.", title);
                    textBox.Focus();
                    return false;
                }
                return true;
            }

            public static bool IsZipCode(TextBox textBox)
            {
                if (textBox.Text.Length != 5 || !int.TryParse(textBox.Text, out _))
                {
                    MessageBox.Show(textBox.Tag + " must be a 5-digit number.", title);
                    textBox.Focus();
                    return false;
                }
                return true;
            }
        }
    }

