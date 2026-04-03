using System;
using System.Collections.Generic;

class MathConstants
{
    public const double Pi = 3.1415926535;
    public static readonly double E = 2.7182818284;
}

class Book
{
    public readonly string Title;
    public string Author;
    public int Pages;

    public Book(string title, string author, int pages)
    {
        Title = title;
        Author = author;
        Pages = pages;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Название: {Title}");
        Console.WriteLine($"Автор: {(Author == null ? "Автор неизвестен" : Author)}");
        Console.WriteLine($"Страниц: {Pages}");
    }
}

class Library
{
    public const int MaxBooks = 1000;
    private Book[] _catalog;
    private string _name;

    public string Name
    {
        get => _name;
        set => _name = value;
    }

    public Library()
    {
        _catalog = new Book[MaxBooks];
    }

    public void AddBook(Book book)
    {
        for (int i = 0; i < _catalog.Length; i++)
        {
            if (_catalog[i] == null)
            {
                _catalog[i] = book;
                break;
            }
        }
    }
}

class Student
{
    public string Name { get; }
    private string _email;
    private List<int> _grades;

    public string Email
    {
        get => _email;
        set
        {
            if (value != null && !value.Contains('@'))
                return;
            _email = value;
        }
    }

    public IReadOnlyList<int> Grades => _grades;

    public Student(string name)
    {
        if (string.IsNullOrEmpty(name))
            throw new ArgumentNullException(nameof(name), "Имя не может быть null или пустым");
        Name = name;
        _grades = new List<int>();
    }
}

class Product
{
    public readonly int Id;
    public readonly string Name;
    public decimal Price;

    public Product(int id, string name, decimal price)
    {
        Id = id;
        Name = name;
        Price = price;
    }
}

class Customer
{
    public readonly int Id;
    public string FullName;
    public string Address;

    public Customer(int id, string fullName)
    {
        Id = id;
        FullName = fullName;
    }
}

class Order
{
    public readonly int OrderId;
    public readonly Customer Customer;
    private List<Product> _products;

    public IReadOnlyList<Product> Products => _products;

    public Order(int orderId, Customer customer)
    {
        OrderId = orderId;
        Customer = customer ?? throw new ArgumentNullException(nameof(customer));
        _products = new List<Product>();
    }

    public void AddProduct(Product p)
    {
        _products.Add(p);
    }

    public decimal TotalPrice
    {
        get
        {
            decimal total = 0;
            foreach (var p in _products)
                total += p.Price;
            return total;
        }
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задача 1: Математические константы ===");
        Console.WriteLine($"Pi = {MathConstants.Pi}");
        Console.WriteLine($"E = {MathConstants.E}");

        Console.WriteLine("\n=== Задача 2-3: Книга ===");
        var book1 = new Book("Война и мир", "Толстой", 1200);
        var book2 = new Book("Анонимная книга", null, 300);
        book1.PrintInfo();
        Console.WriteLine();
        book2.PrintInfo();

        Console.WriteLine("\n=== Задача 4: Библиотека ===");
        var lib = new Library();
        lib.Name = "Городская библиотека";
        lib.AddBook(book1);
        lib.AddBook(book2);
        Console.WriteLine($"Библиотека: {lib.Name}");
        Console.WriteLine($"Максимум книг: {Library.MaxBooks}");

        Console.WriteLine("\n=== Задача 5: Студент ===");
        var student = new Student("Петр Иванов");
        student.Email = "petrivanov@mail.ru";
        Console.WriteLine($"Студент: {student.Name}, Email: {student.Email}");
        student.Email = "invalid-email";
        Console.WriteLine($"Email после попытки присвоить невалидный: {student.Email}");

        Console.WriteLine("\n=== Задача 6: Магазин ===");
        var product1 = new Product(1, "Ноутбук", 50000m);
        var product2 = new Product(2, "Мышь", 1000m);
        var customer = new Customer(101, "Иван Петров");
        customer.Address = "Москва, ул. Ленина, 1";

        var order = new Order(1001, customer);
        order.AddProduct(product1);
        order.AddProduct(product2);

        Console.WriteLine($"Заказ #{order.OrderId}");
        Console.WriteLine($"Клиент: {order.Customer.FullName}, Адрес: {order.Customer.Address}");
        Console.WriteLine($"Товаров в заказе: {order.Products.Count}");
        Console.WriteLine($"Общая сумма: {order.TotalPrice} руб.");
    }
}