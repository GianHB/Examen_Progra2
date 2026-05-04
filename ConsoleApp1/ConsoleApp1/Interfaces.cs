using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrograExamen
{
    public interface IHasHealth
    {
        int GetBaseHealth();
        int GetEnhancedHealth();
        void ModifyBaseHealth(int cantidad);
        bool IsAlive();
    }

    public interface IHasStrenght
    {
        int GetBaseStrenght();
        int GetEnhancedStrenght();
        void ModifyBaseStrenght(int cantidad);
    }

    public interface IHasSkill
    {
        int GetBaseSkill();
        int GetEnhancedSkill();
        void ModifyBaseSkill(int cantidad);
    }
}
