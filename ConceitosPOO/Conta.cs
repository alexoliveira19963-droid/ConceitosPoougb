using System;

namespace ConceitosPOO
{
    public class Conta
    {
        private long _numero;
        public long Numero
        {
            get => _numero;
            private set
            {
                _numero = value;
            }
        }

        private decimal _saldo;
        public decimal Saldo
        {
            get => _saldo;
            private set
            {
                _saldo = value;
            }
        }

        public Conta(long numero, decimal saldo)
        {
            _numero = numero;
            _saldo = saldo;
        }

        public void Deposito(decimal valor)
        {
            if (valor <= 0)
            {
                throw new ArgumentException("Valor de depósito inválido. O valor deve ser positivo.", nameof(valor));
            }

            _saldo += valor;
        }

        public void Saque(decimal valor)
        {
            if (valor <= 0)
            {
                throw new ArgumentException("Valor de saque inválido. O valor deve ser positivo.", nameof(valor));
            }

            if (_saldo < valor)
            {
                throw new InvalidOperationException("Saldo insuficiente para realizar o saque.");
            }

            _saldo -= valor;
        }
    }
}


