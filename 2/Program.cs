using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("1 - Запись контактов");
            Console.WriteLine("2 - Вывод таблицы");
            Console.WriteLine("3 - Изменение CSV-файла");

            Console.Write("Выберите программу: ");
            string choice = Console.ReadLine();

            if (choice == "1")
                Program1.Start();

            else if (choice == "2")
                Program2.Start();

            else if (choice == "3")
                Program3.Start();

            else
                Console.WriteLine("Неверный выбор");
        }
    }
}