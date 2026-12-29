List<string> listaFuncionarios = new List<string>
{
  "Joao","Maria","Claudia","Oscar"  
};

Console.WriteLine(listaFuncionarios[2]); //imprimindo a variavel da posição 2

Console.WriteLine("----------------------------");

//buscando o indice do funcionario Oscar
int indice = listaFuncionarios.IndexOf("Oscar");
Console.WriteLine($"Posicao do Oscar: {indice}");

Console.WriteLine("----------------------------");

//ordenando a lista crescente
listaFuncionarios.Sort();

foreach(string nome in listaFuncionarios)
{
    Console.WriteLine(nome);
}

Console.WriteLine("----------------------------");

//ordenando a lista decrescente
listaFuncionarios.Reverse();
foreach(string nome in listaFuncionarios)
{
    Console.WriteLine(nome);
}

Console.WriteLine("----------------------------");

//adicionando novos funcionarios.
listaFuncionarios.Add("Iasmin");
listaFuncionarios.Sort();
foreach(string nome in listaFuncionarios)
{
    Console.WriteLine(nome);
}

Console.WriteLine("----------------------------");

//removendo funcionarios
listaFuncionarios.Remove("Joao");
listaFuncionarios.Sort();
foreach(string nome in listaFuncionarios)
{
    Console.WriteLine(nome);
}
