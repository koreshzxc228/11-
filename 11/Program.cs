using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("Практическая работа №11 - Программирование рекурсий");

        DemonstrateMethods();
    }

    static void DemonstrateMethods()
    {
        Console.WriteLine("1. ВЫЧИСЛЕНИЕ ФАКТОРИАЛА:");
        int[] factorialTests = { 0, 1, 5, 7, 10 };
        foreach (int n in factorialTests)
        {
            try
            {
                long result = Factorial(n);
                Console.WriteLine($"Факториал {n}! = {result}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        Console.WriteLine("\n2. ВЫЧИСЛЕНИЕ ЧИСЕЛ ФИБОНАЧЧИ:");
        int[] fibonacciTests = { 0, 1, 5, 10, };
        foreach (int n in fibonacciTests)
        {
            try
            {
                long result = Fibonacci(n);
                Console.WriteLine($"F({n}) = {result}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        Console.Write("\nПервые 16 чисел Фибоначчи: ");
        for (int i = 0; i <= 15; i++)
        {
            Console.Write($"{Fibonacci(i)} ");
        }
        Console.WriteLine();


        Console.WriteLine("\n3. ПОИСК МАКСИМАЛЬНОГО ЗНАЧЕНИЯ:");

        int[] array1 = { 3, 7, 2, 9, 1, 8, 5 };
        int[] array2 = { -5, -2, -10, -1, -8 };
        int[] array3 = { 42 };
        int[] array4 = { 10, 20, 30, 40, 50, 40, 30, 20, 10 };

        TestFindMax("Массив 1", array1);
        TestFindMax("Массив 2", array2);
        TestFindMax("Массив 3", array3);
        TestFindMax("Массив 4", array4);

        DemonstrateCalculationProcess();
    }

    static long Factorial(int n)
    {
        if (n < 0)
            throw new ArgumentException("Факториал отрицательного числа не определен");

        if (n > 20)
            throw new ArgumentException("Слишком большое число для типа long");

        if (n == 0 || n == 1)
            return 1;

        return n * Factorial(n - 1);
    }

    static long Fibonacci(int n)
    {
        if (n < 0)
            throw new ArgumentException("Число Фибоначчи для отрицательного индекса не определено");

        if (n > 40)
            throw new ArgumentException("Слишком большое число для рекурсивного вычисления");

        if (n == 0)
            return 0;
        if (n == 1)
            return 1;

        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    static int FindMax(int[] array, int index = 0)
    {
        if (array == null || array.Length == 0)
            throw new ArgumentException("Массив не может быть пустым или null");

        if (index < 0 || index >= array.Length)
            throw new ArgumentException("Индекс выходит за границы массива");

        if (index == array.Length - 1)
            return array[index];

        int current = array[index];
        int maxOfRest = FindMax(array, index + 1);

        return Math.Max(current, maxOfRest);
    }

    static void TestFindMax(string testName, int[] array)
    {
        try
        {
            int max = FindMax(array);
            Console.WriteLine($"{testName}: [{string.Join(", ", array)}]");
            Console.WriteLine($"Максимальное значение: {max}\n");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"{testName}: Ошибка - {ex.Message}");
        }
    }

    static void DemonstrateCalculationProcess()
    {
        Console.WriteLine("\nДЕМОНСТРАЦИЯ ПРОЦЕССА ВЫЧИСЛЕНИЙ:");

        Console.WriteLine("\nФакториал 5:");
        Console.WriteLine("5! = 5 × 4!");
        Console.WriteLine("4! = 4 × 3!");
        Console.WriteLine("3! = 3 × 2!");
        Console.WriteLine("2! = 2 × 1!");
        Console.WriteLine("1! = 1");
        Console.WriteLine("Возврат: 2! = 2 × 1 = 2");
        Console.WriteLine("Возврат: 3! = 3 × 2 = 6");
        Console.WriteLine("Возврат: 4! = 4 × 6 = 24");
        Console.WriteLine("Возврат: 5! = 5 × 24 = 120");

        Console.WriteLine("\nЧисло Фибоначчи F(5):");
        Console.WriteLine("F(5) = F(4) + F(3)");
        Console.WriteLine("F(4) = F(3) + F(2)");
        Console.WriteLine("F(3) = F(2) + F(1)");
        Console.WriteLine("F(2) = F(1) + F(0)");
        Console.WriteLine("F(1) = 1, F(0) = 0");
        Console.WriteLine("Возврат: F(2) = 1 + 0 = 1");
        Console.WriteLine("Возврат: F(3) = 1 + 1 = 2");
        Console.WriteLine("Возврат: F(4) = 2 + 1 = 3");
        Console.WriteLine("Возврат: F(5) = 3 + 2 = 5");

        Console.WriteLine("\nПоиск максимума в [3, 7, 2, 9]:");
        Console.WriteLine("FindMax([3,7,2,9], 0)");
        Console.WriteLine("  maxOfRest = FindMax([7,2,9], 1)");
        Console.WriteLine("    maxOfRest = FindMax([2,9], 2)");
        Console.WriteLine("      maxOfRest = FindMax([9], 3) → возврат 9");
        Console.WriteLine("    возврат max(2, 9) = 9");
        Console.WriteLine("  возврат max(7, 9) = 9");
        Console.WriteLine("возврат max(3, 9) = 9");
    }
}