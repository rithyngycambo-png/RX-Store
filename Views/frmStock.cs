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
    public partial class frmStock : Form
    {
        private Stock stock;
        public frmStock()
        {
            InitializeComponent();
        }

        // Show data on FormLoad 
        private void frmStock_Load(object sender, EventArgs e)
        {
            GetdataFromDatabase();
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 16, FontStyle.Bold);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.ColumnHeadersHeight = 40;
        }

        // Catch Data from database to show on dataGridView 
        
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
                    string query = "EXEC spGetStockByProductID @ProductID;";
                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@ProductID", search);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgv.DataSource = dt;
                }
                else
                {
                    string query = "SELECT * FROM tbStock";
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


        // Event to show when search 
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            GetdataFromDatabase();
        }


        // Show anthoer form to input or update data 
        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmStockAdd addStockForm = new frmStockAdd();
            addStockForm.addStock = true;
            //addProductForm.ShowDialog(); 
            DialogResult result = addStockForm.ShowDialog();


            if (result == DialogResult.OK)
            {
                stock = addStockForm.stock;
                GetdataFromDatabase();

            }
        }

        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv.Columns[e.ColumnIndex].HeaderText == "Delete")
            {
                DialogResult confirm = MessageBox.Show("Are you sure you want to delete?", "Message",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvStockID"].Value);

                    // Create a Product object and set the ID
                    Stock stockToDelete = new Stock { StockID = id };

                    // Call the DeleteProduct method
                    bool isDeleted = StockDB.DeleteStock(stockToDelete);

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
                int stockid, productid, quantity; 

                stockid = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvStockID"].Value);
                productid = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvProductID"].Value);
                quantity = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvQuantity"].Value);
                
                frmStockAdd frmStockAdd = new frmStockAdd(stockid, productid, quantity);
                frmStockAdd.addStock = false;
                frmStockAdd.ShowDialog();
                GetdataFromDatabase();


            }
        }
    }
}
