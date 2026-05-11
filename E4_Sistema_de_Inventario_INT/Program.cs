using Ejercicio_4_Sistema_de_Inventario;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_4_Sistema_de_Inventario
{
    // --- RECORD INMUTABLE (C# 9) ---
    // Representa datos puros. La sintaxis posicional genera propiedades 'init' y 
    // asegura la igualdad por valor de forma automática [2, 3].
    public record Categoria(int Id, string Nombre, string Descripcion);

    // --- CLASE ARTICULO ---
    public class Articulo
    {
        // Campos privados (Backing Fields) para lógica personalizada [4, 5]
        private double _precio;

        // Propiedad completa con validación clásica [6, 7]
        public double Precio
        {
            get => _precio; // Getter abreviado con expression-body [8]
            set
            {
                // Validación: el precio no puede ser negativo para mantener la integridad [9, 10]
                if (value < 0) throw new ArgumentException("El precio no puede ser negativo.");
                _precio = value; // 'value' es el dato entrante [4]
            }
        }

        // Propiedades automáticas simples para datos mutables [11, 12]
        public string Nombre { get; set; }
        public int Stock { get; set; }

        // Propiedad 'init-only': se asigna al nacer y luego es inmutable [13, 14]
        // Además es 'required': el compilador obliga a inicializarla [15, 16]
        public required string Codigo { get; init; }

        // Propiedad 'required' para asegurar que todo artículo tenga una categoría [15]
        public required Categoria Categoria { get; init; }

        // --- PROPIEDADES CALCULADAS (Expression-bodied) ---
        // No ocupan espacio extra en memoria, se calculan al invocarse [17, 18]
        public double PrecioConIVA => _precio * 1.21; // Calcula IVA (21%) al vuelo
        public double ValorInventario => _precio * Stock; // Total invertido en este ítem
        public string EstadoStock => Stock > 10 ? "Óptimo" : Stock > 0 ? "Bajo" : "Agotado";

        // Constructor tradicional para una de las técnicas de creación [19, 20]
        public Articulo(string nombre, double precio, int stock)
        {
            Nombre = nombre;
            Precio = precio; // Pasa por la validación del setter
            Stock = stock;
        }

        // Constructor vacío necesario para usar Object Initializers [20, 21]
        public Articulo() { }

        public override string ToString() // Sobrescritura para mostrar info [17]
        {
            return $"[{Codigo}] {Nombre} ({Categoria.Nombre}) - Precio: {Precio:C2} | Stock: {Stock} ({EstadoStock})";
        }
    }

    // --- CLASE INVENTARIO ---
    public class Inventario
    {
        // Lista interna encapsulada de objetos Articulo [22, 23]
        private List<Articulo> _articulos = new();

        // Método para agregar objetos a la colección [22]
        public void AgregarArticulo(Articulo art) => _articulos.Add(art);

        // Método de búsqueda que devuelve un tipo anulable (Articulo?) [24]
        public Articulo? BuscarPorCodigo(string codigo)
            => _articulos.Find(a => a.Codigo == codigo);

        public void MostrarResumen()
        {
            Console.WriteLine("\n========== RESUMEN DE INVENTARIO ==========");
            foreach (var art in _articulos) // Itera sobre la colección [25]
            {
                Console.WriteLine(art.ToString());
            }

            // Calcula el valor total usando LINQ (suma de los valores calculados) [1, 26]
            double total = _articulos.Sum(a => a.ValorInventario);
            Console.WriteLine("-------------------------------------------");
            Console.WriteLine($"VALOR TOTAL DEL INVENTARIO: {total:C2}");
            Console.WriteLine("===========================================\n");
        }
    }



    class Program
    {
        static void Main()
        {
            var inv = new Inventario();

            // 1. Definición de categorías (usando Records posicionales) [2]
            var catHardware = new Categoria(1, "Hardware", "Componentes físicos");
            var catPerifericos = new Categoria(2, "Periféricos", "Accesorios externos");

            // --- TÉCNICA A: Constructor Tradicional + Object Initializer [21, 27] ---
            // Usamos el constructor para lo básico y el inicializador para 'required/init'
            var art1 = new Articulo("Monitor 24'", 150000, 5)
            {
                Codigo = "MON-001",
                Categoria = catHardware
            };

            // --- TÉCNICA B: Object Initializer Puro (C# 3+) [21] ---
            // Requiere constructor vacío. Es ideal para claridad visual.
            var art2 = new Articulo
            {
                Codigo = "MOU-099",
                Nombre = "Mouse Gamer",
                Precio = 12000,
                Stock = 20,
                Categoria = catPerifericos // Propiedad obligatoria por 'required'
            };

            // --- TÉCNICA C: Target-typed new (C# 9) + Required [28, 29] ---
            // Sintaxis moderna y minimalista.
            Articulo art3 = new()
            {
                Codigo = "KEY-777",
                Nombre = "Teclado Mecánico",
                Precio = 45000,
                Stock = 0,
                Categoria = catPerifericos
            };

            // --- OPERACIONES ---
            inv.AgregarArticulo(art1);
            inv.AgregarArticulo(art2);
            inv.AgregarArticulo(art3);

            // Prueba de búsqueda [30]
            var buscado = inv.BuscarPorCodigo("MOU-099");
            if (buscado != null)
            {
                Console.WriteLine($"\n[BÚSQUEDA] Encontrado: {buscado.Nombre} - Stock actual: {buscado.Stock}");
                buscado.Stock += 5; // Simulación de reingreso de stock [31]
            }

            // Mostrar resumen final
            inv.MostrarResumen();
        }
    }
}