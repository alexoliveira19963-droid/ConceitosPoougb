// See https://aka.ms/new-console-template for more information
using ConceitosPOO;
using System;
using System.Linq;

Console.WriteLine("Hello, World!");

Cliente cliente;
Console.WriteLine("Digite seu nome: ");
string nome = Console.ReadLine();
Console.WriteLine("Digite seu cpf: ");
string cpf = Console.ReadLine();
while (true)
{
    if (cpf.Length == 11)
    {
        string cpfFormatado = Convert.ToUInt64(cpf)
            .ToString(@"000\.000\.000\-00");

        Console.WriteLine($"CPF do cliente: {cpfFormatado}");
        break;
    }
    else
    {
        Console.WriteLine("CPF inválido! CPF deve ter 11 digitos!");
    }
}

cliente = new Cliente(nome, cpf);
// cliente.Nome = "";
Console.WriteLine($"Nome do cliente: {cliente.Nome}");


Agencia agencia = new Agencia(13);
Console.WriteLine("Digite o nome da agencia: ");
agencia.Nome = Console.ReadLine();
Console.WriteLine($"Nome da agencia: {agencia.Nome}");

Console.WriteLine("Digite o Telefone da agencia: ");
agencia.Telefone = Console.ReadLine();
Console.WriteLine($"Telefone da agencia: {agencia.Telefone}");
Console.WriteLine($"Numero da agencia: {agencia.Numero}");

Console.WriteLine("Digite o numero da conta: ");
long numero = Convert.ToInt64(Console.ReadLine());
Console.WriteLine($"informe o saldo inicial da conta { numero}: ");
decimal saldoInicial = Convert.ToDecimal(Console.ReadLine());

// imprimir os dados da conta
Conta conta = new Conta(numero, saldoInicial);
Console.WriteLine();
Console.WriteLine("=== Dados da conta ===");
Console.WriteLine($"Número: {conta.Numero}");
Console.WriteLine($"Saldo inicial: R${conta.Saldo:F2}");

// depositar 1000 na conta (tratado com try/catch)
try
{
    conta.Deposito(1000);
    Console.WriteLine($"Saldo após depósito de R$1000,00: R${conta.Saldo:F2}");
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}

// exibir o saldo
Console.WriteLine();
Console.WriteLine("=== Exibir Saldo ===");
Console.WriteLine($"Saldo atual da conta: R${conta.Saldo:F2}");

// sacar 500 da conta (tratado com try/catch)
try
{
    conta.Saque(500);
    Console.WriteLine($"Saldo após saque de R$500,00: R${conta.Saldo:F2}");
}
catch (ArgumentException ex)
{
    Console.WriteLine(ex.Message);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine();
Console.WriteLine(conta.Saldo >= 2000 ? "Saldo suficiente para saque de R$2000,00" : "Saldo insuficiente para saque de R$2000,00");
Console.WriteLine();

// Menu interativo para exibir saldo / depositar / sacar
while (true)
{
    Console.WriteLine();
    Console.WriteLine("=== Menu ===");
    Console.WriteLine("1 - Exibir saldo");
    Console.WriteLine("2 - Depositar");
    Console.WriteLine("3 - Sacar");
    Console.WriteLine("0 - Sair");
    Console.Write("Escolha uma opção: ");
    string opcao = Console.ReadLine();

    if (opcao == "1")
    {
        Console.WriteLine($"Saldo atual da conta: R${conta.Saldo:F2}");
    }
    else if (opcao == "2")
    {
        Console.Write("Informe o valor para depósito: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal valorDeposito))
        {
            try
            {
                conta.Deposito(valorDeposito);
                Console.WriteLine($"Saldo atualizado: R${conta.Saldo:F2}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        else
        {
            Console.WriteLine("Valor inválido. Use apenas números.");
        }
    }
    else if (opcao == "3")
    {
        Console.Write("Informe o valor para saque: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal valorSaque))
        {
            try
            {
                conta.Saque(valorSaque);
                Console.WriteLine($"Saldo atualizado: R${conta.Saldo:F2}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        else
        {
            Console.WriteLine("Valor inválido. Use apenas números.");
        }
    }
    else if (opcao == "0")
    {
        Console.WriteLine("Encerrando. Até mais!");
        break;
    }
    else
    {
        Console.WriteLine("Opção inválida. Tente novamente.");
    }
}
