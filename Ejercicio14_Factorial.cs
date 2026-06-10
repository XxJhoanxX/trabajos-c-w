using System;

// ==================== EJERCICIO 14 ====================
class Ejercicio14
{
    static void Main()
    {
        int numero = 5;
        int factorial = 1;

        for (int i = 1; i <= numero; i++)
        {
            factorial *= i;
        }

        Console.WriteLine(factorial);
    }
}