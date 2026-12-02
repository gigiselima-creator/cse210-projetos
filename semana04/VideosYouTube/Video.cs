public class Video
{
    public string Titulo { get; private set; }
    public string Autor { get; private set; }
    public int Duracao { get; private set; }

    private List<Comentario> comentarios;

    public Video(string titulo, string autor, int duracao)
    {
        Titulo = titulo;
        Autor = autor;
        Duracao = duracao;
        comentarios = new List<Comentario>();
    }

    public void AdicionarComentario(Comentario comentario)
    {
        comentarios.Add(comentario);
    }

    public int ObterQuantidadeComentarios()
    {
        return comentarios.Count;
    }

    public List<Comentario> ObterComentarios()
    {
        return comentarios;
    }
}
