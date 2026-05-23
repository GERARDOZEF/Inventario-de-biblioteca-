using System;

namespace WebBiblioteca.Models
{
    public class E_Libro
    {
        public int Codigo { get; set; }

        public string Titulo { get; set; }

        public string Autor { get; set; }

        public string Genero { get; set; }

        public int CopiasDisponibles { get; set; }
    }
}