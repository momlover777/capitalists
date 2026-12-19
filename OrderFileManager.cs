using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace LibraryAuth
{
    public class OrderFileManager
    {
        private static string FilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "orders.json");

        public static List<BookOrder> LoadOrders()
        {
            if (!File.Exists(FilePath))
            {
                return new List<BookOrder>();
            }

            string json = File.ReadAllText(FilePath);

            List<BookOrder> orders =
                JsonSerializer.Deserialize<List<BookOrder>>(json);

            return orders ?? new List<BookOrder>();
        }

        public static void SaveOrders(List<BookOrder> orders)
        {
            string json = JsonSerializer.Serialize(
                orders,
                new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(FilePath, json);
        }
    }
}