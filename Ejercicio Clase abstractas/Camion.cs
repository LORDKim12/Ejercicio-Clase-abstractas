using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Clase_abstractas
{
    internal class Camion : Vehiculo
    {
        public double km_recorridos { get; set; }
        int costo_base = 2000;
        public double capacidad_carga_toneladas { get; set; } 

        
        public Camion(string marca, string modelo, int anio, double km, double carga)
        {
            this.marca = marca;
            this.modelo = modelo;
            this.anio = anio;
            this.km_recorridos = km; 
            this.capacidad_carga_toneladas = carga;
        }

        public override double calcular_costo_mantenimiento()
        {
            
            return costo_base + (0.1 * km_recorridos) + (capacidad_carga_toneladas * 0.02);
        }
    }
}
