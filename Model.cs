using System.Collections.Generic;

namespace LibraryAuth   
{
    public class Account
    {
        public string Login { get; set; }
        private string Password { get; set; }

        public Account(string login, string password)
        {
            Login = login;
            Password = password;
        }

        public bool CheckPassword(string password)
        {
            return Password == password;
        }

        public string GetPassword()
        {
            return Password;
        }

        public void ChangePassword(string newPassword)
        {
            Password = newPassword;
        }
    }

    public class User : Account
    {
        public string FullName { get; set; }

        public User(string login, string password, string fullName)
            : base(login, password)
        {
            FullName = fullName;
        }
    }

    public class Client : User
    {
        public Client(string login, string password, string fullName)
            : base(login, password, fullName)
        {
        }
    }

    public class Department
    {
        public string Name { get; set; }

        public Department(string name)
        {
            Name = name;
        }
    }

    public class Employee : User
    {
        public Department Department { get; set; }

        public Employee(string login, string password, string fullName, Department department)
            : base(login, password, fullName)
        {
            Department = department;
        }
    }

    public class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public int Year { get; set; }
        public int Quantity { get; set; } = 1;

        public string DisplayInfo
        {
            get
            {
                return Title + " — " + Author + " (" + Year +
                       "), экземпляров: " + Quantity;
            }
        }

        public Book()
        {
        }

        public Book(string title, string author, string genre, int year)
        {
            Title = title;
            Author = author;
            Genre = genre;
            Year = year;
            Quantity = 1;
        }
    }

    public class BookOrder
    {
        public int Id { get; set; }
        public string BookTitle { get; set; }
        public string BookAuthor { get; set; }
        public int BookYear { get; set; }
        public string ClientLogin { get; set; }
        public string ClientName { get; set; }
        public string OrderDate { get; set; }
    }

    public static class BooksStorage
    {
        public static List<Book> Items { get; set; } = new List<Book>();
    }
}