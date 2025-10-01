using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjParcial
{
    public class Socios
    {
       public int id { get; set; }
       public string nombre { get; set; }
       public string apellido { get; set; }
       public string dni { get; set; }
       public DateTime fecha_nacimiento { get; set; }
       public int numero_socio { get; set; }
       public bool cuota_al_dia { get; set; }
    }
}
