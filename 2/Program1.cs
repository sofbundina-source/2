using System;
using System.IO;
using System.Text;

class Program1
{
    public static void Start()
    {
        Console.WriteLine("Введите количество контактов: ");
        int n = int.Parse(Console.ReadLine());

        using (StreamWriter writer = new StreamWriter("contacts.csv", false, Encoding) )
    }
}
