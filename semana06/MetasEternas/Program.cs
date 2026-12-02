/*
 * RECURSOS EXTRAS IMPLEMENTADOS:
 *
 * 1. Sistema de níveis: o usuário evolui a cada 1.000 pontos acumulados.
 *
 * 2. Sistema de conquistas: são liberadas conquistas especiais
 * conforme o usuário alcança determinadas pontuações.
 *
 * 3. Histórico de atividades: cada registro apresenta a data,
 * o nome da meta e os pontos recebidos.
 *
 * 4. Mensagens motivacionais: o programa apresenta mensagens
 * para incentivar o usuário a continuar sua jornada.
 *
 * 5. Proteção contra registros duplicados: metas simples e
 * checklist concluídas não podem gerar pontos novamente.
 *
 * 6. Salvamento automático ao sair: o progresso é salvo
 * para que o usuário possa continuar posteriormente.
 *
 * Esses recursos foram desenvolvidos para tornar o programa
 * mais interativo, motivador e próximo de um jogo,
 * utilizando conceitos de herança, polimorfismo,
 * encapsulamento e abstração.
 */

using System;

class Program
{
    static void Main(string[] args)
    {
        GerenciadorDeMetas gerenciador = new GerenciadorDeMetas();

        string arquivo = "metas_eternas.txt";

        gerenciador.CarregarArquivo(arquivo);

        int opcao = 0;

        Console.WriteLine("======================================");
        Console.WriteLine("       MISSÃO ETERNA - METAS");
        Console.WriteLine("======================================");
        Console.WriteLine("Sua jornada de crescimento começa aqui!");

        while (opcao != 8)
        {
            Console.WriteLine("\n========== MENU PRINCIPAL ==========");
            Console.WriteLine("1. Cadastrar nova meta");
            Console.WriteLine("2. Listar minhas metas");
            Console.WriteLine("3. Registrar progresso de uma meta");
            Console.WriteLine("4. Consultar pontuação e nível");
            Console.WriteLine("5. Consultar conquistas");
            Console.WriteLine("6. Consultar histórico");
            Console.WriteLine("7. Salvar progresso");
            Console.WriteLine("8. Salvar e sair");

            Console.Write("\nEscolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Digite uma opção numérica válida.");
                continue;
            }

            switch (opcao)
            {
                case 1:
                    CriarMeta(gerenciador);
                    break;

                case 2:
                    gerenciador.ListarMetas();
                    break;

                case 3:
                    gerenciador.ListarMetas();

                    Console.Write("\nDigite o número da meta: ");

                    if (int.TryParse(Console.ReadLine(), out int numero))
                    {
                        gerenciador.RegistrarMeta(numero - 1);
                    }
                    else
                    {
                        Console.WriteLine("Número inválido.");
                    }
                    break;

                case 4:
                    gerenciador.MostrarPontuacao();
                    break;

                case 5:
                    gerenciador.MostrarConquistas();
                    break;

                case 6:
                    gerenciador.MostrarHistorico();
                    break;

                case 7:
                    gerenciador.SalvarArquivo(arquivo);
                    break;

                case 8:
                    gerenciador.SalvarArquivo(arquivo);
                    Console.WriteLine("\nObrigado por utilizar a Missão Eterna!");
                    Console.WriteLine("Continue firme em sua jornada!");
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }
        }
    }

    static void CriarMeta(GerenciadorDeMetas gerenciador)
    {
        Console.WriteLine("\n========== CADASTRAR META ==========");
        Console.WriteLine("1. Meta simples");
        Console.WriteLine("2. Meta eterna");
        Console.WriteLine("3. Meta checklist");

        Console.Write("\nEscolha o tipo de meta: ");

        if (!int.TryParse(Console.ReadLine(), out int tipo) ||
            tipo < 1 || tipo > 3)
        {
            Console.WriteLine("Tipo de meta inválido.");
            return;
        }

        Console.Write("Nome da meta: ");
        string nome = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(nome))
        {
            Console.WriteLine("O nome da meta é obrigatório.");
            return;
        }

        Console.Write("Descrição: ");
        string descricao = Console.ReadLine() ?? "";

        Console.Write("Quantos pontos deseja receber? ");

        if (!int.TryParse(Console.ReadLine(), out int pontos) || pontos <= 0)
        {
            Console.WriteLine("Informe uma quantidade de pontos válida.");
            return;
        }

        Meta novaMeta;

        switch (tipo)
        {
            case 1:
                novaMeta = new MetaSimples(nome, descricao, pontos);
                break;

            case 2:
                novaMeta = new MetaEterna(nome, descricao, pontos);
                break;

            case 3:
                Console.Write("Quantas vezes deseja realizar a meta? ");

                if (!int.TryParse(Console.ReadLine(), out int quantidade) ||
                    quantidade <= 0)
                {
                    Console.WriteLine("Quantidade inválida.");
                    return;
                }

                Console.Write("Quantos pontos de bônus deseja receber ao concluir? ");

                if (!int.TryParse(Console.ReadLine(), out int bonus) || bonus < 0)
                {
                    Console.WriteLine("Bônus inválido.");
                    return;
                }

                novaMeta = new MetaChecklist(
                    nome,
                    descricao,
                    pontos,
                    quantidade,
                    bonus);
                break;

            default:
                return;
        }

        gerenciador.AdicionarMeta(novaMeta);
    }
}

