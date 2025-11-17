using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace progetto_espr_reg
{
    internal class Regespr
    {
        /// <summary>
        /// metodo che restituisce se una stringa matcha con un'espressione regolare
        /// </summary>
        /// <param name="input">la stringa su cui verificare il match</param>
        /// <param name="regex">l'espressione regolare</param>


        public string Result(string input, string regex)
        {
            string res;
            Match results = Regex.Match(input, '@' + regex);
            if (results.Success)
            {
                res = "match";
            }
            else
            {
                res = "mismatch";
            }
            return res;
        }
    }
}
   
