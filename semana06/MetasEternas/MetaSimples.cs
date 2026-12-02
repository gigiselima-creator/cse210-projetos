
public class MetaSimples : Meta
{
    private bool _estaCompletada;

    public MetaSimples(string nome, string descricao, int pontos)
        : base(nome, descricao, pontos)
    {
        _estaCompletada = false;
    }

    public override int RegistrarEvento()
    {
        if (_estaCompletada)
        {
            return 0;
        }

        _estaCompletada = true;
        return Pontos;
    }

    public override bool EstaConcluida()
    {
        return _estaCompletada;
    }

    public override string ObterStatus()
    {
        return _estaCompletada ? "[X]" : "[ ]";
    }

    public override string ConverterParaArquivo()
    {
        return $"SIMPLES|{ProtegerTexto(Nome)}|{ProtegerTexto(Descricao)}|{Pontos}|{_estaCompletada}";
    }

    public MetaSimples(string nome, string descricao, int pontos, bool completada)
        : base(nome, descricao, pontos)
    {
        _estaCompletada = completada;
    }
}
