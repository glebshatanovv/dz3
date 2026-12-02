using System;

class Program
{
    static void Main(string[] args)
    {
        string[] toys =
        {
            "Hello Kitty",
            "Lego",
            "Barbie doll",
            "Teddy bear",
            "Hello Kitty",
            "Car",
            "Barbie doll"
        };
        int bag = 0;
        foreach (string toy in toys)
        {
            if (toy == "Hello Kitty" || toy == "Barbie doll")
            {
                bag++;
            }
        }
        Console.WriteLine("Количество кукол в сумке: " + bag);
    }
}