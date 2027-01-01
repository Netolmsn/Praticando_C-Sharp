/*Livro book1 = new Livro();
book1.titulo = "Dossie";
book1.autor = "Dom";

Livro book2 = new Livro();
book2.titulo = "Baile";
book2.autor = "Cedric";

book1.ExibirCatalogo();
book2.ExibirCatalogo();*/

/*Passagem ticket = new Passagem("Leandro Santos", "Sao Paulo");

ticket.ExibirDados();*/

/*ContaBancaria conta = new ContaBancaria();
conta.NumeroConta = 12345;

conta.Depositar(500.00);
conta.ExbirContaSaldo();*/

/*Funcionario agente = new Funcionario("Carlos Pereira", "Assistente Administrativo");
 
Console.WriteLine("Funcionário: " + agente.Nome);
Console.WriteLine("Cargo Atual: " + agente.Cargo);
 
agente.Promover("Assistente Administrativo");
agente.Promover("Analista de Projetos");
 
Console.WriteLine("--- Após promoção ---");
Console.WriteLine("Funcionário: " + agente.Nome);
Console.WriteLine("Cargo Atual: " + agente.Cargo);*/

/*Retangulo retangulo = new Retangulo(12, 14);

retangulo.CalcularArea();*/

/*Filme filme = new Filme("Matrix", 16);
filme.ExibirResultado(14);
filme.ExibirResultado(20);*/

Pedido pedido = new Pedido("001", "Ana Silva", "Pendente");
pedido.ExibirPedido();
pedido.AtualizarStatus("Pendente");
pedido.AtualizarStatus("Enviado");
pedido.ExibirPedido();

