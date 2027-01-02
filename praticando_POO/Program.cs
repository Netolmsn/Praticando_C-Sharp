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

/*Pedido pedido = new Pedido("001", "Ana Silva", "Pendente");
pedido.ExibirPedido();
pedido.AtualizarStatus("Pendente");
pedido.AtualizarStatus("Enviado");
pedido.ExibirPedido();*/

/*Consulta reagendamento = new Consulta("Neto", "Ana Maria", new DateTime(2030, 1, 1));
reagendamento.ExibirResumo();
reagendamento.Reagendar(new DateTime(2030, 1, 15));
reagendamento.ExibirResumo();*/

/*InformacaoTecnica info = new InformacaoTecnica(1500, "Windows/Mac");
ProdutoDigital produto = new ProdutoDigital("Photoshop", 89.99, info);
produto.ExibirDetalhes();*/

Produto produto = new Produto("Caneta Azul", 20);
produto.Retirar(5);
produto.ExibirEstoque();
produto.Retirar(30);
