int numeroSecreto = 6;
int chute;


while (true)
{
    Console.Write("Digite o numero secreto entre 1 e 25: ");
    chute = int.Parse (Console.ReadLine());
    
    if (chute == numeroSecreto)
    {
        Console.WriteLine("Você acertou o número secreto");
        break;
    }
    else
    {
        Console.WriteLine("Você errou o numero secreto");
    }

}

