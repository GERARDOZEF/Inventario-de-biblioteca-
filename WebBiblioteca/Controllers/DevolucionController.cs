using System.Collections.Generic;
using System.Web.Mvc;
using WebBiblioteca.Datos;
using WebBiblioteca.Models;

namespace WebBiblioteca.Controllers
{
    public class DevolucionController : Controller
    {
        [HttpGet]
        public ActionResult Index()
        {
            D_Libro datos = new D_Libro();

            List<E_Libro> libros =
                datos.ObtenerLibros();

            return View(libros);
        }

        [HttpPost]
        public ActionResult Index(int codigo, int cantidad)
        {
            D_Libro datos = new D_Libro();

            datos.DevolverLibro(codigo, cantidad);

            ViewBag.Mensaje =
                "Se devolvieron " + cantidad +
                " copias del libro";

            List<E_Libro> libros =
                datos.ObtenerLibros();

            return View(libros);
        }
    }
}