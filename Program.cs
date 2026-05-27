using System;
using Microsoft.Data.Sqlite;

class Program
{
    static string connection = "Data Source=shop.db";

    static void Main()
    {
        CreateTables();

        while (true)
        {
            Console.WriteLine("1 - Добавить категорию");
            Console.WriteLine("2 - Показать категории");
            Console.WriteLine("3 - Добавить товар");
            Console.WriteLine("4 - Показать товары");
            Console.WriteLine("5 - Обновить товар");
            Console.WriteLine("6 - Удалить товар");
            Console.WriteLine("0 - Выход");

            string choice = Console.ReadLine();

            if (choice == "1") AddCategory();
            else if (choice == "2") ShowCategories();
            else if (choice == "3") AddProduct();
            else if (choice == "4") ShowProducts();
            else if (choice == "5") UpdateProduct();
            else if (choice == "6") DeleteProduct();
            else if (choice == "0") break;
        }
    }

    static void CreateTables()
    {
        using var con = new SqliteConnection(connection);
        con.Open();

        string sql = @"
        CREATE TABLE IF NOT EXISTS Categories (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT
        );

        CREATE TABLE IF NOT EXISTS Products (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT,
            Price REAL,
            CategoryId INTEGER,
            FOREIGN KEY(CategoryId) REFERENCES Categories(Id)
        );

        CREATE TABLE IF NOT EXISTS Orders (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            ProductId INTEGER,
            Count INTEGER,
            FOREIGN KEY(ProductId) REFERENCES Products(Id)
        );";

        var cmd = new SqliteCommand(sql, con);
        cmd.ExecuteNonQuery();
    }

    static void AddCategory()
    {
        Console.Write("Название категории: ");
        string name = Console.ReadLine();

        using var con = new SqliteConnection(connection);
        con.Open();

        var cmd = new SqliteCommand("INSERT INTO Categories (Name) VALUES (@name)", con);
        cmd.Parameters.AddWithValue("@name", name);
        cmd.ExecuteNonQuery();
    }

    static void ShowCategories()
    {
        using var con = new SqliteConnection(connection);
        con.Open();

        var cmd = new SqliteCommand("SELECT * FROM Categories", con);
        var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine(reader["Id"] + " " + reader["Name"]);
        }
    }

    static void AddProduct()
    {
        Console.Write("Название товара: ");
        string name = Console.ReadLine();

        Console.Write("Цена: ");
        double price = double.Parse(Console.ReadLine());

        Console.Write("Id категории: ");
        int categoryId = int.Parse(Console.ReadLine());

        using var con = new SqliteConnection(connection);
        con.Open();

        var cmd = new SqliteCommand(
            "INSERT INTO Products (Name, Price, CategoryId) VALUES (@name, @price, @categoryId)", con);

        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@price", price);
        cmd.Parameters.AddWithValue("@categoryId", categoryId);

        cmd.ExecuteNonQuery();
    }

    static void ShowProducts()
    {
        using var con = new SqliteConnection(connection);
        con.Open();

        string sql = @"
        SELECT Products.Id, Products.Name, Products.Price, Categories.Name AS CategoryName
        FROM Products
        LEFT JOIN Categories ON Products.CategoryId = Categories.Id";

        var cmd = new SqliteCommand(sql, con);
        var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            Console.WriteLine(
                reader["Id"] + " " +
                reader["Name"] + " " +
                reader["Price"] + " руб. Категория: " +
                reader["CategoryName"]);
        }
    }

    static void UpdateProduct()
    {
        Console.Write("Id товара: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Новое название: ");
        string name = Console.ReadLine();

        Console.Write("Новая цена: ");
        double price = double.Parse(Console.ReadLine());

        using var con = new SqliteConnection(connection);
        con.Open();

        var cmd = new SqliteCommand(
            "UPDATE Products SET Name = @name, Price = @price WHERE Id = @id", con);

        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@price", price);
        cmd.Parameters.AddWithValue("@id", id);

        cmd.ExecuteNonQuery();
    }

    static void DeleteProduct()
    {
        Console.Write("Id товара: ");
        int id = int.Parse(Console.ReadLine());

        using var con = new SqliteConnection(connection);
        con.Open();

        var cmd = new SqliteCommand("DELETE FROM Products WHERE Id = @id", con);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
    }
}