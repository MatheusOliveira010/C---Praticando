using System;

class Program
{
    static void Main()
    {
        // Solicita o ano de nascimento
        Console.Write("Digite o ano de nascimento: ");
        int anoNascimento = int.Parse(Console.ReadLine());

        // Obtém o ano atual automaticamente
        int anoAtual = DateTime.Now.Year;

        // Calcula a idade
        int idade = anoAtual - anoNascimento;

        // Exibe o resultado
        Console.WriteLine($"Você tem {idade} anos.");
    }
}
