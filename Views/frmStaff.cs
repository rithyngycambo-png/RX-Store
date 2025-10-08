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
    public partial class frmStaff : Form
    {
        private Staff staff;
        public frmStaff()
        {
            InitializeComponent();
        }

        private void gunaPanel1_Paint(object sender, PaintEventArgs e)
        {

        }


        // Show on the Form 
        private void frmStaff_Load(object sender, EventArgs e)
        {
            GetdataFromDatabase();
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 16, FontStyle.Bold);
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.ColumnHeadersHeight = 40;
        }


        // Catch Data from database 
        public void GetdataFromDatabase()
        {
            SqlConnection connection = Store2K24.GetConnection();
            connection.Open();
            try
            {
                // string query = "SELECT * FROM tbProduct";
                string query = "EXEC spSearchStaffByFirstName @FirstName";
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
            GetdataFromDatabase ();
        }



         
        private void btnAdd_Click(object sender, EventArgs e)
        {
            

        }

        // Show form When click on Add button
        private void btnAdd_Click_1(object sender, EventArgs e)
        {
            frmStaffAdd addStaffForm = new frmStaffAdd();
            addStaffForm.addStaff = true;
            DialogResult result = addStaffForm.ShowDialog();


            if (result == DialogResult.OK)
            {
                staff = addStaffForm.staff;
                GetdataFromDatabase();

            }
        }


        // Fr click n delete r Update n Datagridview 
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv.Columns[e.ColumnIndex].HeaderText == "Delete")
            {
                DialogResult confirm = MessageBox.Show("Are you sure you want to delete?", "Message",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (confirm == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvStaffID"].Value);

                    // Create a Product object and set the ID
                    Staff staffToDelete = new Staff { StaffID = id };

                    // Call the DeleteProduct method
                    bool isDeleted = StaffDB.DeleteStaff(staffToDelete);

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
                int id; string firstName, lastName, email, phone, position, address;
                DateTime dob, start, stop; Decimal salary; 


                id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["dgvStaffID"].Value);
                firstName = Convert.ToString(dgv.Rows[e.RowIndex].Cells["dgvFirstName"].Value);
                lastName = Convert.ToString(dgv.Rows[e.RowIndex].Cells["dgvLastName"].Value);
                email = Convert.ToString(dgv.Rows[e.RowIndex].Cells["dgvEmail"].Value);
                phone = Convert.ToString(dgv.Rows[e.RowIndex].Cells["dgvPhone"].Value);
                position = Convert.ToString(dgv.Rows[e.RowIndex].Cells["dgvPosition"].Value);
                dob = Convert.ToDateTime(dgv.Rows[e.RowIndex].Cells["dgvDOB"].Value);
                start = Convert.ToDateTime(dgv.Rows[e.RowIndex].Cells["dgvStart"].Value);
                stop = Convert.ToDateTime(dgv.Rows[e.RowIndex].Cells["dgvStop"].Value);
                salary = Convert.ToDecimal(dgv.Rows[e.RowIndex].Cells["dgvSalary"].Value);
                address = Convert.ToString(dgv.Rows[e.RowIndex].Cells["dgvAddress"].Value);


                frmStaffAdd frmStaffAdd = new frmStaffAdd(id, firstName, lastName, email, phone, position, dob, start, stop, salary, address);
                frmStaffAdd.addStaff = false;
                frmStaffAdd.ShowDialog();
                GetdataFromDatabase();


            }
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
