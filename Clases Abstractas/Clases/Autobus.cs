using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases_Abstractas.Clases
{
    internal class Autobus : Vehiculo
    {
        /// <summary>Muestra que el autobús se utiliza principalmente como transporte público y colectivo. ARD 19/08/2026</summary>
        public override void MostrarTipoTransporte()
        {
            Console.WriteLine("Tipo de transporte: Público y colectivo.");
        }

        /// <summary>Describe el rendimiento característico de un autobús. ARD 19/08/2026</summary>
        public override void MostrarRendimiento()
        {
            Console.WriteLine("Rendimiento: Consumo aproximado de 2 a 5 km por litro.");
        }

        /// <summary>Explica que el autobús recorre rutas establecidas para transportar pasajeros. ARD 19/08/2026</summary>
        public override void MostrarOperacion()
        {
            Console.WriteLine("Operación: Recorre rutas establecidas para transportar numerosos pasajeros.");
        }
    }
}
