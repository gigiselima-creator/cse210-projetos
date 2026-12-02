
public class MetaEterna : Meta
{
    private int _quantidadeRegistros;

    public MetaEterna(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
        _quantidadeRegistros = 0;
    }

    public override int RegistrarEvento()
    {
        _quantidadeRegistros++;
        return Pontos;
    }

    public override bool EstaConcluida()
    {
        return false;
    }

    public override string ObterStatus()
    {
        return $"[∞] Registrada {_quantidadeRegistros} vezes";
    }

    public override string ConverterParaArquivo()
    {
        return $"ETERNA|{ProtegerTexto(Nome)}|{ProtegerTexto(Descricao)}|{Pontos}|{_quantidadeRegistros}";
    }

    public MetaEterna(string nome, string descricao, int pontos, int registros)
        : base(nome, descricao, pontos)
    {
        _quantidadeRegistros = registros;
    }
}
