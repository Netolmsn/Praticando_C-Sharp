Console.Write($"\nDigite o código do produto escolhido (1 ou 2): ");
int produto = int.Parse(Console.ReadLine());

if (produto == 1)
{
    Console.WriteLine("O seu produto é perecivel");
}
else if (produto == 2)
{
    Console.WriteLine("O seu produto não é perecivel");
}
else
{
    Console.WriteLine("O código do produto é invalido");
}
