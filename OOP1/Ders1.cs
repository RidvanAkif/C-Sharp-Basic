using Systems;
namespace HelloWorlApp
{
    class Öğrenci
    {
     public string ad;
     public string soyad;
     public string ogr_no;

// public Ogrenci(string isim string soyisim string no ){
//ogr_no=no
//ad=isim
//soyad=soyisim
//}

//Ogrenci01=new Ogrenci("23434535","Ali","Dal");
//şeklinde de yazılabilir


//}
    
  static void Main(string[] args)
        {
            Ogrenci ogr01=new Ogrenci();
            ogr01.ogr_no="1240606024";
            ogr01.ogr.soyad="Canbay";
            ogr01.ogr01.ad="Xerdan";



            Ogrenci ogr02=new Ogrenci();
            ogr02.ogr_no="23453242";
            ogr02.ogr_ad="Sinan";
            ogr02.ogr_soyad="Salman";

            Console.WriteLine("ogr01.ogr_ad"+"ogr01.ogr_soyad"+"ogr01.ogr_no");

        }

}
}