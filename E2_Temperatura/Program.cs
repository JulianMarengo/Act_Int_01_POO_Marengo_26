using Ejercicio_2_Temperatura;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;


namespace Ejercicio_2_Temperatura
{
   
    public class Temperatura // Define la plantilla (clase) que describe el estado y comportamiento del objeto [5, 6]
    {
        // --- CAMPO PRIVADO (ATRIBUTO) ---
        // Almacena el valor interno. Se usa guion bajo por convención de nombres para campos privados [7, 8]
        private double _celsius;

        // --- PROPIEDAD COMPLETA ---
        // Mecanismo controlado para leer y escribir el campo privado '_celsius' [9, 10]
        public double Celsius
        {
            get { return _celsius; } // Descriptor de acceso de lectura: devuelve el valor del campo privado [10, 11]
            set
            {
                // Validación: C# permite lógica en el 'set'. El mínimo físico es -273.15°C [1, 12]
                if (value >= -273.15)
                    _celsius = value; // 'value' es la palabra clave que contiene el dato que el usuario intenta asignar [10, 13]
                else
                    // Lanza una excepción si el valor es inválido, protegiendo la integridad del objeto [14, 15]
                    throw new ArgumentException("La temperatura no puede ser menor al cero absoluto (-273.15°C).");
            }
        }

        // --- PROPIEDADES CALCULADAS (SOLO LECTURA) ---
        // No tienen campo de respaldo; usan sintaxis de cuerpo de expresión (=>) para calcular el valor al vuelo [16, 17]
        public double Fahrenheit => _celsius * 9.0 / 5.0 + 32; // Aplica la fórmula de conversión a Fahrenheit [17, 18]
        public double Kelvin => _celsius + 273.15; // Aplica la fórmula de conversión a Kelvin [18]

        // --- PROPIEDAD ESCALA (STRING) ---
        // Devuelve una categoría descriptiva según el rango actual de temperatura [18]
        public string Escala
        {
            get
            {
                if (_celsius < -150) return "Criogénica"; // Rango para temperaturas extremadamente bajas
                if (_celsius < 0) return "Bajo cero";    // Temperaturas menores al punto de congelación
                if (_celsius <= 30) return "Ambiente";  // Rango templado
                if (_celsius <= 100) return "Caliente";  // Rango elevado
                return "Extremo";                        // Temperaturas superiores al punto de ebullición del agua
            }
        }

        // --- CONSTRUCTOR ---
        // Método especial que inicializa el objeto cuando se usa el operador 'new' [19, 20]
        public Temperatura(double celsiusInicial)
        {
            // Se asigna a la Propiedad (Celsius) en lugar del campo (_celsius) para disparar la validación [21, 22]
            this.Celsius = celsiusInicial;
        }

        // --- FACTORY METHOD ESTÁTICO ---
        // Método que pertenece a la clase (static) y permite fabricar un objeto desde otra escala [18, 23]
        public static Temperatura FabricarDesdeFahrenheit(double fahrenheit)
        {
            // Realiza la conversión matemática antes de instanciar el objeto [23]
            double calculoCelsius = (fahrenheit - 32) * 5.0 / 9.0;
            return new Temperatura(calculoCelsius); // Crea y retorna una nueva instancia de Temperatura [23]
        }

        // --- MÉTODO TOSTRING ---
        // Sobrescribe el comportamiento base para mostrar el estado del objeto en las tres escalas [24, 25]
        public override string ToString()
        {
            // Usa interpolación de strings ($"") y formato numérico (:F2) para redondear a dos decimales [24, 26]
            return $"Escalas -> Celsius: {_celsius:F2}°C | Fahrenheit: {Fahrenheit:F2}°F | Kelvin: {Kelvin:F2}K | Rango: {Escala}";
        }
    }


    class Program
    {
        static void Main()
        {
            try
            {
                // Creación mediante constructor (Celsius)
                Temperatura t1 = new Temperatura(25);
                Console.WriteLine(t1.ToString());

                // Creación mediante Factory Method (Fahrenheit)
                Temperatura t2 = Temperatura.FabricarDesdeFahrenheit(98.6);
                Console.WriteLine(t2.ToString());

                // Prueba de error (Cero absoluto)
                Temperatura t3 = new Temperatura(-300);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error esperado: " + ex.Message); // Captura la validación del 'set'
            }
        }
    }
}