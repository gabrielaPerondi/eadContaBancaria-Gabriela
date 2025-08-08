using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace eadContaBancaria_08_08_25
{
    public class ContaBancaria
    {
        public string Nome { get; private set; }
        public int NumeroConta { get; private set; }
        private decimal Saldo;

        public ContaBancaria(string nome, int numeroConta, decimal saldoInicial)
        {
            Nome = nome;
            NumeroConta = numeroConta;

            if (saldoInicial >= 0)
            {
                Saldo = saldoInicial;
            }
            else
            {
                Saldo = 0;
            }
        }
        public void Depositar(decimal valor)
        {
            if (valor >= 1)
            {
               Saldo += valor;
            }
            else
            {
                Console.WriteLine("não é aceito depósitos menores que R$ 1,00.");
            }
        }
        public void Sacar(decimal valor)
        {
            if (valor <= Saldo)
            {
                Saldo -= valor;
            }
            else
            {
                Console.WriteLine("sem saldo suficiente.");
            }
        }
        public void ExibirDados()
        {
             Console.WriteLine($"titular: {Nome}");
            Console.WriteLine($"numero da Conta: {NumeroConta}");
            Console.WriteLine($"Saldo: R${Saldo.ToString("n2")}");
        }
    }
}