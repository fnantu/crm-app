using Microsoft.Data.SqlClient;
using System.Data;

namespace CRM_uygulamas.Services
{
    public static class RFMService
    {
        public static async Task CalculateRFMAsync()
        {
            using var connection = DatabaseHelper.CreateConnection();
            await connection.OpenAsync();

            var customerIds = new List<int>();
            using (var selectCmd = new SqlCommand("SELECT DISTINCT customer_id FROM [dbo].[Sales_Table]", connection))
            using (var reader = await selectCmd.ExecuteReaderAsync())
            {
                while (await reader.ReadAsync())
                    customerIds.Add((int)reader["customer_id"]);
            }

            foreach (var customerId in customerIds)
            {
                var frequency = await GetPurchaseFrequencyAsync(customerId, connection);
                var monetary = await GetTotalMonetaryAsync(customerId, connection);
                var lastPurchaseDate = await GetLastPurchaseDateAsync(customerId, connection);
                var recency = (int)(DateTime.Now - lastPurchaseDate).TotalDays;

                var rScore = CalculateRScore(recency);
                var fScore = CalculateFScore(frequency);
                var rf = $"{rScore}{fScore}";
                var loyalId = GetLoyalIdFromRF(rf);

                const string upsertQuery = @"
                    IF EXISTS (SELECT 1 FROM [dbo].[RFM_Table] WHERE customer_id = @customer_id)
                    BEGIN
                        UPDATE [dbo].[RFM_Table]
                        SET recency = @recency, frequency = @frequency, monetary = @monetary, 
                            r_score = @r_score, f_score = @f_score, rf = @rf, loyal_id = @loyal_id
                        WHERE customer_id = @customer_id
                    END
                    ELSE
                    BEGIN
                        INSERT INTO [dbo].[RFM_Table] (customer_id, recency, frequency, monetary, r_score, f_score, rf, loyal_id)
                        VALUES (@customer_id, @recency, @frequency, @monetary, @r_score, @f_score, @rf, @loyal_id)
                    END";

                using var upsertCmd = new SqlCommand(upsertQuery, connection);
                upsertCmd.Parameters.Add(new SqlParameter("@customer_id", customerId));
                upsertCmd.Parameters.Add(new SqlParameter("@recency", recency));
                upsertCmd.Parameters.Add(new SqlParameter("@frequency", frequency));
                upsertCmd.Parameters.Add(new SqlParameter("@monetary", monetary));
                upsertCmd.Parameters.Add(new SqlParameter("@r_score", rScore));
                upsertCmd.Parameters.Add(new SqlParameter("@f_score", fScore));
                upsertCmd.Parameters.Add(new SqlParameter("@rf", rf));
                upsertCmd.Parameters.Add(new SqlParameter("@loyal_id", loyalId));
                await upsertCmd.ExecuteNonQueryAsync();
            }
        }

        public static async Task<DataTable> GetRFMChartDataAsync()
        {
            const string query = @"
                SELECT l.loyal_id, l.loyal_name, COUNT(r.customer_id) AS customer_count
                FROM [dbo].[RFM_Table] r
                INNER JOIN [dbo].[Loyal] l ON r.loyal_id = l.loyal_id
                GROUP BY l.loyal_id, l.loyal_name
                ORDER BY l.loyal_id";

            return await DatabaseHelper.ExecuteQueryAsync(query);
        }

        public static async Task<DataTable> GetLoyalGroupsAsync()
        {
            const string query = "SELECT loyal_name FROM [dbo].[Loyal]";
            return await DatabaseHelper.ExecuteQueryAsync(query);
        }

        public static async Task<DataTable> GetRFMDataByLoyalGroupAsync(string loyalName)
        {
            const string query = @"
                SELECT 
                    c.customer_name AS CustomerName,
                    c.email AS Email,
                    c.phone_number AS PhoneNumber,
                    l.loyal_name AS SegmentGroup
                FROM [dbo].[Customer_Table] c
                INNER JOIN [dbo].[RFM_Table] rfm ON c.customer_id = rfm.customer_id
                INNER JOIN [dbo].[Loyal] l ON rfm.loyal_id = l.loyal_id
                WHERE l.loyal_name = @loyalName";

            return await DatabaseHelper.ExecuteQueryAsync(query, new SqlParameter("@loyalName", loyalName));
        }

        public static async Task<(double recencyAvg, double frequencyAvg, double monetaryAvg)> GetRFMStatsAsync(string loyalName)
        {
            const string query = @"
                SELECT 
                    AVG(CAST(rfm.recency AS FLOAT)) AS RecencyAvg,
                    AVG(CAST(rfm.frequency AS FLOAT)) AS FrequencyAvg,
                    AVG(CAST(rfm.monetary AS FLOAT)) AS MonetaryAvg
                FROM [dbo].[RFM_Table] rfm
                INNER JOIN [dbo].[Loyal] l ON rfm.loyal_id = l.loyal_id
                WHERE l.loyal_name = @loyalName";

            using var connection = DatabaseHelper.CreateConnection();
            using var command = new SqlCommand(query, connection);
            command.Parameters.Add(new SqlParameter("@loyalName", loyalName));
            await connection.OpenAsync();
            using var reader = await command.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return (
                    reader["RecencyAvg"] != DBNull.Value ? Convert.ToDouble(reader["RecencyAvg"]) : 0,
                    reader["FrequencyAvg"] != DBNull.Value ? Convert.ToDouble(reader["FrequencyAvg"]) : 0,
                    reader["MonetaryAvg"] != DBNull.Value ? Convert.ToDouble(reader["MonetaryAvg"]) : 0
                );
            }
            return (0, 0, 0);
        }

        private static async Task<int> GetPurchaseFrequencyAsync(int customerId, SqlConnection connection)
        {
            const string query = "SELECT COUNT(*) FROM [dbo].[Sales_Table] WHERE customer_id = @customer_id";
            using var cmd = new SqlCommand(query, connection);
            cmd.Parameters.Add(new SqlParameter("@customer_id", customerId));
            var result = await cmd.ExecuteScalarAsync();
            return result != null ? Convert.ToInt32(result) : 0;
        }

        private static async Task<decimal> GetTotalMonetaryAsync(int customerId, SqlConnection connection)
        {
            const string query = "SELECT SUM(amount) FROM [dbo].[Sales_Table] WHERE customer_id = @customer_id";
            using var cmd = new SqlCommand(query, connection);
            cmd.Parameters.Add(new SqlParameter("@customer_id", customerId));
            var result = await cmd.ExecuteScalarAsync();
            return result != DBNull.Value ? Convert.ToDecimal(result) : 0;
        }

        private static async Task<DateTime> GetLastPurchaseDateAsync(int customerId, SqlConnection connection)
        {
            const string query = "SELECT MAX(purchase_date) FROM [dbo].[Sales_Table] WHERE customer_id = @customer_id";
            using var cmd = new SqlCommand(query, connection);
            cmd.Parameters.Add(new SqlParameter("@customer_id", customerId));
            var result = await cmd.ExecuteScalarAsync();
            return result != DBNull.Value ? Convert.ToDateTime(result) : DateTime.MinValue;
        }

        private static int CalculateRScore(int recency)
        {
            if (recency <= 30) return 5;
            if (recency <= 60) return 4;
            if (recency <= 90) return 3;
            if (recency <= 120) return 2;
            return 1;
        }

        private static int CalculateFScore(int frequency)
        {
            if (frequency >= 10) return 5;
            if (frequency >= 7) return 4;
            if (frequency >= 5) return 3;
            if (frequency >= 3) return 2;
            return 1;
        }

        private static int GetLoyalIdFromRF(string rf)
        {
            return rf switch
            {
                "54" or "55" => 1,
                "34" or "35" or "44" or "45" => 2,
                "42" or "43" or "52" or "53" => 3,
                "51" => 4,
                "41" => 5,
                "33" => 6,
                "31" or "32" => 7,
                "23" or "24" or "13" or "14" => 8,
                "15" or "25" => 9,
                "11" or "12" or "21" or "22" => 10,
                _ => 0
            };
        }
    }
}
