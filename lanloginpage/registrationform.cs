using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace lanloginpage
{
    public partial class registrationpage : Form
    {
        // 💾 TARGET LOCALDB CONNECTION STRING
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=LoginDB;Trusted_Connection=True;Connect Timeout=30;";

        private DataGridView UserGrid => dataGridViewUsers;

        public registrationpage()
        {
            InitializeComponent();

            // Populate Role choices
            comboRole.Items.Clear();
            comboRole.Items.Add("Admin");
            comboRole.Items.Add("Operator");
            comboRole.Items.Add("Manager");
            comboRole.SelectedIndex = 1; // Default to Operator

            // Initialize Grid Configurations
            if (UserGrid != null)
            {
                UserGrid.RowHeadersVisible = false;
                UserGrid.AllowUserToAddRows = false;
                UserGrid.CellContentClick -= dataGridViewUsers_CellContentClick;
                UserGrid.CellContentClick += dataGridViewUsers_CellContentClick;
            }

            // Load records to table canvas on startup
            LoadUsersGrid();
        }

        private void LoadUsersGrid()
        {
            if (UserGrid == null) return;

            // --- FIXED: Changed 'UserID' to 'Id' to match your database query ---
            string sqlQuery = "SELECT Id, Username, Role FROM Users";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(sqlQuery, conn))
                {
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                    DataTable dataTable = new DataTable();

                    try
                    {
                        conn.Open();
                        dataAdapter.Fill(dataTable);
                        UserGrid.DataSource = dataTable;

                        // --- FIXED: Changed references from 'UserID' to 'Id' ---
                        if (UserGrid.Columns.Contains("Id")) UserGrid.Columns["Id"].HeaderText = "ID";
                        if (UserGrid.Columns.Contains("Username")) UserGrid.Columns["Username"].HeaderText = "Username";
                        if (UserGrid.Columns.Contains("Role")) UserGrid.Columns["Role"].HeaderText = "System Role";

                        // Set dimensions sizing layout
                        if (UserGrid.Columns.Contains("Id")) UserGrid.Columns["Id"].Width = 50;
                        if (UserGrid.Columns.Contains("Username")) UserGrid.Columns["Username"].Width = 150;
                        if (UserGrid.Columns.Contains("Role")) UserGrid.Columns["Role"].Width = 100;

                        // Append dynamic action delete tracking column button framework safely if missing
                        if (!UserGrid.Columns.Contains("Action"))
                        {
                            DataGridViewButtonColumn deleteCol = new DataGridViewButtonColumn();
                            deleteCol.Name = "Action";
                            deleteCol.HeaderText = "Action";
                            deleteCol.Text = "Delete";
                            deleteCol.UseColumnTextForButtonValue = true;
                            deleteCol.Width = 80;
                            UserGrid.Columns.Add(deleteCol);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Failed loading system users table statement matrix: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Username and Password fields cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Passwords do not match. Please verify.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string role = comboRole.SelectedItem.ToString();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                string insertQuery = "INSERT INTO Users (Username, Password, Role) VALUES (@Username, @Password, @Role)";

                try
                {
                    conn.Open();

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@Username", username);
                        int userExists = (int)checkCmd.ExecuteScalar();

                        if (userExists > 0)
                        {
                            MessageBox.Show("This username is already taken.", "Registration Blocked", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                            return;
                        }
                    }

                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@Username", username);
                        insertCmd.Parameters.AddWithValue("@Password", password);
                        insertCmd.Parameters.AddWithValue("@Role", role);

                        insertCmd.ExecuteNonQuery();

                        MessageBox.Show($"User '{username}' registered successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFormFields();
                        LoadUsersGrid(); // Refresh table view grid matrix automatically
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Failure: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dataGridViewUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (UserGrid == null || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            // Target column strict mapping structure condition string check matching Action button name
            if (UserGrid.Columns[e.ColumnIndex].Name == "Action")
            {
                string targetedUsername = UserGrid.Rows[e.RowIndex].Cells["Username"].Value?.ToString();

                // --- FIXED: Changed 'UserID' column cell value tracking lookup to 'Id' ---
                object targetedUserId = UserGrid.Rows[e.RowIndex].Cells["Id"].Value;

                if (targetedUserId == null) return;

                DialogResult dialogResult = MessageBox.Show($"Are you sure you want to completely remove user '{targetedUsername}' from access records?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        // --- FIXED: Changed table column target check condition to match 'Id' ---
                        string deleteQuery = "DELETE FROM Users WHERE Id = @Id";
                        try
                        {
                            conn.Open();
                            using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                            {
                                cmd.Parameters.AddWithValue("@Id", targetedUserId);
                                cmd.ExecuteNonQuery();
                            }
                            MessageBox.Show("User entry dropped successfully from tracking system registries.", "Record Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadUsersGrid(); // Reload refresh setup framework metrics engine
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Deletion process failure statement code: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void ClearFormFields()
        {
            txtUsername.Clear();
            txtPassword.Clear();
            txtConfirmPassword.Clear();
            comboRole.SelectedIndex = 1;
            txtUsername.Focus();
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

        private void dataGridViewUsers_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void comboRole_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
    }
}