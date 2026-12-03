string isim,soyisim ;

Console.WriteLine("Lütfen isminizi giriniz:");
isim=Console.ReadLine();
Console.WriteLine("Lütfen soyisminizi giriniz:");
soyisim=Console.ReadLine();

if(soyisim=="Dal"&&isim=="Ridvan")
{
    Console.WriteLine("Doğru bu sizsiniz");

}
else
{
    Console.WriteLine("Bu hesap size ait değil lütfen yeniden deneyeiniz");
}