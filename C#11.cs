using System;
namespace CSifelseproje;
// Klavyeden iki ürünün fiyatını girildiğinde toplam fiyatı 200 ü aşıyorsa,2. üründen %25 indirim yaparak toplam fiyatı ekrana yazdıran program

    class Program
{

    static void Main(string[]args)
    {

        int first_product , second_product,sum;
       


            Console.WriteLine("Enter the price of the first product please:");
            first_product = Convert.ToInt32(Console.ReadLine()); //Console.Readline gets value being string so,we need to convert it to int using Convert.ToInt32() method
            second_product=Convert.ToInt32(Console.ReadLine());
        Console.WriteLine(second_product);
        Console.WriteLine(first_product);

        sum = first_product + second_product;

        if (sum>200)
        {
            sum=second_product * 75 / 100+first_product; // %25 indirim yaparak ikinci ürünün fiyatını hesaplıyoruz
            Console.WriteLine(sum);
        }
        else
        {
            Console.WriteLine(sum);

        }



    }



}
