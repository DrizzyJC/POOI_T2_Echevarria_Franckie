using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TuProyecto.Models;

namespace POOI_T2_Echevarria_Franckie.Controllers
{
    public class TrabajadorController : Controller
    {

        private static List<Trabajador> lista = new List<Trabajador>();
        
        public ActionResult Index()
        {
            return View(lista);
        }

        public ActionResult Agregar()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Agregar(Trabajador t)
        {
            var existe = lista.Any(x => x.Dni == t.Dni);

            if (existe)
            {
                ViewBag.Mensaje = "El DNI ya existe";
                return View();
            }

            lista.Add(t);
            return RedirectToAction("Index");
        }
        public ActionResult Eliminar(string dni)
        {
            var trabajador = lista.FirstOrDefault(x => x.Dni == dni);

            if (trabajador != null)
            {
                lista.Remove(trabajador);
            }

            return RedirectToAction("Index");
        }
        public ActionResult Serializar()
        {
            string ruta = Server.MapPath("~/App_Data/trabajadores.json");

            string json = JsonConvert.SerializeObject(lista, Formatting.Indented);
            System.IO.File.WriteAllText(ruta, json);

            TempData["Mensaje"] = "Datos almacenados correctamente";
            return RedirectToAction("Index");
        }
    }
}