List<string> produtosPrincipal = new List<string> { "Mouse", "Teclado", "Monitor", "Joystick"};  
List<string> produtosSecundaria = new List<string> { "Headset", "Webcam", "Smartphone", "Mousepad" };

foreach(string produto in produtosSecundaria)
{
    produtosPrincipal.Add(produto);
}

Console.WriteLine("Lista consolidada: ");
foreach (string produto in produtosPrincipal)
{
    Console.WriteLine(produto);
}