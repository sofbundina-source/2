using System;
using System.IO;
using System.Text;
class Program1
{
    public static void Start()
    {
        Console.Write("Введите количество контактов: ");
        int n = int.Parse(Console.ReadLine());

        using (StreamWriter writer = new StreamWriter("contacts.csv", false, Encoding.UTF8))
        {
            writer.WriteLine("name;contact");

            for (int i = 0; i < n; i++)
            {
                Console.Write("Введите название контакта: ");
                string name = Console.ReadLine();

                Console.Write("Введите контакт: ");
                string contact = Console.ReadLine();

                writer.WriteLine(name + ";" + contact);
            }
        }
        Console.WriteLine("Контакты записаны в файл contacts.csv");
    }
}