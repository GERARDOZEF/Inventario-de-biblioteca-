using System.Collections.Generic;
using System.Web.Mvc;
using WebBiblioteca.Datos;
using WebBiblioteca.Models;

namespace WebBiblioteca.Controllers
{
    public class BibliotecaController : Controller
    {
        public ActionResult Index()
        {
            D_Libro datos = new D_Libro();

            List<E_Libro> libros = datos.ObtenerLibros();

            return View(libros);
        }

        // agregar 
        [HttpGet]
        public ActionResult Agregar()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Agregar(E_Libro libro)
        {
            D_Libro datos = new D_Libro();

            datos.AgregarLibro(libro);

            return RedirectToAction("Index");
        }

        // editar 
        [HttpGet]
        public ActionResult Editar(int codigo)
        {
            D_Libro datos = new D_Libro();

            E_Libro libro =
                datos.ObtenerLibroPorCodigo(codigo);

            return View(libro);
        }

        [HttpPost]
        public ActionResult Editar(E_Libro libro)
        {
            D_Libro datos = new D_Libro();

            datos.EditarLibro(libro);

            return RedirectToAction("Index");
        }
        // 
        public ActionResult Eliminar(int codigo)
        {
            D_Libro datos = new D_Libro();

            datos.EliminarLibro(codigo);

            return RedirectToAction("Index");
        }

    }









}