public class MetaChecklist : Meta
{
    private int _quantidadeDesejada;
    private int _quantidadeRealizada;
    private int _bonus;

    public MetaChecklist(
        string nome,
        string descricao,
        int pontos,
        int quantidadeDesejada,
        int bonus)
        : base(nome, descricao, pontos)
    {
        _quantidadeDesejada = quantidadeDesejada;
        _quantidadeRealizada = 0;
        _bonus = bonus;
    }

    public MetaChecklist(
        string nome,
        string descricao,
        int pontos,
        int quantidadeDesejada,
        int quantidadeRealizada,
        int bonus)
        : base(nome, descricao, pontos)
    {
        _quantidadeDesejada = quantidadeDesejada;
        _quantidadeRealizada = quantidadeRealizada;
        _bonus = bonus;
    }

    public override int RegistrarEvento()
    {
        if (EstaConcluida())
        {
            return 0;
        }

        _quantidadeRealizada++;

        int pontosGanhos = Pontos;

        if (EstaConcluida())
        {
            pontosGanhos += _bonus;
        }

        return pontosGanhos;
    }

    public override bool EstaConcluida()
    {
        return _quantidadeRealizada >= _quantidadeDesejada;
    }

    public override string ObterStatus()
    {
        string status = EstaConcluida() ? "[X]" : "[ ]";

        return $"{status} Concluída {_quantidadeRealizada}/{_quantidadeDesejada} vezes";
    }

    public override string ConverterParaArquivo()
    {
        return $"CHECKLIST|{ProtegerTexto(Nome)}|{ProtegerTexto(Descricao)}|{Pontos}|{_quantidadeDesejada}|{_quantidadeRealizada}|{_bonus}";
    }
}