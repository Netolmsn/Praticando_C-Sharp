// Receba uma senha.
// Receba um nível de acesso.
// Verifique se:
// A senha está correta (Considere a senha como 42).
// O nível de acesso é igual ou superior a 5.
// Exiba “Acesso liberado” se ambos os critérios forem atendidos, ou “Acesso negado” caso contrário.


Console.Write("\nDigite sua senha: ");
int senha = int.Parse(Console.ReadLine());
Console.Write("Digite seu nivel de Acesso: ");
int nivelAcesso = int.Parse(Console.ReadLine());


if (senha == 42 && nivelAcesso >=5 )
{
    Console.WriteLine("Acesso permitido");
    Console.WriteLine($"Nivel de acesso {nivelAcesso}");
}
else
{
    Console.WriteLine("Acesso negado");
}