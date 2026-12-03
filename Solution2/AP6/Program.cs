//İşlem Operatörleri

int a = 5, b = 3;

 int toplam = a + b;
Console.WriteLine($"sonuc:{toplam}");
Console.WriteLine($"eksi:{a}-{b}={a-b}");

int c = a * b;
Console.WriteLine($"çarpım:{c}");

var e = a / b;
var d = b / a;
Console.WriteLine("e değişkeninin tipi: {e.GetType()}");
Console.WriteLine("e değişkeninin tipi: {d.GetType()}");


int arttirma = ++a;
Console.WriteLine($"a\n");
int azaltma = --a;
Console.WriteLine($"a\n");


f = a % b;
Console.WriteLine($"a nın b ye bölümünden kalanı:{f}");