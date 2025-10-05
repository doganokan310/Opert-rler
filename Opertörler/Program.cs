using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Opertörler
{
    class Program
    {
        static void Main(string[] args)
        {
            int a = 5;
            int b = 3;
            int c = 7;
            int toplam = a + b;
            int fark = a - b;
            int çarp = a * b;
            int div = a / b;
            int mod = a % b;
            Console.WriteLine(toplam);
            Console.WriteLine(fark);
            Console.WriteLine(çarp);
            Console.WriteLine(div);
            Console.WriteLine(mod);
            if (a >= b)
            {
                Console.WriteLine("doğru sonuç");
            }
            Console.ReadKey();
        }
    }
}
