using System;
namespace İsprimitve
{  
class Program
    {
        static void Main(string[] args)
        {
            // Use the correct Type property name (ASCII 'I') - IsPrimitive
            Console.WriteLine(typeof(char).IsPrimitive);
        }
        /* Ram de tutulan değişkenler değer türlü değişkenlerdir . Değer türleri stack de tutulur.Primitive type ---> türetilmemiş veridir.
         * bir veri inte tanımlandıysa char tipinde yazılamaz. Boolean türü false ya da true döndürür.
         */
    }
    }
        /*Ram de tutulan değişkenler değer türlü değişkenlerdir . Değer türleri stack de tutulur.Primitive type ---> türetilmemiş veridir.
         * bir veri inte tanımlandıysa char tipinde yazılamaz. Boolean türü false ya da true döndürür. Heap kısmında ramde nesneleri tutarız.Stack kısmında ise değişkenleri daha doğrusu değer türlü değişkenleri
         * metotların bellek adresleri de stack de tutulur. Primitive type lar ise değer türleridir*/
    
