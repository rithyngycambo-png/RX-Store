using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management.Instrumentation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Microsoft.VisualBasic.Devices;
using RX_Store.ClassDB;

namespace RX_Store.Add
{
    public partial class frmProductAdd : Form
    {
        public bool addProduct;
        public Product product;
        
        //int addid; decimal addunitPrice; string adddescription; DateTime addexpireDate;
        //private object txtExpireDate;

        public frmProductAdd(int id)
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        // 2. For load data on from for update 
        private void frmProductAdd_Load(object sender, EventArgs e)
        {
            if (!addProduct)
            {
                /*txtProductID.Text = addid.ToString();
                txtDescription.Text = adddescription.ToString();
                txtUnitPrice.Text = addunitPrice.ToString();
                dtExpireDate.Text = addexpireDate.ToString();*/

                txtProductID.Text = product.ProductID.ToString();
                txtDescription.Text = product.Description.ToString();
                txtUnitPrice.Text = product.UnitPrice.ToString();
                dtExpireDate.Text = product.ExpireDate.ToString();
                lbProduct.Text = "Update Product";
            }

            txtProductID.Focus();
            
        }


        // 3. Catch data from User input 
        private void PutProductData(Product product)
        {
            product.ProductID = int.Parse(txtProductID.Text);  // Convert string to int
            product.Description = txtDescription.Text;
            product.UnitPrice = decimal.Parse(txtUnitPrice.Text);  // Convert string to decimal
            product.ExpireDate = DateTime.Parse(dtExpireDate.Text);  // Convert string to DateTime
        }



        // 1. Catch Data From DataGridView to Object 
        public frmProductAdd(int id, string description, decimal unitPrice, DateTime expireDate)
        {
            InitializeComponent();
            /*addid = id;
            adddescription = description;
            addunitPrice = unitPrice;
            addexpireDate = expireDate;*/
            product = new Product();
            product.ProductID = id;
            product.Description = description;
            product.UnitPrice = unitPrice;
            product.ExpireDate = expireDate;
            
        }

        public frmProductAdd()
        {
            InitializeComponent();
        }

        // Button Save and tell the customer that add seccessfully 
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (IsValidData())
            {
                if (addProduct)
                {
                    product = new Product(); // adding product
                    this.PutProductData(product);
                    try
                    {
                        product.ProductID = ProductDB.AddProduct(product);
                        this.DialogResult = DialogResult.OK;
                        MessageBox.Show("Product added successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, ex.GetType().ToString());
                    } 
                }
                else
                {

                    /*addid = Convert.ToInt32(txtProductID.Text);
                    adddescription = Convert.ToString(txtDescription.Text);
                    addunitPrice = Convert.ToDecimal(txtUnitPrice.Text);
                    addexpireDate = Convert.ToDateTime(dtExpireDate.Text);*/
                    product.ProductID = Convert.ToInt32(txtProductID.Text);
                    product.Description = Convert.ToString(txtDescription.Text);
                    product.UnitPrice = Convert.ToDecimal(txtUnitPrice.Text);
                    product.ExpireDate = Convert.ToDateTime(dtExpireDate.Text);


                    SqlConnection connection = Store2K24.GetConnection();
                    connection.Open();

                    try
                    {
                        /*string query = "UPDATE tbProduct SET Description=@Description, UnitPrice=@UnitPrice," +
                                       " ExpireDate=@ExpireDate WHERE ProductID = @ProductID";
                        SqlCommand cmd = new SqlCommand(query, connection);

                        cmd.Parameters.AddWithValue("@ProductID", addid);
                        cmd.Parameters.AddWithValue("@Description", adddescription);
                        cmd.Parameters.AddWithValue("@UnitPrice", addunitPrice);
                        cmd.Parameters.AddWithValue("@ExpireDate", addexpireDate);
                        int result = cmd.ExecuteNonQuery();*/
                        int result = ProductDB.UpdateProduct(product);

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

        // Catch Error 
        /*
        private bool IsValidData()
        {
            return
                Validator.IsPresent(txtProductID, "ProductID") &&
                Validator.IsPresent(txtDescription, "Description") &&
                Validator.IsPresent(txtUnitPrice, "Unit Price") &&
                Validator.IsDateSelected(dtExpireDate, "Expire Date") &&
                Validator.IsDecimal(txtProductID, "ProductID");
        }*/
        private bool IsValidData()
        {
            return new TextBoxValidator(txtProductID, "Product ID").Validate() &&
                   new TextBoxValidator(txtDescription, "Description").Validate() &&
                   new TextBoxValidator(txtUnitPrice, "Unit Price").Validate() &&
                   new DateTimeValidator(dtExpireDate, "Expire Date").Validate() &&
                   new IntValidator(txtProductID, "Product ID").Validate() &&  // Assuming Product ID is an integer
                   new DecimalValidator(txtUnitPrice, "Unit Price").Validate(); // Ensuring Unit Price is decimal
        }



        private void txtProductID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
