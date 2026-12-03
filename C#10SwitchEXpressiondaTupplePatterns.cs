using System;
using System.ComponentModel;
namespace Tupplewhichinsideswitchexpression
{
}
class Program
{
static void Main(string[]args)
    {
     int yas=31;
     string isim=Enez;
     string mesaj=(isim,yas) switch 
     {
      ("Enez",31) => mesaj = "Enez Bey", 
      ("Furkan",21) => mesaj = "Furkan Bey",
      ("Ridvan",11)=>mesaj="Rıdvan Bey"
     };

      Console.WriteLine(isim,yas)   ;
   

    }


}