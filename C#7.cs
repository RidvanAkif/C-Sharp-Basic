using System;
namespace Proje7
{
    class Program7
    {
        static void Main(string[]args)
        {
           // obeject operatörü ve cast operatörü ve var keywordü ve dynamic keywordü
           /*C# dilinde Boxing, bir değer tipinin (int, bool, struct) bir object tipine dönüştürülerek "kutulanması" ve Heap belleğe taşınmasıdır. 
           Unboxing ise bu kutunun açılarak değerin tekrar kendi tipine geri döndürülmesidir.*/

          //       1. Değişken Tanımlama (Stack bellekte)
int sayi = 123;

//2. BOXING (Değer tipini object içine paketleme)
// Stack'teki değer Heap belleğe kopyalanır.
object kutu = sayi;

 //3. UNBOXING (Object içindeki değeri kendi tipine geri döndürme)
 //Heap'teki değer stack'e geri kopyalanır. (Açıkça cast edilmelidir) maliyetli olur bu kadar kopyalama işlemi
int geriGelenSayi = (int)kutu;        
 
int a =234;
object saklama_kabi=a;
int gelgeri=(int)saklamakabi;

double ondalikliSayi = 9.75;
int tamSayi = (int)ondalikliSayi; // Sonuç: 9


var isim = "Ahmet"; // Derleyici bunu 'string' olarak belirler.
var yil = 2024;     // Derleyici bunu 'int' olarak belirler.



dynamic veri = 10;      // Şu an int gibi davranıyor
veri = "Merhaba";       // Artık bir string oldu
veri = DateTime.Now;    // Şimdi de bir tarih nesnesi

//C# dilinde dynamic anahtar kelimesi, değişkenin tip kontrolünün derleme zamanında (compile-time) değil, çalışma zamanında (run-time) yapılacağını belirtir. var ile karıştırılsa da aralarında siyah ile beyaz kadar fark vardır.


        }

    }




}