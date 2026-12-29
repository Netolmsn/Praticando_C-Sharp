int minutos = 250;

int horas = minutos / 60;
Console.WriteLine(horas);
int minutoDasHoras = minutos % 60;
Console.WriteLine(minutoDasHoras);

Console.WriteLine($"O tempo total é de {horas} horas e {minutoDasHoras} minutos.");
