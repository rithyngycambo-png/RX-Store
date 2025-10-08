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
using System.Windows.Input;

namespace RX_Store
{
    public partial class frmLogin : Form
    {
        private readonly CommandInvoker _invoker;
        public frmLogin()
        {
            InitializeComponent();
            _invoker = new CommandInvoker();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            /*
            try
            {
                // Establish connection
                SqlConnection connection = Store2K24.GetConnection();
                connection.Open();

                // Get user input
                string Name = txtName.Text;
                string Password = txtPassword.Text;

                // Create and configure SqlCommand
                SqlCommand cmd = new SqlCommand("Select Name, Password FROM tbLogin WHERE Name=@Name and Password=@Password", connection);
                cmd.Parameters.AddWithValue("@Name", Name);
                cmd.Parameters.AddWithValue("@Password", Password);

                // Execute query and handle results
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    frmDashboard frmDashboard = new frmDashboard();
                    frmDashboard.ShowDialog();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Wrong Name or Password!");
                    txtPassword.Text = "";
                    txtName.Text = "";
                    txtName.Focus();
                }
            }
            catch (Exception ex)
            {
                // Handle general exceptions (e.g., issues with data retrieval)
                MessageBox.Show("An unexpected error occurred: " + ex.Message);
            }
            
            */
            string userName = txtName.Text.Trim();
            string userPassword = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(userPassword))
            {
                MessageBox.Show("Please enter both username and password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ICommand loginCommand = new LoginCommand(userName, userPassword, this);
            _invoker.SetCommand(loginCommand);
            _invoker.ExecuteCommand();
            
        }
    }


    // Apply Command Pattern
    public interface ICommand
    {
        void Execute();
    }

    public class LoginCommand : ICommand
    {
        private readonly string _name;
        private readonly string _password;
        private readonly Form _loginForm;

        public LoginCommand(string name, string password, Form loginForm)
        {
            _name = name;
            _password = password;
            _loginForm = loginForm;
        }

        public void Execute()
        {
            try
            {
                using (SqlConnection connection = Store2K24.GetConnection())
                {
                    connection.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM tbLogin WHERE Name=@Name AND Password=@Password", connection))
                    {
                        cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 50).Value = _name;
                        cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 50).Value = _password;

                        int count = (int)cmd.ExecuteScalar();

                        if (count > 0)
                        {
                            MessageBox.Show("Login Successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            frmDashboard dashboard = new frmDashboard();
                            dashboard.ShowDialog();
                            _loginForm.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Wrong Username or Password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class CommandInvoker
    {
        private ICommand _command;

        public void SetCommand(ICommand command)
        {
            _command = command;
        }

        public void ExecuteCommand()
        {
            _command.Execute();
        }
    }
}
