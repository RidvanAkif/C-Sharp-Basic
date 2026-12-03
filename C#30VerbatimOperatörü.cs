using System;
using System.Transactions;
namespace VerbatimOperator
{
    class Program
    {
        static void Main(string[]args)
        {
           
        /*3 kullanımı var birincisi keyword isimleri gibi tanımlanmış isimlerle değişken tanımlamak 
         ikincisi ise parantez içinde özel karakter kullanımının asıl metin değeriyle okunabilmesi
         üçüncü olarak çift tırnak arasındaki cümleler tek satırda yazılma zorunlulugunu kaldırır ve bunların arasına gizli + koyar */

         int @void=34;
         Console.WriteLine(@void);

    
            string metin=@"""Ali aslan oğlum benim""";   
            Console.WriteLine(metin);




        string alan=@"birak ,kaybettiğin duygularini bilimselmiş gibi 
        açiklamana gerek yok ben zaten beni sevmediğini biliyorum
        sadece ne kadar ileri gidebilirsin diye merak ettim
        bilirsin hep motorlara merakim oldu";
      
      string isim="Ridvan",soyisim="dal";

      string Mail_Message=@$"merhaba ben {isim}{soyisim}";
        }
    }
}