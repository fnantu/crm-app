using Microsoft.Data.SqlClient;
using System.Data;

namespace CRM_uygulamas.Services
{
    public static class ComplaintService
    {
        public static async Task<DataTable> GetComplaintsSuggestionsAsync()
        {
            const string query = @"
                SELECT 
                    cs.ticket_id, 
                    c.customer_name, 
                    c.email,
                    p.product_name, 
                    cs.complaints_suggestions, 
                    s.situation
                FROM Complaints_Suggestions_Table cs
                JOIN Customer_Table c ON cs.customer_id = c.customer_id
                JOIN Product_Table p ON cs.product_id = p.product_id
                JOIN Situation_Table s ON cs.situation_id = s.situation_id";

            return await DatabaseHelper.ExecuteQueryAsync(query);
        }

        public static async Task<DataTable> GetSituationsAsync()
        {
            const string query = "SELECT situation_id, situation FROM Situation_Table";
            return await DatabaseHelper.ExecuteQueryAsync(query);
        }

        public static async Task UpdateSituationAsync(int ticketId, int situationId)
        {
            const string query = "UPDATE Complaints_Suggestions_Table SET situation_id = @situation_id WHERE ticket_id = @ticket_id";
            await DatabaseHelper.ExecuteNonQueryAsync(query,
                new SqlParameter("@situation_id", situationId),
                new SqlParameter("@ticket_id", ticketId));
        }
    }
}
