using System;

class Program
{
    static void Main()
    {
        Random rnd = new Random();
        int tutulanSayi = rnd.Next(1, 101); // 1-100 arası sayı

        int tahmin = 0;
        int deneme = 0;

        Console.WriteLine("🎮 Sayı Tahmin Oyununa Hoş Geldin!");
        Console.WriteLine("1 ile 100 arasında bir sayı tuttum. Tahmin et!");

        while (tahmin != tutulanSayi)
        {
            Console.Write("Tahminin: ");
            tahmin = Convert.ToInt32(Console.ReadLine());
            deneme++;

            if (tahmin < tutulanSayi)
            {
                Console.WriteLine("🔼 Daha büyük bir sayı gir!");
            }
            else if (tahmin > tutulanSayi)
            {
                Console.WriteLine("🔽 Daha küçük bir sayı gir!");
            }
            else
            {
                Console.WriteLine("🎉 Tebrikler! Doğru tahmin!");
                Console.WriteLine("Toplam deneme sayın: " + deneme);
            }
        }

        Console.WriteLine("Oyundan çıkmak için bir tuşa bas...");
        Console.ReadKey();
    }
}