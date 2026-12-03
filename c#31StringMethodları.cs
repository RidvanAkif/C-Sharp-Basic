using System;
namespace Metodlar
{
    class Program
    {
        static void Main(string[]args)
        {
     string aşkdurdukça="Dünya döner bir gün daha yeryüzünde aşk durdukça";

#region Contains Metodu


     
      bool sonuç=aşkdurdukça.Contains("olduğum");
      Console.WriteLine(sonuç);
      #endregion
#region StartsWith Metodu

     Console.WriteLine(aşkdurdukça.StartsWith("Dünya"));
      #endregion
#region EndsWith Metodu
    Console.WriteLine(aşkdurdukça.EndsWith("durdukça"));
     #endregion
#region Equals Metodu
Console.WriteLine(aşkdurdukça.Equals("mehmet"));
#endregion
#region Compare Metodu
string metin="Eller vardi uzandim dokundum bir anda taş oldular";
Console.WriteLine(string.Compare(metin,z));
Console.WriteLine(string.Compare(metin,5,metin,8,3));
int sonuç=string.Compare(metin,aşkdurdukça); //eşitse 0 değilse 1 veya -1 ASCII kodlarına bağlı
#endregion
#region CompareTo Metodu

string s1 = "Ankara";
string s2 = "İstanbul";

int sonuc = s1.CompareTo(s2); 

if (sonuc < 0) 
    Console.WriteLine("Ankara, İstanbul'dan önce gelir.");
else if (sonuc > 0)
    Console.WriteLine("Ankara, İstanbul'dan sonra gelir.");
else
    Console.WriteLine("İkisi de aynı.");
#endregion
#region IndexOf Metodu

Console.WriteLine(aşkdurdukça.IndexOf("bir"));  //index değerini döndürür yoksa -1 döner.
int indexno=aşkdurdukça.IndexOf("bir");
#endregion
#region Insert Metodu
aşkdurdukça.Insert(55,"Dünya döner her bir yana sen bir yana ben bir yana");
#endregion
#region Remove Metodu
Console.WriteLine(aşkdurdukça.Remove(12,3));
#endregion
#region Replace Metodu

Console.WriteLine("Dünya","Güneş"); //cahr da da olur char döndürür bu string döndürür.
#endregion
#region Split Metodu
string[] dizi=aşkdurdukça.Split('a'); //her a harfini gördüğünde böler ve bir dizi elemanı yapar bunu da dizi olarak döndürür.
#endregion
#region Substring Metodu
string gazap_üzümleri="Bireysel değil organize";
Console.WriteLine(gazap_üzümleri(5,10));
#endregion
#region ToLower,ToUpper Metotlar
Console.WriteLine(aşkdurdukça.ToLower);
Console.WriteLine(aşkdurdukça.ToUpper);

#endregion
#region Trim Metodu
Console.WriteLine(aşkdurdukça.Trim()); // boşlukları siler.
#endregion
#region TrimEnd TrimStart Metodu
Console.WriteLine(metin.TrimEnd);
Console.WriteLine(metin.TrimStart);
#endregion


        }
    }
}