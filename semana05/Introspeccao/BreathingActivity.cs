
using System;

public class BreathingActivity : Activity
{
    public BreathingActivity()
        : base(
            "Atividade de Respiração",
            "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. " +
            "Limpe sua mente e concentre-se na sua respiração."
        )
    {
    }

    public void Run()
    {
        DisplayStartingMessage();

        DateTime endTime = DateTime.Now.AddSeconds(GetDuration());

        while (DateTime.Now < endTime)
        {
            int remaining = (int)(endTime - DateTime.Now).TotalSeconds;

            if (remaining <= 0)
                break;

            Console.WriteLine();
            Console.WriteLine("Inspire lentamente...");
            ShowCountDown(Math.Min(4, remaining));

            remaining = (int)(endTime - DateTime.Now).TotalSeconds;

            if (remaining <= 0)
                break;

            Console.WriteLine();
            Console.WriteLine("Expire lentamente...");
            ShowCountDown(Math.Min(4, remaining));
        }

        DisplayEndingMessage();
    }
}
