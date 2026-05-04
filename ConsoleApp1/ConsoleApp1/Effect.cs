using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrograExamen
{
    public class Effect
    {
        public int efectoVida;
        public int efectoFuerza;
        public int efectoDestreza;

        public Effect(int vida, int fuerza, int destreza)
        {
            efectoVida = vida;
            efectoFuerza = fuerza;
            efectoDestreza = destreza;
        }

        public bool HasEffects() => efectoVida != 0 || efectoFuerza != 0 || efectoDestreza != 0;
    }
}
