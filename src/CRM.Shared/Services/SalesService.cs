using System.Data;

namespace CRM_uygulamas.Services
{
    public static class SalesService
    {
        public static async Task<DataTable> GetSalesByGenderAsync()
        {
            const string query = @"
                SELECT gender_id, SUM(amount) AS TotalSales
                FROM Customer_Table mv
                JOIN Sales_Table mus ON mv.customer_id = mus.customer_id
                GROUP BY gender_id";

            return await DatabaseHelper.ExecuteQueryAsync(query);
        }

        public static async Task<DataTable> GetMonthlySalesAsync()
        {
            const string query = @"
                SELECT 
                    YEAR(purchase_date) AS Year,
                    MONTH(purchase_date) AS Month,
                    SUM(amount) AS TotalSales
                FROM Sales_Table
                GROUP BY YEAR(purchase_date), MONTH(purchase_date)
                ORDER BY Year DESC, Month DESC";

            return await DatabaseHelper.ExecuteQueryAsync(query);
        }

        public static async Task<DataTable> GetSalesByAgeRangeAsync()
        {
            const string query = @"
                SELECT 
                    CASE 
                        WHEN mv.age BETWEEN 18 AND 25 THEN '18-25'
                        WHEN mv.age BETWEEN 26 AND 35 THEN '26-35'
                        WHEN mv.age BETWEEN 36 AND 45 THEN '36-45'
                        WHEN mv.age BETWEEN 46 AND 55 THEN '46-55'
                        ELSE '56+' 
                    END AS AgeRange,
                    SUM(mus.amount) AS TotalSales
                FROM Customer_Table mv
                JOIN Sales_Table mus ON mv.customer_id = mus.customer_id
                GROUP BY 
                    CASE 
                        WHEN mv.age BETWEEN 18 AND 25 THEN '18-25'
                        WHEN mv.age BETWEEN 26 AND 35 THEN '26-35'
                        WHEN mv.age BETWEEN 36 AND 45 THEN '36-45'
                        WHEN mv.age BETWEEN 46 AND 55 THEN '46-55'
                        ELSE '56+' 
                    END
                ORDER BY AgeRange";

            return await DatabaseHelper.ExecuteQueryAsync(query);
        }

        public static async Task<DataTable> GetCustomerHobbiesAsync()
        {
            const string query = @"
                SELECT H.hobby_name, COUNT(C.customer_id) AS PersonCount
                FROM Hobby_Table H
                LEFT JOIN Customer_Table C ON H.[hobby _id] = C.hobby_id
                GROUP BY H.hobby_name
                ORDER BY H.hobby_name";

            return await DatabaseHelper.ExecuteQueryAsync(query);
        }
    }
}
