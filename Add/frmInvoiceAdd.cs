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
    public partial class frmInvoiceAdd : Form
    {
        public bool addInvoice;
        public Invoice invoice;

        public frmInvoiceAdd()
        {
            InitializeComponent();
        }


        // 2. For load data on from for update 
        private void frmInvoiceAdd_Load(object sender, EventArgs e)
        {
            if (!addInvoice)
            {
                txtInvoiceID.Text = invoice.InvoiceID.ToString();
                txtCustomerID.Text = invoice.CustomerID.ToString();
                txtStaffID.Text = invoice.StaffID.ToString();
                dtInvoiceDate.Text = invoice.InvoiceDate.ToString();
                txtPaymentMethod.Text = invoice.PaymentMethod.ToString();
                lbInvoice.Text = "Update Invoice";
            }
            txtInvoiceID.Focus();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        // 1. Catch Data From DataGridView to Object 
        public frmInvoiceAdd(int invoiceid, int customerid, int staffid, DateTime invoicedate, string paymentmethod)
        {
            InitializeComponent();
            invoice = new Invoice();
            invoice.InvoiceID = invoiceid;
            invoice.CustomerID = customerid;
            invoice.StaffID = staffid;
            invoice.InvoiceDate = invoicedate;
            invoice.PaymentMethod = paymentmethod;
        }


        // 3. Catch data from User input
        
        private void PutInvoiceData(Invoice invoice)
        {
            invoice.InvoiceID = int.Parse(txtInvoiceID.Text);  
            invoice.CustomerID = int.Parse(txtCustomerID.Text);
            invoice.StaffID = int.Parse(txtStaffID.Text);
            invoice.InvoiceDate = DateTime.Parse(dtInvoiceDate.Text);
            invoice.PaymentMethod = txtPaymentMethod.Text;

        }
        

        private void frmProductAdd_Load(object sender, EventArgs e)
        {

        }


        // Catch Error fr User input 
        /*
        private bool IsValidData()
        {
            return
                Validator.IsPresent(txtInvoiceID, "Invoice ID") &&
                Validator.IsPresent(txtCustomerID, "Customer ID") &&
                Validator.IsPresent(txtStaffID, "Staff ID") &&
                Validator.IsDateSelected(dtInvoiceDate, "Invoice Date") &&
                Validator.IsPresent(txtPaymentMethod,  "Payment Method") &&
                Validator.IsDecimal(txtInvoiceID, "Invoice ID") && 
                Validator.IsDecimal(txtCustomerID, "Customer ID") &&
                Validator.IsDecimal(txtStaffID, "Staff ID");
        }*/
        private bool IsValidData()
        {
            return new TextBoxValidator(txtInvoiceID, "Invoice ID").Validate() &&
                   new TextBoxValidator(txtCustomerID, "Customer ID").Validate() &&
                   new TextBoxValidator(txtStaffID, "Staff ID").Validate() &&
                   new DateTimeValidator(dtInvoiceDate, "Invoice Date").Validate() &&
                   new TextBoxValidator(txtPaymentMethod, "Payment Method").Validate() &&
                   new DecimalValidator(txtInvoiceID, "Invoice ID").Validate() &&
                   new DecimalValidator(txtCustomerID, "Customer ID").Validate() &&
                   new DecimalValidator(txtStaffID, "Staff ID").Validate();
        }



        // Save or Update Data when User click 
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (IsValidData())
            {
                if (addInvoice)
                {
                    invoice = new Invoice(); // adding product
                    this.PutInvoiceData(invoice);
                    try
                    {
                        invoice.InvoiceID = InvoiceDB.AddInvoice(invoice);
                        this.DialogResult = DialogResult.OK;
                        MessageBox.Show("Invoice added successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, ex.GetType().ToString());
                    }
                }
                else
                {
                    invoice.InvoiceID = Convert.ToInt32(txtInvoiceID.Text);
                    invoice.CustomerID = Convert.ToInt32(txtCustomerID.Text);
                    invoice.StaffID = Convert.ToInt32(txtStaffID.Text);
                    invoice.InvoiceDate = Convert.ToDateTime(dtInvoiceDate.Text);
                    invoice.PaymentMethod = Convert.ToString(txtPaymentMethod.Text);


                    SqlConnection connection = Store2K24.GetConnection();
                    connection.Open();

                    try
                    {
                        int result = InvoiceDB.UpdateInvoice(invoice);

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
