Dictionary<string, decimal> notas = new Dictionary<string, decimal>();

notas.Add("Ana", 8.75m);
notas.Add("Bruno", 6.90m);
notas.Add("Clara", 9.25m);

foreach (var aluno in notas)  
{  
      Console.WriteLine($"Aluno: {aluno.Key} - Nota: {aluno.Value}");
}