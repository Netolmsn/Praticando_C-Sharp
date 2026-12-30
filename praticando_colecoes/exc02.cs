string[] nomes = { "Fernanda", "Eduardo", "Gustavo", "Carolina", "Alice", "Bruno", "Daniel" };

Array.Sort(nomes);
foreach (string nome in nomes)
{
    Console.WriteLine(nome);
}

Console.WriteLine($"O terceiro nome da lista após ordenação é: {nomes[2]}");