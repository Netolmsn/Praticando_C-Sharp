class Livro
{
    public string titulo;
    public string autor;

    public void ExibirCatalogo()
    {
        Console.WriteLine($"Titulo: {titulo}");
        Console.WriteLine($"Autor: {autor}");
    }
}