Dictionary<string, string> tarefas = new Dictionary<string, string>()  
        {  
            { "Refatorar módulo de login", "Ana" },  
            { "Testar API de pagamentos", "Pedro" }  
        };

/*foreach (var work in tarefas)
{
    Console.WriteLine($"ID: {work.Key} - Item: {work.Value}");
}*/

Console.WriteLine("-------------------");

tarefas.Clear();

tarefas.Add("Implementar autenticação OAuth", "João");  
tarefas.Add("Otimizar consultas SQL", "Maria");  
tarefas.Add("Atualizar documentação", "Carlos");

Console.WriteLine("Tarefas do próximo sprint: ");
foreach (var work in tarefas)
{
    Console.WriteLine($"ID: {work.Key} - Item: {work.Value}");
}