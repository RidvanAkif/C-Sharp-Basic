Console.WriteLine("Program yapmaya çalışıyoruz");


Console.WriteLine("İşlem fonksiyonları");
int c = 20;
int d = 30;
int cevap = 0;
static int Alan(int a,int b,int sonuc)
{
    sonuc = a * b;

    return sonuc;
}
 cevap = Alan(c,d,cevap);
Console.WriteLine($"cevap:{cevap}");


