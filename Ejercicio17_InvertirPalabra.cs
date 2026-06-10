using System;

// ==================== EJERCICIO 17 ====================
class Ejercicio17
{
    static void Main()
    {
        string texto = "hola";

        for (int i = texto.Length - 1; i >= 0; i--)
        {
            Console.Write(texto[i]);
        }
    }
}