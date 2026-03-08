using System;

class Program
{
    static void Main()
    {
        int n;

        Console.Write("Ingrese el tamaño de la matriz (número impar): ");
        n = int.Parse(Console.ReadLine()!);

        while (n % 2 == 0)
        {
            Console.Write("Por favor ingrese un número impar: ");
            n = int.Parse(Console.ReadLine()!);
        }

        int[,] matrix = new int[n, n];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                matrix[i, j] = 2 * i + j;
            }
        }

        Console.WriteLine("\nMATRIZ COMPLETA");

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write(matrix[i, j] + "\t");
            }
            Console.WriteLine();
        }

        Console.WriteLine("\nRELOJ DE ARENA");

        int mid = n / 2;

        for (int i = 0; i < n; i++)
        {
            int start = (i <= mid) ? i : n - i - 1;
            int end = (i <= mid) ? n - i - 1 : i;
            int spaces = start;

            for (int s = 0; s < spaces; s++)
                Console.Write("\t");

            for (int j = start; j <= end; j++)
                Console.Write(matrix[i, j] + "\t");

            Console.WriteLine();
        }
    }
}