using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {

        var name = "John Doe";


        string age = "22";


        bool isStudent = int.Parse(age) < 25;

        
        const double PI = 3.1416;
       


        var person = new
        {
            FirstName = "John",
            LastName = "Doe",
            Age = 22,
            Address = new
            {
                Street = "123 Main St",
                City = "Metropolis",
                Zip = "12345"
            }
        };


        string[] colors = { "Red", "Blue", "Green", "Red", "Yellow" };


        string[] words = { "apple", "banana", "cherry" };
        List<string> transformedWords = new List<string>();

        foreach (string word in words)
        {
            string reversed = "";
            for (int i = word.Length - 1; i >= 0; i--)
            {
                reversed += word[i];
            }
            transformedWords.Add(reversed.ToUpper());
        }

        Console.WriteLine("Transformed Words:");
        foreach (string w in transformedWords)
        {
            Console.WriteLine(w);
        }


        int[] numbers = { 12, 45, 67, 23, 90, 32, 11, 9, 28 };
        List<int> filteredNumbers = new List<int>();
        int count = 0;

        foreach (int num in numbers)
        {
            if (num % 2 == 0 && num > 20)
            {
                filteredNumbers.Add(num);
                count++;
            }
        }

        Console.WriteLine($"\nFound {count} numbers: [{string.Join(", ", filteredNumbers)}]");
    }
}