//"Palindrome Tekshiruvi: Palindrom, so'zning boshidan oxiriga qadar o'qilgandagi tartibida ham, oxiridan boshiga qadar o'qilgandagi tartibida ham bir xil bo'lgan so'z yoki satrdir. Misol uchun, ""kayak"", ""radar"" va ""level"" so'zlari palindromlarga misol bo'lishi mumkin. Sizdan kiritilgan satrning palindrom bo'lishini tekshiruvchi dastur yozishni so'raymiz. Agar kiritilgan satr palindrom bo'lsa, dastur ""Palindrom"" degan xabarni chiqaradi, aks holda ""Palindrom emas"" degan xabarni chiqaradi.
//Output: ""Palindrom""
//"
namespace ConsoleApp20
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Write("So'z kiriting:");
            string palin2 = string.Empty;

            string palin = Console.ReadLine();
            for (int i = palin.Length - 1; i >= 0; i--)
            {
                palin2 += palin[i].ToString();
            }

            if (palin == palin2)
            {

                Console.WriteLine("Palindrom");
            }
            else
            {
                Console.WriteLine("Palindrom Emas");
            }
        }
    }
}

//"Temperatura o'girish: Foydalanuvchidan o'zbek tilida graduslar (Selsiyus) bo'yicha temperaturani kiritishni so'rang. Keyin kiritilgan temperaturani Fahrenheit va Kelvin ga o'girib, natijalarni ekranga chiqaring. Switch-operatoridan foydalaning.
//Input: 25
//Output: Selsiyus: 25, Fahrenheit: 77.0, Kelvin: 298.15
//"
namespace ConsoleApp20
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.Write("graduslar (Selsiyus) bo'yicha temperaturani kiriting:");


            string celsiy = Console.ReadLine();

            double farin = (double.Parse(celsiy) * 9.00 / 5.00) + 32.00;
            double kelvin = (double.Parse(celsiy) + 273.150);
            Console.WriteLine("Celsiyus=" + celsiy);
            Console.WriteLine("Faringate=" + farin);
            Console.WriteLine("kelvin=" + kelvin);

        }
    }
}

//"Sonlarni tartiblash: Foydalanuvchidan o'zbek tilida sonlarni kiritishni so'rang. Keyin kiritilgan sonlarni tartiblangan qator (ascending) va teskari tartib (descending) bo'ylab ekranga chiqaring. Switch-operatoridan foydalaning.
//Input: 9, 4, 7, 2, 5
//Output:
//Tartiblangan qator: 2, 4, 5, 7, 9
//Teskari tartib: 9, 7, 5, 4, 2
"
namespace ConsoleApp20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] array = new int[5];
            Console.WriteLine("5 ta son kiriting=");


            for (int i = 0; i < 5; i++)
            {
                int k = Int32.Parse(Console.ReadLine());
                array[i] = k;

            }
            int[] arr2 = new int[array.Length];
            arr2 = array;

            int temp;

            for (int i = 0; i < array.Length; i++)
            {
                for (int j = 0; j < array.Length - 1; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        temp = array[j];
                        array[j] = array[j + 1];
                        array[j + 1] = temp;

                    }

                }
            }

            for (int i = 0; i < arr2.Length; i++)
            {
                for (int j = 0; j < arr2.Length - 1; j++)
                {
                    if (arr2[j] > arr2[j + 1])
                    {
                        temp = arr2[j];
                        arr2[j] = arr2[j + 1];
                        arr2[j + 1] = temp;

                    }

                }
            }


            Console.WriteLine(" Tartiblangan(asc) yoki Teskari tartib (des) ni kiriting");
            string selection = Console.ReadLine();
            switch (selection)

            {
                case "asc":
                    for (int i = 0; i < array.Length; i++)
                    { Console.Write(array[i]); }
                    break;

                //        for (int i = 0; i < arr2.Length; i++)

                //{
                //    Console.Write(arr2[i]);
                //}

                //for (int i = 0; i < arr3.Length; i++)

                //{
                case "des":
                    //Console.Write(arr2);
                    for (int i = 0; i < arr2.Length; i++)
                    { Console.Write(arr2[i]); }
                    break;
            }


        }
    }
}
//"Berilgan matnning simvol sanasini hisoblash: Foydalanuvchidan bir matn kiritishni so'rang. Keyin, kiritilgan matndagi har bir simvolni sanash va har bir simvolning nechta marta qaytarilganini aniqlang. Natijalarni ekranga chiqaring.
//Input: ""Hello, world!""
//Output: 'H': 1 martta, 'e': 1 martta, 'l': 3 martta, 'o': 2 martta, ',': 1 martta, ' ': 1 martta, 'w': 1 martta, 'r': 1 martta, 'd': 1 martta, '!': 1 martta
//"
using System;
using System.Collections.Generic;

public class CharCounter
{
    public static void Main(string[] args)
    {
        Console.Write("Matn kiriting:");
        string text = Console.ReadLine();
        Dictionary<char, int> charCounts = new Dictionary<char, int>();

        foreach (char c in text)
        {
            if (charCounts.ContainsKey(c))
            {
                charCounts[c]++;
            }
            else
            {
                charCounts[c] = 1;
            }
        }

        foreach (KeyValuePair<char, int> entry in charCounts)
        {
            Console.WriteLine("belgi '{0}': {1} martta", entry.Key, entry.Value);
        }
    }
}