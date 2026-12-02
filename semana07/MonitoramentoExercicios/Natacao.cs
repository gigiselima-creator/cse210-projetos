
using System;

namespace MonitoramentoExercicios
{
    public class Natacao : Atividade
    {
        private int _quantidadeVoltas;

        public Natacao(DateTime data, int duracaoMinutos, int quantidadeVoltas)
            : base(data, duracaoMinutos)
        {
            _quantidadeVoltas = quantidadeVoltas;
        }

        public override double ObterDistancia()
        {
            return (_quantidadeVoltas * 50.0) / 1000;
        }

        public override double ObterVelocidade()
        {
            return (ObterDistancia() / ObterDuracaoMinutos()) * 60;
        }

        public override double ObterRitmo()
        {
            return ObterDuracaoMinutos() / ObterDistancia();
        }
    }
}
