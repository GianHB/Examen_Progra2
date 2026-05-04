using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrograExamen
{
    public class Option
    {
        public string descripcion;
        public Requirement requirement;
        public Effect effect;
        public GameNode nextNode;

        public Option(string descripcion, Requirement requirement, Effect effect, GameNode nextNode)
        {
            this.descripcion = descripcion;
            this.requirement = requirement;
            this.effect = effect;
            this.nextNode = nextNode;
        }
    }
}
