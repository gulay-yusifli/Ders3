using System;
using System.Linq;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n1. Sign Up");
            Console.WriteLine("2. Sign In");
            Console.WriteLine("3. Exit");
            Console.Write("Select option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    SignUp();
                    break;
                case "2":
                    SignIn();
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    static void SignUp()
    {
        using var context = new AppDbContext();

        Console.Write("UserName: ");
        string username = Console.ReadLine();

        if (context.Users.Any(u => u.UserName == username))
        {
            Console.WriteLine("Username already exists.");
            return;
        }

        Console.Write("Password: ");
        string password = Console.ReadLine();

        Console.Write("First Name: ");
        string firstName = Console.ReadLine();

        Console.Write("Last Name: ");
        string lastName = Console.ReadLine();

        Console.Write("Age: ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Gender (M/F): ");
        bool gender = Console.ReadLine().ToUpper() == "M";

        var user = new Users
        {
            UserName = username,
            Password = password,
            FirstName = firstName,
            LastName = lastName,
            Age = age,
            Gender = gender
        };

        context.Users.Add(user);
        context.SaveChanges();

        Console.WriteLine("User registered successfully.");
    }

    static void SignIn()
    {
        using var context = new AppDbContext();

        Console.Write("UserName: ");
        string username = Console.ReadLine();

        Console.Write("Password: ");
        string password = Console.ReadLine();

        var user = context.Users
            .FirstOrDefault(u => u.UserName == username && u.Password == password);

        if (user == null)
        {
            Console.WriteLine("Invalid username or password.");
            return;
        }

        Console.WriteLine($"Welcome, {user.FirstName} {user.LastName}!");
    }
}

