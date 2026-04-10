using prKol_ind1_taztdinova_v6;

using System;
using System.Collections.Generic;
using System.Linq;

internal class Program
{
    private static void Main(string[] args)
    {
        try
        {
            Console.Write("Введите выражение: ");
            string infix = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(infix))
            {
                Console.WriteLine("Пустая строка!");
                Console.ReadKey();
                return;
            }

            InfixToPrefixConverter converter = new InfixToPrefixConverter();

            string prefix = converter.Convert(infix);

            Console.WriteLine($"Инфикс:  {infix}");
            Console.WriteLine($"Префикс: {prefix}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.ReadKey();

    }
}