
using System;

namespace MonitoramentoExercicios
{
    public class Corrida : Atividade
    {
        private double _distancia;

        public Corrida(DateTime data, int duracaoMinutos, double distancia)
            : base(data, duracaoMinutos)
        {
            _distancia = distancia;
        }

        public override double ObterDistancia()
        {
            return _distancia;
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
