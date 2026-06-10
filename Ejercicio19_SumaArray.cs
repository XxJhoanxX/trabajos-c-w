using System;

// ==================== EJERCICIO 19 ====================
class Ejercicio19
{
    static void Main()
    {
        int[] numeros = { 1, 2, 3, 4, 5 };

        int suma = 0;

        foreach (int n in numeros)
        {
            suma += n;
        }

        Console.WriteLine(suma);
    }
}