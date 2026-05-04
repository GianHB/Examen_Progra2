using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrograExamen
{
    public class Item
    {
        public string nombre;
        public Effect efecto;

        public Item(string nombre, Effect efecto)
        {
            this.nombre = nombre;
            this.efecto = efecto;
        }
    }
}
