
using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<string> history = new List<string>();

        int totalActivities = 0;
        int totalSeconds = 0;

        bool running = true;

        while (running)
        {
            Console.Clear();

            Console.WriteLine("==================================");
            Console.WriteLine("     PROGRAMA DE INTROSPECÇÃO");
            Console.WriteLine("==================================");
            Console.WriteLine();
            Console.WriteLine("Escolha uma das opções:");
            Console.WriteLine();
            Console.WriteLine("1. Iniciar atividade de respiração");
            Console.WriteLine("2. Iniciar atividade de reflexão");
            Console.WriteLine("3. Iniciar atividade de listagem");
            Console.WriteLine("4. Consultar relatório de atividades");
            Console.WriteLine("5. Sair");
            Console.WriteLine();

            Console.Write("Digite sua opção: ");

            string choice = Console.ReadLine();

            Activity activity = null;

            switch (choice)
            {
                case "1":
                    activity = new BreathingActivity();
                    break;

                case "2":
                    activity = new ReflectionActivity();
                    break;

                case "3":
                    activity = new ListingActivity();
                    break;

                case "4":
                    DisplayReport(history, totalActivities, totalSeconds);
                    continue;

                case "5":
                    running = false;
                    Console.WriteLine();
                    Console.WriteLine("Obrigado por utilizar o Programa de Introspecção!");
                    break;

                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    Console.WriteLine("Pressione ENTER para continuar.");
                    Console.ReadLine();
                    continue;
            }

            if (activity != null)
            {
                // Polimorfismo: cada atividade executa seu próprio método Run.

                if (activity is BreathingActivity breathing)
                {
                    breathing.Run();
                }
                else if (activity is ReflectionActivity reflection)
                {
                    reflection.Run();
                }
                else if (activity is ListingActivity listing)
                {
                    listing.Run();
                }

                totalActivities++;

                totalSeconds += activity.GetDuration();

                history.Add(
                    $"{totalActivities}. {activity.GetDuration()} segundos"
                );

                Console.WriteLine();
                Console.WriteLine("Pressione ENTER para retornar ao menu.");
                Console.ReadLine();
            }
        }
    }

    static void DisplayReport(
        List<string> history,
        int totalActivities,
        int totalSeconds)
    {
        Console.Clear();

        Console.WriteLine("==================================");
        Console.WriteLine("       RELATÓRIO DE ATIVIDADES");
        Console.WriteLine("==================================");
        Console.WriteLine();

        Console.WriteLine($"Total de atividades realizadas: {totalActivities}");
        Console.WriteLine($"Tempo total de introspecção: {totalSeconds} segundos");

        Console.WriteLine();
        Console.WriteLine("Histórico de atividades:");

        if (history.Count == 0)
        {
            Console.WriteLine("Nenhuma atividade realizada ainda.");
        }
        else
        {
            foreach (string item in history)
            {
                Console.WriteLine(item);
            }
        }

        Console.WriteLine();
        Console.WriteLine("Pressione ENTER para retornar ao menu.");
        Console.ReadLine();
    }
}

/*
CRIATIVIDADE E REQUISITOS EXTRAS:

1. Foi adicionado um histórico das atividades realizadas.
2. Foi criado um relatório que apresenta a quantidade de
   atividades concluídas e o tempo total de introspecção.
3. Foi implementado um mecanismo para evitar a repetição
   das perguntas de reflexão até que todas sejam utilizadas.
4. Foi adicionada uma contagem da quantidade de itens
   registrados durante a atividade de listagem.
5. Foram utilizadas animações de contagem regressiva
   e indicador de progresso para melhorar a experiência.

Essas funcionalidades tornam o programa mais interativo
e incentivam a prática regular da introspecção.
*/
