using System;
using System.Collections.Generic;
using System.Linq;

namespace Practica_LINQ_CI
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Producto> productos = new List<Producto>
            {
                new Producto { Id = 1, Nombre = "Laptop Pro", Descripcion = "Laptop con pantalla 15 pulgadas", Precio = 1200.50m, Stock = 8, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,12,20)},
                new Producto { Id = 2, Nombre = "Mouse Gamer", Descripcion = "Mouse óptico RGB", Precio = 45.99m, Stock = 25, Categoria = "Electrónica", FechaCreacion = new DateTime(2023,1,10)},
                new Producto { Id = 3, Nombre = "Disco SSD 1TB", Descripcion = "Almacenamiento rápido", Precio = 150.75m, Stock = 12, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2022,5,18)},
                new Producto { Id = 4, Nombre = "Audífonos Pro", Descripcion = "Audio con cancelación de ruido", Precio = 320.40m, Stock = 5, Categoria = "Audio", FechaCreacion = new DateTime(2023,3,2)},
                new Producto { Id = 5, Nombre = "Monitor HD", Descripcion = "Monitor con pantalla LED", Precio = 280.00m, Stock = 15, Categoria = "Electrónica", FechaCreacion = new DateTime(2021,11,15)},
                new Producto { Id = 6, Nombre = "Teclado Mecánico", Descripcion = "Teclado RGB mecánico", Precio = 89.99m, Stock = 20, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,6,30)},
                new Producto { Id = 7, Nombre = "Memoria USB 64GB", Descripcion = "Almacenamiento portátil", Precio = 19.50m, Stock = 50, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2023,4,12)},
                new Producto { Id = 8, Nombre = "Bocina Bluetooth", Descripcion = "Audio portátil inalámbrico", Precio = 75.25m, Stock = 18, Categoria = "Audio", FechaCreacion = new DateTime(2022,8,8)},
                new Producto { Id = 9, Nombre = "Tablet Pro", Descripcion = "Tablet con pantalla táctil", Precio = 600.90m, Stock = 7, Categoria = "Electrónica", FechaCreacion = new DateTime(2023,7,19)},
                new Producto { Id = 10, Nombre = "Cámara HD", Descripcion = "Cámara digital profesional", Precio = 950.00m, Stock = 4, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,9,9)},
                new Producto { Id = 11, Nombre = "Smart TV", Descripcion = "Televisor con pantalla 50 pulgadas", Precio = 800.00m, Stock = 6, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,10,1)},
                new Producto { Id = 12, Nombre = "Router Pro", Descripcion = "Router de alta velocidad", Precio = 130.60m, Stock = 14, Categoria = "Electrónica", FechaCreacion = new DateTime(2023,2,14)},
                new Producto { Id = 13, Nombre = "Impresora Laser", Descripcion = "Impresora multifuncional", Precio = 210.45m, Stock = 9, Categoria = "General", FechaCreacion = new DateTime(2021,6,5)},
                new Producto { Id = 14, Nombre = "Power Bank", Descripcion = "Batería portátil", Precio = 35.00m, Stock = 30, Categoria = "General", FechaCreacion = new DateTime(2023,5,5)},
                new Producto { Id = 15, Nombre = "Laptop Basic", Descripcion = "Laptop con pantalla 14 pulgadas", Precio = 700.00m, Stock = 10, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,1,20)},
                new Producto { Id = 16, Nombre = "SSD 512GB", Descripcion = "Disco sólido interno", Precio = 95.30m, Stock = 16, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2022,3,17)},
                new Producto { Id = 17, Nombre = "Disco Duro 2TB", Descripcion = "Almacenamiento externo", Precio = 180.80m, Stock = 11, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2023,6,6)},
                new Producto { Id = 18, Nombre = "Auriculares Pro", Descripcion = "Audio envolvente profesional", Precio = 220.20m, Stock = 13, Categoria = "Audio", FechaCreacion = new DateTime(2022,4,4)},
                new Producto { Id = 19, Nombre = "Microfono Pro", Descripcion = "Micrófono profesional USB", Precio = 140.00m, Stock = 17, Categoria = "Audio", FechaCreacion = new DateTime(2021,12,12)},
                new Producto { Id = 20, Nombre = "Laptop Ultra", Descripcion = "Laptop ultradelgada pantalla 17 pulgadas", Precio = 1500.99m, Stock = 3, Categoria = "Electrónica", FechaCreacion = new DateTime(2023,8,1)},
                new Producto { Id = 21, Nombre = "Mouse Pro", Descripcion = "Mouse ergonómico profesional", Precio = 60.50m, Stock = 19, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,7,7)},
                new Producto { Id = 22, Nombre = "Altavoz Mini", Descripcion = "Altavoz portátil compacto", Precio = 55.00m, Stock = 21, Categoria = "Audio", FechaCreacion = new DateTime(2023,1,1)},
                new Producto { Id = 23, Nombre = "Cargador Rápido", Descripcion = "Cargador USB tipo C", Precio = 25.99m, Stock = 40, Categoria = "General", FechaCreacion = new DateTime(2022,2,2)},
                new Producto { Id = 24, Nombre = "Webcam HD", Descripcion = "Cámara web con pantalla HD", Precio = 110.75m, Stock = 8, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,11,11)},
                new Producto { Id = 25, Nombre = "Disco SSD Pro", Descripcion = "Almacenamiento de alto rendimiento", Precio = 300.00m, Stock = 6, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2023,3,3)},
                new Producto { Id = 26, Nombre = "Laptop Gamer", Descripcion = "Laptop con pantalla 144Hz", Precio = 1800.00m, Stock = 2, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,9,15)},
                new Producto { Id = 27, Nombre = "Tablet Mini", Descripcion = "Tablet pequeña pantalla táctil", Precio = 250.00m, Stock = 9, Categoria = "Electrónica", FechaCreacion = new DateTime(2021,10,10)},
                new Producto { Id = 28, Nombre = "Memoria RAM 16GB", Descripcion = "Memoria para PC alto rendimiento", Precio = 130.00m, Stock = 14, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2022,12,20)},
                new Producto { Id = 29, Nombre = "Audífonos Bluetooth", Descripcion = "Audio inalámbrico con pantalla digital", Precio = 95.95m, Stock = 12, Categoria = "Audio", FechaCreacion = new DateTime(2023,4,4)},
                new Producto { Id = 30, Nombre = "Smart Watch", Descripcion = "Reloj inteligente con pantalla táctil", Precio = 210.10m, Stock = 10, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,6,6)},
                new Producto { Id = 31, Nombre = "Laptop Air", Descripcion = "Laptop ligera con pantalla 13 pulgadas", Precio = 999.99m, Stock = 5, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,8,20)},
                new Producto { Id = 32, Nombre = "Parlante Pro", Descripcion = "Audio potente profesional", Precio = 400.00m, Stock = 7, Categoria = "Audio", FechaCreacion = new DateTime(2023,5,15)},
                new Producto { Id = 33, Nombre = "Disco Externo 1TB", Descripcion = "Almacenamiento externo portátil", Precio = 120.00m, Stock = 16, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2021,3,3)},
                new Producto { Id = 34, Nombre = "Laptop Office", Descripcion = "Laptop básica para oficina", Precio = 650.00m, Stock = 18, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,4,14)},
                new Producto { Id = 35, Nombre = "Teclado Pro", Descripcion = "Teclado mecánico profesional", Precio = 150.00m, Stock = 11, Categoria = "Electrónica", FechaCreacion = new DateTime(2023,2,2)},
                new Producto { Id = 36, Nombre = "SSD 256GB", Descripcion = "Disco sólido compacto", Precio = 70.00m, Stock = 22, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2022,7,7)},
                new Producto { Id = 37, Nombre = "Cámara Pro", Descripcion = "Cámara profesional con pantalla LCD", Precio = 1100.00m, Stock = 4, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,1,1)},
                new Producto { Id = 38, Nombre = "Auricular Gamer", Descripcion = "Audio gamer con micrófono", Precio = 85.00m, Stock = 15, Categoria = "Audio", FechaCreacion = new DateTime(2023,6,6)},
                new Producto { Id = 39, Nombre = "Laptop X", Descripcion = "Laptop experimental pantalla 4K", Precio = 2000.00m, Stock = 1, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,12,20)},
                new Producto { Id = 40, Nombre = "Tablet Pro Max", Descripcion = "Tablet avanzada pantalla grande", Precio = 750.00m, Stock = 6, Categoria = "Electrónica", FechaCreacion = new DateTime(2023,7,7)},
                new Producto { Id = 41, Nombre = "Monitor Pro", Descripcion = "Monitor profesional 27 pulgadas", Precio = 500.00m, Stock = 8, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,3,3)},
                new Producto { Id = 42, Nombre = "Disco SSD 2TB", Descripcion = "Almacenamiento alta velocidad", Precio = 400.00m, Stock = 7, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2023,8,8)},
                new Producto { Id = 43, Nombre = "Laptop Student", Descripcion = "Laptop para estudiantes", Precio = 550.00m, Stock = 13, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,5,5)},
                new Producto { Id = 44, Nombre = "Auriculares Mini", Descripcion = "Audio compacto portátil", Precio = 35.00m, Stock = 27, Categoria = "Audio", FechaCreacion = new DateTime(2023,4,1)},
                new Producto { Id = 45, Nombre = "Memoria RAM 8GB", Descripcion = "Memoria para PC básica", Precio = 65.00m, Stock = 19, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2022,6,10)},
                new Producto { Id = 46, Nombre = "Laptop Creator", Descripcion = "Laptop para diseño gráfico pantalla 4K", Precio = 1700.00m, Stock = 3, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,9,9)},
                new Producto { Id = 47, Nombre = "Bocina Pro Max", Descripcion = "Audio potente con pantalla LED", Precio = 450.00m, Stock = 5, Categoria = "Audio", FechaCreacion = new DateTime(2023,1,1)},
                new Producto { Id = 48, Nombre = "USB 128GB", Descripcion = "Almacenamiento portátil rápido", Precio = 30.00m, Stock = 33, Categoria = "Almacenamiento", FechaCreacion = new DateTime(2022,2,20)},
                new Producto { Id = 49, Nombre = "Tablet Kids", Descripcion = "Tablet con pantalla resistente", Precio = 180.00m, Stock = 14, Categoria = "Electrónica", FechaCreacion = new DateTime(2021,8,8)},
                new Producto { Id = 50, Nombre = "Laptop Business", Descripcion = "Laptop empresarial pantalla HD", Precio = 1300.00m, Stock = 9, Categoria = "Electrónica", FechaCreacion = new DateTime(2022,12,20)}
            };

            EjecutarEjercicios(productos);

            Console.ReadLine();
        }

        static void EjecutarEjercicios(List<Producto> productos)
        {
            Console.WriteLine("===== EJERCICIO 1 =====");
            MostrarProductos(productos);

            Console.WriteLine("===== EJERCICIO 2 =====");
            productos.Select(p => p.Nombre).ToList()
                .ForEach(n => Console.WriteLine(n));

            Console.WriteLine("===== EJERCICIO 3 =====");
            MostrarProductos(productos.Where(p => p.Precio > 500));

            Console.WriteLine("===== EJERCICIO 4 =====");
            MostrarProductos(productos.Where(p => p.Stock < 10));

            Console.WriteLine("===== EJERCICIO 5 =====");
            MostrarProductos(productos.Where(p => p.Categoria == "Electrónica"));

            Console.WriteLine("===== EJERCICIO 6 =====");
            MostrarProductos(productos.Where(p => p.Nombre.StartsWith("L")));

            Console.WriteLine("===== EJERCICIO 7 =====");
            MostrarProductos(productos.Where(p => p.Precio >= 100 && p.Precio <= 500));

            Console.WriteLine("===== EJERCICIO 8 =====");
            MostrarProductos(productos.OrderBy(p => p.Precio));

            Console.WriteLine("===== EJERCICIO 9 =====");
            MostrarProductos(productos.OrderByDescending(p => p.Precio));

            Console.WriteLine("===== EJERCICIO 10 =====");
            MostrarProductos(productos.OrderBy(p => p.Nombre));

            Console.WriteLine("===== EJERCICIO 11 =====");
            MostrarProductos(productos.OrderByDescending(p => p.Stock));

            Console.WriteLine("===== EJERCICIO 12 =====");
            MostrarProductos(productos.OrderByDescending(p => p.Precio).Take(5));

            Console.WriteLine("===== EJERCICIO 13 =====");
            MostrarProductos(productos.OrderBy(p => p.Stock).Take(10));

            Console.WriteLine("===== EJERCICIO 14 =====");
            Console.WriteLine(productos.Count());

            Console.WriteLine("===== EJERCICIO 15 =====");
            Console.WriteLine(productos.Sum(p => p.Precio));

            Console.WriteLine("===== EJERCICIO 16 =====");
            Console.WriteLine(productos.Average(p => p.Precio));

            Console.WriteLine("===== EJERCICIO 17 =====");
            MostrarProductos(new List<Producto> { productos.OrderByDescending(p => p.Precio).First() });

            Console.WriteLine("===== EJERCICIO 18 =====");
            MostrarProductos(new List<Producto> { productos.OrderBy(p => p.Precio).First() });

            Console.WriteLine("===== EJERCICIO 19 =====");
            Console.WriteLine(productos.Any(p => p.Precio > 1000));

            Console.WriteLine("===== EJERCICIO 20 =====");
            Console.WriteLine(productos.All(p => p.Stock > 5));

            Console.WriteLine("===== EJERCICIO 21 =====");
            Console.WriteLine(productos.Count(p => p.Categoria == "Audio"));

            Console.WriteLine("===== EJERCICIO 22 =====");
            foreach (var grupo in productos.GroupBy(p => p.Categoria))
                Console.WriteLine($"{grupo.Key} - {grupo.Count()}");

            Console.WriteLine("===== EJERCICIO 23 =====");
            Console.WriteLine(productos.GroupBy(p => p.Categoria)
                .OrderByDescending(g => g.Count()).First().Key);

            Console.WriteLine("===== EJERCICIO 24 =====");
            Console.WriteLine(productos.Sum(p => p.Stock));

            Console.WriteLine("===== EJERCICIO 25 =====");
            MostrarProductos(new List<Producto> {
                productos.OrderByDescending(p => p.Nombre.Length).First()
            });

            Console.WriteLine("===== EJERCICIO 26 =====");
            MostrarProductos(new List<Producto> {
                productos.OrderBy(p => p.Descripcion.Length).First()
            });

            Console.WriteLine("===== EJERCICIO 27 =====");
            MostrarProductos(productos.Where(p =>
                p.Descripcion.ToLower().Contains("pantalla")));

            Console.WriteLine("===== EJERCICIO 28 =====");
            Console.WriteLine(productos.Where(p => p.Categoria == "Almacenamiento")
                .Average(p => p.Stock));

            Console.WriteLine("===== EJERCICIO 29 =====");
            DateTime fecha = new DateTime(2022, 12, 20);
            MostrarProductos(productos.Where(p =>
                p.FechaCreacion.Date == fecha));

            Console.WriteLine("===== EJERCICIO 30 =====");
            MostrarProductos(productos.Where(p => p.Id % 2 == 0));

            Console.WriteLine("===== EJERCICIO 31 =====");
            MostrarProductos(productos.Where(p => p.Id % 2 != 0));

            Console.WriteLine("===== EJERCICIO 32 =====");
            MostrarProductos(productos.Where(p =>
                p.Precio - Math.Truncate(p.Precio) > 0.50m));

            Console.WriteLine("===== EJERCICIO 33 =====");
            MostrarProductos(productos.Where(p =>
                p.Nombre.Length > 10));

            Console.WriteLine("===== EJERCICIO 34 =====");
            MostrarProductos(productos.Where(p =>
                EsPrimo(p.Stock)));

            Console.WriteLine("===== EJERCICIO 35 =====");
            MostrarProductos(productos.Where(p =>
                p.Nombre.Contains("Pro")));

            Console.WriteLine("===== EJERCICIO 36 =====");
            MostrarProductos(productos.Where(p =>
                p.Stock % 5 == 0));

            Console.WriteLine("===== EJERCICIO 37 =====");
            MostrarProductos(productos.Where(p =>
                p.Descripcion.Length > 20));

            Console.WriteLine("===== EJERCICIO 38 =====");
            MostrarProductos(productos.Where(p =>
                p.Precio % 1 == 0));

            Console.WriteLine("===== EJERCICIO 39 =====");
            MostrarProductos(productos.Where(p =>
                p.Nombre.Split(' ').Length == 2));

            Console.WriteLine("===== EJERCICIO 40 =====");
            Console.WriteLine(productos.Count(p =>
                p.Categoria != "General"));
        }

        static void MostrarProductos(IEnumerable<Producto> lista)
        {
            foreach (var p in lista)
                Console.WriteLine($"ID:{p.Id}, {p.Nombre}, ${p.Precio}, Stock:{p.Stock}, {p.Categoria};");

            Console.WriteLine("--------------------------------------------------");
        }

        static bool EsPrimo(int numero)
        {
            if (numero <= 1) return false;
            for (int i = 2; i <= Math.Sqrt(numero); i++)
                if (numero % i == 0)
                    return false;

            return true;
        }
    }

    class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string Categoria { get; set; }
        public DateTime FechaCreacion { get; set; }
    }
}
