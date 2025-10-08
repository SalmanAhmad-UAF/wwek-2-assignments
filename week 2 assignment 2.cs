using System;
{
            Console.Write("Enter full name: ");
    string fullName = Console.ReadLine();
    Console.Write("Enter city: ");
            string city = Console.ReadLine();

            if (fullName == "" || city == "")
            {
                Console.WriteLine("Name and city cannot be empty.");
                return;
            }

            string[] parts = fullName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
    string initials = "";
    for (int i = 0; i < parts.Length; i++)
    {
        string part = parts[i];
        if (part.Length > 0)
        {
            char firstChar = part[0];
            initials += char.ToUpper(firstChar);
        }
    }
    int nameLength = fullName.Length;
            string cityUpper = city.ToUpper().Replace(" ", "_");
            string id = $"{cityUpper}_{initials}_{nameLength}";
            Console.WriteLine();
            Console.WriteLine($"Hello, {fullName} ({initials}) from {city}");
            Console.WriteLine($"Name length: {nameLength}");
            Console.WriteLine($"ID: {id}");
        }