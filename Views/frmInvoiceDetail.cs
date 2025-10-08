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
    public partial class frmInvoiceDetail : Form
    {
        private InvoiceDetail invoiceDetail;
        public frmInvoiceDetail()
        {
            InitializeComponent();
        }

        // For show Data on DataGridView 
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
                    string query = "EXEC spGetInvoiceDetailsByInvoiceID @InvoiceID";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@InvoiceID", search);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgv.DataSource = dt;
                }
                else
                {
                    string query = "EXEC spGetAllInvoiceDetails;";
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

        private void gunaPanel1_Paint(object sender, PaintEventArgs e)
        {

        }


        // Show on the form when Open 
        private void frmInvoiceDetail_Load(object sender, EventArgs e)
        {
            GetdataFromDatabase();
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 16, FontStyle.Bold);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.ColumnHeadersHeight = 40;
        }

        // Catch to show when User search on text box
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            GetdataFromDatabase();
        }


        // Show When user Click on Add button 
        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmInvoiceDetailAdd addInvoiceDetailForm = new frmInvoiceDetailAdd();
            addInvoiceDetailForm.addInvoiceDetail = true;
            DialogResult result = addInvoiceDetailForm.ShowDialog();


            if (result == DialogResult.OK)
            {
                invoiceDetail = addInvoiceDetailForm.invoiceDetail;
                GetdataFromDatabase();

            }
        }


        // For Update AND Delete Data when Click on DataGridView 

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
                    InvoiceDetail invoiceDetailToDelete = new InvoiceDetail { InvoiceID = id };

                    // Call the DeleteProduct method
                    bool isDeleted = InvoiceDetailDB.DeleteInvoiceDetail(invoiceDetailToDelete);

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
                int invoiceid, productid, quantity; decimal unitprice;


                invoiceid = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvInvoiceID"].Value);
                productid = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvProductID"].Value);
                quantity = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvQuantity"].Value);
                unitprice = Convert.ToDecimal(dgv.Rows[e.RowIndex].Cells["dgvUnitPrice"].Value);
                

                frmInvoiceDetailAdd frmInvoiceDetailAdd = new frmInvoiceDetailAdd(invoiceid, productid, quantity, unitprice);
                frmInvoiceDetailAdd.addInvoiceDetail = false;
                frmInvoiceDetailAdd.ShowDialog();
                GetdataFromDatabase();


            }
        }
    }
}
