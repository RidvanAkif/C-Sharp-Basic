//String ve Char İlişkisi   OTP
// ASCII 65-90(A-Z)
Random rnd = new Random();
string userCode = "";
Console.WriteLine("ASCII Karakterleri(A-Z)");
for(int code =65;code<=90;code++)
{
    char letter=(char)code;
    Console.Write(letter +" ");

}
Console.WriteLine("\n");

//6 haneli bir kullanıcı kodu 

for(int i=0;i<6;i++)
{
    int ascii = rnd.Next(65, 91);
    char randomLetter = (char)ascii;
    userCode += randomLetter;

}
Console.WriteLine($"Oluşturulan Kullanıcı Adı:{userCode}");
Console.ReadKey();