using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrograExamen
{
    public abstract class GameNode
    {
        public string statement;

        public GameNode(string texto)
        {
            statement = texto;
        }
    }

    public class StoryNode : GameNode
    {
        public GameNode nextNode;

        public StoryNode(string texto, GameNode siguiente) : base(texto)
        {
            nextNode = siguiente;
        }
    }

    public class EventNode : GameNode
    {
        public List<Option> options;

        public EventNode(string texto, List<Option> opciones) : base(texto)
        {
            options = opciones;
        }
    }

    public class ItemStoryNode : StoryNode
    {
        public Item item;

        public ItemStoryNode(string texto, GameNode siguiente, Item item) : base(texto, siguiente)
        {
            this.item = item;
        }
    }
}
