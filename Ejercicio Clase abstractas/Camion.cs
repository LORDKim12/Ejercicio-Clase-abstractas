using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Clase_abstractas
{
    internal class Camion:Vehiculo
    {
        public double km_recorridos { get; set; }
        int costo_base = 2000;
        double capacidad_carga_toneladas;

        public override double calcular_costo_mantenimiento()
        {

            return costo_base + (0.01 * km_recorridos) + (capacidad_carga_toneladas * 0.02);
        }
    }
}
