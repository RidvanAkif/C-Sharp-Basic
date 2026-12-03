using System;
namespace Csharp
{
 class Program
    {
        
      static void Main(string[]args)
        {
          int a=45;
          string b="Dorgeles Nene";

          switch(a)
            {
              case 14 when(b=="yiğit Efe Demir"):
              Console.WriteLine("Yiğit 14 Numara");
              break;
              case 37 when(b=="Milan Skriniar"):
              Console.WriteLine("Milan Skriniar 37 Numara");
              break;
              case 45 when(b="Dorgeles Nene"):
              Console.WriteLine("Clutch Time Hero 45");
              break;
              default:
              Console.WriteLine("Eşleşme Bulunamadi");
              break;

            }       

        }    
    }   

}
