/*using Miembros;
class Program
{
    public static void Main(string[] args)
    {
        Console.Clear();
        Password pass1 = new(10);
        Console.WriteLine(pass1.esFuerte() ? "Contraseña fuerte" :
       "Contraseña débil");
    }
}*/
using Miembros;
class Program
{
    public static void Main(string[] args)
    {
        Console.Clear();
        Password pass1 = new(10); /*Password("AB12345ñ");*/
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(pass1.esFuerte() ? "Contraseña fuerte" :
       "Tu contraseña es débil Sasuke");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Contraseña aleatoria sugerida: {pass1.generarPassword()}");
        Console.ResetColor();
    }
}