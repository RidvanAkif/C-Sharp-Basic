Console.WriteLine("Sayıların iki tabanında gösterilmesi binary mode\n ");
for(int i=0;i<=256;i++){

    Console.WriteLine($"Sayi:{i},Sayilarin binary gösterimi:{Convert.ToString(i, 2)}");
    Console.ReadKey();
}