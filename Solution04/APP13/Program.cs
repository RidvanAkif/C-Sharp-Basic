
Console.WriteLine("Diziden max min değer çeken program");
int[] numbers = new[] { 23, 45, 77, 49, 65, 36, 90, 75, 34 };
int max = numbers[0];
for (int i = 0; i < numbers.Length; i++) 
{
    Console.WriteLine($"değerler:{numbers[i]}\n");
   
    if (numbers[i] > max)
    {
        max = numbers[i];

    }
}
Console.WriteLine($"En büyük sayi:{max}");