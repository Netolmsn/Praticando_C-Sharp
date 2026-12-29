decimal salarioAtual = 1255.50m;
decimal aumentoSalarial = 0.10m;
decimal novoSalario = salarioAtual + (salarioAtual * aumentoSalarial / 100);

Console.WriteLine($"Novo salário após aumento de 10% é de {novoSalario:F2} reais");