using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RX_Store.ClassDB
{
    public static class StaffDB
    {
        private static object staff;

        // =========================================================================================
        // For add Product 
        public static int AddStaff(Staff staff)
        {
            SqlConnection connection = Store2K24.GetConnection();
            string insertStatement = "INSERT INTO tbStaff (StaffID, FirstName, " +
                "LastName, Email, Phone, Position, DOB, Start, Stop, Salary, Address) " +
                "VALUES (@StaffID, @FirstName, @LastName, @Email, @Phone, @Position, " +
                "@DOB, @Start, @Stop, @Salary, @Address)"; 

            SqlCommand insertCommand = new SqlCommand(insertStatement, connection);
            insertCommand.Parameters.AddWithValue("@StaffID", staff.StaffID);
            insertCommand.Parameters.AddWithValue("@FirstName", staff.FirstName);
            insertCommand.Parameters.AddWithValue("@LastName", staff.LastName);
            insertCommand.Parameters.AddWithValue("@Email", staff.Email);
            insertCommand.Parameters.AddWithValue("@Phone", staff.Phone);
            insertCommand.Parameters.AddWithValue("@Position", staff.Position);
            insertCommand.Parameters.AddWithValue("@DOB", staff.DOB);
            insertCommand.Parameters.AddWithValue("@Start", staff.Start);
            insertCommand.Parameters.AddWithValue("@Stop", staff.Stop);
            insertCommand.Parameters.AddWithValue("@Salary", staff.Salary);
            insertCommand.Parameters.AddWithValue("@Address", staff.Address);
            try
            {
                connection.Open();
                insertCommand.ExecuteNonQuery();

                // Return the user-provided ProductID since it is not auto-generated
                return staff.StaffID;
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                connection.Close();
            }
        }

        // ===========================================================================
        // For Delete Product 
        public static bool DeleteStaff(Staff staff)
        {
            SqlConnection connection = Store2K24.GetConnection();
            string deleteStatement = "DELETE FROM tbStaff WHERE StaffID = @StaffID";
            SqlCommand deleteCommand = new SqlCommand(deleteStatement, connection);
            deleteCommand.Parameters.AddWithValue("@StaffID", staff.StaffID);

            try
            {
                connection.Open();
                int rowsAffected = deleteCommand.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                // Handle the exception, potentially logging it
                throw new Exception("Error deleting the staff.", ex);
            }
            finally
            {
                connection.Close();
            }
        }

        //===============================================================
        // Method update product
        public static int UpdateStaff(Staff staff)
        {
            using (SqlConnection connection = Store2K24.GetConnection())
            {
                string updateStatement = "UPDATE tbStaff SET FirstName = @FirstName, LastName = @LastName, " +
                    "Email = @Email, Phone = @Phone, Position = @Position, DOB = @DOB, Start = @Start, Stop = @Stop, " +
                    "Salary = @Salary, Address = @Address WHERE StaffID = @StaffID";


                SqlCommand updateCommand = new SqlCommand(updateStatement, connection);
                updateCommand.Parameters.AddWithValue("@StaffID", staff.StaffID);
                updateCommand.Parameters.AddWithValue("@FirstName", staff.FirstName);
                updateCommand.Parameters.AddWithValue("@LastName", staff.LastName);
                updateCommand.Parameters.AddWithValue("@Email", staff.Email);
                updateCommand.Parameters.AddWithValue("@Phone", staff.Phone);
                updateCommand.Parameters.AddWithValue("@Position", staff.Position);
                updateCommand.Parameters.AddWithValue("@DOB", staff.DOB);
                updateCommand.Parameters.AddWithValue("@Start", staff.Start);
                updateCommand.Parameters.AddWithValue("@Stop", staff.Stop);
                updateCommand.Parameters.AddWithValue("@Salary", staff.Salary);
                updateCommand.Parameters.AddWithValue("@Address", staff.Address);

                try
                {
                    connection.Open();
                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        return staff.StaffID;
                    else
                        return -1; // Indicate that no rows were updated
                }
                catch (SqlException ex)
                {
                    throw ex;
                }
            }
        }

    }
}
