Console.Write($"\nDigite a nota do aluno: ");
decimal nota = decimal.Parse(Console.ReadLine());

if (nota >= 9 )
{
    Console.WriteLine("A sua nota é A");
}
else if (nota >= 7)
{
    Console.WriteLine("A sua nota é B");
}
else if (nota >= 5)
{
    Console.WriteLine("A sua nota é C");
}
else
{
    Console.WriteLine("A sua nota é D");
}
