using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases_Abstractas.Clases
{
    
    public abstract class Vehiculo
    {
        public string Marca { get; set; }
        public string Modelo { get; set; }
        public int Año { get; set; }
        public int CapacidadPasajeros { get; set; }

        /// <summary>Muestra los datos generales del vehículo. ARD 19/08/2026</summary>
        public void MostrarDatosGenerales()
        {
            Console.WriteLine($"Marca: {Marca}");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Año: {Año}");
            Console.WriteLine($"Capacidad de pasajeros: {CapacidadPasajeros}");
        }

        /// <summary>Muestra el tipo de transporte o servicio que proporciona el vehículo. ARD 19/08/2026</summary>
        public abstract void MostrarTipoTransporte();

        /// <summary>Muestra información relacionada con el rendimiento o consumo del vehículo. ARD 19/08/2026</summary>
        public abstract void MostrarRendimiento();

        /// <summary>Explica cómo opera el vehículo y cuál es su función principal. ARD 19/08/2026</summary>
        public abstract void MostrarOperacion();
    }
}
