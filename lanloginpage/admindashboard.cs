using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lanloginpage
{
    public partial class admindashboard : Form
    {
        public admindashboard()
        {
            InitializeComponent();
        }

        private void admindashboard_Load(object sender, EventArgs e)
        {
            // Executed automatically when the dashboard initializes.
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            // Custom panel graphics drawing context if applicable.
        }

        private void label8_Click(object sender, EventArgs e)
        {
            // Event hook reserved for future analytics label clicks.
        }

        private void label2_Click(object sender, EventArgs e)
        {
            // Event hook reserved for future text matrix labels.
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {
            // Paint events run continuously; navigation logic belongs in click events instead.
        }

        private void label3_Click(object sender, EventArgs e)
        {
            // Event hook reserved for label interaction triggers.
        }

        private void label5_Click(object sender, EventArgs e)
        {
            // Event hook reserved for label data binds.
        }

        private void label7_Click(object sender, EventArgs e)
        {
            // Event hook reserved for audit logging label clicks.
        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {
            // Paint layout placeholder method.
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Monthlyproductionreport mform = new Monthlyproductionreport();
            mform.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            daliyproduction mform = new daliyproduction();
            mform.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MechBOMForm form = new MechBOMForm();
            form.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            monthlyproreport mform = new monthlyproreport();
            mform.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            RequisitionSlipForm mform = new RequisitionSlipForm();
            mform.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            frmRequisitionFinal mform = new frmRequisitionFinal();
            mform.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            finalfile mform = new finalfile();
            mform.Show();
            this.Hide();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            finalfile mform = new finalfile();
            mform.Show();
            this.Hide();
        }

        private void btnback_Click(object sender, EventArgs e)
        {
            Form homeDashboard = null;

            foreach (Form openForm in Application.OpenForms)
            {
                if (openForm is form2)
                {
                    homeDashboard = openForm;
                    break;
                }
            }

            if (homeDashboard != null)
            {
                homeDashboard.Show();
                homeDashboard.BringToFront();
            }
            else
            {
                form2 freshHome = new form2();
                freshHome.Show();
            }

            this.Close();
        }
    }
}