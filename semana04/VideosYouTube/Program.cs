using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Criando o primeiro vídeo
        Video video1 = new Video(
            "Aprenda C# do Zero",
            "Canal Programação Fácil",
            600
        );

        video1.AdicionarComentario(new Comentario("Ana", "Excelente explicação!"));
        video1.AdicionarComentario(new Comentario("Carlos", "Aprendi bastante."));
        video1.AdicionarComentario(new Comentario("Maria", "Conteúdo muito bom!"));

        // Criando o segundo vídeo
        Video video2 = new Video(
            "Dicas de Excel para Iniciantes",
            "Canal Tecnologia",
            850
        );

        video2.AdicionarComentario(new Comentario("João", "Muito útil para meu trabalho."));
        video2.AdicionarComentario(new Comentario("Paula", "Gostei das dicas."));
        video2.AdicionarComentario(new Comentario("Lucas", "Quero mais vídeos assim."));

        // Criando o terceiro vídeo
        Video video3 = new Video(
            "Como Organizar sua Vida Financeira",
            "Canal Educação Financeira",
            720
        );

        video3.AdicionarComentario(new Comentario("Fernanda", "Ótimas orientações!"));
        video3.AdicionarComentario(new Comentario("Roberto", "Vou colocar em prática."));
        video3.AdicionarComentario(new Comentario("Juliana", "Muito esclarecedor."));

        // Criando o quarto vídeo
        Video video4 = new Video(
            "Introdução ao Power BI",
            "Canal Dados e Tecnologia",
            950
        );

        video4.AdicionarComentario(new Comentario("Pedro", "Excelente aula."));
        video4.AdicionarComentario(new Comentario("Mariana", "Aprendi muito!"));
        video4.AdicionarComentario(new Comentario("Beatriz", "Aguardando a próxima aula."));

        // Armazenando os vídeos em uma lista
        List<Video> videos = new List<Video>();

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);
        videos.Add(video4);

        // Exibindo as informações dos vídeos
        foreach (Video video in videos)
        {
            Console.WriteLine("==============================");
            Console.WriteLine("INFORMAÇÕES DO VÍDEO");
            Console.WriteLine("==============================");

            Console.WriteLine($"Título: {video.Titulo}");
            Console.WriteLine($"Autor: {video.Autor}");
            Console.WriteLine($"Duração: {video.Duracao} segundos");
            Console.WriteLine($"Quantidade de comentários: {video.ObterQuantidadeComentarios()}");

            Console.WriteLine("\nCOMENTÁRIOS:");

            foreach (Comentario comentario in video.ObterComentarios())
            {
                Console.WriteLine($"- {comentario.NomePessoa}: {comentario.Texto}");
            }

            Console.WriteLine();
        }
    }
}
