List<int> scores = new List<int>();

scores.Add(150);
scores.Add(90);
scores.Add(200);
scores.Add(120);
scores.Add(150);
scores.Add(80);
scores.Add(180);
scores.Add(200);

scores.Sort();
foreach(int numeros in scores)
{
    Console.WriteLine(numeros);
}
