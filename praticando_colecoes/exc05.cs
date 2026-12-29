List<string> mensagem = new List<string>
{
    "o", "d", "n", "u", "m", " ", "á", "l", "o"
};

/*Console.WriteLine(mensagem[8]);
Console.WriteLine(mensagem[7]);
Console.WriteLine(mensagem[6]);
Console.WriteLine(mensagem[5]);
Console.WriteLine(mensagem[4]);
Console.WriteLine(mensagem[3]);
Console.WriteLine(mensagem[2]);
Console.WriteLine(mensagem[1]);
Console.WriteLine(mensagem[0]);*/

//opcao simplificada
mensagem.Reverse();
 
foreach(string texto in mensagem)
{
    Console.WriteLine(texto);
}