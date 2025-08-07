using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double sayi = 30;
            double sayi2 = 10;

            double toplam = sayi + sayi2;
            double fark = sayi - sayi2;
            double carpim = sayi * sayi2;
            double bolum = sayi / sayi2;
            double kalan = sayi % sayi2;
            double arttır = ++sayi;
            double azalt = --sayi;

            Console.WriteLine("Toplam: " + toplam.ToString("0.00"));
            Console.WriteLine("Fark: " + fark.ToString("0.00"));
            Console.WriteLine("Çarpım: " + carpim.ToString("0.00"));
            Console.WriteLine("Bölüm: " + bolum.ToString("0.00"));
            Console.WriteLine("Bölümden Kalan: " + kalan.ToString("0.00"));
            Console.WriteLine("Bölümden Artır: " + arttır.ToString("0.00"));
            Console.WriteLine("Bölümden Azalt: " + azalt.ToString("0.00"));

            Console.Read();

        }

    }
}
