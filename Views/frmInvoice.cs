using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RX_Store.Add;
using RX_Store.ClassDB;

namespace RX_Store.Views
{
    public partial class frmInvoice : Form
    {

        private Invoice invoice;
        public frmInvoice()
        {
            InitializeComponent();
        }

        private void frmInvoice_Load(object sender, EventArgs e)
        {
            GetdataFromDatabase();
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 16, FontStyle.Bold);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.ColumnHeadersHeight = 40;
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        // Get Data from database 
        public void GetdataFromDatabase()
        {
            SqlConnection connection = Store2K24.GetConnection();

            // Check if connection is available
            if (connection == null)
            {
                MessageBox.Show("Database connection could not be established.");
                return;
            }

            try
            {
                connection.Open();

                // Parse the search term only if it's a valid integer
                if (int.TryParse(txtSearch.Text, out int search))
                {
                    string query = "EXEC spGetInvoiceByInvoiceID @InvoiceID;";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@InvoiceID", search);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgv.DataSource = dt;
                }
                else
                {
                    string query = "EXEC spGetAllInvoice;";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgv.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
            finally
            {
                connection.Close();
            }
        }



        // For Update or Delete When user Click on DataGridView 
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv.Columns[e.ColumnIndex].HeaderText == "Delete")
            {
                DialogResult confirm = MessageBox.Show("Are you sure you want to delete?", "Message",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvInvoiceID"].Value);

                    // Create a Product object and set the ID
                    Invoice invoiceToDelete = new Invoice { InvoiceID = id };

                    // Call the DeleteProduct method
                    bool isDeleted = InvoiceDB.DeleteInvoice(invoiceToDelete);

                    // Check the result and display the appropriate message
                    if (isDeleted)
                    {
                        MessageBox.Show("Data deleted successfully.");
                        GetdataFromDatabase();
                    }
                    else
                    {
                        MessageBox.Show("Data not deleted.");
                    }
                }
            }

            // Code for show form for update data 
            if (dgv.Columns[e.ColumnIndex].HeaderText == "Update")
            {
                int invoiceid, customerid, staffid; string paymentmethod; DateTime invoicedate;


                invoiceid = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvInvoiceID"].Value);
                customerid = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvCustomerID"].Value);
                staffid = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvStaffID"].Value);
                invoicedate = Convert.ToDateTime(dgv.Rows[e.RowIndex].Cells["dgvInvoiceDate"].Value);
                paymentmethod = Convert.ToString(dgv.Rows[e.RowIndex].Cells["dgvPaymentMethod"].Value);

                frmInvoiceAdd frmInvoiceAdd = new frmInvoiceAdd(invoiceid, customerid, staffid, invoicedate, paymentmethod);
                frmInvoiceAdd.addInvoice = false;
                frmInvoiceAdd.ShowDialog();
                GetdataFromDatabase();


            }

            //For Print 
            if (dgv.Columns[e.ColumnIndex].HeaderText == "Print")
            {
                int printID = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvInvoiceID"].Value);
                decimal printTotal = Convert.ToDecimal(dgv.Rows[e.RowIndex].Cells["dgvInvoiceTotal"].Value);
                frmReceipt frmReceipt = new frmReceipt(printID, printTotal);
                frmReceipt.ShowDialog();
            }


        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            GetdataFromDatabase();
        }


        // Show Form when click on add button 
        private void btnAdd_Click(object sender, EventArgs e)
        {
            

        }

        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            frmInvoiceAdd addInvoiceForm = new frmInvoiceAdd();
            addInvoiceForm.addInvoice = true;
            //addProductForm.ShowDialog(); 
            DialogResult result = addInvoiceForm.ShowDialog();


            if (result == DialogResult.OK)
            {
                invoice = addInvoiceForm.invoice;
                GetdataFromDatabase();

            }
        }

        private void gunaPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
