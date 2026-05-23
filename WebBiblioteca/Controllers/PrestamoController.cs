using System.Collections.Generic;
using System.Web.Mvc;
using WebBiblioteca.Datos;
using WebBiblioteca.Models;

namespace WebBiblioteca.Controllers
{
    public class PrestamoController : Controller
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

            int copias =
                datos.ObtenerCopias(codigo);

            if (cantidad > copias)
            {
                ViewBag.Error =
                    "No hay copias suficientes para realizar el préstamo";
            }
            else
            {
                datos.PrestarLibro(codigo, cantidad);

                ViewBag.Mensaje =
                    "Se prestaron " + cantidad +
                    " copias del libro";
            }

            List<E_Libro> libros =
                datos.ObtenerLibros();

            return View(libros);
        }
    }
}