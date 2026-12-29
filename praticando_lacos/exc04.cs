List<string> alunos = new List<string> { "Ana", "Carlos", "Bianca", "João", "Marina" };
 
Console.WriteLine("Digite o nome do aluno:");
string nomeBusca = Console.ReadLine();
int indice = 0;
bool encontrado = false;
 
while (indice < alunos.Count)
{
    if (alunos[indice] == nomeBusca)
    {
        encontrado = true;
        break;  
    }
    indice++; 
}
 
if (encontrado)
{
    Console.WriteLine($"Aluno encontrado na posição: {indice}");
}
else
{
    Console.WriteLine("Aluno não está presente na lista");
}