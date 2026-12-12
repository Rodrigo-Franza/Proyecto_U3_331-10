using System;
//Rodrigo Franza 331-10

namespace CS8
{
    class Program
    {
        static void Main(string[] args)
        {
            int m = 8;

            int funcionR(int m, int i)
            {
                if (i == 1) { return 1; }

                else
                {
                    if (m % i == 0) { return 1 + funcionR(m, i - 1); }
                    else { return 0 + funcionR(m, i - 1); }
                }
            }

            Console.WriteLine($"Devolucion: {funcionR(m, m)}");

            // Escribir las invocaciones, devoluciones y evaluaciones para obtener la devolucion impresa.

            int a = 8, b = 9;

            int funcionS(int a, int b)
            {
                if (a == 0 && b == 0) { return 0; }
                else
                {
                    if (a > 0) { return a + funcionS(a - 1, b); }
                    else { return b + funcionS(a, b - 1); }
                }
            }

            /*
            | Invocación | Devolución | Evaluación       |
            |   (8, 9)   | 8 + (7, 9) | 8 > 0            |
            |   (7, 9)   | 7 + (6, 9) | 7 > 0            |
            |   (6, 9)   | 6 + (5, 9) | 6 > 0            |
            |   (5, 9)   | 5 + (4, 9) | 5 > 0            |
            |   (4, 9)   | 4 + (3, 9) | 4 > 0            |
            |   (3, 9)   | 3 + (2, 9) | 3 > 0            |
            |   (2, 9)   | 2 + (1, 9) | 2 > 0            |
            |   (1, 9)   | 1 + (0, 9) | 1 > 0            |
            |   (0, 9)   | 9 + (0, 8) | 0 > 0 (Falso)    |
            |   (0, 8)   | 8 + (0, 7) | 0 > 0 (Falso)    |
            |   (0, 7)   | 7 + (0, 6) | 0 > 0 (Falso)    |
            |   (0, 6)   | 6 + (0, 5) | 0 > 0 (Falso)    |
            |   (0, 5)   | 5 + (0, 4) | 0 > 0 (Falso)    |
            |   (0, 4)   | 4 + (0, 3) | 0 > 0 (Falso)    |
            |   (0, 3)   | 3 + (0, 2) | 0 > 0 (Falso)    |
            |   (0, 2)   | 2 + (0, 1) | 0 > 0 (Falso)    |
            |   (0, 1)   | 1 + (0, 0) | 0 > 0 (Falso)    |
            |   (0, 0)   | 0          | 0 == 0 && 0 == 0 |
            */

            Console.WriteLine($"Devolución de funcionS: {funcionS(a, b)}");

            //PROYECTO - Rodrigo Franza 331-10

            int numeroPerfecto(int n, int p)
            {
                if (n - 1 == 1)
                {
                    return n - 1;
                }
                else
                {
                    if (p % (n - 1) == 0)
                    {
                        return (n - 1) + numeroPerfecto(n - 1, p);
                    }
                    else
                    {
                        return (n - n) + numeroPerfecto(n - 1, p);
                    }
                }
            }

            /*
            | Invocación | Evaluación    | Devolución    |
            |   (28,28)  | 28 % 27 != 0  | 0 + (27, 28)  |
            |   (27,28)  | 28 % 26 != 0  | 0 + (26, 28)  |
            |   (26,28)  | 28 % 25 != 0  | 0 + (25, 28)  |
            |   (25,28)  | 28 % 24 != 0  | 0 + (24, 28)  |
            |   (24,28)  | 28 % 23 != 0  | 0 + (23, 28)  |
            |   (23,28)  | 28 % 22 != 0  | 0 + (22, 28)  |
            |   (22,28)  | 28 % 21 != 0  | 0 + (21, 28)  |
            |   (21,28)  | 28 % 20 != 0  | 0 + (20, 28)  |
            |   (20,28)  | 28 % 19 != 0  | 0 + (19, 28)  |
            |   (19,28)  | 28 % 18 != 0  | 0 + (18, 28)  |
            |   (18,28)  | 28 % 17 != 0  | 0 + (17, 28)  |
            |   (17,28)  | 28 % 16 != 0  | 0 + (16, 28)  |
            |   (16,28)  | 28 % 15 != 0  | 0 + (15, 28)  |
            |   (15,28)  | 28 % 14 == 0  | 14 + (14, 28) |
            |   (14,28)  | 28 % 13 != 0  | 0 + (13, 28)  |
            |   (13,28)  | 28 % 12 != 0  | 0 + (12, 28)  |
            |   (12,28)  | 28 % 11 != 0  | 0 + (11, 28)  |
            |   (11,28)  | 28 % 10 != 0  | 0 + (10, 28)  |
            |   (10,28)  | 28 % 9 != 0   | 0 + (9, 28)   |
            |   (9,28)   | 28 % 8 != 0   | 0 + (8, 28)   |
            |   (8,28)   | 28 % 7 == 0   | 7 + (7, 28)   |
            |   (7,28)   | 28 % 6 != 0   | 0 + (6, 28)   |
            |   (6,28)   | 28 % 5 != 0   | 0 + (5, 28)   |
            |   (5,28)   | 28 % 4 == 0   | 4 + (4, 28)   |
            |   (4,28)   | 28 % 3 != 0   | 0 + (3, 28)   |
            |   (3,28)   | 28 % 2 == 0   | 2 + (2, 28)   |
            |   (2,28)   | 1 == 1        | 1             |
            */

            Console.WriteLine($"Numero perfecto: {numeroPerfecto(28, 28)}");
        }



    }


}