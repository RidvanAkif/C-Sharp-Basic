using System;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace isimlendirmevedeğişkenler
{

    class Program
    {


        static void Main(string[] args)

        {
            #region
            int a;
            Boolean b = false;
            string c = "Merhaba";
            char d = 'A';
            /* Snake case değişken tipi kullanımı örneği
             * int sayi_bir=5;*/
            #endregion

            #region



            // Tanımlama ve Atama
            var kisi = (Id: 1, Ad: "Ahmet", Yas: 25);

            // Kullanım
            Console.WriteLine(kisi.Ad); // Ahmet
            Console.WriteLine(kisi.Yas); // 25

            #endregion

            //var örtük türleme yapar ve kendisi seçer derleyici hangi değişken türü olduguna 





            // Tuple'ı parçalara ayırarak değişkenlere atama
            var (id, ad, yas) = (1, "Ahmet", 25);

            // Artık doğrudan değişken isimlerini kullanabilirsiniz
            Console.WriteLine(ad); // Ahmet




            //Eğer değerlerden birine ihtiyacınız yoksa, atılmış değişken(discard) olan alt tire _ kullanabilirsiniz:

           
           // C#

            // Sadece ad ve yas'ı al, id'yi görmezden gel
            var (_, ad, yas) = (1, "Ahmet", 25);

            //sayılar 100000 şeklinde değilde 100_000 şeklinde yazılabilir bu okunurluğu artırır




        }
    }
}