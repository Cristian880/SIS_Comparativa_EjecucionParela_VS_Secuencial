using Simulación_del_Funcionamiento_de_un_Monoprocesador.Models.ViewModeles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Simulación_del_Funcionamiento_de_un_Monoprocesador.Controllers
{
    public class TareasController : Controller
    {
        private static MonoprocesadorViewModel monoprocesador = new MonoprocesadorViewModel();

        public ActionResult Index()
        {
            return View(monoprocesador);
        }

        [HttpPost]
        public ActionResult AgregarTarea(string nombre, int duracion)
        {
            monoprocesador.Tareas.Add(new TareasViewModel { nombre = nombre, duracion = duracion });
            return RedirectToAction("Index");
        }

        public ActionResult Ejecutar()
        {
            var comparacion = monoprocesador.EjecutarYComparar();
            monoprocesador.Tareas.Clear();
            return View("Resultados", comparacion);
        }
    }
}