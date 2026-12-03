using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Karşılaştırma");

        var a = "İstanbul"; 
        var b = "Istanbul"; 
        var c = "istanbul"; 

        // 1. Standart Karşılaştırma (Büyük/küçük harfe duyarlıdır)
        Console.WriteLine($"{a} == {b} ? {a == b}"); // False döner

        Console.WriteLine("---");
        Console.WriteLine("equals mode");

        // 2. Ordinal Karşılaştırma (İngilizce karakter mantığına göre büyük/küçük harf pasif)
        // 'İ' ve 'I' harfleri farklı Unicode karakterleri olduğu için False döner.
        bool ordinalSonuc = string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        Console.WriteLine($"Equals({a}, {b}, StringComparison.OrdinalIgnoreCase) -> {ordinalSonuc}");

        // 3. CurrentCulture Karşılaştırması (Bilgisayar dili Türkçe ise 'İ' ile 'i'yi eşit kabul eder)
        // a ("İstanbul") ve c ("istanbul") karşılaştırılıyor.
        bool cultureSonuc = string.Equals(a, c, StringComparison.CurrentCultureIgnoreCase);
        Console.WriteLine($"Equals({a}, {c}, StringComparison.CurrentCultureIgnoreCase) -> {cultureSonuc}");
    }
}