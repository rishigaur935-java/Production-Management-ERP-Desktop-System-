using System;
using System.Drawing;
using System.Windows.Forms;

namespace lanloginpage
{
    public static class InputBox
    {
        public static string Show(
            IWin32Window owner,
            string title,
            string prompt,
            string initialValue = "")
        {
            using (var dialog = new InputPromptForm(title, prompt, initialValue))
            {
                return dialog.ShowDialog(owner) == DialogResult.OK
                    ? dialog.InputValue.Trim()
                    : null;
            }
        }

        private sealed class InputPromptForm : Form
        {
            private readonly TextBox input = new TextBox();

            public InputPromptForm(string title, string prompt, string initialValue)
            {
                Text = title;
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                ShowInTaskbar = false;
                MaximizeBox = false;
                MinimizeBox = false;
                ClientSize = new Size(460, 155);
                BackColor = Color.White;
                Font = new Font("Segoe UI", 9.5f);

                var label = new Label
                {
                    AutoSize = false,
                    Text = prompt,
                    Location = new Point(20, 17),
                    Size = new Size(420, 42),
                    ForeColor = Color.FromArgb(45, 55, 65)
                };

                input.Location = new Point(20, 62);
                input.Size = new Size(420, 25);
                input.Text = initialValue;

                var ok = new Button
                {
                    Text = "OK",
                    DialogResult = DialogResult.OK,
                    Location = new Point(270, 105),
                    Size = new Size(80, 32),
                    BackColor = Color.SeaGreen,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                ok.FlatAppearance.BorderSize = 0;

                var cancel = new Button
                {
                    Text = "Cancel",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(360, 105),
                    Size = new Size(80, 32),
                    BackColor = Color.DimGray,
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                cancel.FlatAppearance.BorderSize = 0;

                Controls.Add(label);
                Controls.Add(input);
                Controls.Add(ok);
                Controls.Add(cancel);

                AcceptButton = ok;
                CancelButton = cancel;
                Shown += delegate
                {
                    input.Focus();
                    input.SelectAll();
                };
            }

            public string InputValue
            {
                get { return input.Text; }
            }
        }
    }
}
