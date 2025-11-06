using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio_Clase_abstractas
{
    internal class Moto : Vehiculo
    {
        public double km_recorridos { get; set; }
        int costo_base = 2000;

        
        public Moto(string marca, string modelo, int anio, double km)
        {
            this.marca = marca;
            this.modelo = modelo;
            this.anio = anio;
            this.km_recorridos = km;
        }

        public override double calcular_costo_mantenimiento()
        {
            return costo_base + (0.03 * km_recorridos);
        }
    }
}
