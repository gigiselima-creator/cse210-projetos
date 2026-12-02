
using System;
using System.Globalization;

namespace MonitoramentoExercicios
{
    public abstract class Atividade
    {
        private DateTime _data;
        private int _duracaoMinutos;

        public Atividade(DateTime data, int duracaoMinutos)
        {
            _data = data;
            _duracaoMinutos = duracaoMinutos;
        }

        public abstract double ObterDistancia();
        public abstract double ObterVelocidade();
        public abstract double ObterRitmo();

        public string ObterResumo()
        {
            string dataFormatada = _data.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);

            return $"{dataFormatada} {GetType().Name} ({_duracaoMinutos} min) - " +
                   $"Distância {ObterDistancia():F1} km, " +
                   $"Velocidade {ObterVelocidade():F1} km/h, " +
                   $"Ritmo {ObterRitmo():F2} min/km";
        }

        protected int ObterDuracaoMinutos()
        {
            return _duracaoMinutos;
        }
    }
}
