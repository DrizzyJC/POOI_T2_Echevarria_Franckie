using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace POOI_T2_Echevarria_Franckie.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public DateTime FechaPedido { get; set; }
        public string Apellidos { get; set; }
        public string Nombres { get; set; }
        public string Direccion { get; set; }
        public string CiudadDestino { get; set; }
    }
}