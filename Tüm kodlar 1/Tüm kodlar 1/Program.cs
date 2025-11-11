using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tüm_kodlar_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region
            //[BAŞLANGIÇ]

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            int toplam = 0;
            for (int sayac = 1; sayac <= 100; sayac++)
            {
                if (sayac % 2 == 0)
                {
                    toplam += sayac;
                }
            }
            Console.WriteLine("toplam : {0}", toplam);
            Console.ReadLine();

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            Console.Write("Değeri giriniz :");
            string gelendeğer = Console.ReadLine();
            int değer1 = Convert.ToInt32(gelendeğer);

            int gelen1 = 1;

            for (int sayaç91 = değer1; sayaç91 > 1; sayaç91--)
            // for (int sayaç = 1; sayaç <= değer1; sayaç++)
            {
                gelen1 *= sayaç91;
            }
            // Console.WriteLine("toplam : {0}",gelen1);
            Console.WriteLine("{0} değerini<in faktöryel sonucu : {1}", gelendeğer, gelen1);
            Console.ReadLine();

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            for (; ; )
            {
                Console.WriteLine("Sonsuz döngü kodu");
            }

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            int sonsuzdeğersayaç = 0;
            for (; ; )
            {
                sonsuzdeğersayaç++;
                if (sonsuzdeğersayaç == 3)
                    break;                      //3'e kadar olanları yazar durdurur
                Console.WriteLine(sonsuzdeğersayaç);
                Console.WriteLine("Merhaba ben sonsuz döngüyüm");
            }

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            int sonsozdeğerSAYAÇ = 0;
            for (; ; )
            {
                sonsozdeğerSAYAÇ++;
                if (sonsozdeğerSAYAÇ == 3)
                    continue;                  //3'ü es geçer devam eder
                Console.WriteLine(sonsozdeğerSAYAÇ);
                Console.WriteLine("Merhaba ben sonsuz döngüyüm");
            }

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            for (int i = 1; i <= 20; i++)                 //*
            {                                             //**
                for (int j = 1; j <= i; j++)              //***
                {                                         //****
                    Console.Write("*");                   //*****
                }
                Console.WriteLine();
            }

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            for (int m = 10; 1 <= m; m--)                //*****
            {                                            //****   
                for (int n = 1; n <= m; n++)             //***
                {                                        //**
                    Console.Write("*");                  //*
                }
                Console.WriteLine();
            }
            Console.ReadLine();

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            for(int a : array)
            {
            }

            for (int i = 1; i <= 9; i++)
            {
                for (int j = 1; j <= 9; j++)
                {
                    int carpımsonuç = i * j;
                    Console.Write("{0}*{1}={2}\t", i, j, carpımsonuç);
                    // Console.Write("{0}*{1}={2} \t",i,j,carpımsonuç);
                }
                Console.WriteLine();
            }
            Console.Clear();

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            string[] İSİMLER = new[] { "Cengiz Atilla", "Mustafa Gökmen", "Ahmet Kurtulmuş", "Recep İvedik" };

            foreach (string item in İSİMLER)          //[ item = 1 tane seçer sırasıyla alır ]//
            {
                Console.WriteLine(item);
            }
            Console.Clear();

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            int sayaç = 1;
            while (sayaç <= 10)
            {
                Console.WriteLine(sayaç);          //[ SONUÇ EVET OLDUKÇA ÇALIŞMAYA DEVAM EDER ]//
                sayaç++;
            }
            Console.Clear();

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            Console.Write("Sayı 1 değerini giriniz :");
            string s1 = Console.ReadLine();
            double sayı1 = Convert.ToDouble(s1);
            Console.Clear();

            while (sayı1 >= 0)
            {
                Console.WriteLine(sayı1);
                sayı1--;
            }
            Console.Clear();

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            Console.WriteLine("Lütfen toplamak isteediğiniz sayıları yazınız :");
            Console.WriteLine("Not : -1 değeri işlemlerinizi durdurur.");
            int ornkullanımtoplam = 0;
            while (true)
            {
                string orngelendeğer = Console.ReadLine();
                int orngelendeğerint = Convert.ToInt32(orngelendeğer);
                if (orngelendeğerint < 0)
                    break;
                else
                    ornkullanımtoplam = ornkullanımtoplam + orngelendeğerint;

            }
            Console.WriteLine("Toplam değer :{0}", ornkullanımtoplam);

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            int sistemsayı = 0;
            Random rrd = new Random();
            sistemsayı = rrd.Next(1, 10);

            Console.WriteLine("Sistemimiz 1  10 arasından bir sayı seçti...");
            Console.Write("Lütfen tahmin ettiğiniz değeri giriniz:");

            while (true)
            {
                string değer01 = Console.ReadLine();

                int değer12 = 0;
                değer12++;

                if (sistemsayı == Convert.ToInt32(değer01))    //[Kısa yol]//
                {
                    Console.Clear();
                    Console.WriteLine("Tebrikler deneme sayınız :{0}", değer12);
                    break;
                }
                else
                    Console.WriteLine("Tahmin ettiğiniz değer yanliştir.");
                Console.Write("Lütfen tekrar değer giriniz :");
            }
            Console.ReadLine();

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            //ad = DEMO
            //şifre = DEMO
            string kullanıcıadı = string.Empty;
            string kullanıcışifre = string.Empty;


            Console.WriteLine("Sisteme girebilmek için ad ve şifre girmeniz gerekiyor");
            int sayaç123 = 0;



            do
            {
                if (sayaç123 > 0)
                {
                    Console.WriteLine("Kullanıcıa adı veya şifreniz hatalı tekrar deneyiniz ...");
                }

                Console.Write("Lütfen adınızı giriniz :");
                kullanıcıadı = Console.ReadLine();

                Console.Write("Lütfen şifrenizi giriniz :");
                kullanıcışifre = Console.ReadLine();

                sayaç123++;
                Console.Clear();

            } while (kullanıcıadı.ToLower() != "demo" || kullanıcışifre.ToLower() != "demo");

            Console.WriteLine("Başarılı kullanıcı girişi");
            Console.ReadLine();

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            string[] öğrenciisimlistesi = new string[5];

            öğrenciisimlistesi[0] = "Cengiz ATİLLA";
            öğrenciisimlistesi[1] = "Ahmet KUT";
            öğrenciisimlistesi[2] = "Mustafa SOYDAŞ";
            öğrenciisimlistesi[3] = "Ali TEKÇE";
            öğrenciisimlistesi[4] = "Recep İVEDİK";

            // Console.WriteLine(öğrenciisimlistesi[2]);

            foreach (string item in öğrenciisimlistesi)
            {
                Console.WriteLine(item);
            }

            Console.Clear();

            for (int ö = 0; ö < öğrenciisimlistesi.Length; ö++)   //(öğrenciisimlistesi.Length) yerine 5 de yazabiliriz //
            {
                string gelenisiM = öğrenciisimlistesi[ö];
                Console.WriteLine(gelenisiM);
            }

            Console.Clear();

            #endregion

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            Console.Write("Oluşturmak istediğiniz dizinin uzunluğunu giriniz :");
            int uzunluk = Convert.ToInt32(Console.ReadLine());

            int[] DİZİ = new int[uzunluk];

            for (int i = 0; i < DİZİ.Length; i++)
            {
                Console.Write("{0}.index değeri giriniz :", i);
                DİZİ[i] = Convert.ToInt32(Console.ReadLine());
            }

            Console.Clear();

            int toplam = 0;

            foreach (int item in DİZİ)
            {
                int sayaç = 0;
                sayaç++;
                Console.WriteLine("Girmiş olduğunuz {0}.değer = {1}", sayaç, item);
                toplam = toplam + item;
            }

            Console.Clear();

            int ort = toplam / DİZİ.Length;
            Console.WriteLine("Girmiş olduğunuz değerlerin toplamı = {0}", toplam);
            Console.WriteLine("Girmiş olduğunuz değerlerin ortalması = {0}", ort);
            Console.ReadLine();

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

            int sayaç22 = 0;
            int[] DİZİ1 = new int[20];

            Random rrd = new Random();

            for (int i = 0; i < DİZİ1.Length; i++)
            {

                DİZİ1[i] = rrd.Next(1, 10);
            }

            int bul = 0;

            foreach (int item in DİZİ1)
            {
                sayaç22++;
                Console.WriteLine("{0}.değer = {1}", sayaç22, item);
                if (item == 4)
                    bul++;
            }

            Console.WriteLine("Sistemde toplam {0} adet 4 vardır", bul);
            Console.ReadLine();

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////


        }
    }
}
