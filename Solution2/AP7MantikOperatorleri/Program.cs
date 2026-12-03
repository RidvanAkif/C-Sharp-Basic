int a = 5, b = 10;
Console.WriteLine("c değerini giriniz:");
int? c = int.Parse(Console.ReadLine());

Console.WriteLine($"{a}!={b}={a!=b}");
Console.WriteLine($"{a}>{b}={a>b}");
Console.WriteLine($"{a}<{b}");