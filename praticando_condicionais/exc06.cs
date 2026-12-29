Console.Write("Digite o primeiro numero: ");
int num1 = int.Parse(Console.ReadLine());

Console.Write("Digite o segundo numero: ");
int num2 = int.Parse(Console.ReadLine());

Console.Write("\nDigite a operação que deseja realizar (+, -, *, /): ");
string operacao = Console.ReadLine();

/*switch (operacao)
{
    case "+":
        Console.WriteLine(num1 + num2);
        break;
    case "-": 
        Console.WriteLine(num1 - num2);
        break;
    case "*":
        Console.WriteLine(num1 * num2);
        break;
    case "/":
        Console.WriteLine(num1 / num2);
        break;
    default:
        Console.WriteLine("Opcao Invalida");
        break;
}*/

int resultado;

resultado = operacao switch

{
    "+" => num1 + num2,
    "-" => num1 - num2,
    "*" => num1 * num2,
    "/" => num1 / num2,
    _ => 0
};

Console.WriteLine(resultado);


/*switch (operacao)
{
    case "+":
        Console.WriteLine(num1 + num2);
        break;
    case "-": 
        Console.WriteLine(num1 - num2);
        break;
    case "*":
        Console.WriteLine(num1 * num2);
        break;
    case "/":
        Console.WriteLine(num1 / num2);
        break;
    default:
        Console.WriteLine("Opcao Invalida");
        break;
}*/