using System;
namespace trycatch2
{
    class Program
    {
    static void Main(string[] args)
        {
        try{
          int sayi1=0,sayi2=10;
          int a=sayi2/sayi1;  

          Console.WriteLine("cevap:"+ a);
        }
         catch(Exception hata)
            {
             Console.WriteLine("Mesaj:"+ hata.Message);
            }
        }
  
    }

}