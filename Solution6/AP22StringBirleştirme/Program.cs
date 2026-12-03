//+ operatörü
Console.WriteLine("Adınız Giriniz");
string isim = Console.ReadLine();
Console.WriteLine("Soyadınızı Giriniz");
string soyisim = Console.ReadLine();
Console.WriteLine(isim + soyisim);

//Concat
string birleşim=String.Concat("Sayın",isim," ",soyisim,"Girişinizi Başarıyla Tamamladınız.");
Console.WriteLine($"{birleşim}"); //İnterpolasyon bu zaten

