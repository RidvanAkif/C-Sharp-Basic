using System;
namespace Arraydegeratama {
  class Program
    {
    static void Main(string[] args)
        { 
       int[]dizi=new int[3];
       dizi[0]=30;
       dizi[1]=31;
       dizi[2] =32;
       Array dizi2 =dizi;

    Array dizi1=new int[4]{3,6,7,5};
    Array dizi3=new int{3,5,4,6,7};
    Array dizi4=new{"Ahmet","Mehmet","Possarabibre"};



    Array dizi5=new int[5];
    dizi5.SetValue(22,0);
    dizi5.SetValue(13,1);
    dizi5.SetValue(23,2);
    dizi5.SetValue(34,3);
    dizi5.SetValue(32,4);
   
    object value=dizi5.GetValue(1);
    Console.WriteLine(value);// object olarak aldıgı için boxlı getirir ,gerekirse açılır.












        } 








    }  
}