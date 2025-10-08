using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RX_Store.ClassDB
{
    public static class ProductDB
    {
        private static object product;

        // ====================================================================================
        // Method to search for Customer
        public static Product GetProduct(int productID)
        {
            SqlConnection connection = Store2K24.GetConnection();
            string selectStatement = "SELECT * FROM tbProduct WHERE ProductID = @ProductID";

            SqlCommand selectCommand = new SqlCommand(selectStatement, connection);
            selectCommand.Parameters.AddWithValue("@ProductID", productID);

            try
            {
                connection.Open();
                SqlDataReader proReader = selectCommand.ExecuteReader(System.Data.CommandBehavior.SingleRow);
                if (proReader.Read())
                {
                    Product product = new Product();
                    product.ProductID = (int)proReader["ProductID"];
                    product.Description = proReader["Description"].ToString();
                    product.UnitPrice = (decimal)proReader["UnitPrice"];
                    product.ExpireDate = (DateTime)proReader["ExpireDate"];
                    
                    return product;
                }
                else
                {
                    return null;
                }
            }catch(SqlException ex)
            {
                throw ex;
            }
            finally
            {
                connection.Close();
            }
        }
        // =========================================================================================
        // For add Product 
        public static int AddProduct(Product product)
        {
            SqlConnection connection = Store2K24.GetConnection();
            string insertStatement = "INSERT INTO tbProduct (ProductID, Description, UnitPrice, ExpireDate) " +
                "VALUES (@ProductID, @Description, @UnitPrice, @ExpireDate)";

            SqlCommand insertCommand = new SqlCommand(insertStatement, connection);
            insertCommand.Parameters.AddWithValue("@ProductID", product.ProductID);
            insertCommand.Parameters.AddWithValue("@Description", product.Description);
            insertCommand.Parameters.AddWithValue("@UnitPrice", product.UnitPrice);
            insertCommand.Parameters.AddWithValue("@ExpireDate", product.ExpireDate);
            

            try
            {
                connection.Open();
                insertCommand.ExecuteNonQuery();

                // Return the user-provided ProductID since it is not auto-generated
                return product.ProductID;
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
        public static bool DeleteProduct(Product product)
        {
            SqlConnection connection = Store2K24.GetConnection();
            string deleteStatement = "DELETE FROM tbProduct WHERE ProductID = @ProductID";
            SqlCommand deleteCommand = new SqlCommand(deleteStatement, connection);
            deleteCommand.Parameters.AddWithValue("@ProductID", product.ProductID);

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

        //===============================================================
        // Method update product
        public static int UpdateProduct(Product product)
        {
            using (SqlConnection connection = Store2K24.GetConnection())
            {
                string updateStatement = "UPDATE tbProduct SET Description = @Description, UnitPrice = @UnitPrice, " +
                                         "ExpireDate = @ExpireDate WHERE ProductID = @ProductID";

                SqlCommand updateCommand = new SqlCommand(updateStatement, connection);
                updateCommand.Parameters.AddWithValue("@ProductID", product.ProductID);
                updateCommand.Parameters.AddWithValue("@Description", product.Description);
                updateCommand.Parameters.AddWithValue("@UnitPrice", product.UnitPrice);
                updateCommand.Parameters.AddWithValue("@ExpireDate", product.ExpireDate);
                //updateCommand.Parameters.AddWithValue("@Pimage", product.Pimage);

                try
                {
                    connection.Open();
                    int rowsAffected = updateCommand.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        return product.ProductID;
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
