using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Net.Http.Headers;

namespace EjParcial
{
    public class RSocios
    {
        string cadena = "Data Source=OMEN\\SQLEXPRESS;Initial Catalog=CrudWindowsForm;Integrated Security=True;Persist Security Info=False;Pooling=False;Encrypt=False;";

        List<Socios> socios;

        public RSocios() 
        {
            socios = new List<Socios>();
        }

        public List<Socios> ObtenerSocios()
        {
            socios.Clear();
            string query = "SELECT * FROM Socios";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                SqlCommand comando = new SqlCommand(query, conexion);
                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();
                    while (reader.Read())
                    {
                        Socios s = new Socios();
                        s.id = reader.GetInt32(0);
                        s.nombre = reader.GetString(1);
                        s.apellido = reader.GetString(2);
                        s.dni = reader.GetString(3);
                        s.fecha_nacimiento = reader.GetDateTime(4);
                        s.numero_socio = reader.GetInt32(5);
                        s.cuota_al_dia = reader.GetBoolean(6);
                        socios.Add(s);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener socios", ex);
                }
            }
            return socios;
        }

        public void AgregarSocio(Socios s)
        {
            string query = $"INSERT INTO Socios (nombre, apellido, dni, fecha_nacimiento, numero_socio, cuota_al_dia) " +
                $"VALUES (@nombre, @apellido, @dni, @fecha_nacimiento, @numero_socio, @cuota_al_dia)";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                SqlCommand comando = new SqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@nombre", s.nombre);
                comando.Parameters.AddWithValue("@apellido", s.apellido);
                comando.Parameters.AddWithValue("@dni", s.dni);
                comando.Parameters.AddWithValue("@fecha_nacimiento", s.fecha_nacimiento);
                comando.Parameters.AddWithValue("@numero_socio", s.numero_socio);
                comando.Parameters.AddWithValue("@cuota_al_dia", s.cuota_al_dia);
                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al agregar socio", ex);
                }
            }
        }

        public void EliminarSocios(int id)
        {
            string query = "DELETE FROM Socios WHERE id=@id";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                SqlCommand comando = new SqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@id", id);
                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al eliminar socio", ex);
                }
            }
        }

        public void EditarSocios(Socios s)
        {
            string query = "UPDATE Socios SET nombre=@nombre, apellido=@apellido, dni=@dni, fecha_nacimiento=@fecha_nacimiento, numero_socio=@numero_socio, cuota_al_dia=@cuota_al_dia WHERE id=@id";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                SqlCommand comando = new SqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@nombre", s.nombre);
                comando.Parameters.AddWithValue("@apellido", s.apellido);
                comando.Parameters.AddWithValue("@dni", s.dni);
                comando.Parameters.AddWithValue("@fecha_nacimiento", s.fecha_nacimiento);
                comando.Parameters.AddWithValue("@numero_socio", s.numero_socio);
                comando.Parameters.AddWithValue("@cuota_al_dia", s.cuota_al_dia);
                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al editar socio", ex);
                }
            }
        }

        public List<Socios> ObtenerSociosConCuotaAlDia()
        {
            var sociosAlDia = new List<Socios>();
            string query = "SELECT * FROM Socios WHERE cuota_al_dia = 1";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                SqlCommand comando = new SqlCommand(query, conexion);
                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();
                    while (reader.Read())
                    {
                        Socios s = new Socios();
                        s.id = reader.GetInt32(0);
                        s.nombre = reader.GetString(1);
                        s.apellido = reader.GetString(2);
                        s.dni = reader.GetString(3);
                        s.fecha_nacimiento = reader.GetDateTime(4);
                        s.numero_socio = reader.GetInt32(5);
                        s.cuota_al_dia = reader.GetBoolean(6);
                        sociosAlDia.Add(s);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener socios con cuota al día", ex);
                }
            }
            return sociosAlDia;
        }

        public List<Socios> ObtenerSociosPorEdadMinima(int edadMinima)
        {
            var sociosPorEdad = new List<Socios>();
            string query = "SELECT * FROM Socios";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                SqlCommand comando = new SqlCommand(query, conexion);
                try
                {
                    conexion.Open();
                    SqlDataReader reader = comando.ExecuteReader();
                    while (reader.Read())
                    {
                        Socios s = new Socios();
                        s.id = reader.GetInt32(0);
                        s.nombre = reader.GetString(1);
                        s.apellido = reader.GetString(2);
                        s.dni = reader.GetString(3);
                        s.fecha_nacimiento = reader.GetDateTime(4);
                        s.numero_socio = reader.GetInt32(5);
                        s.cuota_al_dia = reader.GetBoolean(6);

                        int edad = DateTime.Now.Year - s.fecha_nacimiento.Year;
                        if (s.fecha_nacimiento > DateTime.Now.AddYears(-edad)) edad--;

                        if (edad >= edadMinima)
                        {
                            sociosPorEdad.Add(s);
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener socios por edad mínima", ex);
                }
            }
            return sociosPorEdad;
        }

    }
}
