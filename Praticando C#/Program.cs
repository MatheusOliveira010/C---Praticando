using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("-----------------------");
        Console.WriteLine("-- Calculadora em C# --");
        Console.WriteLine("-----------------------");

        Console.WriteLine();

        Console.WriteLine("O que você deseja : ");
        Console.WriteLine(" + (Somar)");
        Console.WriteLine(" - (Subtrair)");
        Console.WriteLine(" / (Dividir)");
        Console.WriteLine(" * (Multiplicar)");

        Console.WriteLine();

        Console.Write("Digite o código da operação: ");
        string opcao = Console.ReadLine();

        Console.Write("Insira o 1º número: ");
        double num1 = double.Parse(Console.ReadLine());
        Console.Write("Insira o 2º número: ");
        double num2 = double.Parse(Console.ReadLine());

        double resultado = 0;

        switch (opcao) {
            case "+" :
                resultado = num1 + num2;
                break;
            case "-" :
                resultado = num1 - num2;
                break;
            case "/" :
                if (num2 != 0) 
                   resultado = num1 / num2;
                else
                    Console.WriteLine("Erro: divisão por zero não permitida!");
                break;
            case "*":
                resultado = num1 * num2;
                break;
            default:
                Console.WriteLine("Opção inválida!");
                break;
        }

        Console.WriteLine("O resultado é: "+resultado);
    }
}
