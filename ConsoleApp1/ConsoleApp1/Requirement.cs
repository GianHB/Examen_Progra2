using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  PrograExamen
{
    public class Requirement
    {
        public int vidaMinima;
        public int fuerzaMinima;
        public int destrezaMinima;

        public Requirement(int vida, int fuerza, int destreza)
        {
            vidaMinima = vida;
            fuerzaMinima = fuerza;
            destrezaMinima = destreza;
        }

        public bool Cumple(Player jugador)
        {
            return jugador.GetEnhancedHealth() >= vidaMinima &&
                   jugador.GetEnhancedStrenght() >= fuerzaMinima &&
                   jugador.GetEnhancedSkill() >= destrezaMinima;
        }
    }
}
