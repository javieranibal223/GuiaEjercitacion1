using System;

namespace Guia_Ejercitacion1_Javier_Anibal_Rios
{
    class EjercicioB
    {
        // SECCIÓN B — ANALIZAR EL CÓDIGO
        // ==================================
        // B1. Clase abstracta y polimorfismo
        // ¿Qué imprime?:

        // Color: rojo Area: 78.5
        // Color: azul Area: 16

        // Explicá por qué:

        /* El polimorfismo en Programacion Orientada a Objetos permite que diferentes objetos respondan aun mismo metodo de forma diferente
         Por ejemplo: El area de un circulo se calcula : 3,14 * radio * radio, mientras que el area de un cuadrado es lado * lado
         */


        // ==================================
        // B2. Lista polimórfica con interfaz
        // ¿Qué imprime?:
        //
        // Rex dice: Guau!
        // Misi dice: Miau!
        // Bobi dice: Guau!
        //
        // Explicá por qué:
        //
        /* La lista contiene objetos que utilizan la interfaz ISonido y cada objeto
           tiene su propia respuesta al método HacerSonido():

           class Perro : Animal, ISonido
           {
               public Perro(string nombre) : base(nombre) {}

               public void HacerSonido()
               {
                   Console.WriteLine(Nombre + " dice: Guau!");
               }
           }

           class Gato : Animal, ISonido
           {
               public Gato(string nombre) : base(nombre) {}

               public void HacerSonido()
               {
                   Console.WriteLine(Nombre + " dice: Miau!");
               }
           }
        */

        // ==================================
        // B3. virtual y override — polimorfismo de herencia
        // ¿Qué imprime?:

        // Ford: nafta
        // Toyota: diesel
        // Tesla: electrico

        // ¿Qué pasaría si quitás override de Auto.TipoMotor()?: No compilaria el programa ya que no se puede sobreescribir un metodo virtual sin utilizar override
    }
}
