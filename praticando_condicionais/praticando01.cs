/*Console.Write("Digite o número da opção: ");
int opcao = int.Parse(Console.ReadLine());

switch (opcao)
{
    case 1:
        Console.WriteLine("Mostrando produtos...");
        break;
    case 2:
        Console.WriteLine("Pedido Realizado!!");
        break;
    case 3:
        Console.WriteLine("Saindo....");
        break;
    default:
        Console.WriteLine("Opcao Invalido");
        break;
}*/

Console.Write("Digite o número da opção(1, 2 ou 3): ");
int opcao = int.Parse(Console.ReadLine());

string escolha;

escolha = opcao switch
{
    1 => "Mostrando produtos...",
    2 => "Pedido Realizado!!",
    3 => "Saindo....",
    _ => "Opcao Invalido"
};

Console.WriteLine(escolha);



/*Console.Write("Digite o tipo de Cliente (Comum, VIP, Premium): ");
string tipoCliente = Console.ReadLine();

decimal desconto;

desconto = tipoCliente switch
{
    "Comum" => 0.05m,
    "VIP" => 0.10m,
    "Premium" => 0.15m,
    _  => 0.00m

};

Console.WriteLine(desconto);*/