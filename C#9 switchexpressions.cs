using System;
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;
namespace Switchexpressionkullanim
// 1. ADIM: Global değişkenlerin tutulacağı sınıf
{
public static class GlobalDegiskenler
{
    // 'public' her yerden görünmesini, 'static' ise ortak bellek alanında tutulmasını sağlar.
    public static int a = 5;
    public static string b = "mesaj";
}
class Program
{
    static void Main(string[] args)
    {
       switch(GlobalDegiskenler.a)
            {      
             case 1:
             Console.WriteLine("unproffesional attitude");
             break;
             case 2 when(GlobalDegiskenler.b="masaj"):
            Console.WriteLine("False Nine");
            break;
            case 3:
            goto case 4;
            break;
            case 4 when(GlobalDegiskenler.b="mesaj"):
            Console.WriteLine("Mesaj yazmayi basardin aferin kucuk kurt");
            break;
            default:
            break;
        
            }
     
        static void SanaSevdayaGeldum()
            {
                
           GlobalDegiskenler.a=5;
           GlobalDegiskenler.b="Mesaj" switch
           {
              5 when GlobalDegiskenler=="Mesaj"=> "Ridvan",
              var x when x == 7&& x %2==1  =>"C#",
              2=>"Rize", 
              1=>"Why are you laughing"
            };

            }















    }



}
    }