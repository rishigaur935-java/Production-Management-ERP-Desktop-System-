using lanloginpage;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Net;
using System.Net.Mail;
using System.Windows.Forms;

namespace YourERPNamespace
{
    public partial class EmailForm : Form
    {
        // SMTP settings are loaded from environment variables/appSettings. Never hardcode credentials.
        private static string SenderEmail { get { return SecureAppConfig.SmtpEmail; } }
        private static string SenderPassword { get { return SecureAppConfig.SmtpPassword; } }
        private static string SmtpHost { get { return SecureAppConfig.SmtpHost; } }
        private static int SmtpPort { get { return SecureAppConfig.SmtpPort; } }

        // 🗄️ LOCALDB CONNECTION STRING
        private readonly string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LAN_ERP;Integrated Security=True;Connect Timeout=30;Encrypt=False;";

        public EmailForm()
        {
            InitializeComponent();
            LoadEmailData();
        }

        // 🔄 FETCH: Loads rows cleanly from your EmailSettings table
        private void LoadEmailData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT Id, ReceiverEmail FROM EmailSettings";
                    using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvRecipients.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("LocalDB Connection Error:\n" + ex.Message, "Database Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ➕ CREATE: Saves a new receiver address into the table safely
        private void btnCreate_Click(object sender, EventArgs e)
        {
            string emailInput = txtNewEmail.Text.Trim();

            if (string.IsNullOrEmpty(emailInput))
            {
                MessageBox.Show("Please type an email address before clicking Create.", "Validation Alert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check duplicate configurations
                    string checkQuery = "SELECT COUNT(1) FROM EmailSettings WHERE ReceiverEmail = @Email";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@Email", emailInput);
                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (exists > 0)
                        {
                            MessageBox.Show("This receiver email address is already registered.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            return;
                        }
                    }

                    // Insert record cleanly
                    string insertQuery = "INSERT INTO EmailSettings (ReceiverEmail) VALUES (@Email)";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@Email", emailInput);
                        insertCmd.ExecuteNonQuery();
                    }
                }

                txtNewEmail.Clear();
                LoadEmailData(); // Refresh grid instantly
                MessageBox.Show("Receiver target added cleanly!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save record:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ❌ DELETE: Triggered securely when the click registers on the action column button row
        private void dgvRecipients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure the click lands on a valid row data cell and targets your button column
            if (e.RowIndex >= 0 && e.ColumnIndex == ColAction.Index)
            {
                try
                {
                    string recordID = "";
                    string targetingEmail = "";

                    // 🔍 FAILSAFE: Scan properties directly via their database names to avoid conversion errors
                    foreach (DataGridViewCell cell in dgvRecipients.Rows[e.RowIndex].Cells)
                    {
                        if (cell.OwningColumn.DataPropertyName == "Id")
                        {
                            recordID = cell.Value?.ToString();
                        }
                        else if (cell.OwningColumn.DataPropertyName == "ReceiverEmail")
                        {
                            targetingEmail = cell.Value?.ToString();
                        }
                    }

                    // Backup fallback using strict design coordinates if binding names vary
                    if (string.IsNullOrEmpty(recordID) || recordID == "Delete")
                    {
                        recordID = dgvRecipients.Rows[e.RowIndex].Cells[ColID.Index].Value?.ToString();
                        targetingEmail = dgvRecipients.Rows[e.RowIndex].Cells[ColEmail.Index].Value?.ToString();
                    }

                    DialogResult result = MessageBox.Show($"Are you sure you want to permanently remove '{targetingEmail}'?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            string deleteQuery = "DELETE FROM EmailSettings WHERE Id = @Id";
                            using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                            {
                                // Converts string ID to integer parameter safely
                                cmd.Parameters.AddWithValue("@Id", Convert.ToInt32(recordID));
                                conn.Open();
                                cmd.ExecuteNonQuery();
                            }
                        }

                        LoadEmailData(); // Refresh UI grid layout instantly
                        MessageBox.Show("Deleted cleanly from database list.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Failed to remove record:\n" + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ✉️ SEND: Collects all recipient rows out of EmailSettings and fires SMTP message
        private void btnSendAutomatedMail_Click(object sender, EventArgs e)
        {
            try
            {
                if (!SecureAppConfig.IsSmtpConfigured)
                {
                    MessageBox.Show(SecureAppConfig.MissingSmtpMessage, "SMTP Settings Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SmtpClient smtp = new SmtpClient(SmtpHost, SmtpPort))
                {
                    smtp.Credentials = new NetworkCredential(SenderEmail, SenderPassword);
                    smtp.EnableSsl = SecureAppConfig.SmtpEnableSsl;

                    using (MailMessage mail = new MailMessage())
                    {
                        mail.From = new MailAddress(SenderEmail);
                        mail.Subject = "LAN Technologies - ERP System Alert";
                        mail.Body = "This is an automated system notification message dispatched from your LAN Technologies ERP dashboard environment.";

                        int activeRecipientsCount = 0;

                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            string query = "SELECT ReceiverEmail FROM EmailSettings";
                            using (SqlCommand cmd = new SqlCommand(query, conn))
                            {
                                conn.Open();
                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        mail.To.Add(reader["ReceiverEmail"].ToString());
                                        activeRecipientsCount++;
                                    }
                                }
                            }
                        }

                        if (activeRecipientsCount == 0)
                        {
                            MessageBox.Show("The receiver list is empty. Cannot dispatch alert.", "Transmission Stop", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        smtp.Send(mail);
                        MessageBox.Show($"ERP mail successfully dispatched to all {activeRecipientsCount} active targets!", "Broadcast Finished", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SMTP Delivery Error:\n" + ex.Message, "Transmission Failure", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // 🎯 1. Scan your open forms in the background for your dashboard ('form2')
            Form dashboardForm = null;
            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is form2)
                {
                    dashboardForm = openForm;
                    break;
                }
            }

            // 🎯 2. If form2 is running hidden in the background, bring it back up
            if (dashboardForm != null)
            {
                dashboardForm.Show();
                dashboardForm.BringToFront();
            }
            else
            {
                // 🎯 3. Safe Fallback: If it was completely closed, spin up a fresh one cleanly
                form2 freshDash = new form2();
                freshDash.Show();
            }

            // 🎯 4. Close this registration window safely
            this.Close();
        }
    }
}