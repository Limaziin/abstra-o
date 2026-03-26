using System;
using System.Globalization;

// ABSTRAÇÃO
abstract class Entrega
{
    public string Remetente;
    public DateTime Data;
    public double Peso;

    public Entrega(string remetente, DateTime data, double peso)
    {
        Remetente = remetente;
        Data = data;
        Peso = peso;
    }

    public abstract string Tipo();
    public abstract double Coeficiente();

    public double CalcularFrete(double distancia)
    {
        return (distancia * 10 + Peso / 10.0) / Coeficiente();
    }

    public string GerarCodigo()
    {
        string nome = Remetente.Replace(" ", "").ToUpper();
        string prefixo = nome.Length >= 3 ? nome.Substring(0, 3) : nome;
        return $"{prefixo}-{Data:yyyyMMdd}-{Peso:0}";
    }
}

// HERANÇA
class Eco : Entrega
{
    public Eco(string r, DateTime d, double p) : base(r, d, p) { }
    public override string Tipo() => "ECO";
    public override double Coeficiente() => 5;
}

class Normal : Entrega
{
    public Normal(string r, DateTime d, double p) : base(r, d, p) { }
    public override string Tipo() => "Normal";
    public override double Coeficiente() => 2;
}

class Expressa : Entrega
{
    public Expressa(string r, DateTime d, double p) : base(r, d, p) { }
    public override string Tipo() => "Expressa";
    public override double Coeficiente() => 1;
}

class Prioritaria : Entrega
{
    public Prioritaria(string r, DateTime d, double p) : base(r, d, p) { }
    public override string Tipo() => "Prioritária";
    public override double Coeficiente() => 0.5;
}

class Program
{
    static void Main()
    {
        Console.Write("Remetente: ");
        string nome = Console.ReadLine();

        Console.Write("Data (dd/MM/yyyy): ");
        if (!DateTime.TryParseExact(Console.ReadLine(), "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime data))
        {
            Console.WriteLine("Data inválida!");
            return;
        }

        Console.Write("Peso (g): ");
        if (!double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out double peso))
        {
            Console.WriteLine("Peso inválido!");
            return;
        }

        Console.Write("Distância (km): ");
        if (!double.TryParse(Console.ReadLine(), NumberStyles.Any, CultureInfo.InvariantCulture, out double distancia))
        {
            Console.WriteLine("Distância inválida!");
            return;
        }

        Console.WriteLine("\n1 - ECO\n2 - Normal\n3 - Expressa\n4 - Prioritária");
        Console.Write("Escolha: ");
        if (!int.TryParse(Console.ReadLine(), out int op))
        {
            Console.WriteLine("Opção inválida!");
            return;
        }

        Entrega e = op switch
        {
            1 => new Eco(nome, data, peso),
            2 => new Normal(nome, data, peso),
            3 => new Expressa(nome, data, peso),
            4 => new Prioritaria(nome, data, peso),
            _ => null
        };

        if (e == null)
        {
            Console.WriteLine("Tipo de entrega inválido!");
            return;
        }

        Console.WriteLine("\n--- RESULTADO ---");
        Console.WriteLine($"Código: {e.GerarCodigo()}");
        Console.WriteLine($"Tipo: {e.Tipo()}");
        Console.WriteLine($"Frete: R$ {e.CalcularFrete(distancia):F2}");
    }
}