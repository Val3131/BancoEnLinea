using System;

class Program
{
    static void Main()
    {
        var contrasena = "Admin#123";

        var hash = BCrypt.Net.BCrypt.HashPassword(contrasena);

        Console.WriteLine("Hash generado:");
        Console.WriteLine(hash);

        Console.WriteLine("Presione una tecla para salir...");
        Console.ReadKey();
    }
}
