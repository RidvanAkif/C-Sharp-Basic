var dollarRate = 43.75m;     
decimal euroRate = 50;
decimal gramAltin = 6700;
Console.WriteLine("TL miktarını giriniz\n:");
decimal amountInTL = Convert.ToDecimal(Console.ReadLine());

//Dönüstürme Menüsü

Console.WriteLine("Hnagi birime dönüştürmek istersiniz :1-3");
Console.WriteLine("1-Gram Altın\n");
Console.WriteLine("2-Euro\n");
Console.WriteLine("3-Dolar\n");
int choice = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"Değer:{choice}\n");

decimal result = 0m;


switch(choice )
{
    case 1:
        result = (amountInTL) / (gramAltin);
        Console.WriteLine($"altin sayisi:{result}");
        break;
    case 2:
        result = (amountInTL) / (euroRate);
        Console.WriteLine($"euro miktariniz:{result}");
        break;
    case 3:
        result=(amountInTL) / (dollarRate);
        Console.WriteLine($"dolar miktariniz:{dollarRate}");
        break;
    default:
        Console.WriteLine("gecersiz sayi");
        break;
        return;
}

DateTime dateTime = DateTime.Now;
Console.WriteLine($"Tarih:{dateTime}"); 



Console.ReadKey(); 