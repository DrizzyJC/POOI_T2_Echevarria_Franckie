using POOI_T2_Echevarria_Franckie.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace POOI_T2_Echevarria_Franckie.Controllers
{
    public class PedidoController : Controller
    {
        string cadena = ConfigurationManager.ConnectionStrings["BSD"].ConnectionString;
        // GET: Pedido
        public ActionResult Consulta()
        {
            return View(new List<Pedido>());
        }

        [HttpPost]
        public ActionResult Consulta(int anio)
        {
            List<Pedido> lista = new List<Pedido>();

            using (SqlConnection cn = new SqlConnection(cadena))
            {
                SqlCommand cmd = new SqlCommand("sp_ListarPedidosPorAnio", cn);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Anio", anio);

                cn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    lista.Add(new Pedido
                    {
                        Id = (int)dr["id"],
                        FechaPedido = (DateTime)dr["fechaPedido"],
                        Apellidos = dr["apellidos"].ToString(),
                        Nombres = dr["nombres"].ToString(),
                        Direccion = dr["direccion"].ToString(),
                        CiudadDestino = dr["ciudadDestino"].ToString()
                    });
                }
            }

            return View(lista);
        }
    }
}