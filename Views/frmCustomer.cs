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
    public partial class frmCustomer : Form
    {
        private Customer customer;
        public frmCustomer()
        {
            InitializeComponent();
        }

        private void gunaPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        // To show when open the form 
        private void frmCustomer_Load(object sender, EventArgs e)
        {
            GetdataFromDatabase();
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 16, FontStyle.Bold);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.ColumnHeadersHeight = 40;
        }




        // For got data from Database 
        public void GetdataFromDatabase()
        {
            SqlConnection connection = Store2K24.GetConnection();
            connection.Open();
            try
            {
                // string query = "SELECT * FROM tbProduct";
                string query = "EXEC spSearchCustomerByFirstName @FirstName;";
                SqlCommand cmd = new SqlCommand(query, connection);
                // Add the parameter with the search term from txtSearch
                cmd.Parameters.AddWithValue("@FirstName", txtSearch.Text);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgv.DataSource = dt;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                connection.Close();
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            GetdataFromDatabase(); 
        }


        // Show Form When Click Add 
        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmCustomerAdd addCustomerForm = new frmCustomerAdd();
            addCustomerForm.addCustomer = true;
            //addProductForm.ShowDialog(); 
            DialogResult result = addCustomerForm.ShowDialog();


            if (result == DialogResult.OK)
            {
                customer = addCustomerForm.customer;
                GetdataFromDatabase();

            }
        }

        // Execute When Click on button Delete or Update 
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv.Columns[e.ColumnIndex].HeaderText == "Delete")
            {
                DialogResult confirm = MessageBox.Show("Are you sure you want to delete?", "Message",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvCustomerID"].Value);

                    // Create a Product object and set the ID
                    Customer customerToDelete = new Customer { CustomerID = id };

                    // Call the DeleteProduct method
                    bool isDeleted = CustomerDB.DeleteCustomer(customerToDelete);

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
                int customerID; string firstName, lastName, email, phone, address;


                customerID = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvCustomerID"].Value);
                firstName = Convert.ToString(dgv.Rows[e.RowIndex].Cells["dgvFirstName"].Value);
                lastName = Convert.ToString(dgv.Rows[e.RowIndex].Cells["dgvLastName"].Value);
                email = Convert.ToString(dgv.Rows[e.RowIndex].Cells["dgvEmail"].Value);
                phone = Convert.ToString(dgv.Rows[e.RowIndex].Cells["dgvPhone"].Value);
                address = Convert.ToString(dgv.Rows[e.RowIndex].Cells["dgvAddress"].Value);


                frmCustomerAdd frmCustomerAdd = new frmCustomerAdd(customerID, firstName, lastName, email, phone, address);
                frmCustomerAdd.addCustomer = false;
                frmCustomerAdd.ShowDialog();
                GetdataFromDatabase();


            }
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
