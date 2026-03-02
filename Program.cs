using System;

class Program
{
    static void MostrarMenu()
    {
        Console.WriteLine("\n=== MENU ===");
        Console.WriteLine("1 - Adicionar");
        Console.WriteLine("2 - Subtrair");
        Console.WriteLine("3 - Sair");
    }

    static int LerOpcao()
    {
        Console.Write("Digite a opção desejada: ");
        return int.Parse(Console.ReadLine());
    }

    static int Adicionar(int num1, int num2)
    {
        return num1 + num2;
    }

    static int Subtrair(int num1, int num2)
    {
        return num1 - num2;
    }

    static void Executar()
    {
        int opcao = 0;
        
        while (opcao != 3)
        {
            MostrarMenu();
            opcao = LerOpcao();
            
            if (opcao == 1 || opcao == 2)
            {
                Console.Write("Digite o primeiro número: ");
                int num1 = int.Parse(Console.ReadLine());
                Console.Write("Digite o segundo número: ");
                int num2 = int.Parse(Console.ReadLine());
                
                if (opcao == 1)
                    Console.WriteLine($"Resultado: {Adicionar(num1, num2)}");
                else
                    Console.WriteLine($"Resultado: {Subtrair(num1, num2)}");
            }
            else if (opcao == 3)
            {
                Console.WriteLine("Saindo...");
            }
            else
            {
                Console.WriteLine("Opção inválida!");
            }
        }
    }

    static void Main(string[] args)
    {
        Executar(); 
    }
}