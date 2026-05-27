using System;
using System.Collections.Generic;

namespace Materia3A.Cafeteria
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            List<Bebida> pedido = new List<Bebida>();

            
            pedido.Add(new BebidaCaliente(
                "Café Americano",
                "Grande",
                90.5f,
                45.00f));

            pedido.Add(new BebidaCaliente(
                "Capuccino",
                "Mediano",
                92.0f,
                55.00f));

            pedido.Add(new BebidaCaliente(
                "Chocolate",
                "Chico",
                85.0f,
                40.00f));

            pedido.Add(new BebidaFria(
                "Frappé de Fresa ",
                "Grande",
                5,
                65.00f));

            pedido.Add(new BebidaFria(
                "Cafe frio",
                "Mediano",
                3,
                35.00f));

            Console.WriteLine("COMANDA DE BARRA \n");

            float total = 0;

           
            foreach (Bebida bebida in pedido)
            {
                Console.WriteLine(bebida.Preparar());

               
                if (bebida is BebidaCaliente caliente)
                {
                    if (caliente.Temperatura > 88)
                    {
                        Console.WriteLine(
                            "!ADVERTENCIA: ¡Cuidado, bebida muy caliente!");
                    }
                }

                total += bebida.precio;

                Console.WriteLine();
            }

            Console.WriteLine("======================");
            Console.WriteLine("TOTAL: $" + total);
            

            Console.ReadKey();
        }
    }
}