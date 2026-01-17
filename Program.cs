Random rnd = new Random();

int tutulanSayi = rnd.Next(1, 11);

while (true)
{
    Console.WriteLine("1 ile 10 arasında sayı tahmin et:");
    int tahmin = int.Parse(Console.ReadLine());

    if (tahmin == tutulanSayi)
    {
        Console.WriteLine("Tebrikler doğru bildin!");
        break;
    }
    else
    {
        Console.WriteLine("Yanlış tahmin,tekrar dene");
    }

}
Console.ReadLine();