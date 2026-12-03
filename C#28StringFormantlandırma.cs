using System;
namespace StringFormat
{
  class Program
    { 
        static void Main(string[]args)
        {
         int yas=20,TcNo=232323232323;
         string isim="Altan",soyisim="Tek isim sahibiyim efendim Altan";
         bool Medeni_Durum=true;

         Console.WriteLine("Yaş:"+yas+",Tc Numarasi:"+TcNo+",İsminiz:"+isim+",soyisminiz:"+soyisim+",medeni durumunuz:"+Medeni_Durum+"");

         string a=string.Format("Tc Numarasi:{0} olan {1}{2} kişinin şahsi bilgileri yaşi{3},Medeni Durumu:{4}",TcNo,isim,soyisim,yas,Medeni_Durum?"Evli":"Bekar");  //EVLİ YA DA BEKAR DEĞERİ DÖNDÜRMEK İÇİN Ternary kullanıyoruz.
         

        Console.WriteLine($"Tc Numarasi:{TcNo}olan{isim}{soyisim}şahsin bilgileri |yaş:{yaş},|Medeni Hal:{(Medeni_Durum?"Evli":"Bekar")}");



















        }
    }  

}