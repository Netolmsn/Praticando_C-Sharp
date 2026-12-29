/*int contador = 10;
while(contador >= 1)
{
    Console.WriteLine(contador);
    contador --;
}
Console.WriteLine("\nA contagem chegou ao fim!\n");

for (int contador = 10; contador >= 1; contador--)
{
    Console.WriteLine(contador);
}
Console.WriteLine("\nA contagem chegou ao fim!\n");*/


/*List <string> funcionarios = new List<string>
        {
            "João-Gerente-8500",
            "Maria-Analista de Sistemas-6200",
            "Carlos-Desenvolvedor-5500",
            "Ana-Designer-4800",
            "Pedro-Suporte Técnico-3900",
            "Fernanda-Coordenadora de Projetos-7300",
            "Ricardo-Contador-6000",
            "Juliana-RH-4500"
        };

for (int i = 0; i <= funcionarios.Count; i++)
{
    var nome = funcionarios[i].Split("-")[0];
    if(nome.Equals("Fernanda"))
    {
        Console.WriteLine($"Dados do funcionário buscado: {funcionarios[i]}\n");
        break;
    }
}

for (int i = 0; i < funcionarios.Count; i++)
{
    var salario = funcionarios[i].Split("-")[2];
    int salarioInt = int.Parse(salario);
    if(salarioInt > 5300)
    {
        continue;
    }
    Console.WriteLine($"Dados do funcionário buscado: {funcionarios[i]}");
}*/

List <string> funcionarios = new List<string>
        {
            "João-Gerente-8500",
            "Maria-Analista de Sistemas-6200",
            "Carlos-Desenvolvedor-5500",
            "Ana-Designer-4800",
            "Pedro-Suporte Técnico-3900",
            "Fernanda-Coordenadora de Projetos-7300",
            "Ricardo-Contador-6000",
            "Juliana-RH-4500"
        };

foreach (string funcionario in funcionarios)
{
    var nome = funcionario.Split("-")[0];
    if(nome.Equals("Fernanda"))
    {
        Console.WriteLine($"Dados do funcionário buscado: {funcionario}\n");
        break;
    }
}
