using System;

Console.WriteLine("Program2");
Console.WriteLine("Verilen sayıların bölümünü bulan program");

Console.Write("Dizide kaç sayı istiyorsunuz: ");
int boyut = Convert.ToInt32(Console.ReadLine());

int[] dizi = new int[boyut];

for (int i = 0; i < boyut; i++)
{
    Console.Write($"{i + 1}. sayıyı giriniz: ");
    dizi[i] = Convert.ToInt32(Console.ReadLine());
}


SayiBolumu(dizi);



void SayiBolumu(int[] gelenDizi)
{
    Console.Write("Sayıları kaça bölmek istiyorsunuz?: ");
    int bolen = Convert.ToInt32(Console.ReadLine());

   
    while (bolen == 0)
    {
        Console.Write("0'a bölemezsin dostum, başka sayı gir: ");
        bolen = Convert.ToInt32(Console.ReadLine());
    }

    Console.WriteLine("\n--- Sonuçlar ---");

 
    for (int i = 0; i < gelenDizi.Length; i++)
    {
        double sonuc = (double)gelenDizi[i] / bolen;
        Console.WriteLine($"{i + 1}. sayı ({gelenDizi[i]}) / {bolen} = {sonuc}");
    }
}