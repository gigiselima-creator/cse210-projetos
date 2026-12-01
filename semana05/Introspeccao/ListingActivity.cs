
using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private List<string> _prompts;
    private List<string> _answers;
    private static Random _random = new Random();

    public ListingActivity()
        : base(
            "Atividade de Listagem",
            "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida, " +
            "fazendo com que você liste o máximo de coisas que puder em uma determinada área."
        )
    {
        _prompts = new List<string>
        {
            "Quais são as pessoas que você aprecia?",
            "Quais são seus pontos fortes pessoais?",
            "Quem são as pessoas que você ajudou esta semana?",
            "Quando você sentiu o Espírito Santo neste mês?",
            "Quem são alguns dos seus heróis pessoais?"
        };

        _answers = new List<string>();
    }

    public void Run()
    {
        DisplayStartingMessage();

        _answers.Clear();

        string prompt = _prompts[_random.Next(_prompts.Count)];

        Console.WriteLine();
        Console.WriteLine("Liste o máximo de respostas que conseguir para a seguinte pergunta:");
        Console.WriteLine();
        Console.WriteLine($"--- {prompt} ---");

        Console.WriteLine();
        Console.Write("Você poderá começar em: ");
        ShowCountDown(5);

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            Console.WriteLine();
            Console.Write("Digite um item (ou pressione ENTER para encerrar): ");

            string answer = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(answer))
            {
                break;
            }

            _answers.Add(answer.Trim());

            Console.WriteLine($"Quantidade de itens registrados: {_answers.Count}");
        }

        Console.WriteLine();
        Console.WriteLine($"Você registrou {_answers.Count} itens!");

        DisplayEndingMessage();
    }
}
