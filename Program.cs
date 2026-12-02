using System;

class Program
{
    enum Days
    {
        Понедельник = 1,
        Вторник = 2,
        Среда = 3,
        Четверг = 4,
        Пятница = 5,
        Суббота = 6,
        Воскресенье = 7
    }

    static void Main(string[] args)
    {
        Console.Write("Введите номер дня недели (1-7): ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (number >= 1 && number <= 7)
        {
            Days day = (Days)number;
            Console.WriteLine("День недели: " + day);
        }
        else
        {
            Console.WriteLine("Неверный номер дня недели!");
        }
    }
}