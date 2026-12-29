List<string> nomes = new List<string> { "Ana", "Carlos", "Mariana", "João", "Lúcia" };

foreach(string nome in nomes)
{
    Console.WriteLine(nome);
}

Console.WriteLine("------------------------");

nomes.Sort();
foreach(string nome in nomes)
{
    Console.WriteLine(nome);
}

Console.WriteLine("------------------------");

nomes.Reverse();
foreach(string nome in nomes)
{
    Console.WriteLine(nome);
}

Console.WriteLine("------------------------");

nomes.Remove("Ana");
nomes.Add("Ana");
foreach(string nome in nomes)
{
    Console.WriteLine(nome);
}

Console.WriteLine($"A pessoa sorteada na posição 3 foi a: {nomes[3]}");

//Usando Join
List<string> nomes = new List<string> { "Ana", "Carlos", "Mariana", "João", "Lúcia" };
 
Console.WriteLine("Lista original:");
Console.WriteLine(string.Join(", ", nomes));
 
nomes.Sort();
Console.WriteLine("\nApós Sort (ordem alfabética):");
Console.WriteLine(string.Join(", ", nomes));
 
nomes.Reverse();
Console.WriteLine("\nApós Reverse (ordem invertida):");
Console.WriteLine(string.Join(", ", nomes));
 
string primeiroNome = nomes[0];
nomes.Remove(primeiroNome);
nomes.Add(primeiroNome);
Console.WriteLine("\nApós remover o primeiro e adicioná-lo no fim:");
Console.WriteLine(string.Join(", ", nomes));
 
Console.WriteLine($"\nA pessoa sorteada foi: {nomes[3]}");