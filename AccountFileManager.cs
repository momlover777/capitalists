
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace LibraryAuth
{
    public class AccountData
    {
        public string Login { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public string DepartmentName { get; set; }
    }

    public class AccountFileManager
    {
        private static string FilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "accounts.json");

        public static List<User> LoadUsers()
        {
            if (!File.Exists(FilePath))
            {
                return new List<User>();
            }

            using (StreamReader reader = new StreamReader(FilePath))
            {
                string json = reader.ReadToEnd();

                List<AccountData> data =
                    JsonSerializer.Deserialize<List<AccountData>>(json);

                List<User> users = new List<User>();

                if (data == null)
                {
                    return users;
                }

                foreach (AccountData item in data)
                {
                    if (item.Role == "Employee")
                    {
                        Department department =
                            new Department(item.DepartmentName);

                        users.Add(new Employee(
                            item.Login,
                            item.Password,
                            item.FullName,
                            department));
                    }
                    else
                    {
                        users.Add(new Client(
                            item.Login,
                            item.Password,
                            item.FullName));
                    }
                }

                return users;
            }
        }

        public static void SaveUsers(List<User> users)
        {
            List<AccountData> data = new List<AccountData>();

            foreach (User user in users)
            {
                AccountData item = new AccountData();

                item.Login = user.Login;
                item.Password = user.GetPassword();
                item.FullName = user.FullName;

                if (user is Employee employee)
                {
                    item.Role = "Employee";
                    item.DepartmentName = employee.Department.Name;
                }
                else
                {
                    item.Role = "Client";
                    item.DepartmentName = "";
                }

                data.Add(item);
            }

            string json = JsonSerializer.Serialize(
                data,
                new JsonSerializerOptions { WriteIndented = true });

            using (StreamWriter writer = new StreamWriter(FilePath, false))
            {
                writer.Write(json);
            }
        }

        public static bool LoginExists(List<User> users, string login)
        {
            return users.Any(user =>
                user.Login.Equals(login, StringComparison.OrdinalIgnoreCase));
        }
    }
}
