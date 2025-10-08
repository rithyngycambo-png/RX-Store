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
    public partial class frmStaffAdd : Form
    {
        
        public bool addStaff;
        public Staff staff;

        public frmStaffAdd()
        {
            InitializeComponent();
        }

        // 1. Catch Data From DataGridView to Object 
        public frmStaffAdd(int id, string firstName, string lastName, string email, 
            string phone, string position, DateTime dob, DateTime start, DateTime stop, 
            decimal salary, string address)
        {
            InitializeComponent();
            staff = new Staff();
            staff.StaffID = id;
            staff.FirstName = firstName;
            staff.LastName = lastName;
            staff.Email = email;
            staff.Phone = phone;
            staff.Position = position;
            staff.DOB = dob;
            staff.Start = start;
            staff.Stop = stop;
            staff.Salary = salary;
            staff.Address = address;
        }

        // 2. For load Data on form for update
        private void frmStaffAdd_Load(object sender, EventArgs e)
        {
            if (!addStaff)
            {
                
                txtStaffID.Text = staff.StaffID.ToString();
                txtFirstName.Text = staff.FirstName.ToString();
                txtLastName.Text = staff.LastName.ToString();
                txtEmail.Text = staff.Email.ToString();
                txtPhone.Text = staff.Phone.ToString();
                txtPosition.Text = staff.Position.ToString();
                dtDOB.Text = staff.DOB.ToString();
                dtStart.Text = staff.Start.ToString();
                dtStop.Text = staff.Stop.ToString();
                txtSalary.Text = staff.Salary.ToString();
                txtAddress.Text = staff.Address.ToString();
                lbStaff.Text = "Update Staff";
                
            }

            txtStaffID.Focus();
        }

        // 3. Catch data from User input 
        private void PutStaffData(Staff staff)
        {
            staff.StaffID = int.Parse(txtStaffID.Text);  // Convert string to int
            staff.FirstName = txtFirstName.Text;
            staff.LastName = txtLastName.Text;
            staff.Email = txtEmail.Text;
            staff.Phone = txtPhone.Text;
            staff.Position = txtPosition.Text;
            staff.DOB = DateTime.Parse(dtDOB.Text);
            staff.Start = DateTime.Parse(dtStart.Text);
            staff.Stop = DateTime.Parse(dtStop.Text);
            staff.Salary = decimal.Parse(txtSalary.Text);
            staff.Address = txtAddress.Text;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Catch Error 
        /*
        private bool IsValidData()
        {
            return
                Validator.IsPresent(txtStaffID, "Staff ID") &&
                Validator.IsPresent(txtFirstName, "First Name") &&
                Validator.IsPresent(txtLastName, "Last Name") &&
                Validator.IsPresent(txtEmail, "Email") &&
                Validator.IsPresent(txtPhone, "Phone") &&
                Validator.IsPresent(txtPosition, "Position") &&
                Validator.IsPresent(txtSalary, "Salary") &&
                Validator.IsPresent(txtAddress, "Address") &&
                Validator.IsDateSelected(dtDOB, "DOB") &&
                Validator.IsDateSelected(dtStart, "Start") &&
                Validator.IsDateSelected(dtDOB, "Stop") &&
                Validator.IsDecimal(txtStaffID, "Staff ID");
        }*/
        private bool IsValidData()
        {
            return new TextBoxValidator(txtStaffID, "Staff ID").Validate() &&
                   new TextBoxValidator(txtFirstName, "First Name").Validate() &&
                   new TextBoxValidator(txtLastName, "Last Name").Validate() &&
                   new TextBoxValidator(txtEmail, "Email").Validate() &&
                   new TextBoxValidator(txtPhone, "Phone").Validate() &&
                   new TextBoxValidator(txtPosition, "Position").Validate() &&
                   new TextBoxValidator(txtSalary, "Salary").Validate() &&
                   new TextBoxValidator(txtAddress, "Address").Validate() &&
                   new DateTimeValidator(dtDOB, "Date of Birth").Validate() &&
                   new DateTimeValidator(dtStart, "Start Date").Validate() &&
                   new DateTimeValidator(dtStop, "Stop Date").Validate() &&
                   new IntValidator(txtStaffID, "Staff ID").Validate() && // Assuming Staff ID is an integer
                   new DecimalValidator(txtSalary, "Salary").Validate(); // Ensuring Salary is decimal
        }



        // For save or update data
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (IsValidData())
            {
                if (addStaff)
                {
                    staff = new Staff(); // adding product
                    this.PutStaffData(staff);
                    try
                    {
                        staff.StaffID = StaffDB.AddStaff(staff);
                        this.DialogResult = DialogResult.OK;
                        MessageBox.Show("Staff added successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, ex.GetType().ToString());
                    }
                }
                else
                {
                    staff.StaffID = Convert.ToInt32(txtStaffID.Text);
                    staff.FirstName = Convert.ToString(txtFirstName.Text);
                    staff.LastName = Convert.ToString(txtLastName.Text);
                    staff.Email = Convert.ToString(txtEmail.Text);
                    staff.Phone = Convert.ToString(txtPhone.Text);
                    staff.Position = Convert.ToString(txtPosition.Text);
                    staff.DOB = Convert.ToDateTime(dtDOB.Text);
                    staff.Start = Convert.ToDateTime(dtStart.Text);
                    staff.Stop = Convert.ToDateTime(dtStop.Text);
                    staff.Salary = Convert.ToDecimal(txtSalary.Text);
                    staff.Address = Convert.ToString(txtAddress.Text);


                    SqlConnection connection = Store2K24.GetConnection();
                    connection.Open();

                    try
                    {
                        
                        int result = StaffDB.UpdateStaff(staff);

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
