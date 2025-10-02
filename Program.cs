using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_semana_3
{
    internal class Program
    {
        class Planta
        {
            public string Nombre;
            public int TiempoVid;
            public int Frutos;
            public int ValorSem;
            public int ValorProd;

            public Planta(string nombre, int tiempovid, int frutos, int valorSem, int valorProd)
            {
                Nombre = nombre;
                TiempoVid = tiempovid;
                Frutos = frutos;
                ValorSem = valorSem;
                ValorProd = valorProd;
            }
            public void Turnos()
            {
                if (TiempoVid > 0)
                    TiempoVid--;
            }
            public bool ListaCosecha()
            {
                return TiempoVid <= 0;
            }
            public int Cosecha()
            {
                return Frutos * ValorProd;
            }

            public void PasarTurno()
            {
                if (TiempoVid > 0)
                    TiempoVid--;
            }

        }
        static void Main(string[] args)
        {
            Console.WriteLine("Ingresa tu dinero");
            int dinero = int.Parse(Console.ReadLine());

            List<Planta> granja = new List<Planta>();

            List<Planta> catalogo = new List<Planta>()
                {
                    new Planta("Lechuga", 3, 5, 6, 2),
                    new Planta("Tomate", 2, 6, 3, 4),
                    new Planta("Papa", 4, 2, 3, 5)
                };
            bool salir = false;
            while (!salir)
            {
                Console.WriteLine("Tu dinero: " + dinero + "| Plantas sembradas" + granja.Count);
                Console.WriteLine("Elige una opción: ");
                Console.WriteLine("1. Comprar semilla y sembrar");
                Console.WriteLine("2. Cosechar");
                Console.WriteLine("3. Ver tus plantas");
                Console.WriteLine("4. Pasar turno");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine("Catálogo de plantas");
                        for (int i = 0; i < catalogo.Count; i++)
                        {
                            var p = catalogo[i];

                            Console.WriteLine($"{i + 1}. {p.Nombre} (Semilla: {p.ValorSem})");
                        }
                        Console.Write("Elige una planta: ");
                        int elegir = int.Parse(Console.ReadLine()) - 1;
                        if (elegir >= 0 && elegir < catalogo.Count)
                        {
                            Planta seleccionada = catalogo[elegir];
                            if (dinero >= seleccionada.ValorSem)
                            {
                                granja.Add(new Planta(seleccionada.Nombre, seleccionada.TiempoVid, seleccionada.Frutos, seleccionada.ValorSem, seleccionada.ValorProd));
                                dinero -= seleccionada.ValorSem;

                                Console.WriteLine($"Has sembrado {seleccionada.Nombre}");
                            }
                            else
                            {
                                Console.WriteLine("No tienes dinero");
                            }
                        }
                        break;

                    case "2":
                        Console.WriteLine("Plantas: ");
                        for (int i = 0; i < granja.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {granja[i].Nombre} - Turnos restantes: {granja[i].TiempoVid}");
                        }
                        Console.WriteLine("Elige una planta: ");
                        int idx = int.Parse(Console.ReadLine()) - 1;
                        if (idx >= 0 && idx < granja.Count)
                        {
                            Planta p = granja[idx];
                            if (p.ListaCosecha())
                            {
                                int ganancia = p.Cosecha();
                                dinero += ganancia;
                                Console.WriteLine($"Cosechaste {p.Nombre} y ganaste {ganancia} monedas");
                                granja.RemoveAt(idx);
                            }
                            else
                            {
                                {
                                    Console.WriteLine("La planta no está lista");
                                }
                            }
                        }
                        break;
                    case "3":
                        Console.WriteLine("Tus plantas:");
                        for (int i = 0; i < granja.Count; i++)
                        {
                            Console.WriteLine($"{i + 1}. {granja[i].Nombre} - Turnos restantes: {granja[i].TiempoVid} - Lista para cosechar: {(granja[i].ListaCosecha() ? "Sí" : "No")}");
                        }
                        break;
                    case "4":
                        foreach (var planta in granja)
                            planta.PasarTurno();
                        Console.WriteLine("Haz pasado un turno");
                        break;
                }
            }

        }
    }

}

