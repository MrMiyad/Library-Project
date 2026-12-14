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
    public class FineRepository
    {

        public static int? Add(FineDTO fine)
        {

            int? NewFineID = null;

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {

                using (SqlCommand command = new SqlCommand("SP_Fine_Create", connection))
                {

                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@LoanID", fine.LoanID);
                    command.Parameters.AddWithValue("@Reason", fine.Reason);
                    command.Parameters.AddWithValue("@Amount", fine.Amount);
                    command.Parameters.AddWithValue("@FineStatus", fine.FineStatus);
                    if (fine.PaidUserID != null)
                        command.Parameters.AddWithValue("@UserID", fine.PaidUserID);
                    else
                        command.Parameters.AddWithValue("@UserID", DBNull.Value);

                    if(fine.PayDate != null)
                    command.Parameters.AddWithValue("@PayDate", fine.PayDate);
                    else
                     command.Parameters.AddWithValue("@PayDate", DBNull.Value);

                    try
                    {
                        connection.Open();
                        object result = command.ExecuteScalar();
                        if (result != null && int.TryParse(result.ToString(), out int ID))
                            NewFineID = ID;
                    }
                    catch (Exception ex)
                    {
                        clsLogEvent.Log($"Error adding fine: {ex.Message}", System.Diagnostics.EventLogEntryType.Error);
                        throw ex;
                    }



                }
            }

            return NewFineID;
        }

        public static bool Update(FineDTO fine)
        {
            bool IsUpdated = false;

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {

                using (SqlCommand command = new SqlCommand("SP_Fine_Update", connection))
                {

                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@FineID", fine.FineID);
                    command.Parameters.AddWithValue("@LoanID", fine.LoanID);
                    command.Parameters.AddWithValue("@Reason", fine.Reason);
                    command.Parameters.AddWithValue("@Amount", fine.Amount);
                    command.Parameters.AddWithValue("@FineStatus", fine.FineStatus);
                    if (fine.PaidUserID != null)
                        command.Parameters.AddWithValue("@UserID", fine.PaidUserID);
                    else
                        command.Parameters.AddWithValue("@UserID", DBNull.Value);

                    if (fine.PayDate != null)
                        command.Parameters.AddWithValue("@PayDate", fine.PayDate);
                    else
                        command.Parameters.AddWithValue("@PayDate", DBNull.Value);

                    try
                    {
                        connection.Open();
                        int AffectedRows = command.ExecuteNonQuery();
                        IsUpdated = AffectedRows> 0;
                    }
                    catch (Exception ex)
                    {
                        clsLogEvent.Log($"Error updating fine with ID {fine.FineID}: {ex.Message}", System.Diagnostics.EventLogEntryType.Error);
                        throw ex;
                    }

                }
            }

            return IsUpdated;

        }

        public static bool Delete(int FineID)
        {
            bool IsDeleted = false;

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {

                using (SqlCommand command = new SqlCommand("SP_Fine_Delete", connection))
                {

                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@FineID", FineID);

                    try
                    {
                        connection.Open();
                        IsDeleted = command.ExecuteNonQuery() > 0;
                    }
                    catch (Exception ex)
                    {
                        clsLogEvent.Log($"Error deleting fine with ID {FineID}: {ex.Message}", System.Diagnostics.EventLogEntryType.Error);
                        throw ex;
                    }

                }
            }

            return IsDeleted;

        }

        public static FineDTO GetByID(int FineID)
        {
            FineDTO fine = null;

            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {

                using (SqlCommand command = new SqlCommand("SP_Fine_GetByID", connection))
                {

                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@FineID", FineID);

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                fine = new FineDTO()
                                {
                                    FineID = FineID,
                                    LoanID = reader.GetInt32(reader.GetOrdinal("LoanID")),
                                    Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                                    FineStatus = (DTO.Enums.FineStatus)reader.GetByte(reader.GetOrdinal("FineStatus")),
                                    Reason = reader.GetString(reader.GetOrdinal("Reason")),
                                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
                                };

                                if (reader.IsDBNull(reader.GetOrdinal("PayDate")))
                                    fine.PayDate = null;
                                else
                                    fine.PayDate = reader.GetDateTime(reader.GetOrdinal("PayDate"));

                                if (reader.IsDBNull(reader.GetOrdinal("PaidUserID")))
                                    fine.PaidUserID = null;
                                else
                                    fine.PaidUserID = reader.GetInt32(reader.GetOrdinal("PaidUserID"));


                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        clsLogEvent.Log($"Error retrieving fine with ID {FineID}: {ex.Message}", System.Diagnostics.EventLogEntryType.Error);
                        throw ex;
                    }

                }
            }

            return fine;
        }

        public static DataTable GetAll()
        {

            DataTable dtAllFines = new DataTable();
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {

                using (SqlCommand command = new SqlCommand("SP_Fine_GetAll", connection))
                {

                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                dtAllFines.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        clsLogEvent.Log($"Error retrieving all fines: {ex.Message}", System.Diagnostics.EventLogEntryType.Error);
                        throw ex;
                    }

                }
            }

            return dtAllFines;
        }

        public static DataTable GetAll_View()
        {

            DataTable dtAllFines = new DataTable();
            using (SqlConnection connection = new SqlConnection(DataAccessSettings.ConnectionString))
            {

                using (SqlCommand command = new SqlCommand("SELECT * FROM Fines_View", connection))
                {


                    try
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows)
                            {
                                dtAllFines.Load(reader);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }

                }
            }

            return dtAllFines;
        }


    }
}
