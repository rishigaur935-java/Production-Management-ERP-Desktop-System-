using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace lanloginpage
{
    public class LanBaseForm : System.Windows.Forms.Form
    {
        protected void SetupLabel(params object[] args)
        {
            Label label = args.OfType<Label>().FirstOrDefault();
            if (label == null) return;

            foreach (object arg in args)
            {
                if (arg is string)
                    label.Text = Convert.ToString(arg);

                if (arg is Font)
                    label.Font = (Font)arg;

                if (arg is Color)
                    label.ForeColor = (Color)arg;

                if (arg is Point)
                    label.Location = (Point)arg;

                if (arg is Size)
                    label.Size = (Size)arg;
            }

            label.AutoSize = false;
        }

        protected void SetupTopButton(params object[] args)
        {
            Button button = args.OfType<Button>().FirstOrDefault();
            if (button == null) return;

            SetupButtonCommon(button, args);
        }

        protected void SetupBottomButton(params object[] args)
        {
            Button button = args.OfType<Button>().FirstOrDefault();
            if (button == null) return;

            SetupButtonCommon(button, args);
        }

        private void SetupButtonCommon(Button button, params object[] args)
        {
            foreach (object arg in args)
            {
                if (arg is string)
                    button.Text = Convert.ToString(arg);

                if (arg is Font)
                    button.Font = (Font)arg;

                if (arg is Color)
                    button.BackColor = (Color)arg;

                if (arg is Point)
                    button.Location = (Point)arg;

                if (arg is Size)
                    button.Size = (Size)arg;
            }

            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            button.Cursor = Cursors.Hand;
        }
    }
}