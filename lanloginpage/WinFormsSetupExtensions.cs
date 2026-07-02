using System;
using System.Drawing;
using System.Windows.Forms;

namespace lanloginpage
{
    public static class WinFormsSetupExtensions
    {
        public static void SetupLabel(this Form form, params object[] args)
        {
            Label label = null;

            foreach (object arg in args)
            {
                if (arg is Label)
                {
                    label = (Label)arg;
                    break;
                }
            }

            if (label == null)
                return;

            foreach (object arg in args)
            {
                if (arg is string)
                    label.Text = Convert.ToString(arg);

                if (arg is Font)
                    label.Font = (Font)arg;

                if (arg is Color)
                    label.ForeColor = (Color)arg;
            }

            label.AutoSize = true;
        }

        public static void SetupTopButton(this Form form, params object[] args)
        {
            Button button = null;

            foreach (object arg in args)
            {
                if (arg is Button)
                {
                    button = (Button)arg;
                    break;
                }
            }

            if (button == null)
                return;

            SetupButtonCommon(button, args);
        }

        public static void SetupBottomButton(this Form form, params object[] args)
        {
            Button button = null;

            foreach (object arg in args)
            {
                if (arg is Button)
                {
                    button = (Button)arg;
                    break;
                }
            }

            if (button == null)
                return;

            SetupButtonCommon(button, args);
        }

        private static void SetupButtonCommon(Button button, params object[] args)
        {
            foreach (object arg in args)
            {
                if (arg is string)
                    button.Text = Convert.ToString(arg);

                if (arg is Font)
                    button.Font = (Font)arg;

                if (arg is Color)
                    button.BackColor = (Color)arg;
            }

            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
        }
    }
}