using Clases_Abstractas.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases_Abstractas
{
    internal class Program
    {
        /// <summary>Clase principal que crea los vehículos y muestra sus características y comportamientos. ARD 19/08/2026</summary>

        static void Main(string[] args)
        {
            // Crear automóvil
            Automovil automovil = new Automovil();

            automovil.Marca = "Toyota";
            automovil.Modelo = "Corolla";
            automovil.Año = 2024;
            automovil.CapacidadPasajeros = 5;

            // Crear motocicleta
            Motocicleta motocicleta = new Motocicleta();

            motocicleta.Marca = "Honda";
            motocicleta.Modelo = "CB190R";
            motocicleta.Año = 2023;
            motocicleta.CapacidadPasajeros = 2;

            // Crear autobús
            Autobus autobus = new Autobus();

            autobus.Marca = "Mercedes-Benz";
            autobus.Modelo = "Sprinter";
            autobus.Año = 2022;
            autobus.CapacidadPasajeros = 20;

            // Mostrar información del automóvil
            Console.WriteLine("AUTOMÓVIL");

            automovil.MostrarDatosGenerales();
            automovil.MostrarTipoTransporte();
            automovil.MostrarRendimiento();
            automovil.MostrarOperacion();

            // Mostrar información de la motocicleta
            Console.WriteLine("MOTOCICLETA");

            motocicleta.MostrarDatosGenerales();
            motocicleta.MostrarTipoTransporte();
            motocicleta.MostrarRendimiento();
            motocicleta.MostrarOperacion();

            // Mostrar información del autobús
            Console.WriteLine("AUTOBÚS");

            autobus.MostrarDatosGenerales();
            autobus.MostrarTipoTransporte();
            autobus.MostrarRendimiento();
            autobus.MostrarOperacion();

            Console.ReadKey();
        }
    }
    
}
