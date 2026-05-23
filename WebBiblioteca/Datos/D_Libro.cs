using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WebBiblioteca.Models;

namespace WebBiblioteca.Datos
{
    public class D_Libro
    {
        private string cadenaConexion =
            "server=DESKTOP-JUALUA6\\SQLEXPRESS;database=Biblioteca;user=sa;password=123";

        public List<E_Libro> ObtenerLibros()
        {
            List<E_Libro> lista = new List<E_Libro>();

            SqlConnection conexion =
                new SqlConnection(cadenaConexion);

            conexion.Open();

            string query = "SELECT * FROM Libros";

            SqlCommand comando =
                new SqlCommand(query, conexion);

            SqlDataReader reader =
                comando.ExecuteReader();

            while (reader.Read())
            {
                E_Libro libro = new E_Libro();

                libro.Codigo =
                    Convert.ToInt32(reader["Codigo"]);

                libro.Titulo =
                    reader["Titulo"].ToString();

                libro.Autor =
                    reader["Autor"].ToString();

                libro.Genero =
                    reader["Genero"].ToString();

                libro.CopiasDisponibles =
                    Convert.ToInt32(reader["CopiasDisponibles"]);

                lista.Add(libro);
            }

            conexion.Close();

            return lista;
        }
         // regresamos los libros 
        public void AgregarLibro(E_Libro libro)
        {
            SqlConnection conexion =
                new SqlConnection(cadenaConexion);

            conexion.Open();

            string query =
                "INSERT INTO Libros(Titulo,Autor,Genero,CopiasDisponibles) " +
                "VALUES(@p1,@p2,@p3,@p4)";

            SqlCommand comando =
                new SqlCommand(query, conexion);

            comando.Parameters.AddWithValue("@p1",
                libro.Titulo);

            comando.Parameters.AddWithValue("@p2",
                libro.Autor);

            comando.Parameters.AddWithValue("@p3",
                libro.Genero);

            comando.Parameters.AddWithValue("@p4",
                libro.CopiasDisponibles);

            comando.ExecuteNonQuery();

            conexion.Close();
        }

        // aqui 
        public E_Libro ObtenerLibroPorCodigo(int codigo)
        {
            E_Libro libro = new E_Libro();

            SqlConnection conexion =
                new SqlConnection(cadenaConexion);

            conexion.Open();

            string query =
                "SELECT * FROM Libros WHERE Codigo=@p1";

            SqlCommand comando =
                new SqlCommand(query, conexion);

            comando.Parameters.AddWithValue("@p1", codigo);

            SqlDataReader reader =
                comando.ExecuteReader();

            if (reader.Read())
            {
                libro.Codigo =
                    Convert.ToInt32(reader["Codigo"]);

                libro.Titulo =
                    reader["Titulo"].ToString();

                libro.Autor =
                    reader["Autor"].ToString();

                libro.Genero =
                    reader["Genero"].ToString();

                libro.CopiasDisponibles =
                    Convert.ToInt32(reader["CopiasDisponibles"]);
            }

            conexion.Close();

            return libro;
        }
        // aqui  es editar 
        public void EditarLibro(E_Libro libro)
        {
            SqlConnection conexion =
                new SqlConnection(cadenaConexion);

            conexion.Open();

            string query =
                "UPDATE Libros SET " +
                "Titulo=@p1," +
                "Autor=@p2," +
                "Genero=@p3," +
                "CopiasDisponibles=@p4 " +
                "WHERE Codigo=@p5";

            SqlCommand comando =
                new SqlCommand(query, conexion);

            comando.Parameters.AddWithValue("@p1",
                libro.Titulo);

            comando.Parameters.AddWithValue("@p2",
                libro.Autor);

            comando.Parameters.AddWithValue("@p3",
                libro.Genero);

            comando.Parameters.AddWithValue("@p4",
                libro.CopiasDisponibles);

            comando.Parameters.AddWithValue("@p5",
                libro.Codigo);

            comando.ExecuteNonQuery();

            conexion.Close();
        }

        //Eliminar Libro
        public void EliminarLibro(int codigo)
        {
            SqlConnection conexion =
                new SqlConnection(cadenaConexion);

            conexion.Open();

            string query =
                "DELETE FROM Libros WHERE Codigo=@p1";

            SqlCommand comando =
                new SqlCommand(query, conexion);

            comando.Parameters.AddWithValue("@p1", codigo);

            comando.ExecuteNonQuery();

            conexion.Close();
        }
        //prestarLibro
        public void PrestarLibro(int codigo, int cantidad)
        {
            SqlConnection conexion =
                new SqlConnection(cadenaConexion);

            conexion.Open();

            string query =
                "UPDATE Libros SET " +
                "CopiasDisponibles = CopiasDisponibles - @p1 " +
                "WHERE Codigo=@p2";

            SqlCommand comando =
                new SqlCommand(query, conexion);

            comando.Parameters.AddWithValue("@p1", cantidad);

            comando.Parameters.AddWithValue("@p2", codigo);

            comando.ExecuteNonQuery();

            conexion.Close();
        }
        //
        public void DevolverLibro(int codigo, int cantidad)
        {
            SqlConnection conexion =
                new SqlConnection(cadenaConexion);

            conexion.Open();

            string query =
                "UPDATE Libros SET " +
                "CopiasDisponibles = CopiasDisponibles + @p1 " +
                "WHERE Codigo=@p2";

            SqlCommand comando =
                new SqlCommand(query, conexion);

            comando.Parameters.AddWithValue("@p1", cantidad);

            comando.Parameters.AddWithValue("@p2", codigo);

            comando.ExecuteNonQuery();

            conexion.Close();
        }



        //
        public int ObtenerCopias(int codigo)
        {
            int copias = 0;

            SqlConnection conexion =
                new SqlConnection(cadenaConexion);

            conexion.Open();

            string query =
                "SELECT CopiasDisponibles " +
                "FROM Libros WHERE Codigo=@p1";

            SqlCommand comando =
                new SqlCommand(query, conexion);

            comando.Parameters.AddWithValue("@p1", codigo);

            SqlDataReader reader =
                comando.ExecuteReader();

            if (reader.Read())
            {
                copias =
                    Convert.ToInt32(
                        reader["CopiasDisponibles"]);
            }

            conexion.Close();

            return copias;
        }
    }
}