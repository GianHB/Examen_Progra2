using PrograExamen;
using System;
using System.Collections.Generic;

public class Controller
{
    private int puntosMaximos = 100;

    public void Execute()
    {
        Item anilloVida = new Item("Anillo de Vida", new Effect(20, 0, 0));

        StoryNode nodoInicio = new StoryNode("Comienzas tu aventura en el bosque.", null);

        EventNode nodoGrieta = new EventNode("Encuentras una gran grieta.", new List<Option>());

        ItemStoryNode nodoTesoro = new ItemStoryNode("Saltas y encuentras un anillo mágico.", null, anilloVida);

        EventNode nodoOgro = new EventNode("Un ogro bloquea tu camino.", new List<Option>());

        EventNode nodoFinal = new EventNode("Una bruja aparece frente a ti.", new List<Option>());

        StoryNode finalBueno = new StoryNode("Obtienes el elixir. FINAL BUENO.", null);
        StoryNode finalNeutral = new StoryNode("Sobrevives pero no logras tu objetivo. FINAL NEUTRAL.", null);
        StoryNode finalMalo = new StoryNode("La bruja te destruye. FINAL MALO.", null);

        nodoInicio.nextNode = nodoGrieta;

        nodoGrieta.options.Add(new Option("Saltar la grieta", new Requirement(0, 40, 0), new Effect(0, 0, 0), nodoTesoro));
        nodoGrieta.options.Add(new Option("Rodearla", new Requirement(0, 0, 0), new Effect(0, 0, 0), nodoOgro));

        nodoTesoro.nextNode = nodoOgro;

        nodoOgro.options.Add(new Option("Pelear", new Requirement(0, 0, 0), new Effect(-20, 0, 0), nodoFinal));
        nodoOgro.options.Add(new Option("Huir", new Requirement(0, 0, 30), new Effect(0, 0, 0), nodoFinal));

        nodoFinal.options.Add(new Option("Aceptar trato", new Requirement(50, 0, 0), new Effect(0, 0, 0), finalBueno));
        nodoFinal.options.Add(new Option("Ignorar", new Requirement(20, 0, 0), new Effect(0, 0, 0), finalNeutral));
        nodoFinal.options.Add(new Option("Atacar", new Requirement(0, 0, 0), new Effect(-50, 0, 0), finalMalo));

        Player jugador = CrearJugador();

        GameNode nodoActual = nodoInicio;

        while (nodoActual != null && jugador.IsAlive())
        {
            nodoActual = EjecutarNodo(nodoActual, jugador);
        }

        Console.WriteLine("\nFin del juego");
        Console.ReadKey();
    }

    private Player CrearJugador()
    {
        Console.WriteLine("Nombre del jugador:");
        string nombre = Console.ReadLine();

        Console.WriteLine("Vida:");
        int vida = int.Parse(Console.ReadLine());

        Console.WriteLine("Fuerza:");
        int fuerza = int.Parse(Console.ReadLine());

        Console.WriteLine("Destreza:");
        int destreza = int.Parse(Console.ReadLine());

        return new Player(nombre, vida, fuerza, destreza, new List<Item>(), new List<Item>());
    }

    private GameNode EjecutarNodo(GameNode nodo, Player jugador)
    {
        Console.WriteLine("\n" + nodo.statement);

        if (nodo is ItemStoryNode nodoItem)
        {
            jugador.itemsGuardados.Add(nodoItem.item);
            Console.WriteLine("Obtienes: " + nodoItem.item.nombre);
            return nodoItem.nextNode;
        }

        if (nodo is EventNode nodoEvento)
        {
            for (int i = 0; i < nodoEvento.options.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {nodoEvento.options[i].descripcion}");
            }

            int opcion = int.Parse(Console.ReadLine()) - 1;
            Option opcionElegida = nodoEvento.options[opcion];

            if (opcionElegida.effect.HasEffects())
            {
                jugador.ModifyBaseHealth(opcionElegida.effect.efectoVida);
            }

            return opcionElegida.nextNode;
        }

        if (nodo is StoryNode nodoHistoria)
        {
            return nodoHistoria.nextNode;
        }

        return null;
    }
}
