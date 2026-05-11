using Ejercicio_3_CuentaAhorro;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_3_CuentaAhorro
{
    public class CuentaAhorro // Define la clase que representa la entidad de negocio [5]
    {
        // --- PROPIEDADES MODERNAS (C# 9/11) ---

        // 'required' obliga a inicializarla al crear el objeto; 'init' impide modificarla después [1, 2]
        public required string NumeroCuenta { get; init; }

        // 'required' asegura que el titular siempre esté presente desde el nacimiento del objeto [2]
        public required string Titular { get; init; }

        // Propiedad obligatoria e inmutable para la fecha de creación del registro [1]
        public required DateTime FechaApertura { get; init; }

        // 'private set' permite lectura pública pero solo la clase puede modificar el valor internamente [6]
        public double Saldo { get; private set; }

        // Propiedad automática con valor predeterminado asignado en la declaración [7, 8]
        public double TasaAnual { get; set; } = 0.03;

        // Otra propiedad automática con valor por defecto para la divisa [7]
        public string Moneda { get; set; } = "ARS";

        // --- PROPIEDADES CALCULADAS (Expression-bodied) ---

        // Calcula el interés proyectado basándose en el estado actual del saldo y la tasa [9, 10]
        public double InteresAnual => Saldo * TasaAnual;

        // Calcula la diferencia en días entre la fecha actual y la de apertura [11]
        public int DiasDesdeApertura => (DateTime.Today - FechaApertura).Days;

        // --- MÉTODOS DE COMPORTAMIENTO ---

        // Incrementa el saldo interno tras validar que el monto sea positivo [12, 13]
        public void Depositar(double monto)
        {
            if (monto > 0) Saldo += monto; // Modifica el saldo a través del setter privado interno
        }

        // Valida fondos antes de restar; devuelve 'true' si la operación fue exitosa [13, 14]
        public bool Extraer(double monto)
        {
            if (monto > 0 && monto <= Saldo) // Verifica que el monto sea válido y existan fondos
            {
                Saldo -= monto; // Resta el monto del saldo interno
                return true; // Informa éxito al objeto cliente [13]
            }
            return false; // Informa fallo (ej: fondos insuficientes)
        }

        // Aplica el interés calculado al saldo actual de la cuenta [15]
        public void AplicarInteres()
        {
            Saldo += InteresAnual; // Capitaliza el interés proyectado en el saldo
        }

        // Sobrescribe ToString para mostrar un resumen rápido del estado del objeto [16]
        public override string ToString()
        {
            return $"Cuenta: {NumeroCuenta} | Titular: {Titular} | Saldo: {Saldo:C2}";
        }
    }


    class Program
    {
        static void Main()
        {
            // 'required' nos obliga a setear NumeroCuenta, Titular y FechaApertura aquí [2]
            // Intentar omitir uno de estos generaría un error de compilación inmediato.
            var miCuenta = new CuentaAhorro
            {
                NumeroCuenta = "CA-001", // Asignado vía 'init' (inmutable tras esta línea) [1]
                Titular = "Sofía Martín", // Obligatorio por 'required'
                FechaApertura = DateTime.Today // Inicializa la fecha de apertura
            };

            // --- FLUJO DE OPERACIONES (Simulando la salida esperada) ---
            miCuenta.Depositar(50000); // Saldo inicial: $50.000,00
            Console.WriteLine(miCuenta.ToString()); // Muestra estado inicial

            Console.WriteLine($"Tasa anual: {miCuenta.TasaAnual:P2} | Interés anual: {miCuenta.InteresAnual:C2}");
            Console.WriteLine($"Días desde apertura: {miCuenta.DiasDesdeApertura}");

            miCuenta.Depositar(20000); // + Depósito $20.000,00
            Console.WriteLine($"+ Depósito $20.000,00 -> Saldo: {miCuenta.Saldo:C2}");

            if (miCuenta.Extraer(10000)) // - Extracción $10.000,00
                Console.WriteLine($"- Extracción $10.000,00 -> Saldo: {miCuenta.Saldo:C2}");

            double interes = miCuenta.InteresAnual; // Guarda el valor para el mensaje
            miCuenta.AplicarInteres(); // $ Interés acreditado
            Console.WriteLine($"$ Interés acreditado {interes:C2} -> Saldo: {miCuenta.Saldo:C2}");

            // X INTENTOS INVÁLIDOS (Demostración de inmutabilidad)
            // miCuenta.NumeroCuenta = "CA-999"; // ERROR: No se puede asignar 'init-only' fuera del inicializador [17]
            // miCuenta.Saldo = 1000000; // ERROR: El setter es 'private' (solo modificable internamente) [18]
        }
    }

}