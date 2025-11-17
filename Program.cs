using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace progetto_espr_reg
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("inserisci la stringa su cui verificare il match");
            string input=Console.ReadLine();
            Console.WriteLine("Ora inserisci l'espressione regolare da utilizzare");
            string regespr = Console.ReadLine();

            Regespr Regespr = new Regespr();
            string res = Regespr.Result(input, regespr);
            Console.WriteLine("la stringa che hai inserito fa "+ res);

            Console.ReadKey();
;        }
    }
}
