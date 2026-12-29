string [] funcionarios = {"Joao","Maria","Claudia","Oscar"};

Console.WriteLine(funcionarios[0]);
int indice = Array.IndexOf(funcionarios,"Oscar");
Console.WriteLine($"A posição do Oscar = {indice}");

Array.Sort(funcionarios);
foreach(string nome in funcionarios)
{
    Console.WriteLine(nome);
}

Console.WriteLine("---------------");
string [] novoArray = new string[5];
Array.Copy(funcionarios, novoArray, funcionarios.Length);
foreach(string nome in novoArray)
{
    Console.WriteLine(nome);
}
novoArray [4] = "Joana";
Console.WriteLine("-------------");
foreach(string nome in novoArray)
{
    Console.WriteLine(nome);
}