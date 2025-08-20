namespace Miembros;

public class Password
{
    private int longitud;

    public int Longitud
    {
        get => longitud;
        set => longitud = value;
    }
    private string pass;

    public string Pass
    {
        get => pass;
    }

    public Password(string pass)
    {
        this.Longitud = 8;

        if (pass.Length == 8)
        {
            this.pass = pass;
        }

        else
        {
            throw new Exception("Error, la longitud de la contraseña es mayor a 8");
        }
    }

    public Password(int longitud)
    {
        this.Longitud = longitud;
        this.pass = generarPassword();
    }

    public string generarPassword()
    {
        Random rand = new Random();
        List<char> caracteres = new List<char>();

        // Agregar 2 mayúsculas
        for (int i = 0; i < 2; i++)
        {
            caracteres.Add(generarMayuscula()[0]);
        }
        // Agregar 1 minúscula
        caracteres.Add(generarMinuscula()[0]);
        // Agregar 5 números
        for (int i = 0; i < 5; i++)
        {
            caracteres.Add(generarNumero().ToString()[0]);
        }

        /*Aqui lo que sucede es que se generaran caracteres si la longitud es mas de 8 y seguira las reglas establecidas para pasar la verificacion de numero de caracteres en mayusculas y minusculas y los numeros*/
        for (int i = caracteres.Count; i < this.Longitud; i++)
        {
            int tipo = rand.Next(3);
            switch (tipo)
            {
                case 0: caracteres.Add(generarMayuscula()[0]); break;
                case 1: caracteres.Add(generarMinuscula()[0]); break;
                case 2: caracteres.Add(generarNumero().ToString()[0]); break;
            }
        }

        /*Con esta funcion LINQ que ordena las letras y numeros contenidos en las List vacias para que las letras y numeros generados aleatoriamente y los agrega a sus respecivas List para despues desordenar los caracteres*/
        caracteres = caracteres.OrderBy(x => rand.Next()).ToList();

        return new string(caracteres.ToArray());
    }
    

    private string generarMayuscula()
    {
        Random rand = new Random();
        int numero = rand.Next(26);
        char letra = (char)(((int)'A') + numero);
        return char.ToString(letra);
    }

    private string generarMinuscula()
    {
        Random rand = new Random();
        int numero = rand.Next(26);
        char letra = (char)(((int)'a') + numero);
        return char.ToString(letra);
    }

    private int generarNumero()
    {
        Random rand = new Random();
        int numero = rand.Next(9);
        return numero;
    }

    public bool esFuerte()
    {
        int mayusculas = 0, minusculas = 0, numeros = 0;
        for (int i = 0; i < pass.Length; i++)
        {
            if (Char.IsUpper(pass, i))
            {
                mayusculas++;
            }

            if (Char.IsLower(pass, i))
            {
                minusculas++;
            }

            if (Char.IsNumber(pass, i))
            {
                numeros++;
            }
        }
        if (mayusculas >= 2 && minusculas >= 1 && numeros >= 5)
        {
            return true;
        }

        return false;
    }
}
