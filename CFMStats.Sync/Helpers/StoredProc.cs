using System;
using System.Data;
using System.Data.SqlClient;

namespace CFMStats.Sync.Helpers
{
    public class StoredProc
    {
        private static string _connectionString;

        public StoredProc()
        {
            var appSettingsJson = AppSettingsJson.GetAppSettings();
            _connectionString = appSettingsJson["ConnectionStrings:Default"];
        }

        public string Name { get; set; }

        public SqlCommand ParameterSet { get; set; }

        public bool IsSqlCommand { get; set; }

        public static bool NonQuery(StoredProc sp)
        {
            var isSuccessful = false;

            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var command = new SqlCommand(sp.Name, conn);
                conn.Open();

                if (!sp.IsSqlCommand)
                {
                    command.CommandType = CommandType.StoredProcedure;
                }

                // Always add parameters if present
                if (sp.ParameterSet != null)
                {
                    foreach (SqlParameter item in sp.ParameterSet.Parameters)
                    {
                        command.Parameters.AddWithValue(item.ParameterName, item.Value ?? DBNull.Value);
                    }
                }


                command.ExecuteNonQuery();

                isSuccessful = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"error {ex.Message}");

                isSuccessful = false;
            }

            return isSuccessful;
        }

        public static DataSet ShowMeTheData(StoredProc SP)
        {
            var myData = new DataSet();

            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var command = new SqlCommand(SP.Name, conn);
                conn.Open();

                if (SP.IsSqlCommand == false)
                {
                    command.CommandType = CommandType.StoredProcedure;
                    foreach (SqlParameter item in SP.ParameterSet.Parameters)
                    {
                        command.Parameters.AddWithValue(item.ParameterName, item.Value);
                    }
                }

                var da = new SqlDataAdapter(command);

                da.Fill(myData);
                if (da == null)
                {
                    myData.Tables.Add("blank");
                }
            }
            catch (Exception ex)
            {
                var dt = new DataTable();
                dt.Columns.Add("kjdStatus", typeof(string));
                dt.Columns.Add("kjdMessage", typeof(string));
                dt.Rows.Add("Error", ex.Message);

                myData.Tables.Add(dt);
            }

            return myData;
        }

    }
}