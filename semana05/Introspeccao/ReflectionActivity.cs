
using System;
using System.Collections.Generic;

public class ReflectionActivity : Activity
{
    private List<string> _prompts;
    private List<string> _questions;
    private static Random _random = new Random();

    public ReflectionActivity()
        : base(
            "Atividade de Reflexão",
            "Esta atividade ajudará você a refletir sobre momentos da sua vida " +
            "em que demonstrou força e resiliência. Isso ajudará você a reconhecer " +
            "o poder que possui e como pode utilizá-lo em outras situações da sua vida."
        )
    {
        _prompts = new List<string>
        {
            "Pense em uma ocasião em que você defendeu outra pessoa.",
            "Pense em uma ocasião em que você fez algo realmente difícil.",
            "Pense em uma ocasião em que você ajudou alguém necessitado.",
            "Pense em uma ocasião em que você fez algo verdadeiramente altruísta."
        };

        _questions = new List<string>
        {
            "Por que essa experiência foi significativa para você?",
            "Você já fez algo assim antes?",
            "Como você começou?",
            "Como você se sentiu quando terminou?",
            "O que tornou esse momento diferente de outras vezes?",
            "Qual é a sua coisa favorita sobre essa experiência?",
            "O que você pode aprender com essa experiência para aplicar em outras situações?",
            "O que você aprendeu sobre si mesmo por meio dessa experiência?",
            "Como você pode manter essa experiência em mente no futuro?"
        };
    }

    public void Run()
    {
        DisplayStartingMessage();

        Console.WriteLine();
        Console.WriteLine("Considere a seguinte situação:");

        string prompt = _prompts[_random.Next(_prompts.Count)];

        Console.WriteLine();
        Console.WriteLine($"--- {prompt} ---");

        Console.WriteLine();
        Console.WriteLine("Quando tiver pensado em uma experiência, pressione ENTER para continuar.");
        Console.ReadLine();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            // Funcionalidade extra: as perguntas não se repetem
            // até que todas tenham sido utilizadas.

            if (_questions.Count == 0)
            {
                _questions = new List<string>
                {
                    "Por que essa experiência foi significativa para você?",
                    "Você já fez algo assim antes?",
                    "Como você começou?",
                    "Como você se sentiu quando terminou?",
                    "O que tornou esse momento diferente de outras vezes?",
                    "Qual é a sua coisa favorita sobre essa experiência?",
                    "O que você pode aprender com essa experiência para aplicar em outras situações?",
                    "O que você aprendeu sobre si mesmo por meio dessa experiência?",
                    "Como você pode manter essa experiência em mente no futuro?"
                };
            }

            int index = _random.Next(_questions.Count);

            string question = _questions[index];

            _questions.RemoveAt(index);

            Console.WriteLine();
            Console.WriteLine(question);

            ShowSpinner(5);
        }

        DisplayEndingMessage();
    }
}
