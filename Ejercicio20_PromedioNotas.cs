using System;

// ==================== EJERCICIO 20 ====================
class Ejercicio20
{
    static void Main()
    {
        int[] notas = { 4, 5, 3, 4 };

        int suma = 0;

        foreach (int nota in notas)
        {
            suma += nota;
        }

        Console.WriteLine((double)suma / notas.Length);
    }
}