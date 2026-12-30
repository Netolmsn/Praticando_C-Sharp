Dictionary<int, string> produtos = new Dictionary<int, string>
        {
            { 4587963, "Teclado" },
            { 3374561, "Cadeira gamer" },
            { 2456987, "Notebook" },
            { 6356984, "Teclado" },
            { 8647921, "Mouse" }
        };

Console.WriteLine(produtos[6356984]);

Dictionary<string, string> palavras = new Dictionary<string, string>
        {
            {"olá", "Hello"},
            {"mundo", "world"}
        };

Console.WriteLine(palavras["olá"]);