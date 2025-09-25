//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

namespace CapaEntidades
{
    public class Ruta
    {
        public int ID { get; set; }
        public string Nombre { get; set; }
        public string PuntoInicial { get; set; }
        public string PuntoFinal { get; set; }
        public TimeSpan Duracion { get; set; }//ojo con el tipo de dato, si es hora, minuto, segundo, etc.
        public decimal PrecioPorCLiente { get; set; }
        public bool Estado { get; set; } //Activo, Inactivo, etc. 
        public string Pais { get; set; }
        public string Ciudad { get; set; }
        public string Direccion { get; set; }
    }
}