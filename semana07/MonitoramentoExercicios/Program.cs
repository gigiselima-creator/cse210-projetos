
using System;
using System.Collections.Generic;

namespace MonitoramentoExercicios
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Atividade> atividades = new List<Atividade>();

            // Criando uma atividade de cada tipo
            Corrida corrida = new Corrida(
                new DateTime(2022, 11, 3), 30, 5.0);

            Ciclismo ciclismo = new Ciclismo(
                new DateTime(2022, 11, 4), 45, 20.0);

            Natacao natacao = new Natacao(
                new DateTime(2022, 11, 5), 30, 40);

            // Adicionando todas as atividades na mesma lista
            atividades.Add(corrida);
            atividades.Add(ciclismo);
            atividades.Add(natacao);

            Console.WriteLine("==========================================");
            Console.WriteLine("       MONITORAMENTO DE EXERCÍCIOS");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            // Percorrendo a lista e exibindo os resumos
            foreach (Atividade atividade in atividades)
            {
                Console.WriteLine(atividade.ObterResumo());
                Console.WriteLine();
            }

            Console.WriteLine("==========================================");
            Console.WriteLine("       FIM DO MONITORAMENTO");
            Console.WriteLine("==========================================");
        }
    }
}
