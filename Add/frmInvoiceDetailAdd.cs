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
    public partial class frmInvoiceDetailAdd : Form
    {
        public bool addInvoiceDetail;
        public InvoiceDetail invoiceDetail;

        public frmInvoiceDetailAdd()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        public frmInvoiceDetailAdd(int invoiceid, int productid, int quantity, Decimal unitprice)
        {
            InitializeComponent();
            invoiceDetail = new InvoiceDetail();
            invoiceDetail.InvoiceID = invoiceid;
            invoiceDetail.ProductID = productid;
            invoiceDetail.Quantity = quantity;
            invoiceDetail.UnitPrice = unitprice;
        }


        //  2. For load data on from for update 
        private void frmInvoiceDetailAdd_Load(object sender, EventArgs e)
        {
            if (!addInvoiceDetail)
            {
                txtInvoiceID.Text = invoiceDetail.InvoiceID.ToString();
                txtProductID.Text = invoiceDetail.ProductID.ToString();
                txtQuantity.Text = invoiceDetail.Quantity.ToString();
                txtUnitPrice.Text = invoiceDetail.UnitPrice.ToString();
                lbInvoiceDetail.Text = "Update Invoice Detail";
            }
            txtInvoiceID.Focus();
        }


        // 3. Catch data from User input
        private void PutInvoiceDetailData(InvoiceDetail invoiceDetail)
        {
            invoiceDetail.InvoiceID = int.Parse(txtInvoiceID.Text);
            invoiceDetail.ProductID = int.Parse(txtProductID.Text);
            invoiceDetail.Quantity = int.Parse(txtQuantity.Text);
            invoiceDetail.UnitPrice = decimal.Parse(txtUnitPrice.Text);

        }


        // For Catch Error when Input 
        /*private bool IsValidData()
        {
            return
                Validator.IsPresent(txtInvoiceID, "Invoice ID") &&
                Validator.IsPresent(txtProductID, "Product ID") &&
                Validator.IsPresent(txtQuantity, "Quantity") &&
                Validator.IsPresent(txtUnitPrice, "Unit Price") &&

                Validator.IsDecimal(txtInvoiceID, "Invoice ID") &&
                Validator.IsDecimal(txtProductID, "Product ID") &&
                Validator.IsDecimal(txtQuantity, "Quantity");
        }*/
        private bool IsValidData()
        {
            return new TextBoxValidator(txtInvoiceID, "Invoice ID").Validate() &&
                   new TextBoxValidator(txtProductID, "Product ID").Validate() &&
                   new TextBoxValidator(txtQuantity, "Quantity").Validate() &&
                   new TextBoxValidator(txtUnitPrice, "Unit Price").Validate() &&

                   new DecimalValidator(txtInvoiceID, "Invoice ID").Validate() &&
                   new DecimalValidator(txtProductID, "Product ID").Validate() &&
                   new DecimalValidator(txtQuantity, "Quantity").Validate();
        }


        // Button For Add or Update Data 
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (IsValidData())
            {
                if (addInvoiceDetail)
                {
                    invoiceDetail = new InvoiceDetail(); // adding invoiceDetail
                    this.PutInvoiceDetailData(invoiceDetail);
                    try
                    {
                        invoiceDetail.InvoiceID = InvoiceDetailDB.AddInvoiceDetail(invoiceDetail);
                        this.DialogResult = DialogResult.OK;
                        MessageBox.Show("Invoice Detail added successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, ex.GetType().ToString());
                    }
                }
                else
                {
                    invoiceDetail.InvoiceID = Convert.ToInt32(txtInvoiceID.Text);
                    invoiceDetail.ProductID = Convert.ToInt32(txtProductID.Text);
                    invoiceDetail.Quantity = Convert.ToInt32(txtQuantity.Text);
                    invoiceDetail.UnitPrice = Convert.ToDecimal(txtUnitPrice.Text);


                    SqlConnection connection = Store2K24.GetConnection();
                    connection.Open();

                    try
                    {
                        int result = InvoiceDetailDB.UpdateInvoiceDetail(invoiceDetail);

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
