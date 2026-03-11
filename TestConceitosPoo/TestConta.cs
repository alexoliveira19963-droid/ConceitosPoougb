using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ConceitosPOO;

namespace TestConceitosPoo
{
    [TestClass]
    public class TestConta
    {
        [TestMethod]
        public void TestDeposito()
        {
            // cenário
            decimal saldoInicial = 1000;
            decimal valorDeposito = 500;
            decimal saldoEsperado = 1500;
            Conta conta = new Conta(123456, saldoInicial);

            // ação
            conta.Deposito(valorDeposito);

            // verificação
            Assert.AreEqual(saldoEsperado, conta.Saldo);
        }

        [TestMethod]
        public void TestSaque()
        {
            // cenário
            decimal saldoInicial = 1000;
            decimal valorSaque = 500;
            decimal saldoEsperado = 500;
            Conta conta = new Conta(123456, saldoInicial);

            // ação
            conta.Saque(valorSaque);

            // verificação
            Assert.AreEqual(saldoEsperado, conta.Saldo);
        }

        [TestMethod]
        public void TestTransferir()
        {
            // cenário
            Conta origem = new Conta(111, 1000);
            Conta destino = new Conta(222, 200);
            decimal valorTransferencia = 300;
            decimal saldoOrigemEsperado = 700;
            decimal saldoDestinoEsperado = 500;

            // ação
            origem.Transferir(destino, valorTransferencia);

            // verificação
            Assert.AreEqual(saldoOrigemEsperado, origem.Saldo);
            Assert.AreEqual(saldoDestinoEsperado, destino.Saldo);
        }
    }
}
