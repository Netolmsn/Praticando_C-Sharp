class ContaBancaria
{
    public int NumeroConta;
    public double Saldo = 1000;

    public void Depositar(double valor)
    {
        if (valor <= 0)
        {
            throw new ArgumentException("O valor do depósito deve ser maior que zero.");
        }

        Saldo += valor;
    }
    public void ExbirContaSaldo()
    {
        Console.WriteLine(NumeroConta);
        Console.WriteLine(Saldo);
    }
}