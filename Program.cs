using System;

namespace ContaBancaria
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("🏦 === SISTEMA BANCÁRIO === 🏦\n");

            // Criando uma conta bancária
            ContaBancaria conta = new ContaBancaria("João Silva");

            Console.WriteLine($"Titular: {conta.Titular}\n");

            // Simulando transações

            // Depósito válido
            conta.Depositar(500.00m);
            conta.ExibirSaldo();
            Console.WriteLine();

            // Tentativa de saque maior que o saldo
            Console.WriteLine("Tentativa de saque: R$ 700,00");
            conta.Sacar(700.00m);
            Console.WriteLine();

            // Saque válido
            conta.Sacar(200.00m);
            conta.ExibirSaldo();
            Console.WriteLine();

            // Tentativa de depósito inválido
            Console.WriteLine("Tentativa de depósito negativo:");
            conta.Depositar(-50.00m);
            Console.WriteLine();

            // Saldo final
            Console.WriteLine("=== SALDO FINAL ===");
            conta.ExibirSaldo();

            Console.WriteLine("\nPressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}