/*int estoque = 5;

    Console.Write("Deseja adicionar um produto ao estoque(1 - Sim | 0 - Não)? ");
    int resposta = int.Parse (Console.ReadLine());*/

/*while(resposta == 1)
{
    Console.WriteLine("Qual a quantidade deseja adicionar?")
    estoque =+ quantidade;
}*/

/*do
{
    Console.Write("Deseja adicionar um produto ao estoque(1 - Sim | 0 - Não)? ");
    int resposta = int.Parse (Console.ReadLine());

    if (resposta == 1)
    {
        Console.WriteLine()
    }
}while(resposta != 0);*/

int estoque = 5;
 
Console.WriteLine("Deseja adicionar um produto ao estoque?");
Console.WriteLine("1 - Sim | 0 - Não");
int resposta = int.Parse(Console.ReadLine());
 
while (resposta == 1)
{
    Console.WriteLine("Quantidade:");
    int quantidade = int.Parse(Console.ReadLine());
    estoque += quantidade;
 
    Console.WriteLine($"Estoque atual: {estoque}");
 
    Console.WriteLine("Deseja continuar?");
    Console.WriteLine("1 - Sim | 0 - Não");
    resposta = int.Parse(Console.ReadLine());
}
 
Console.WriteLine("Obrigado por usar nosso sistema de estoque!");
    
