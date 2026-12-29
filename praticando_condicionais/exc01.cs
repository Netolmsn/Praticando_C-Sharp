Console.Write("Digite o saldo: ");
decimal saldo = decimal.Parse(Console.ReadLine());

if (saldo > 0)
{
    Console.WriteLine("Seu saldo é positivo");
}
else if (saldo == 0)
{
    Console.WriteLine("Seu saldo é zero");
}
else
{
    Console.WriteLine("Seu saldo é negativo");
}