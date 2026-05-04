using System.Collections.Generic;

namespace PrograExamen
{
    public class Player : IHasHealth, IHasStrenght, IHasSkill
    {
        public string nombre;
        public int vida;
        public int fuerza;
        public int destreza;

        public List<Item> itemsGuardados;
        public List<Item> itemsActivos;

        public Player(string nombre, int vida, int fuerza, int destreza, List<Item> itemsGuardados, List<Item> itemsActivos)
        {
            this.nombre = nombre;
            this.vida = vida;
            this.fuerza = fuerza;
            this.destreza = destreza;
            this.itemsGuardados = itemsGuardados;
            this.itemsActivos = itemsActivos;
        }

        public int GetBaseHealth() => vida;
        public int GetEnhancedHealth() => vida;
        public void ModifyBaseHealth(int cantidad) => vida += cantidad;
        public bool IsAlive() => vida > 0;

        public int GetBaseStrenght() => fuerza;
        public int GetEnhancedStrenght() => fuerza;
        public void ModifyBaseStrenght(int cantidad) => fuerza += cantidad;

        public int GetBaseSkill() => destreza;
        public int GetEnhancedSkill() => destreza;
        public void ModifyBaseSkill(int cantidad) => destreza += cantidad;
    }
}
