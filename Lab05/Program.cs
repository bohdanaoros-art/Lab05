using System;

namespace Lab05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Обчислення факторіала та таблиці факторіалів ===");
            Console.Write("Введіть ціле невід'ємне число n (від 0 до 20): ");
            string? input = Console.ReadLine();

            //перевірка коректності введення та меж [0; 20]
            if (!int.TryParse(input, out int n) || n < 0 || n > 20)
            {
                Console.WriteLine("Помилка: введіть ціле число в межах від 0 до 20.");
                return;
            }

            if (n == 0)
            {
                Console.WriteLine("Число дорівнює 0: цикл не виконується.");
            }
            else
            {
                Console.WriteLine("\n--- Спосіб 1: цикл for ---");
                long factorialFor = 1; //накопичувач добутку (початкове значення 1)

                for (int i = 1; i <= n; i++)
                {
                    factorialFor *= i;
                    Console.WriteLine($"{i,2}! = {factorialFor}");
                }
                Console.WriteLine($"Підсумок (for): {n}! = {factorialFor}");

                Console.WriteLine("\n--- Спосіб 2: цикл while ---");
                long factorialWhile = 1; //накопичувач добутку
                int k = 1;               //лічильник ітерацій

                while (k <= n)
                {
                    factorialWhile *= k;
                    Console.WriteLine($"{k,2}! = {factorialWhile}");
                    k++;
                }
                Console.WriteLine($"Підсумок (while): {n}! = {factorialWhile}");
            }


            Console.WriteLine("\n=== Рівень Б: Малювання квадрата ===");
            Console.Write("Введіть сторону квадрата (ціле число від 3 до 20): ");
            string? sideInput = Console.ReadLine();

            if (!int.TryParse(sideInput, out int side) || side < 3 || side > 20)
            {
                Console.WriteLine("Помилка: сторона квадрата має бути цілим числом від 3 до 20.");
                return;
            }

            Console.WriteLine();
            for (int i = 0; i < side; i++)
            {
                for (int j = 0; j < side; j++)
                {
                    char symbol;
                    //головна діагональ (i == j) або побічна діагональ (i + j == side - 1)
                    if (i == j || i + j == side - 1)
                    {
                        symbol = '#';
                    }
                    //межа квадрата
                    else if (i == 0 || i == side - 1 || j == 0 || j == side - 1)
                    {
                        symbol = '*';
                    }
                    //внутрішні клітинки
                    else
                    {
                        symbol = ' ';
                    }

                    Console.Write(symbol);
                }
                Console.WriteLine();
            }
        }
    }
}