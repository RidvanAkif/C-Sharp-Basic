using System;
using System.Runtime.InteropServices.Marshalling;
namespace switchcase
{
    class Program
{
    static void Main(string[]args)
    {
        
    int number=34;
    switch(number)
            {
                case 34:
                Console.WriteLine("number is right");
                break;
                case 35 when(number%3==1):
                Console.WriteLine("number is wrong");
                break;
                case 36:
                goto case 34;
                default:
                Console.WriteLine("tekrar sayi giriniz");
                break;
            }






    }
}
}