using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RX_Store.Views;

namespace RX_Store
{
    public partial class frmDashboard : Form
    {
        public static object Instance { get; private set; }

        public frmDashboard()
        {
            InitializeComponent();
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            AddControls(new frmHome());
        }

        private void gunaControlBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void gunaControlBox2_Click(object sender, EventArgs e)
        {

        }

        private void gunaButton4_Click(object sender, EventArgs e)
        {
            AddControls(new frmCustomer());
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            AddControls(new frmHome());
        }

        private void gunaButton2_Click(object sender, EventArgs e)
        {
            AddControls(new frmProduct());
        }

        public void AddControls(Form F)
        {
            this.CenterPanel.Controls.Clear();
            F.Dock = DockStyle.Fill;
            F.TopLevel = false;
            CenterPanel.Controls.Add(F);
            F.Show();
        }

        private void CenterPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gunaPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            AddControls(new frmStaff());
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
            AddControls(new frmStock());
        }

        private void btnInvoice_Click(object sender, EventArgs e)
        {
            AddControls(new frmInvoice());
        }

        private void btnInvoiceDetail_Click(object sender, EventArgs e)
        {
            AddControls(new frmInvoiceDetail());
        }

        private void gunaButton1_Click(object sender, EventArgs e)
        {
            AddControls(new frmHome());
            frmLogin frmLogin = new frmLogin();
            frmLogin.ShowDialog();
            //this.Hide();
        }
    }
}
