using System;
using System.Collections.Generic;
using System.Linq;
using CAKE_FACTORY_ASCP.src.Application;
using CAKE_FACTORY_ASCP.src.Entities;

namespace CAKE_FACTORY_ASCP
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Generando una lista de 25 productos (frutas y postres):\n");

            List<object> productos = new List<object>();
            List<Fruta> allFoundFruits = new List<Fruta>();

            // 1. Consultar Frutas (generic list of 25 fruits, we will take some from this)
            IConsultarFrutas consultarFrutasService = new ConsultarFrutas();
            List<Fruta> todasLasFrutas = consultarFrutasService.Ejecutar();

            // 2. Consultar Frutas Nativas de Noruega
            IConsultarFrutasNativasDeNoruega consultarFrutasNoruegaService = new ConsultarFrutasNativasDeNoruega();
            List<Fruta> frutasNoruegas = consultarFrutasNoruegaService.Ejecutar();
            productos.AddRange(frutasNoruegas);

            // 3. Consultar Todos los Postres de Ecuador
            IConsultarTodosLosPostresDeEcuador consultarPostresEcuadorService = new ConsultarTodosLosPostresDeEcuador();
            List<Postre> postresEcuador = consultarPostresEcuadorService.Ejecutar();
            productos.AddRange(postresEcuador);

            // 4. Consultar Todos los Postres que Contengan Mango
            IConsultarTodosLosPostresQueContenganMango consultarPostresMangoService = new ConsultarTodosLosPostresQueContenganMango();
            List<Postre> postresMango = consultarPostresMangoService.Ejecutar();
            productos.AddRange(postresMango);
            
            // Add some unique fruits from the generic fruit list until we have enough items
            int fruitsToAddCount = Math.Min(25 - productos.Count, todasLasFrutas.Count);
            if (fruitsToAddCount > 0)
            {
                // Ensure we don't add duplicates if possible, or just add distinct random ones
                var existingFruitNames = productos.OfType<Fruta>().Select(f => f.Nombre).ToHashSet();
                foreach (var fruta in todasLasFrutas)
                {
                    if (productos.Count >= 25) break; // Stop if we reach 25 products
                    if (!existingFruitNames.Contains(fruta.Nombre))
                    {
                        productos.Add(fruta);
                        existingFruitNames.Add(fruta.Nombre);
                    }
                }
            }

            // If still less than 25 after adding distinct fruits, add more until 25
            int currentProductCount = productos.Count;
            if (currentProductCount < 25)
            {
                var random = new Random();
                for (int i = 0; i < (25 - currentProductCount); i++)
                {
                     // Add a random fruit from the `todasLasFrutas` list
                    productos.Add(todasLasFrutas[random.Next(todasLasFrutas.Count)]);
                }
            }


            Console.WriteLine($"Total de productos en la lista: {productos.Count}\n");

            int productNumber = 1;
            foreach (var producto in productos)
            {
                Console.WriteLine($"--- Producto {productNumber++} ---");
                if (producto is Fruta fruta)
                {
                    allFoundFruits.Add(fruta);
                    Console.WriteLine($"Tipo: Fruta");
                    Console.WriteLine($"Nombre: {fruta.Nombre}");
                    Console.WriteLine($"Sabor: {fruta.Sabor}");
                    Console.WriteLine($"Color: {fruta.Color}");
                    Console.WriteLine($"País de Origen: {fruta.PaisDeOrigen}");
                    Console.WriteLine($"Clasificación: {fruta.Tipo}");
                }
                else if (producto is Postre postre)
                {
                    if (postre.Frutas != null && postre.Frutas.Any())
                    {
                        allFoundFruits.AddRange(postre.Frutas);
                    }
                    Console.WriteLine($"Tipo: Postre");
                    Console.WriteLine($"Nombre: {postre.Nombre}");
                    Console.WriteLine($"Descripción: {postre.Descripcion}");
                    Console.WriteLine($"Calorías: {postre.Calorias}");
                    Console.WriteLine($"Precio: {postre.Precio:C}");
                    Console.WriteLine($"País de Origen: {postre.PaisDeOrigen}");
                    if (postre.Frutas != null && postre.Frutas.Any())
                    {
                        Console.WriteLine("  Frutas en el Postre:");
                        foreach (var frutaEnPostre in postre.Frutas)
                        {
                            Console.WriteLine($"    - {frutaEnPostre.Nombre} ({frutaEnPostre.Tipo})");
                        }
                    }
                }
                else
                {
                    Console.WriteLine($"Tipo: Desconocido - {producto?.GetType().Name}");
                    Console.WriteLine($"Detalles: {producto?.ToString()}");
                }
                Console.WriteLine("--------------------\n");
            }

            Console.WriteLine("Generación de lista de productos completada.");

            Console.WriteLine("\n--- Resumen ---");

            Console.WriteLine("\n--- Postres de Ecuador ---");
            if (postresEcuador.Any())
            {
                foreach (var postre in postresEcuador)
                {
                    Console.WriteLine($"- {postre.Nombre}");
                }
            }
            else
            {
                Console.WriteLine("No se encontraron postres de Ecuador.");
            }

            Console.WriteLine("\n--- Frutas Nativas de Noruega ---");
            if (frutasNoruegas.Any())
            {
                foreach (var fruta in frutasNoruegas)
                {
                    Console.WriteLine($"- {fruta.Nombre}");
                }
            }
            else
            {
                Console.WriteLine("No se encontraron frutas nativas de Noruega.");
            }

            Console.WriteLine("\n--- Postres que Contengan Mango ---");
            if (postresMango.Any())
            {
                foreach (var postre in postresMango)
                {
                    Console.WriteLine($"- {postre.Nombre}");
                }
            }
            else
            {
                Console.WriteLine("No se encontraron postres que contengan mango.");
            }

            Console.WriteLine("\n--- Todas las Frutas Encontradas ---");
            if (allFoundFruits.Any())
            {
                foreach (var fruta in allFoundFruits.OrderBy(f => f.Nombre).DistinctBy(f => f.Nombre))
                {
                    Console.WriteLine($"- {fruta.Nombre} (Origen: {fruta.PaisDeOrigen}, Color: {fruta.Color})");
                }
            }
            else
            {
                Console.WriteLine("No se encontraron frutas en los productos.");
            }
        }
    }
}