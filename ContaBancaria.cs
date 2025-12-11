using System;

namespace ContaBancaria
{       
    public class ContaBancaria
    {
        // Atributo público - pode ser acessado diretamente
        public string Titular { get; set; }

        // Atributo privado - só pode ser acessado pelos métodos da classe
        private decimal saldo;
             
        public ContaBancaria(string titular)
        {
            Titular = titular;
            saldo = 0; // Conta inicia com saldo zero
        }

        public void Depositar(decimal valor)
        {
            // Valida se o valor é positivo
            if (valor <= 0)
            {
                Console.WriteLine("O valor do depósito deve ser positivo!");
                return;
            }

            // Adiciona o valor ao saldo
            saldo += valor;
            Console.WriteLine($"Depósito de R$ {valor:F2} realizado com sucesso!");
        }

        public void Sacar(decimal valor)
        {
            // Valida se o valor é positivo
            if (valor <= 0)
            {
                Console.WriteLine("O valor do saque deve ser positivo!");
                return;
            }

            // Verifica se há saldo suficiente
            if (valor > saldo)
            {
                Console.WriteLine("Saldo insuficiente para realizar o saque!");
                return;
            }

            // Realiza o saque
            saldo -= valor;
            Console.WriteLine($"Saque de R$ {valor:F2} realizado com sucesso!");
        }

        public void ExibirSaldo()
        {
            Console.WriteLine($"Saldo atual: R$ {saldo:F2}");
        }
    }
}