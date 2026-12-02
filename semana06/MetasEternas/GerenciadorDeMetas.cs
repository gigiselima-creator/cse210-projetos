
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class GerenciadorDeMetas
{
    private List<Meta> _metas;
    private List<string> _historico;
    private int _pontuacao;

    public GerenciadorDeMetas()
    {
        _metas = new List<Meta>();
        _historico = new List<string>();
        _pontuacao = 0;
    }

    public int Pontuacao => _pontuacao;

    public int Nivel => (_pontuacao / 1000) + 1;

    public void AdicionarMeta(Meta meta)
    {
        _metas.Add(meta);
        Console.WriteLine("Meta cadastrada com sucesso!");
    }

    public void ListarMetas()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Nenhuma meta cadastrada.");
            return;
        }

        Console.WriteLine("\n========== MINHAS METAS ==========");

        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].ObterStatus()} {_metas[i].Nome}");
            Console.WriteLine($"   Descrição: {_metas[i].Descricao}");
            Console.WriteLine($"   Pontos por registro: {_metas[i].Pontos}");
        }
    }

    public void RegistrarMeta(int indice)
    {
        if (indice < 0 || indice >= _metas.Count)
        {
            Console.WriteLine("Número de meta inválido.");
            return;
        }

        Meta meta = _metas[indice];

        if (meta.EstaConcluida())
        {
            Console.WriteLine("Essa meta já foi concluída!");
            return;
        }

        int pontosGanhos = meta.RegistrarEvento();

        if (pontosGanhos == 0)
        {
            Console.WriteLine("Nenhum ponto foi recebido.");
            return;
        }

        int nivelAnterior = Nivel;

        _pontuacao += pontosGanhos;

        string registro =
            $"{DateTime.Now:dd/MM/yyyy HH:mm} - {meta.Nome}: +{pontosGanhos} pontos";

        _historico.Add(registro);

        Console.WriteLine($"\nParabéns! Você ganhou {pontosGanhos} pontos!");

        if (meta.EstaConcluida())
        {
            Console.WriteLine("Você concluiu essa meta!");
        }

        if (Nivel > nivelAnterior)
        {
            Console.WriteLine($"PARABÉNS! Você alcançou o nível {Nivel}!");
        }

        MostrarConquistas();
    }

    public void MostrarPontuacao()
    {
        Console.WriteLine("\n========== SUA EVOLUÇÃO ==========");
        Console.WriteLine($"Pontuação total: {_pontuacao}");
        Console.WriteLine($"Nível atual: {Nivel}");
        Console.WriteLine($"Próximo nível: {Nivel * 1000} pontos");
        Console.WriteLine($"Faltam {Nivel * 1000 - _pontuacao} pontos para evoluir.");
    }

    public void MostrarConquistas()
    {
        Console.WriteLine("\n========== CONQUISTAS ==========");

        if (_pontuacao >= 1000)
            Console.WriteLine("Conquista: Primeiro Milhar!");

        if (_pontuacao >= 3000)
            Console.WriteLine("Conquista: Discípulo Dedicado!");

        if (_pontuacao >= 5000)
            Console.WriteLine("Conquista: Guerreiro da Fé!");

        if (_pontuacao >= 10000)
            Console.WriteLine("Conquista: Jornada Eterna!");
    }

    public void MostrarHistorico()
    {
        Console.WriteLine("\n========== HISTÓRICO ==========");

        if (_historico.Count == 0)
        {
            Console.WriteLine("Nenhuma atividade registrada.");
            return;
        }

        foreach (string registro in _historico)
        {
            Console.WriteLine(registro);
        }
    }

    public void SalvarArquivo(string caminho)
    {
        try
        {
            List<string> linhas = new List<string>();

            linhas.Add($"PONTOS|{_pontuacao}");

            foreach (string registro in _historico)
            {
                linhas.Add("HISTORICO|" +
                    Convert.ToBase64String(
                        System.Text.Encoding.UTF8.GetBytes(registro)));
            }

            foreach (Meta meta in _metas)
            {
                linhas.Add(meta.ConverterParaArquivo());
            }

            File.WriteAllLines(caminho, linhas);

            Console.WriteLine("Dados salvos com sucesso!");
        }
        catch (Exception erro)
        {
            Console.WriteLine($"Erro ao salvar: {erro.Message}");
        }
    }

    public void CarregarArquivo(string caminho)
    {
        if (!File.Exists(caminho))
        {
            Console.WriteLine("Arquivo não encontrado. Iniciando novo programa.");
            return;
        }

        try
        {
            string[] linhas = File.ReadAllLines(caminho);

            _metas.Clear();
            _historico.Clear();
            _pontuacao = 0;

            foreach (string linha in linhas)
            {
                string[] dados = linha.Split('|');

                switch (dados[0])
                {
                    case "PONTOS":
                        _pontuacao = int.Parse(dados[1]);
                        break;

                    case "HISTORICO":
                        string registro = System.Text.Encoding.UTF8.GetString(
                            Convert.FromBase64String(dados[1]));

                        _historico.Add(registro);
                        break;

                    case "SIMPLES":
                        _metas.Add(new MetaSimples(
                            dados[1],
                            dados[2],
                            int.Parse(dados[3]),
                            bool.Parse(dados[4])));
                        break;

                    case "ETERNA":
                        _metas.Add(new MetaEterna(
                            dados[1],
                            dados[2],
                            int.Parse(dados[3]),
                            int.Parse(dados[4])));
                        break;

                    case "CHECKLIST":
                        _metas.Add(new MetaChecklist(
                            dados[1],
                            dados[2],
                            int.Parse(dados[3]),
                            int.Parse(dados[4]),
                            int.Parse(dados[5]),
                            int.Parse(dados[6])));
                        break;
                }
            }

            Console.WriteLine("Dados carregados com sucesso!");
        }
        catch (Exception erro)
        {
            Console.WriteLine($"Erro ao carregar arquivo: {erro.Message}");
        }
    }
}
