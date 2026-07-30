using System.Data;

namespace CRM_uygulamas.Services
{
    public static class LeadService
    {
        public static async Task<DataTable> GetLeadsBySourceAsync()
        {
            const string query = @"
                SELECT L.lead_name, LS.leadsource_name
                FROM dbo.Leads L
                JOIN dbo.LeadSource LS ON L.leadsource_id = LS.leadsource_id
                ORDER BY LS.leadsource_name";

            return await DatabaseHelper.ExecuteQueryAsync(query);
        }

        public static async Task<DataTable> GetLeadsByAgeAsync()
        {
            const string query = @"
                SELECT 
                    L.lead_name, L.age,
                    CASE 
                        WHEN L.age BETWEEN 18 AND 25 THEN '18-25'
                        WHEN L.age BETWEEN 26 AND 35 THEN '26-35'
                        WHEN L.age BETWEEN 36 AND 45 THEN '36-45'
                        WHEN L.age BETWEEN 46 AND 60 THEN '46-60'
                        ELSE '60+' 
                    END AS age_group
                FROM dbo.Leads L
                ORDER BY age_group";

            return await DatabaseHelper.ExecuteQueryAsync(query);
        }

        public static async Task<DataTable> GetLeadsByGenderAsync()
        {
            const string query = @"
                SELECT 
                    L.lead_name, L.age, L.gender_id,
                    CASE 
                        WHEN L.gender_id = 1 THEN 'Male'
                        WHEN L.gender_id = 2 THEN 'Female'
                        ELSE 'Other'
                    END AS gender,
                    CASE 
                        WHEN L.age BETWEEN 18 AND 25 THEN '18-25'
                        WHEN L.age BETWEEN 26 AND 35 THEN '26-35'
                        WHEN L.age BETWEEN 36 AND 45 THEN '36-45'
                        WHEN L.age BETWEEN 46 AND 60 THEN '46-60'
                        ELSE '60+' 
                    END AS age_group
                FROM dbo.Leads L
                ORDER BY gender, age_group";

            return await DatabaseHelper.ExecuteQueryAsync(query);
        }

        public static async Task<DataTable> GetLeadsByStatusAsync()
        {
            const string query = @"
                SELECT 
                    L.lead_name, LSt.leadstatus_name, LSt.leadstatus_id
                FROM dbo.Leads L
                JOIN dbo.LeadStatus LSt ON L.leadstatus_id = LSt.leadstatus_id
                WHERE LSt.leadstatus_id IN (301, 302, 303, 304, 305)
                ORDER BY LSt.leadstatus_id";

            return await DatabaseHelper.ExecuteQueryAsync(query);
        }
    }
}
