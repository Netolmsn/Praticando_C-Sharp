int qtdImpares = 0;
 
for (int i = 0; i < 10; i++)
{
    Console.Write("Digite um número: ");
    int numero = int.Parse(Console.ReadLine());
 
    if (numero % 2 != 0)
    {
        qtdImpares++;
    }
}
 
Console.WriteLine($"Você digitou {qtdImpares} números ímpares.");