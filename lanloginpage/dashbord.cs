using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using YourERPNamespace;

namespace lanloginpage
{
    public partial class form2 : Form
    {
        // Fields to store details internally for this session instance
        private string loggedInUser;
        private string userRole;

        // --- CONSTRUCTOR 1: DEFAULT FALLBACK ---
        // Keeps old calls in admindashboard and registrationpage working smoothly
        public form2()
        {
            InitializeComponent();

            this.loggedInUser = "Admin";
            this.userRole = "Admin";

            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.dashbord_FormClosed);
        }

        // --- CONSTRUCTOR 2: PARAMETERIZED ---
        // Catches explicit data passed forward from Form1
        public form2(string username, string role)
        {
            InitializeComponent();

            this.loggedInUser = username;
            this.userRole = role;

            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.dashbord_FormClosed);
        }

        private void dashbord_Load(object sender, EventArgs e)
        {
            // Update your dashboard panel welcome message dynamically
            label1.Text = $"Welcome, {loggedInUser}";

            // AUTOMATIC ROLE CHECK: Show or completely hide admin-only buttons
            if (userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                button2.Visible = true;  // Visible to Admin accounts (Add User)
                button4.Visible = true;  // FIXED: Visible to Admin accounts (Email Config)
            }
            else
            {
                button2.Visible = false; // Completely invisible to standard Operator/User accounts
                button4.Visible = false; // FIXED: Completely invisible to standard Operator/User accounts
            }
        }

        // --- "Add User" Button Click Event ---
        private void button2_Click(object sender, EventArgs e)
        {
            // BACKEND GUARD: Safety gate check to prevent security bypasses
            if (!userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Access Denied: Only administrators can add new users.",
                                "Security Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            registrationpage mform = new registrationpage();
            mform.Show();
            this.Hide();
        }

        // --- "Dashboard" Button Click Event ---
        private void button1_Click(object sender, EventArgs e)
        {
            admindashboard mform = new admindashboard();
            mform.Show();
            this.Hide();
        }

        // --- "Email Configuration" Button Click Event ---
        private void button4_Click(object sender, EventArgs e)
        {
            // FIXED BACKEND GUARD: Security gate check to prevent forced navigation bypasses
            if (!userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Access Denied: Only administrators can access email configurations.",
                                "Security Warning", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            EmailForm mform = new EmailForm();
            mform.Show();
            this.Hide();
        }

        // --- LOGOUT BUTTON FUNCTIONALITY ---
        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // Unsubscribe from FormClosed to prevent complete Application.Exit() on logout
                this.FormClosed -= this.dashbord_FormClosed;

                Form1 loginForm = new Form1();
                loginForm.Show();

                this.Close();
            }
        }

        // Shuts down background application processes completely when closing via window 'X'
        private void dashbord_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}