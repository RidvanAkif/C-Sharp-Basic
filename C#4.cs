using System;
namespace Projesabitler
{
    class Program
    {
        // GLOBAL DEĞİŞKEN: Sınıfın her yerinden erişilir.
        static int sayi = 10;
        static void Main(string[]args)
            { 

              // LOCAL DEĞİŞKEN: Sadece bu metodun içinde yaşar.
        string mesaj = "Merhaba";

        Console.WriteLine(mesaj + " " + sayi); // İkisine de erişebiliriz.
        }
    }

}