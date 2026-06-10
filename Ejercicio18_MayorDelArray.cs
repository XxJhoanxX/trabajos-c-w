using System;

// ==================== EJERCICIO 18 ====================
class Ejercicio18
{
    static void Main()
    {
        int[] numeros = { 5, 10, 30, 8 };

        int mayor = numeros[0];

        foreach (int n in numeros)
        {
            if (n > mayor)
                mayor = n;
        }

        Console.WriteLine(mayor);
    }
}