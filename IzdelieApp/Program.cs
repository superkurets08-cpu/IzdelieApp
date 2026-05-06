using System;

namespace IzdelieApp
{
    class Izdelie
    {
        private string name;
        private string cipher;
        private int quantity;
        public Izdelie()
        {
            name = "Не указано";
            cipher = "000";
            quantity = 0;
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }
        public string Cipher
        {
            get { return cipher; }
            set { cipher = value; }
        }
        public int Quantity
        {
            get { return quantity; }
            set
            {
                if (value >= 0)
                    quantity = value;
                else
                    Console.WriteLine("Oshibka: kolichestvo ne mozhet byt' otricatelnym!");
            }
        }

        /// <summary>
        /// Вывод информации об изделии
        /// </summary>
        public void PrintInfo()
        {
            Console.WriteLine("================================");
            Console.WriteLine("Nazvanie : " + name);
            Console.WriteLine("Shifr    : " + cipher);
            Console.WriteLine("Kolichestvo: " + quantity + " sht.");
            Console.WriteLine("================================");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
        }
    }
}