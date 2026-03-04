using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace While
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Ingrese un numero");
            int numero = Convert.ToInt32(Console.ReadLine());
            do
            {
                Console.WriteLine(numero);
                numero--;
            } while (numero >= 0) ;

            Console.ReadLine();
        }
    }
}
