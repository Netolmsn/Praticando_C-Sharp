Console.WriteLine("""
    1 - Manhã
    2 - Tarde
    3 - Noite
    """);

Console.Write("Digite qual é momento do dia agora? ");
int momento = int.Parse (Console.ReadLine());

Console.Write("Qual é o seu nome? ");
string nome = Console.ReadLine();

string mensagem;

mensagem = momento switch
{
    1 => "Boa Manhã " + nome,
    2 => "Boa Tarde " + nome,
    3 => "Boa Noite " + nome,
    _ => "Opcao Invalida"
};

Console.WriteLine(mensagem);


/*switch (momento)
{
    case 1:
        Console.WriteLine($"Boa Manhã {nome}");
        break;
    case 2:
        Console.WriteLine($"Boa Manhã {nome}");
        break;
    case 3:
        Console.WriteLine($"Boa Manhã {nome}");
        break;
    default:
        Console.WriteLine("Opcao Invalida");
        break;
}*/