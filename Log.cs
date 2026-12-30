using System;
using System.IO;
using System.Text.Json;

// 1.
class Fraction
{
    public int Numerator { get; set; }
    public int Denominator { get; set; }

    public Fraction() { }

    public Fraction(int numerator, int denominator)
    {
        Numerator = numerator;
        Denominator = denominator;
    }

    public void Print()
    {
        Console.WriteLine($"{Numerator}/{Denominator}");
    }
}

// 2.
class Magazine
{
    public string Name { get; set; }
    public string Publisher { get; set; }
    public DateTime ReleaseDate { get; set; }
    public int Pages { get; set; }

    public List<Article> Articles { get; set; } = new List<Article>();

    public void Input()
    {
        Console.Write("Magazine name: ");
        Name = Console.ReadLine();

        Console.Write("Publisher: ");
        Publisher = Console.ReadLine();

        Console.Write("Release date (dd.mm.yyyy): ");
        ReleaseDate = DateTime.Parse(Console.ReadLine());

        Console.Write("Number of pages: ");
        Pages = Convert.ToInt32(Console.ReadLine());

        Console.Write("Number of articles: ");
        int count = Convert.ToInt32(Console.ReadLine());
    }

    public void Print()
    {
        Console.WriteLine("\nMagazine information:");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Publisher: {Publisher}");
        Console.WriteLine($"Release Date: {ReleaseDate.ToShortDateString()}");
        Console.WriteLine($"Number of Pages: {Pages}");
        Console.WriteLine("\nArticles List:");
        foreach (Article article in Articles)
        {
            Console.WriteLine("\n--------------------");
            article.Print();
        }
    }
}

// 3.
class Article
{
    public string Title { get; set; }
    public int Characters { get; set; }
    public string Announcement { get; set; }

    public void Input()
    {
        Console.Write("Article title: ");
        Title = Console.ReadLine();

        Console.Write("Number of characters: ");
        Characters = Convert.ToInt32(Console.ReadLine());

        Console.Write("Article announcement: ");
        Announcement = Console.ReadLine();
    }

    public void Print()
    {
        Console.WriteLine($"Title: {Title}");
        Console.WriteLine($"Number of Characters: {Characters}");
        Console.WriteLine($"Announcement: {Announcement}");
    }
}

class Program
{
    static void Main()
    {
        // Task 1
        Fraction[] fractions = new Fraction[0];
        string fileName = "fractions.json";

        while (true)
        {
            Console.WriteLine("\n1. Enter array of fractions");
            Console.WriteLine("2. Display array of fractions");
            Console.WriteLine("3. Save array to file");
            Console.WriteLine("4. Load array from file");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an action: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.Write("Quantity of fractions: ");
                    int n = Convert.ToInt32(Console.ReadLine());

                    fractions = new Fraction[n];

                    for (int i = 0; i < n; i++)
                    {
                        Console.WriteLine($"Fraction №{i + 1}");

                        Console.Write("Numerator: ");
                        int numerator = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Denominator: ");
                        int denominator = Convert.ToInt32(Console.ReadLine());

                        while (denominator == 0)
                        {
                            Console.Write("Denominator cannot be 0. Please re-enter: ");
                            denominator = Convert.ToInt32(Console.ReadLine());
                        }

                        fractions[i] = new Fraction(numerator, denominator);
                    }
                    break;

                case 2:
                    foreach (Fraction f in fractions)
                    {
                        f.Print();
                    }
                    break;

                case 3:
                    string json = JsonSerializer.Serialize(
                        fractions,
                        new JsonSerializerOptions { WriteIndented = true }
                    );

                    File.WriteAllText(fileName, json);

                    Console.WriteLine("Array saved");
                    break;

                case 4:
                    if (File.Exists(fileName))
                    {
                        string data = File.ReadAllText(fileName);

                        fractions = JsonSerializer.Deserialize<Fraction[]>(data);

                        Console.WriteLine("Array loaded");
                    }
                    else
                    {
                        Console.WriteLine("File not found!");
                    }
                    break;

                case 0:
                    return;

                default:
                    Console.WriteLine("Wrong choice!");
                    break;
            }

            // Tasks 2-4
            Magazine[] magazines = new Magazine[0];
            string fileName = "magazines.json";

            while (true)
            {
                Console.WriteLine("\n===== MENU =====");
                Console.WriteLine("1. Create array of magazines");
                Console.WriteLine("2. Display all magazines");
                Console.WriteLine("3. Save array to file");
                Console.WriteLine("4. Load array from file");
                Console.WriteLine("0. Exit");

                Console.Write("Your choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Number of magazines: ");
                        int count = Convert.ToInt32(Console.ReadLine());

                        magazines = new Magazine[count];

                        for (int i = 0; i < count; i++)
                        {
                            Console.WriteLine($"\n===== MAGAZINE №{i + 1} =====");

                            magazines[i] = new Magazine();
                            magazines[i].Input();
                        }

                        break;

                    case 2:
                        if (magazines.Length == 0)
                        {
                            Console.WriteLine("Array of magazines is empty");
                        }
                        else
                        {
                            foreach (Magazine magazine in magazines)
                            {
                                magazine.Print();
                            }
                        }

                        break;

                    case 3:
                        string json = JsonSerializer.Serialize(
                            magazines,
                            new JsonSerializerOptions { WriteIndented = true }
                        );

                        File.WriteAllText(fileName, json);

                        Console.WriteLine("Array of magazines saved");
                        break;

                    case 4:
                        if (File.Exists(fileName))
                        {
                            string data = File.ReadAllText(fileName);

                            magazines = JsonSerializer.Deserialize<Magazine[]>(data);

                            Console.WriteLine("Array of magazines loaded");
                        }
                        else
                        {
                            Console.WriteLine("File not found!");
                        }

                        break;

                    case 0:
                        return;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }
    }
}
