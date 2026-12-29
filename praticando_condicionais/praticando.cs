/*bool conexaoAtiva = false;

if (conexaoAtiva)
{
    Console.WriteLine("Iniciando o jogo!");
}
else
{
    Console.WriteLine("Conexao perdida");
}*/

double valorCompra = 300.00;
bool clienteVip = true;

if (valorCompra > 300 && clienteVip)
{
    double desconto = valorCompra * 0.12;
    Console.WriteLine($"Você ganhou {desconto:F2} reais de desconto");
}
else if (valorCompra < 300 )
{
    Console.WriteLine($"Você ganhou o estacionamento gratuito!!");
}
else if (valorCompra == 300)
{
    double direito = 300.00 - valorCompra;
    Console.WriteLine($"O desconto só é válido para compras acima de 300 reais");
}
else
{
    double diferenca = 300.00 - valorCompra;
    Console.WriteLine($"Para ganhar o desconto faltou {diferenca:F2} reais de compra");
}