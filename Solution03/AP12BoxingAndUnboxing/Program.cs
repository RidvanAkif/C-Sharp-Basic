    

object data = "Xabi Alonso";

if (data is string)
{
    Console.WriteLine("Veri türü stringtir.");
}
else if(data is int)
{
    Console.WriteLine("Veri türü integerdir");
}
else
{
    Console.WriteLine("Veri başka bir tiptir.");
}

string unboxedvalue = (string)data;
Console.WriteLine(unboxedvalue);








//Boxing / Unboxing yalnızca Değer Tipleri (int, double, char, struct vb.) ile Referans Tipleri (object) arasında mekik dokurken gerçekleşir
// cast unboxing karıştırma

int sayi = 123;          


object kutu = sayi; //boxing

// 2. UNBOXING: Object içindeki veriyi açıkça (cast ederek) geri çıkarıyoruz (Stack'e döner)
int unboxedSayi = (int)kutu;