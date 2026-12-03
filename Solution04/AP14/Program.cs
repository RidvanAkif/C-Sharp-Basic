using System.ComponentModel.DataAnnotations;

Console.WriteLine("While kullanimi ile fizideki pozitif sayilari yazdirma.");

int[] dizi = { 23, 34, 45, 56, 67, 78, -21 };

for(int i = 0; i < dizi.Length;i++)
{
  
    if(dizi[i] < 0)
    {
        continue;
    }
    Console.WriteLine(dizi[i]);

}