using System;

// ==================== EJERCICIO 16 ====================
class Ejercicio16
{
    static void Main()
    {
        string palabra = "programacion";
        int contador = 0;

        foreach (char letra in palabra)
        {
            if ("aeiou".Contains(letra))
                contador++;
        }

        Console.WriteLine(contador);
    }
}