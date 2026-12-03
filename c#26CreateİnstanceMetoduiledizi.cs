using System;
namespace CreateInstance
{
    class Program
    {
    static void Main(string[]args)
        {
        Array dizi= Array.CreateInstance(typeof (int),4); //tek boyutlu 4 elemanlı dizi;
         Array metin=Array.CreateInstance(typeof(string),4,5,6);   //3 boyutlu bir dizi;
         Console.WriteLine(metin.Rank);
         Console.WriteLine(dizi.Rank);

        }    
    }
}