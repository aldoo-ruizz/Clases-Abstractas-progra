using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases_Abstractas.Clases
{
    internal class Motocicleta : Vehiculo
    {
        /// <summary>Muestra que la motocicleta se utiliza principalmente para transporte individual. ARD 19/08/2026</summary>
        public override void MostrarTipoTransporte()
        {
            Console.WriteLine("Tipo de transporte: Individual y mensajería.");
        }

        /// <summary>Describe el rendimiento característico de una motocicleta. ARD 19/08/2026</summary>
        public override void MostrarRendimiento()
        {
            Console.WriteLine("Rendimiento: Consumo aproximado de 25 a 35 km por litro.");
        }

        /// <summary>Explica que la motocicleta permite desplazarse rápidamente mediante un motor. ARD 19/08/2026</summary>
        public override void MostrarOperacion()
        {
            Console.WriteLine("Operación: Permite desplazarse rápidamente entre el tráfico.");
        }
    }
}
