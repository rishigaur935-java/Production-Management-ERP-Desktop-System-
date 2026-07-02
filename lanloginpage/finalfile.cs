using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;
using System.Xml;

namespace lanloginpage
{
    public partial class finalfile : Form
    {
        private readonly DatabaseHelper database = new DatabaseHelper();

        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=LAN_ERP;Integrated Security=True;Connect Timeout=30;";

        private DataTable filesTable = new DataTable();

        public finalfile()
        {
            InitializeComponent();
        }

        private void finalfile_Shown(object sender, EventArgs e)
        {
            RunAction(LoadFiles);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            RunAction(LoadFiles);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            RunAction(LoadFiles);
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            RunAction(OpenSelectedFile);
        }

        private void dgvFiles_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                RunAction(OpenSelectedFile);
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            RunAction(delegate
            {
                var selected = GetSelectedFiles();

                if (selected.Count == 0)
                {
                    MessageBox.Show(this, "Please select a file to download.", "Final Files", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (selected.Count == 1)
                {
                    using (var dialog = new SaveFileDialog())
                    {
                        dialog.Title = "Download Final File";
                        dialog.FileName = selected[0].FileName;

                        if (dialog.ShowDialog(this) != DialogResult.OK)
                            return;

                        File.Copy(selected[0].FilePath, dialog.FileName, true);
                    }
                }
                else
                {
                    using (var dialog = new FolderBrowserDialog())
                    {
                        dialog.Description = "Select folder to copy selected final files";

                        if (dialog.ShowDialog(this) != DialogResult.OK)
                            return;

                        foreach (var file in selected)
                            File.Copy(file.FilePath, Path.Combine(dialog.SelectedPath, file.FileName), true);
                    }
                }

                MessageBox.Show(this, "Selected file(s) downloaded successfully.", "Final Files", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private void btnMail_Click(object sender, EventArgs e)
        {
            RunAction(delegate
            {
                var selected = GetSelectedFiles();

                if (selected.Count == 0)
                {
                    MessageBox.Show(this, "Please select file(s) to mail.", "Final Files", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                foreach (var file in selected)
                {
                    if (!File.Exists(file.FilePath))
                    {
                        MessageBox.Show(this, "File not found:\n\n" + file.FilePath, "Final Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                EnsureEmailSettingsTableExists();

                if (!SecureAppConfig.IsSmtpConfigured)
                {
                    MessageBox.Show(SecureAppConfig.MissingSmtpMessage, "SMTP Settings Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (SmtpClient smtpClient = new SmtpClient(SecureAppConfig.SmtpHost))
                {
                    smtpClient.Port = SecureAppConfig.SmtpPort;
                    smtpClient.Credentials = new NetworkCredential(SecureAppConfig.SmtpEmail, SecureAppConfig.SmtpPassword);
                    smtpClient.EnableSsl = SecureAppConfig.SmtpEnableSsl;

                    using (MailMessage mail = new MailMessage())
                    {
                        mail.From = new MailAddress(SecureAppConfig.SmtpEmail);
                        mail.Subject = "LAN Technologies Final Files - " + DateTime.Now.ToString("dd-MMM-yyyy");
                        mail.IsBodyHtml = true;
                        mail.Body = GenerateHtmlMailBody(selected);

                        int activeReceiversCount = 0;

                        using (SqlConnection conn = new SqlConnection(connectionString))
                        {
                            string query = "SELECT ReceiverEmail FROM dbo.EmailSettings";

                            using (SqlCommand cmd = new SqlCommand(query, conn))
                            {
                                conn.Open();

                                using (SqlDataReader reader = cmd.ExecuteReader())
                                {
                                    while (reader.Read())
                                    {
                                        string dynamicEmail = Convert.ToString(reader["ReceiverEmail"]).Trim();

                                        if (!string.IsNullOrEmpty(dynamicEmail))
                                        {
                                            mail.To.Add(dynamicEmail);
                                            activeReceiversCount++;
                                        }
                                    }
                                }
                            }
                        }

                        if (activeReceiversCount == 0)
                        {
                            MessageBox.Show(
                                "The receiver directory table in your database is empty.\nGo to the Email Admin Panel to configure receivers first.",
                                "Mailing Halted",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                            return;
                        }

                        foreach (var file in selected)
                            mail.Attachments.Add(new Attachment(file.FilePath));

                        smtpClient.Send(mail);

                        MessageBox.Show(
                            "Selected final file(s) successfully dispatched to all " + activeReceiversCount + " active targets!",
                            "Success",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            });
        }

        private string GenerateHtmlMailBody(List<FinalFileInfo> selected)
        {
            StringBuilder html = new StringBuilder();

            html.Append("<html><body style='font-family:Segoe UI, Arial;'>");
            html.Append("<h2 style='color:#1C3048;'>LAN Technologies - Final Files</h2>");
            html.Append("<p>Please find attached the selected final file(s).</p>");
            html.Append("<p><b>Date:</b> " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt") + "</p>");

            html.Append("<table border='1' cellpadding='8' cellspacing='0' style='border-collapse:collapse;width:100%;'>");
            html.Append("<tr style='background-color:#2C4B6C;color:white;'>");
            html.Append("<th>S.No.</th>");
            html.Append("<th>File Name</th>");
            html.Append("<th>Project Name</th>");
            html.Append("<th>Document Type</th>");
            html.Append("</tr>");

            int sn = 1;

            foreach (var file in selected)
            {
                html.Append("<tr>");
                html.Append("<td>" + sn + "</td>");
                html.Append("<td>" + HtmlEncode(file.FileName) + "</td>");
                html.Append("<td>" + HtmlEncode(file.ProjectName) + "</td>");
                html.Append("<td>" + HtmlEncode(file.DocumentType) + "</td>");
                html.Append("</tr>");

                sn++;
            }

            html.Append("</table>");
            html.Append("<br/><p>Regards,<br/>LAN Engineering & Technologies</p>");
            html.Append("</body></html>");

            return html.ToString();
        }

        private void EnsureEmailSettingsTableExists()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string sql = @"
IF OBJECT_ID('dbo.EmailSettings', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.EmailSettings
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ReceiverEmail NVARCHAR(255) NOT NULL
    )
END";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                    cmd.ExecuteNonQuery();
            }
        }

        private static string HtmlEncode(string value)
        {
            if (value == null) return "";

            return value
                .Replace("&", "&amp;")
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&#39;");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            RunAction(delegate
            {
                var selected = GetSelectedFiles();

                if (selected.Count == 0)
                {
                    MessageBox.Show(this, "Please select a file to delete.", "Final Files", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (MessageBox.Show(
                        this,
                        "Are you sure you want to delete selected file(s)?",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                foreach (var file in selected)
                {
                    database.DeleteFinalFileRecord(file.FinalFileId);
                    TryDelete(file.FilePath);
                }

                LoadFiles();

                MessageBox.Show(this, "Selected file(s) deleted successfully.", "Final Files", MessageBoxButtons.OK, MessageBoxIcon.Information);
            });
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form admindash = Application.OpenForms["admindashboard"];

            if (admindash != null)
                admindash.Show();
            else
                new admindashboard().Show();

            this.Hide();
        }

        private void LoadFiles()
        {
            filesTable = database.SearchFinalFiles(txtSearch.Text);

            dgvFiles.AutoGenerateColumns = false;
            colFinalFileId.DataPropertyName = "FinalFileId";
            dgvFiles.DataSource = filesTable;
            dgvFiles.ClearSelection();
        }

        private void OpenSelectedFile()
        {
            var selected = GetSelectedFiles();

            if (selected.Count == 0)
            {
                MessageBox.Show(this, "Please select a file to open.", "Final Files", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var path = selected[0].FilePath;

            if (!File.Exists(path))
            {
                MessageBox.Show(this, "File was not found:\n\n" + path, "Final Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var info = new ProcessStartInfo();
            info.FileName = path;
            info.UseShellExecute = true;
            Process.Start(info);
        }

        private List<FinalFileInfo> GetSelectedFiles()
        {
            var result = new List<FinalFileInfo>();

            foreach (DataGridViewRow row in dgvFiles.SelectedRows)
            {
                if (row.IsNewRow) continue;

                var file = new FinalFileInfo
                {
                    FinalFileId = Convert.ToInt32(row.Cells[colFinalFileId.Name].Value ?? 0),
                    FileName = Convert.ToString(row.Cells[colFileName.Name].Value) ?? string.Empty,
                    ProjectName = Convert.ToString(row.Cells[colProjectName.Name].Value) ?? string.Empty,
                    DocumentType = Convert.ToString(row.Cells[colDocumentType.Name].Value) ?? string.Empty,
                    FilePath = Convert.ToString(row.Cells[colFilePath.Name].Value) ?? string.Empty
                };

                if (file.FinalFileId > 0)
                    result.Add(file);
            }

            return result;
        }

        private static void TryDelete(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch
            {
            }
        }

        private void RunAction(Action action)
        {
            try
            {
                UseWaitCursor = true;
                action();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Final Files", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                UseWaitCursor = false;
            }
        }
    }
}