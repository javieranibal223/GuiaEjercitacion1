using System;

namespace Guia_Ejercitacion1_Javier_Anibal_Rios
{
    class EjercicioC
    {
        // SECCIÓN C — DETECTAR EL ERROR
        // ==================================
        // C1
        // ¿Cuál es el error?: El método Calcular() en Rectangulo está mal porque la Clase Rectangulo hereda de una clase abstracta y no aplica override
        // ¿Cómo se corrige?: 

        /* Agregando override en la implementación del método:

        public override double Calcular()
        {
            return Ancho * Alto;
        }
        */

        // ==================================
        // C2
        // ¿Cuál es el error?: No se puede modificar la variable Saldo ya que es un atributo privado, por lo que no es accesible ni siquiera por las clases hijas
        // ¿Cómo se corrige?:

        /* Convirtiendo al atributo Saldo en protected:

        class CuentaBancaria
        {
            protected decimal saldo;
            public CuentaBancaria(decimal saldoInicial)
            {
                saldo = saldoInicial;
            }
            public decimal ObtenerSaldo() { return saldo; }
        }
        class CuentaCorriente : CuentaBancaria
        {
            public CuentaCorriente(decimal saldoInicial) : base(saldoInicial) {}
            public void Depositar(decimal monto)
            {
                saldo = saldo + monto; // ← algo está mal acá
            }
        }
        */

        // ==================================
        // C3
        // ¿Cuál es el error?: Si una clase utiliza una interfaz, debe implementar todos los metodos de esta ultima
        // ¿Qué necesita agregar Documento para compilar?:

        /* Los metodos que faltan:
         
        class Documento : IGuardable
        {
            public string Titulo { get; private set; }

            public Documento(string titulo) { Titulo = titulo; }

            public void Guardar()
            {
                Console.WriteLine(Titulo + " guardado.");
            }

            public void Cargar()
            {
                Console.WriteLine(Titulo + " cargado.");
            }

            public bool EstaGuardado()
            {
                return true;
            }
        }
        */

    }
}
