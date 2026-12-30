Dictionary<int, string> inventario = new Dictionary<int, string>()
        {
            { 1, "Espada Longa" },
            { 2, "Arco Curto" },
            { 3, "Escudo de Ferro" }
        };

foreach (var itens in inventario)  
{  
      Console.WriteLine($"ID: {itens.Key} - Item: {itens.Value}");
}

Console.WriteLine("-_________________-");

inventario.Remove(2);
inventario.Add(4, "Pocao de Vida");
foreach (var itens in inventario)  
{  
      Console.WriteLine($"ID: {itens.Key} - Item: {itens.Value}");
}
