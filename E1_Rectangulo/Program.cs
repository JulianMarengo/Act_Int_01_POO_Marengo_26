using Ejercicio_1_Rectangulo;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_1_Rectangulo
{
    public class Rectangulo
    {
        // --- ATRIBUTOS PRIVADOS (CAMPOS) ---
        // Se usa el guión bajo por convención para campos privados [3, 4].
        private double _base;
        private double _altura;

        // --- PROPIEDADES COMPLETAS (Sintaxis C# 1/2) ---
        // Permiten el control de acceso a los campos privados [2, 5].
        public double Base
        {
            get { return _base; } // Descriptor de lectura: devuelve el valor del campo [5].
            set
            {
                // Validación: el valor ('value') debe ser mayor a cero [6, 7].
                if (value > 0)
                    _base = value;
                else
                    throw new ArgumentException("La base debe ser mayor a cero.");
            }
        }
        public double Altura
        {
            get { return _altura; }
            set
            {
                if (value > 0)
                    _altura = value;
                else
                    throw new ArgumentException("La altura debe ser mayor a cero.");
            }
        }
        // --- PROPIEDADES CALCULADAS (Solo lectura) ---
        // No tienen un campo de respaldo propio; se calculan al momento de ser llamadas [8, 9].
        public double Area
        {
            get { return _base * _altura; } // base x altura [10].
        }

        public double Perimetro
        {
            get { return 2 * (_base + _altura); } // 2x(base+altura) [10].
        }

        public bool EsCuadrado
        {
            get { return Base == Altura; } // Compara si los lados son iguales.
        }

        // --- CONSTRUCTORES ---
        // Constructor parametrizado: recibe valores externos [11, 12].
        public Rectangulo(double baseInicial, double alturaInicial)
        {
            // Se recomienda asignar a las Propiedades para disparar las validaciones del 'set'.
            this.Base = baseInicial;
            this.Altura = alturaInicial;
        }

        // Constructor sin parámetros (por defecto): crea un cuadrado de lado 1 [12, 13].
        public Rectangulo()
        {
            _base = 1;
            _altura = 1;
        }

        // --- MÉTODOS ---
        // Define el comportamiento de la clase para mostrar su información [14, 15].
        public void MostrarInfo()
        {
            string respuestaCuadrado = EsCuadrado ? "Sí" : "No"; // Operador ternario para el texto [16].
            Console.WriteLine($"Rectángulo {_base} x {_altura}:"); // Interpolación de strings [17].
            Console.WriteLine($"Área: {Area:F2} | Perímetro: {Perimetro:F2} | ¿Es cuadrado? {respuestaCuadrado}");
        }
    }





}

class Program
{
    static void Main()
    {
        try
        {
            // Caso 1: Rectángulo 8x5
            Rectangulo r1 = new Rectangulo(8, 5);
            r1.MostrarInfo();

            // Caso 2: Rectángulo por defecto (1x1)
            Rectangulo r2 = new Rectangulo();
            r2.MostrarInfo();

            // Caso 3: Error de validación
            Console.WriteLine("\nIntentando crear rectángulo con base 0...");
            Rectangulo r3 = new Rectangulo(0, 5);
        }
        catch (ArgumentException ex)
        {
            // Captura el error definido en la propiedad [18, 19].
            Console.WriteLine("Error esperado: " + ex.Message);
        }
    }
}
