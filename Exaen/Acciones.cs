using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Exaen
{
    internal class Acciones
    {
        public Dictionary<string, int> estados = new Dictionary<string, int>()
        {
             {"AL", 9}, {"AK", 3}, {"AZ", 11}, {"AR", 6}, {"CA", 55},
            {"CO", 9}, {"CT", 7}, {"DE", 3}, {"FL", 29}, {"GA", 16},
            {"HI", 4}, {"ID", 4}, {"IL", 20}, {"IN", 11}, {"IA", 6},
            {"KS", 6}, {"KY", 8}, {"LA", 8}, {"ME", 4}, {"MD", 10},
            {"MA", 11}, {"MI", 16}, {"MN", 10}, {"MS", 6}, {"MO", 10},
            {"MT", 3}, {"NE", 5}, {"NV", 6}, {"NH", 4}, {"NJ", 14},
            {"NM", 5}, {"NY", 29}, {"NC", 15}, {"ND", 3}, {"OH", 18},
            {"OK", 7}, {"OR", 7}, {"PA", 20}, {"RI", 4}, {"SC", 9},
            {"SD", 3}, {"TN", 11}, {"TX", 38}, {"UT", 6}, {"VT", 3},
            {"VA", 13}, {"WA", 12}, {"WV", 5}, {"WI", 10}, {"WY", 3}
        };
        public Dictionary<string, int> republicanos = new Dictionary<string, int>();
        public Dictionary<string, int> democratas = new Dictionary<string, int>();
        public bool agregarestados(Dictionary<string, int> dic, string key)
        {
            if (estados.TryGetValue(key, out int valor))
            {
               if (!dic.ContainsKey(key))
                {
                    dic.Add(key, valor);
                    estados.Remove(key);
                    return true;
                }
            }
            return false;
        }
        public bool eliminarestado(Dictionary<string, int> dic, string key)
        {
            if (dic.TryGetValue(key, out int valor))
            {
                dic.Remove(key);
                estados.Add(key, valor);
                return true;
            }
            return false;
        }
        public void CalcularVotos (out int sumaRepublicanos, out int sumaDemocratas)
        {
            sumaRepublicanos = republicanos.Values.Sum();
            sumaDemocratas = democratas.Values.Sum();
        }
       
    }
}
