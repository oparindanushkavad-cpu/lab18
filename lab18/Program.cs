using System;

Console.WriteLine("Введите нижнее основание трапеции (целое число):");
int lowerBase = int.Parse(Console.ReadLine());

Console.WriteLine("Введите верхнее основание трапеции (целое число):");
int upperBase = int.Parse(Console.ReadLine());

double semiSum = (lowerBase + upperBase) / 2.0;

Console.WriteLine($"\nПолу-сумма оснований трапеции: {semiSum}");