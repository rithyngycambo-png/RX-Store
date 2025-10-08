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
using System.Xml.Linq;
using RX_Store.Add;
using RX_Store.ClassDB;

namespace RX_Store.Views
{
    public partial class frmProduct : Form
    {
        //private object connection;
        
        private Product product;
        private byte pimage;

        public frmProduct()
        {
            InitializeComponent();
        }

        private void gunaDataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        // For Show on Form 
        private void frmProduct_Load(object sender, EventArgs e)
        {
            GetdataFromDatabase();
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 16, FontStyle.Bold);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.ColumnHeadersHeight = 40;

        }

        private void gunaPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gunaDataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void frmProduct_TextChanged(object sender, EventArgs e)
        {
            
        }

        

        private void dgSearch_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        // Show form When click on Add button 
        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmProductAdd addProductForm = new frmProductAdd();
            addProductForm.addProduct = true;
            //addProductForm.ShowDialog(); 
            DialogResult result = addProductForm.ShowDialog();
            
           
            if (result == DialogResult.OK)
            {
                product = addProductForm.product;
                GetdataFromDatabase();
                 
            }
            
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {

        }

        private void gunaLabel1_Click(object sender, EventArgs e)
        {

        }

        private void gunaTextBox1_TextChanged(object sender, EventArgs e)
        {
            GetdataFromDatabase();
        }

        // Get Data to show on DGV
        public void GetdataFromDatabase()
        {
            SqlConnection connection = Store2K24.GetConnection();
            connection.Open();
            try
            {
               // string query = "SELECT * FROM tbProduct";
                string query = "EXEC spSearchProductByDescription @Description";
                SqlCommand cmd = new SqlCommand(query, connection);
                // Add the parameter with the search term from txtSearch
                cmd.Parameters.AddWithValue("@Description", txtSearch.Text);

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




        // Button for Update and Delete on DGV
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv.Columns[e.ColumnIndex].HeaderText == "Delete")
            {
                DialogResult confirm = MessageBox.Show("Are you sure you want to delete?", "Message",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvProductID"].Value);

                    // Create a Product object and set the ID
                    Product productToDelete = new Product { ProductID = id };

                    // Call the DeleteProduct method
                    bool isDeleted = ProductDB.DeleteProduct(productToDelete);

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
                int id; decimal unitPrice; string description; DateTime expireDate; // byte pimage;
                

                id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvProductID"].Value);
                description = Convert.ToString(dgv.Rows[e.RowIndex].Cells["dgvDescription"].Value);
                unitPrice = Convert.ToDecimal(dgv.Rows[e.RowIndex].Cells["dgvUnitPrice"].Value);
                expireDate = Convert.ToDateTime(dgv.Rows[e.RowIndex].Cells["dgvExpireDate"].Value);
                



                frmProductAdd frmProductAdd = new frmProductAdd(id, description, unitPrice, expireDate);
                frmProductAdd.addProduct = false;
                frmProductAdd.ShowDialog();
                GetdataFromDatabase(); 
                

            }
        }

        
        private void frmProduct_Activated(object sender, EventArgs e)
        {
           
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
