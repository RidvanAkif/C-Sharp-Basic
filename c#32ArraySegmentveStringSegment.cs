using System;
using Microsoft.Extension.Orimitives;
using System.Text;
using System.Runtime.CompilerServices;
namespace Segmentler
{
    class Program
    {
        static void Main(string[]args)
        {
            int[]sayilar={3,4,5,6,7,8,9,0,1,2};
            int[]sayilar2=sayilar[2..5];

            ArraySegment<int>segment1=new ArraySegment<int>(sayilar);
            ArraySegment<int>segment2=new ArraySegment<int>(sayilar1(2..5));//2. index ,5 sıra no 
//Slice özelliği 

ArraySegment<int>segment=new ArraySegment<int>(sayilar);
ArraySegment<int>segment1=segment.Slice(0,3);
ArraySegment<int>segment2=segment.Slice(4,8);

//StringSegment için Microsoft.Extension.Orimitives paketinin yüklenmesi gerekir ve yukarıda tanımlanmalı.

string text="Sabah olmadan";
StringSegment segment5=new StringSegment(text,2,5); //3. karakterden 5 ilerle


//String Builder sınıfı
StringBuilder builder =new StringBuilder();
Builder.Append(isim);
Builder.Append(" ");
Builder.Append(soyisim);
Console.WriteLine(builder.ToString);
        }
    }


}