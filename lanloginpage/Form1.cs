using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace lanloginpage
{
    public partial class Form1 : System.Windows.Forms.Form
    {
        public Form1()
        {
            InitializeComponent();

            // Hide password by default
            textBox2.UseSystemPasswordChar = true;

            // Pressing ESC will close login form
            this.CancelButton = this.button1;

            // Enter key navigation
            this.textBox1.KeyPress += new KeyPressEventHandler(this.textBox1_KeyPress);
            this.textBox2.KeyPress += new KeyPressEventHandler(this.textBox2_KeyPress);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                textBox2.Focus();
            }
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                button2.PerformClick();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        // Exit button
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Login button
        private void button2_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter username and password.",
                    "Login",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string conString =
                @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=LoginDB;Integrated Security=True";

            try
            {
                using (SqlConnection con = new SqlConnection(conString))
                {
                    string query =
                        "SELECT Role FROM Users WHERE Username = @username AND Password = @password";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@password", password);

                        con.Open();
                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            string userRole = result.ToString();

                            MessageBox.Show(
                                "Login Successful!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            form2 dashboard = new form2(username, userRole);
                            dashboard.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Invalid Username or Password.",
                                "Login Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Database Error:\n\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !textBox2.UseSystemPasswordChar;

            if (textBox2.UseSystemPasswordChar)
            {
                show_pasword.Text = "Show Password";
            }
            else
            {
                show_pasword.Text = "Hide Password";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }
    }
}