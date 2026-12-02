using System;

public abstract class Meta
{
    private string _nome;
    private string _descricao;
    private int _pontos;

    public string Nome => _nome;
    public string Descricao => _descricao;
    public int Pontos => _pontos;

    protected Meta(string nome, string descricao, int pontos)
    {
        _nome = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    public abstract int RegistrarEvento();

    public abstract bool EstaConcluida();

    public abstract string ObterStatus();

    public abstract string ConverterParaArquivo();

    protected string ProtegerTexto(string texto)
    {
        return texto.Replace("|", "/").Replace("\n", " ");
    }
}
