Console.Write("Digite sua idade: ");
int idade = int.Parse(Console.ReadLine());

if (idade < 0)
{
   Console.WriteLine("\nIdade invalida, digite um numero positivo");
}
else if(idade <= 12)
{
    Console.WriteLine("Classificação: Infantil");
}
else if (idade <= 17)
{
    Console.WriteLine("Classificação: Adolescente");
}
else if (idade <= 59)
{
    Console.WriteLine("Classificação: Adulto");
}
else
{
    Console.WriteLine("Classificação: Idoso");
}