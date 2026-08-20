using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases_Abstractas.Clases
{

    internal class Automovil : Vehiculo
    {
        /// <summary>Muestra que el automóvil se utiliza principalmente como transporte particular. ARD 19/08/2026</summary>
        public override void MostrarTipoTransporte()
        {
            Console.WriteLine("Tipo de transporte: Particular o individual.");
        }

        /// <summary>Describe el rendimiento característico de un automóvil. ARD 19/08/2026</summary>
        public override void MostrarRendimiento()
        {
            Console.WriteLine("Rendimiento: Consumo aproximado de 12 a 18 km por litro.");
        }

        /// <summary>Explica que el automóvil sirve para transportar personas de manera individual. ARD 19/08/2026</summary>
        public override void MostrarOperacion()
        {
            Console.WriteLine("Operación: Transporta personas de un lugar a otro mediante un motor.");
        }
    }
}
