using System;
using System.Collections.Generic;

// Classe Pessoa
public class Pessoa
{
    public string Nome { get; set; }
    public string Sobrenome { get; set; }
}

// Classe Suite
public class Suite
{
    public string TipoSuite { get; set; }
    public int Capacidade { get; set; }
    public decimal ValorDiaria { get; set; }
}

// Classe Reserva
public class Reserva
{
    public List<Pessoa> Hospedes { get; private set; } = new List<Pessoa>();
    public Suite Suite { get; private set; }
    public int DiasReservados { get; set; }

    // Método para cadastrar hóspedes
    public void CadastrarHospedes(List<Pessoa> hospedes)
    {
        Hospedes = hospedes;
    }

    // Método para cadastrar suíte
    public void CadastrarSuite(Suite suite)
    {
        Suite = suite;
    }

    // Método para obter quantidade de hóspedes
    public int ObterQuantidadeHospedes()
    {
        return Hospedes.Count;
    }

    // Método para calcular o valor total da diária
    public decimal CalcularValorDiaria()
    {
        if (Suite == null || DiasReservados <= 0)
            return 0;

        return Suite.ValorDiaria * DiasReservados;
    }
}

// Exemplo de uso
class Program
{
    static void Main()
    {
        // Criando hóspedes
        var hospede1 = new Pessoa { Nome = "Zin", Sobrenome = "Prayer" };
        var hospede2 = new Pessoa { Nome = "Ana", Sobrenome = "Silva" };

        List<Pessoa> listaHospedes = new List<Pessoa> { hospede1, hospede2 };

        // Criando suíte
        var suite = new Suite { TipoSuite = "Luxo", Capacidade = 2, ValorDiaria = 500m };

        // Criando reserva
        var reserva = new Reserva();
        reserva.CadastrarHospedes(listaHospedes);
        reserva.CadastrarSuite(suite);
        reserva.DiasReservados = 3;

        // Exibindo informações
        Console.WriteLine($"Quantidade de hóspedes: {reserva.ObterQuantidadeHospedes()}");
        Console.WriteLine($"Valor total da diária: {reserva.CalcularValorDiaria():C}");
    }
}
