
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace LibraryAuth
{
    public class FileManager
    {
        private static string FilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "books.json");

        public static List<Book> LoadBooks()
        {
            if (!File.Exists(FilePath))
            {
                return null;
            }

            using (StreamReader reader = new StreamReader(FilePath))
            {
                string json = reader.ReadToEnd();

                return JsonSerializer.Deserialize<List<Book>>(json);
            }
        }

        public static void SaveBooks(List<Book> books)
        {
            string json = JsonSerializer.Serialize(
                books,
                new JsonSerializerOptions { WriteIndented = true });

            using (StreamWriter writer = new StreamWriter(FilePath, false))
            {
                writer.Write(json);
            }
        }
    }
}
