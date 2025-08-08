using eadContaBancaria_08_08_25;
ContaBancaria conta = new ContaBancaria("", 0, 0);

bool loop = true;

while (loop)
{
    Console.WriteLine("\nQual opção gostaria de escolher?");
    Console.WriteLine("1-Criar nova conta\n2.Depositar\n3.Sacar\n4.Exibir dados\n5.Sair");
    int opcao = int.Parse(Console.ReadLine());
    switch (opcao)
    {
        case 1:
            Console.Write("Titular: ");
            string nome = Console.ReadLine();

            Console.Write("Numero da conta: ");
            int numeroConta = int.Parse(Console.ReadLine());

            Console.Write("Saldo inicial: ");
            decimal saldoInicial = decimal.Parse(Console.ReadLine());

            conta = new ContaBancaria(nome, numeroConta, saldoInicial);
            Console.WriteLine("conta criada");
            break;
        case 2:
            Console.Write("Valor para depósito: ");
            decimal valorDeposito = decimal.Parse(Console.ReadLine());
            conta.Depositar(valorDeposito);

            break;
        case 3:
            Console.Write("Valor para saque: ");
            decimal valorSaque = decimal.Parse(Console.ReadLine());
            conta.Sacar(valorSaque);

            break;
        case 4:
            conta.ExibirDados();
            break;

        case 5:
            Console.WriteLine("Saindo do sistema");
            loop = false;
            break;

    }
}