using System;
class Program
{
    static void Main(string[] args)
    {
        int[] numbers = new int[10];
        for (int i = 0; i < 10; i++)
        {
            Console.Write("Введите число: ");
            numbers[i] = Convert.ToInt32(Console.ReadLine());
        }
        bool ordered = true;
        for (int i = 1; i < 10; i++)
        {
            if (numbers[i] <= numbers[i - 1])
            {
                ordered = false;
                Console.WriteLine("Последовательность не упорядочена.");
                Console.WriteLine("Порядковый номер первого числа, нарушающего последовательность: " + (i + 1));

                break;
            }
        }
        if (ordered)
        {
            Console.WriteLine("Последовательность упорядочена по возрастанию.");
        }
    }
}