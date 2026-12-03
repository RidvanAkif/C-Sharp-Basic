using System;
namespace İfprojeleri
{
    class Program
    {
        static void Main(string[] args)
        {
            char a;
            int sayi1, sayi2;
            Console.WriteLine("Lütfen yapacağınız işlemi seçiniz:");
           
            a = Convert.ToChar(Console.ReadLine());
            Console.WriteLine("Lütfen iki sayı giriniz:");
            sayi1 = Convert.ToInt32(Console.ReadLine()); 
            sayi2 = Convert.ToInt32(Console.ReadLine()); 
            if (a == '+')
            {
                Console.WriteLine($"Toplama işleminin sonucu: {sayi1 + sayi2}");
            }
            else if (a == '-')
            {

                Console.WriteLine($"Çıkarma işleminin sonucu: {sayi1 - sayi2 }");

            }
            else if (a == '*')
                {
                    Console.WriteLine($"Çarpma işleminin sonucu:{sayi1 * sayi2}");
                }
                else if (a == '/')
                {
                    Console.WriteLine($"Bölme işleminin sonucu:{sayi1 / sayi2} ");

            }
            else
            {
                Console.WriteLine("Geçersiz işlem seçtiniz.");
            }
        }
    }
}