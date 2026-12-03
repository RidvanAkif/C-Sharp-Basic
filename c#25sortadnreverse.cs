using System;
namespace sortAndReverse
{
 class Program
    {
      static void Main(string[]args)
     {
     int[] sayi_dizisi=new int[4]{3,56,34,23};
     Array.Reverse(sayi_dizisi);
     Console.WriteLine(string.Join(", ", sayi_dizisi));  
     Array.Sort(sayi_dizisi); 
      for(int i=0;i<sayi_dizisi.Length;i++){
    Console.WriteLine(sayi_dizisi.GetValue(i));
      }
     string[]sandviçler=new string[4]{"domatesli","peynirli","sosisli","salam"};
     Array.Sort(sandviçler);
      for(int i=0;i<sandviçler.Length;i++){
    Console.WriteLine(sandviçler.GetValue(i));

  Console.WriteLine(sayi_dizisi.IsReadOnly);
  Console.WriteLine(sandviçler.IsReadOnly);
  Console.WriteLine(sandviçler.IsFixedSize);
  Console.WriteLine(sandviçler.Rank);
  Console.WriteLine(sayi_dizisi.IsReadOnly);
  Console.WriteLine(sayi_dizisi.IsFixedSize);
  Console.WriteLine(sayi_dizisi.Rank);





      }

     }
    }
}