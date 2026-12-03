Console.WriteLine("Referans tipli değişkenklerin kalıcı olarak değer değiştirmesi(adres işlemleri yüzünden )\n");
int a = 20, b = 30;

 void SwapArray(int a,int b)
{
    int temp = a;
    a = b;
    b = temp;
}
SwapArray(a, b);
Console.WriteLine($"a:{a},b:{b}\n");




int[] dizi = { 20, 30 };
Console.WriteLine("Diziyle yapılan Değişiklik");

void SwapNumbers(int[] dizi)
{
    int temp = dizi[0];
    dizi[0] = dizi[1];
    dizi[1] = temp;

}
SwapNumbers(dizi);
Console.WriteLine($"a:{dizi[0]},b:{dizi[1]}");
