# Act_Int_01_POO_Marengo
Lenguaje C# Temas:
- Constructores, Destructores y Herencia
- Clases, Objetos, Atributos, Métodos y Propiedades

Ejercicios:
  -E1 Clase Rectangulo — campos, métodos y propiedades básicas

  Consigna:
    Implementar la clase Rectangulo con los siguientes requisitos:
  • Atributos privados: _base (double) y _altura (double).
  • Propiedades completas (C# 1/2): Base y Altura con validación (deben ser mayores a cero).
  • Propiedades calculadas: Area (base × altura), Perimetro (2×(base+altura)), EsCuadrado (Base == Altura).
  • Constructor: recibe base y altura. Otro constructor sin parámetros que crea un cuadrado de lado 1.
  • Método MostrarInfo(): muestra todas las propiedades y si es cuadrado o no.

  Salida esperada:
  
    Rectángulo 8 x 5:
    Área: 40,00 | Perímetro: 26,00 | ¿Es cuadrado? No
    Rectángulo 1 x 1 (por defecto):
    Área: 1,00 | Perímetro: 4,00 | ¿Es cuadrado? Sí
    Error esperado: La base debe ser mayor a cero.

  -E2 Clase Temperatura — propiedad con conversión automática

  Consigna:
    Implementar la clase Temperatura que almacena el valor internamente en Celsius e implementa:
  • Campo privado: _celsius (double).
  • Propiedad Celsius: getter y setter completo con validación (mínimo -273.15, cero absoluto).
  • Propiedades calculadas de solo lectura: Fahrenheit y Kelvin (sin backing field, calculadas en el getter).
  • Propiedad Escala: string que devuelve 'Criogénica', 'Bajo cero', 'Ambiente', 'Caliente' o 'Extremo' según el rango.
  • Constructor: con valor en Celsius. Sobrecarga: factory method estático FabricarDesdeFahrenheit(double f).
  • Método ToString(): muestra las tres escalas.

  Pista de implementación:
  
    // Fórmulas de conversión:
    // Fahrenheit = Celsius * 9/5 + 32
    // Kelvin = Celsius + 273.15
    // Factory method estático:
    public static Temperatura FabricarDesdeFahrenheit(double fahrenheit)
      => new Temperatura((fahrenheit - 32) * 5 / 9);

  -E3 Clase CuentaAhorro — propiedades modernas y evolución

  Consigna:
    Implementar la clase CuentaAhorro usando propiedades modernas de C# 9/11, con los siguientes

  requisitos:
  • required + init-only: NumeroCuenta (string), Titular (string) y FechaApertura (DateTime) deben ser obligatorias e inmutables.
  • Propiedad automática con private set: Saldo (double), solo modificable internamente.
  • Propiedad automática con valor por defecto: TasaAnual (double) = 0.03; Moneda (string) = "ARS".
  • Propiedad calculada: InteresAnual (Saldo × TasaAnual), DiasDesdeApertura.
  • Métodos: Depositar(double monto), Extraer(double monto) → bool, AplicarInteres() (incrementa saldo con el interés calculado).
  • Crear con object initializer: demostrar que NumeroCuenta, Titular y FechaApertura son required.

  Salida esperada (parcial):

    Cuenta: CA-001 | Titular: Sofía Martín | Saldo: $50.000,00
    Tasa anual: 3,00% | Interés anual proyectado: $1.500,00
    Días desde apertura: 0
    + Depósito $20.000,00 → Saldo: $80.000,00
    - Extracción $10.000,00 → Saldo: $70.000,00
    $ Interés acreditado $2.100,00 → Saldo: $72.100,00

  E4 Sistema de Inventario — integrador completo

  Consigna:
    Diseñar un pequeño sistema de inventario que combine todas las técnicas del apunte:
  • Record Categoria: Id (int), Nombre (string), Descripcion (string). Inmutable.
  • Clase Articulo: campos privados con propiedad completa para Precio (con validación), propiedades automáticas para Nombre y Stock, propiedad init-only para Codigo, propiedad required para Categoria, propiedades calculadas: PrecioConIVA, ValorInventario (Precio × Stock), EstadoStock.
  • Clase Inventario: Lista interna de artículos (List<Articulo>). Métodos: AgregarArticulo, BuscarPorCodigo (string codigo) → Articulo?, MostrarResumen() que muestre cada artículo y al final el valor total del inventario sumando ValorInventario de todos.
  • En Main(): crear al menos 3 artículos con distintas técnicas (constructor, object initializer, required/init), realizar operaciones y mostrar el resumen final.
