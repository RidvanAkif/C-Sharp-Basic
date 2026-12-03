using System;
// String Tanımlama
string a = "Ronaldo";
Console.WriteLine("Ben Seni" + a);
string newMessage = "Sanki" + a;
Console.WriteLine("Yeni mesaj" + newMessage);
// immitable bir yapıya sahip oldugu için değişmez.

//Dizi benzeri işlemler yapılır referans tipli değişken oldugu için ,
Console.WriteLine($"{newMessage[3]}");
Console.WriteLine("ilk karakter" + a[a.Length-3]);

//StringMetotları
Console.WriteLine("Sen"+ a.ToUpper());
Console.WriteLine("Dünya ifadesi içeriyor mu içermiyor mu?"+a.Contains("Dünya"));