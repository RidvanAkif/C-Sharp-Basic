// dosya yolları(/t ve/n yi kullanıyoruz diye burda belirtmedim ) 
using System.Text.Json.Nodes;

string pathToParis="C:\\Users\\Admin\\Documents\\data.txt";
Console.WriteLine("Kaçış Karakterleri ile yol:" + pathToParis);  // yazarken 2 tane slash çıktıda 1 tane slash çıkar verbatim(@) operatörü ile sadece 1 tane slash yeterlidir

string pathToParis2 = @"C:\Users\Admin\Documents\data.txt";
Console.WriteLine("Verbatim ile yol gösterme"+ pathToParis2);
//Json Çıkışı
string jsonescaped = "{\"username\":\"Rıdvan\"}";
Console.WriteLine(jsonescaped);
//Json Verbatim
string jsonVerbatim= @"{""username"":""Admin""}";
Console.WriteLine(jsonVerbatim);
Console.WriteLine(jsonVerbatim);
