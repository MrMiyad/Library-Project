using LibraryManagment.DTO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagment.DAL
{
    public class CustomerRepository
    {
        public static CustomerDTO GetCustomerInfoByID(int CustomerID)
        {
            CustomerDTO Customers= new CustomerDTO();

            using (SqlConnection Connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetCustomerInfoByID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@CustomerID",CustomerID);
                    try
                    {
                        Connection.Open();

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                Customers.CustomerID = Convert.ToInt32(reader["CustomerID"]);
                                Customers.FullName =Convert.ToString(reader["FullName"]);

                                if (reader["Phone"] != DBNull.Value)
                                    Customers.Phone = Convert.ToString(reader["Phone"]);
                                else
                                    Customers.Phone = "";
                                if (reader["Email"] != DBNull.Value)
                                    Customers.Email = Convert.ToString(reader["Email"]);
                                else
                                    Customers.Email = "";

                                Customers.RegistrationDate = Convert.ToDateTime(reader["RegistrationDate"]);
                                Customers.IsActive = Convert.ToBoolean(reader["IsActive"]);
                            }
                        }
                    }

                    catch (Exception)
                    {
                        clsLogEvent.Log($"Error occurred while retrieving customer with ID {CustomerID} from the database.", System.Diagnostics.EventLogEntryType.Error);
                        throw;
                    }
                }
            }
            return Customers;

        }

        public static DataTable GetAllCustomers()
        {
            DataTable dt = new DataTable();


            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand("SP_GetAllCustomers", connection);
                command.CommandType = CommandType.StoredProcedure;

                try
                {
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            dt.Load(reader);
                        }

                    }
                }
                catch (Exception )
                {              
                    clsLogEvent.Log("Error occurred while retrieving all customers from the database.", System.Diagnostics.EventLogEntryType.Error);
                    throw;
                }


                return dt;
            }



        }

        public static int? CreateCustomer(CustomerDTO Customers)
        {
            int? CustomerID = null;
            string query = "SP_CreateCustomer";
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@FullName",(object) Customers.FullName??DBNull.Value);
                command.Parameters.AddWithValue("@Phone", (object) Customers.Phone??DBNull.Value);
                command.Parameters.AddWithValue("@Email", (object) Customers.Email??DBNull.Value);
                command.Parameters.AddWithValue("@RegistrationDate", DateTime.Now);
                command.Parameters.AddWithValue("@IsActive",Customers.IsActive);
                try
                {
                    connection.Open();
                    object result = command.ExecuteScalar();

                    if (result != null && int.TryParse(result.ToString(), out int insertedID))
                    {
                        CustomerID = insertedID;
                    }

                }
                catch (Exception ex)
                {
                    CustomerID = null;
                    clsLogEvent.Log($"Error occurred while creating customer: {ex.Message}", System.Diagnostics.EventLogEntryType.Error);
                    throw;
                }
            }
            return CustomerID;
        }

        public static bool UpdateCustomer(CustomerDTO Customers)
        {
            int ISUpdated = 0;
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand("SP_UpdateCustomer", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CustomerID",(object)Customers.CustomerID ?? DBNull.Value  );
                command.Parameters.AddWithValue("@FullName", (object)Customers.FullName ?? DBNull.Value);
                command.Parameters.AddWithValue("@Phone", (object)Customers.Phone ?? DBNull.Value);
                command.Parameters.AddWithValue("@Email", (object)Customers.Email ?? DBNull.Value);
                command.Parameters.AddWithValue("@IsActive", Customers.IsActive);

                try
                {
                    connection.Open();
                    ISUpdated = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsLogEvent.Log($"Error occurred while updating customer: {ex.Message}", System.Diagnostics.EventLogEntryType.Error);
                    throw;  
                }

            }
            return ISUpdated > 0;
        }

        public static bool DeleteCustomer(int CustomerID)
        {
            int IsDeleted = 0;
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {
                SqlCommand command = new SqlCommand("SP_DeleteCustomer", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@CustomerID", CustomerID);
                try
                {
                    connection.Open();
                    IsDeleted = command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    clsLogEvent.Log($"Error occurred while deleting customer with ID {CustomerID}: {ex.Message}", System.Diagnostics.EventLogEntryType.Error);
                    throw;
                }
            }
            return IsDeleted > 0;
        }

    }
}
