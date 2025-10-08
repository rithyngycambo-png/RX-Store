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
    public partial class frmCustomerAdd : Form
    {
        /*
        //Factory
        public interface ICustomerFactory
        {
            Customer CreateCustomer(int customerID, string firstName, string lastName, string email, string phone, string address);
        }

        //Factory
        public class CustomerFactory : ICustomerFactory
        {
            public Customer CreateCustomer(int customerID, string firstName, string lastName, string email, string phone, string address)
            {
                return new Customer
                {
                    CustomerID = customerID,
                    FirstName = firstName,
                    LastName = lastName,
                    Email = email,
                    Phone = phone,
                    Address = address
                };
            }
        }*/


        // Strategy Pattern
        public interface ICustomerStrategy
        {
            void Execute(Customer customer);
        }

        // Concrete Strategy for Adding a Customer
        public class AddCustomerStrategy : ICustomerStrategy
        {
            public void Execute(Customer customer)
            {
               
                try
                {
                    customer.CustomerID = CustomerDB.AddCustomer(customer);
                    MessageBox.Show("Customer added successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, ex.GetType().ToString());
                }
            }
        }

        // Concrete Strategy for Updating a Customer
        public class UpdateCustomerStrategy : ICustomerStrategy
        {
            public void Execute(Customer customer)
            {
                SqlConnection connection = Store2K24.GetConnection();
                connection.Open();

                try
                {
                    int result = CustomerDB.UpdateCustomer(customer);
                    if (result > 0)
                    {
                        MessageBox.Show("Customer updated successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Customer update failed!", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, ex.GetType().ToString());
                }
                finally
                {
                    connection.Close();
                }
            }
        }


        public bool addCustomer; // Set for identify for add or update 
        public Customer customer;
        private ICustomerStrategy customerStrategy; // Strategy object


        public frmCustomerAdd(int id)
        {
            InitializeComponent();
            addCustomer = true;
        }

        public frmCustomerAdd(int customerID, string firstName, string lastName, string email, string phone, string address)
        {
            InitializeComponent();
            customer = new Customer();
            customer.CustomerID = customerID;
            customer.FirstName = firstName;
            customer.LastName = lastName;
            customer.Email = email;
            customer.Phone = phone;
            customer.Address = address;
        }

        public frmCustomerAdd()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // For Load Data on Form For Update 
        private void frmCustomerAdd_Load(object sender, EventArgs e)
        {
            if (!addCustomer)
            {
                txtCustomerID.Text = customer.CustomerID.ToString();
                txtFirstName.Text = customer.FirstName.ToString();
                txtLastName.Text = customer.LastName.ToString();
                txtEmail.Text = customer.Email.ToString();
                txtPhone.Text = customer.Phone.ToString();
                txtAddress.Text = customer.Address.ToString();
                lbCustomer.Text = "Update Customer"; 
            }

            txtCustomerID.Focus();
        }


        // Catch data from User input 
        private void PutCustomerData(Customer customer)
        {
            customer.CustomerID = int.Parse(txtCustomerID.Text);
            customer.FirstName = txtFirstName.Text;
            customer.LastName = txtLastName.Text;
            customer.Email = txtEmail.Text;
            customer.Phone = txtPhone.Text;
            customer.Address = txtAddress.Text;
            /*
            customer.CustomerID = int.Parse(txtCustomerID.Text);  // Convert string to int
            customer.FirstName = txtFirstName.Text;
            customer.LastName = txtLastName.Text;
            customer.Email = txtEmail.Text;
            customer.Phone = txtPhone.Text;
            customer.Address = txtAddress.Text;
            */
        }



        // For Catch Error When input Data on form 
        /*
        private bool IsValidData()
        {
            return
                Validator.IsPresent(txtCustomerID, "Customer ID") &&
                Validator.IsPresent(txtFirstName, "First Name") &&
                Validator.IsPresent(txtLastName, "Last Name") &&
                Validator.IsPresent(txtEmail, "Email") &&
                Validator.IsPresent(txtPhone, "Phone") &&
                Validator.IsPresent(txtAddress, "Address") &&
                Validator.IsDecimal(txtCustomerID, "Customer ID");
        }
        */

        private bool IsValidData()
        {
            return new TextBoxValidator(txtCustomerID, "Customer ID").Validate() &&
                   new TextBoxValidator(txtFirstName, "First Name").Validate() &&
                   new TextBoxValidator(txtLastName, "Last Name").Validate() &&
                   new TextBoxValidator(txtEmail, "Email").Validate() &&
                   new TextBoxValidator(txtPhone, "Phone").Validate() &&
                   new TextBoxValidator(txtAddress, "Address").Validate() &&
                   new DecimalValidator(txtCustomerID, "Customer ID").Validate();
        }


        // For add or update customer 
        private void btnSave_Click(object sender, EventArgs e)
        {
            

        }

        private void btnSave_Click_1(object sender, EventArgs e)
        {
            /*
            if (IsValidData())
            {
                if (addCustomer)
                {
                    customer = new Customer(); // adding product
                    this.PutCustomerData(customer);
                    try
                    {
                        customer.CustomerID = CustomerDB.AddCustomer(customer);
                        this.DialogResult = DialogResult.OK;
                        MessageBox.Show("Customer added successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, ex.GetType().ToString());
                    }
                }
                else
                {
                    customer.CustomerID = Convert.ToInt32(txtCustomerID.Text);
                    customer.FirstName = Convert.ToString(txtFirstName.Text);
                    customer.LastName = Convert.ToString(txtLastName.Text);
                    customer.Email = Convert.ToString(txtEmail.Text);
                    customer.Phone = Convert.ToString(txtPhone.Text);
                    customer.Address = Convert.ToString(txtAddress.Text);


                    SqlConnection connection = Store2K24.GetConnection();
                    connection.Open();

                    try
                    {
                        int result = CustomerDB.UpdateCustomer(customer);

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

            }*/

            //Strategy Pattern
            if (IsValidData())
            {
                // Ensure customer is initialized before using it
                if (customer == null)
                {
                    customer = new Customer();
                }

                PutCustomerData(customer); // Pass the initialized 'customer' object

                // Explicitly specify the type for strategy assignment
                if (addCustomer)
                {
                    customerStrategy = new AddCustomerStrategy();
                }
                else
                {
                    customerStrategy = new UpdateCustomerStrategy();
                }

                // Execute the chosen strategy
                customerStrategy.Execute(customer);

                this.Close();
            }

        }
    }
}
