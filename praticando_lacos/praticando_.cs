/*int contador = 10;

while(contador >= 1)
{
    Console.WriteLine(contador);
    contador --;
}
Console.WriteLine("\nA contagem chegou ao fim!\n");*/

/*int contador = 0;
do
{
    Console.WriteLine(contador);
    contador --;
} while(contador >= 1);

Console.WriteLine("\nA contagem chegou ao fim!\n");*/


int opcao;

do
{
    Console.WriteLine("\nMenu");
    Console.WriteLine("1 - Ver Produtos");
    Console.WriteLine("2 - Pedido Realizado");
    Console.WriteLine("0 - Sair");

    Console.Write("Digite o número da opção(1, 2 ou 0): ");
    opcao = int.Parse(Console.ReadLine());

    switch (opcao)
    {
        case 1:
            Console.WriteLine("Mostrando produtos...");
            break;
        case 2:
            Console.WriteLine("Pedido Realizado!!");
            break;
        case 0:
            Console.WriteLine("Saindo....");
            break;
        default:
            Console.WriteLine("Opcao Invalido");
            break;
    }
    Thread.Sleep(1000);
    Console.Clear(); 
} while(opcao != 0);
