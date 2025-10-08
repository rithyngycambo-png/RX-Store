using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RX_Store.ClassDB
{
    public static class StockDB
    {
        private static object stock;


        // For add Stock  
        public static int AddStock(Stock stock)
        {
            SqlConnection connection = Store2K24.GetConnection();
            string insertStatement = "INSERT INTO tbStock (StockID, ProductID, Quantity) " +
                "VALUES (@StockID, @ProductID, @Quantity)";

            SqlCommand insertCommand = new SqlCommand(insertStatement, connection);
            insertCommand.Parameters.AddWithValue("@StockID", stock.StockID);
            insertCommand.Parameters.AddWithValue("@ProductID", stock.ProductID);
            insertCommand.Parameters.AddWithValue("@Quantity", stock.Quantity);
            
            try
            {
                connection.Open();
                insertCommand.ExecuteNonQuery();

                // Return the user-provided ProductID since it is not auto-generated
                return stock.StockID;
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

        // For delete data from database 
        public static bool DeleteStock(Stock stock)
        {
            SqlConnection connection = Store2K24.GetConnection();
            string deleteStatement = "DELETE FROM tbStock WHERE StockID = @StockID";
            SqlCommand deleteCommand = new SqlCommand(deleteStatement, connection);
            deleteCommand.Parameters.AddWithValue("@StockID", stock.StockID);

            try
            {
                connection.Open();
                int rowsAffected = deleteCommand.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch (SqlException ex)
            {
                // Handle the exception, potentially logging it
                throw new Exception("Error deleting the product.", ex);
            }
            finally
            {
                connection.Close();
            }
        }

        // Method for Update Product 
        public static int UpdateStock(Stock stock)
        {
            using (SqlConnection connection = Store2K24.GetConnection())
            {
                string updateStatement = "UPDATE tbStock SET ProductID = @ProductID, Quantity = @Quantity " +
                                         "WHERE StockID = @StockID";

                SqlCommand updateCommand = new SqlCommand(updateStatement, connection);
                updateCommand.Parameters.AddWithValue("@StockID", stock.StockID);
                updateCommand.Parameters.AddWithValue("@ProductID", stock.ProductID);
                updateCommand.Parameters.AddWithValue("@Quantity", stock.Quantity);
                

                try
                {
                    connection.Open();
                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        return stock.StockID;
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
