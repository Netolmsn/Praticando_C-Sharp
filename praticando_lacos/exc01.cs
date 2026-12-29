int valor = 0;
int valorTotal = 0;

do
{
    Console.Write("Digite o valor da venda (ou 0 para encerrar): ");
    valor = int.Parse(Console.ReadLine());
    valorTotal += valor;

}while(valor != 0 );

Console.WriteLine($"Valor total é de {valorTotal}");
