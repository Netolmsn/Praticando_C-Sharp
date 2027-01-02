class Pedido
{
    public string NumeroPedido;
    public string NomeCliente;
    public string Status;
    public Pedido(string numeroPedido, string nomeCliente, string status)
    {
        NumeroPedido = numeroPedido;
        NomeCliente = nomeCliente;
        Status = status;
    }
    public void AtualizarStatus(string novoStatus)
    {
        if(novoStatus != Status)
        {
            Status = novoStatus;
            Console.WriteLine($"Status Atualizado: {Status}");
        }
        else
        {
            Console.WriteLine("Não foi possivel atualizar o status");
        }
    }
    public void ExibirPedido()
    {
        Console.WriteLine(NumeroPedido);
        Console.WriteLine(NomeCliente);
        Console.WriteLine(Status);
    }
}
