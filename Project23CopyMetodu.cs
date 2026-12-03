using System;
namespace CopyMetodu{
class Methods
{
  static void Main(string[]args)
  {
   //kopyalanan kaynak dizi array olmak zorunda 
   Array dizikaynak=new int[3]{32,34,35};
   int[] diziaktarim=new int[3];
   Array.Copy(dizikaynak,diziaktarim,3);

   //Array.Copy(dizikaynak ,1,diziaktarim ,0,2) kaynakdiziden1. yi aktarimdizine 0 yerine yazar ve 2 tanesini devam ettirir









  }

        






}



}
