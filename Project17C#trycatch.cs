using System;
namespace Try_catch
{
    class Program
    {
    static void Main(string[]args)
        {
      
      Console.WriteLine("Lutfen birinci sayiyi giriniz:");
      int sayi1=0, sayi2=0;
            try
            {
          sayi1=int.Parse(Console.Readline());         
          Console.WriteLine("Lutfen ikinci sayiyi giriniz");
          sayi2=int.Parse(Console.Readline());
         Console.Writeline("Toplam :"+(sayi1+sayi2));
            }
            catch
            {
                Console.Writeline("Lutfen dogru bir ifade giriniz.");
            }
            
        }


    }


}