using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spaceX2._0
{
    public class Tripulante
    {
        public string NombreCompleto { get; set; }
        public int Edad { get; set; }
        public string Nacionalidad { get; set; }
        public string RolMision { get; set; }

        public override string ToString()
        {
            return $"{NombreCompleto} - {Edad} años - {Nacionalidad} - {RolMision}";
        }
    }

    public class Mision
    {
        public string Nombre { get; set; }
        public DateTime FechaLanzamiento { get; set; }
        public string TipoMision { get; set; }
        public int NumTripulantes { get; set; }
        public List<Tripulante> Tripulantes { get; set; }

        public Mision()
        {
            Tripulantes = new List<Tripulante>();
        }

        public override string ToString()
        {
            string tripulantesInfo = "";
            foreach (var tripulante in Tripulantes)
            {
                tripulantesInfo += $"    • {tripulante}\n";
            }

            return $"MISIÓN: {Nombre}\n" +
                   $"Fecha: {FechaLanzamiento.ToShortDateString()}\n" +
                   $"Tipo: {TipoMision}\n" +
                   $"Tripulantes ({NumTripulantes}):\n" +
                   $"{tripulantesInfo}\n" +
                   $"{"".PadRight(50, '-')}\n";
        }
    }
}