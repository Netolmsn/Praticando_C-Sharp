Console.Write("Digite o código de recompensa (DOBRAR, CURAR, OURO, ESPECIAL): ");
string recompensa = Console.ReadLine();

/*switch (recompensa)
{
    case "DOBRAR":
        Console.WriteLine("Parabens! Você ganhou 2x EXP por 1 hora.");
        break;
    case "CURAR":
        Console.WriteLine("Parabens! Você ganhou uma poção de cura.");
        break;
    case "OURO":
        Console.WriteLine("Parabens! Você ganhou 1000 moedas de ouro.");
        break;
    case "ESPECIAL":
        Console.WriteLine("Parabens! Você ganhou um Item lendário.");
        break;
    default:
        Console.WriteLine("Opcao Invalida");
        break;
}*/

string voucher;

voucher = recompensa switch
{
    "DOBRAR" => "Parabens! Você ganhou 2x EXP por 1 hora.",
    "CURAR" => "Parabens! Você ganhou 1000 moedas de ouro.",
    "ESPECIAL" => "Parabens! Você ganhou um Item lendário.",
    "OURO" => "Parabens! Você ganhou um Item lendário.",
    _ => "Opcao Invalida"
};

Console.WriteLine(voucher);