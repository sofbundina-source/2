using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    class Program3
    {
        public static void Start()
        {
            Console.Write("Введите имя исходного CSV-файла: ");
            string file = Console.ReadLine();

            Console.WriteLine("Выберите кодировку: 1 - UTF8, 2 - Unicode, 3 - ASCII");
            string code = Console.ReadLine();

            Console.Write("Введите новый разделитель: ");
            string separator = Console.ReadLine();

            Console.Write("Введите имя нового файла: ");
            string newFile = Console.ReadLine();

            Encoding encoding = Encoding.UTF8;

            if (code == "2")
                encoding = Encoding.Unicode;
            else if (code == "3")
                encoding = Encoding.ASCII;

            string[] lines = File.ReadAllLines(file, Encoding.UTF8);

            using (StreamWriter writer = new StreamWriter(newFile, false, encoding))
            {
                foreach (string line in lines)
                {
                    string newLine = line.Replace(";", separator);
                    writer.WriteLine(newLine);
                }
            }
            Console.WriteLine("Файл успешно изменён!");
        }
    }
}