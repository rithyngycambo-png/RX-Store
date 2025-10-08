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
using RX_Store.ClassDB;

namespace RX_Store.Add
{
    public partial class frmStockAdd : Form
    {
        public bool addStock;
        public Stock stock;

        public frmStockAdd()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        // 1. Catch Data From DataGridView to Object 
        public frmStockAdd(int stockid,int productid, int quantity)
        {
            InitializeComponent();
            stock = new Stock();
            stock.StockID = stockid;
            stock.ProductID = productid;
            stock.Quantity = quantity;
        }


        // 2. For load Data into Form 
        private void frmStockAdd_Load(object sender, EventArgs e)
        {
            if (!addStock)
            {
                txtStockID.Text = stock.StockID.ToString();
                txtProductID.Text = stock.ProductID.ToString();
                txtQuantity.Text = stock.Quantity.ToString();
                lbstock.Text = "Update Stock";
            }

            txtProductID.Focus();
        }


        // 3. Catch data from User input 
        private void PutStockData(Stock stock)
        {
            stock.StockID = int.Parse(txtStockID.Text);
            stock.ProductID = int.Parse(txtProductID.Text);
            stock.Quantity = int.Parse(txtQuantity.Text); 
        }



        // Catch input error on the form 
        /*
        private bool IsValidData()
        {
            return
                Validator.IsPresent(txtStockID, "Stock ID") &&
                Validator.IsPresent(txtProductID, "Product ID") &&
                Validator.IsPresent(txtQuantity, "Quantity") &&
                Validator.IsDecimal(txtStockID, "Stock ID") &&
                Validator.IsDecimal(txtProductID, "Product ID");
        }*/
        private bool IsValidData()
        {
            return new TextBoxValidator(txtStockID, "Stock ID").Validate() &&
                   new TextBoxValidator(txtProductID, "Product ID").Validate() &&
                   new TextBoxValidator(txtQuantity, "Quantity").Validate() &&
                   new IntValidator(txtStockID, "Stock ID").Validate() && // Assuming Stock ID is an integer
                   new IntValidator(txtProductID, "Product ID").Validate(); // Assuming Product ID is an integer
        }



        // Save when Add or Update into the form 
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (IsValidData())
            {
                if (addStock)
                {
                    stock = new Stock(); // adding product
                    this.PutStockData(stock);
                    try
                    {
                        stock.StockID = StockDB.AddStock(stock);
                        this.DialogResult = DialogResult.OK;
                        MessageBox.Show("Stock added successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, ex.GetType().ToString());
                    }
                }
                else
                {
                    stock.StockID = Convert.ToInt32(txtStockID.Text);
                    stock.ProductID = Convert.ToInt32(txtProductID.Text);
                    stock.Quantity = Convert.ToInt32(txtQuantity.Text);


                    SqlConnection connection = Store2K24.GetConnection();
                    connection.Open();

                    try
                    {
                        int result = StockDB.UpdateStock(stock);

                        if (result > 0)
                        {
                            MessageBox.Show("Data Update successfully!");


                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("Data Not update!");
                        }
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

            }
        }
    }
}
