//Metodo para não ser possível criar vazio
/*class Passagem
{
    public string Passageiro {get; private set;}
    public string Destino {get; private set;}

    public Passagem(string passageiro, string destino)
    {
        if (string.IsNullOrWhiteSpace(passageiro))
        {
            throw new ArgumentException("O passageiro não pode ser vazio");
        }
        if (string.IsNullOrWhiteSpace(destino))
        {
            throw new ArgumentException("O destino não pode ser vazio");
        }

        Passageiro = passageiro;
        Destino = destino;
    }

    public void ExibirDados()
    {
        Console.WriteLine(Passageiro);
        Console.WriteLine(Destino);
    }
}*/

//Opcao mais simples => força os Dados na criação
public class Passagem
{
    public string Passageiro { get; set; }
    public string Destino { get; set; }

    public Passagem(string passageiro, string destino)
    {
        Passageiro = passageiro;
        Destino = destino;
    }
    public void ExibirDados()
    {
        Console.WriteLine(Passageiro);
        Console.WriteLine(Destino);
    }
}