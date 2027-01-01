class Retangulo
{
    public int Altura;
    public int Largura;

    public Retangulo(int altura, int largura)
    {
        Altura = altura;
        Largura = largura;
    }

    public void CalcularArea()
    {
        int area = Altura * Largura;
        Console.WriteLine($"Area: {area}");
    }
}