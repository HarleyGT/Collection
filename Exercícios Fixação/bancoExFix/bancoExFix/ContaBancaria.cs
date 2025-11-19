using System.Globalization;

namespace bancoExFix
{
    internal class ContaBancaria
    {
        public int Numero { get; set; }
        public string Titular { get; set; }
        public double Saldo { get; private set; }
        private double SaqueTax = 5.00;


        public ContaBancaria(int numero, string titular)
        {
            Numero = numero;
            Titular = titular;
            Saldo = 0;
        }
        public ContaBancaria(int numero, string titular, double valIni) : this (numero, titular) 
        {
            Deposito(valIni);
        }

        public void Deposito(double numero)
        {
            Saldo += numero;
        }
        public void Saque(double numero)
        {
            Saldo = (Saldo - numero) - SaqueTax;
        }
        public override string ToString()
        {
            return $"Conta {Numero}, " 
            + $"Titular: {Titular}, " 
            + $"Saldo: ${Saldo.ToString("F2", CultureInfo.InvariantCulture)}";
        }
    }
}
