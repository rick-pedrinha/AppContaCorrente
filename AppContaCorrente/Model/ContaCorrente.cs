using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppContaCorrente.Model
{
    public class ContaCorrente
    {
        private string numeroConta;
        private string nome;
        private double saldo = 1000000;

        public string NumeroConta { get => numeroConta; set => numeroConta = value; }
        public string Nome { get => nome; set => nome = value; }
        public double Saldo { get => saldo; private set => saldo = value; }
    }
}
