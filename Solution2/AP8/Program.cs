

Console.WriteLine("Yaşınızı Giriniz:");
int a=Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Sağlık raporunuz mevcut mu?\n");
string b = Convert.ToString(Console.ReadLine().ToLower());

if(b=="evet" &&a>=18)
{
    Console.WriteLine("Ehliyet Sınavına girebilirsiniz.");

}
else
{
    Console.WriteLine("Giremezsiniz");
}




