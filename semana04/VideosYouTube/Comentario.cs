public class Comentario
{
    public string NomePessoa { get; private set; }
    public string Texto { get; private set; }

    public Comentario(string nomePessoa, string texto)
    {
        NomePessoa = nomePessoa;
        Texto = texto;
    }
}
