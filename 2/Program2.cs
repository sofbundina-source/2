using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2
{
    class Program2
    {
        public static void Start()
        {
            string[] lines = File.ReadAllLines("table.csv", Encoding.UTF8);

            foreach (string line in lines)
            {
                string[] parts = line.Split(';');

                foreach (string part in parts)
                {
                    Console.Write(part.PadRight(18));
                }
                Console.WriteLine();
            }
        }
    }
}
