using System;

class Program
{
    static void Main()
    {
        string kata = "malam";
        string balik = new string(kata.ToCharArray().Reverse().ToArray());
        
        Console.WriteLine($"Kata: {kata}");
        Console.WriteLine($"Balik: {balik}");
        Console.WriteLine($"Palindrom? {kata.ToLower() == balik.ToLower()}");
    }
}


