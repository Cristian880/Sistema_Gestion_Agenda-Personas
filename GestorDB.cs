using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gestor_Agenda_Electronica  
{

    public class GestorDB
    {
        private readonly string conexionConDB;

        public GestorDB()
        {
            try
            {
                conexionConDB = "Server=DESKTOP-CUUOMB2;Database=Agenda_electronica;Integrated Security=True;";
                using (SqlConnection conexion = new SqlConnection(conexionConDB))
                {
                    conexion.Open();
                    conexion.Close();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al conectar con la base de datos. Verifique que el servidor esté disponible: " + ex.Message);
            }
        }
        public void AgregarRegistro(Registro registro)
        {
            using (SqlConnection conexion = new SqlConnection(conexionConDB))
            {
                try
                {
                    conexion.Open();
                    using (SqlCommand cmd = new SqlCommand("INSERT INTO Registro (Nombre, Apellido, FechaNacimiento, Direccion, genero, EstadoCivil, Movil, Telefono, CorreoElectronico) VALUES (@Nombre, @Apellido, @FechaNacimiento, @Direccion, @genero, @EstadoCivil, @Movil, @Telefono, @CorreoElectronico); SELECT SCOPE_IDENTITY();", conexion))
                    {
                        cmd.Parameters.AddWithValue("@Nombre", registro.Nombre);
                        cmd.Parameters.AddWithValue("@Apellido", registro.Apellido);
                        cmd.Parameters.AddWithValue("@FechaNacimiento", registro.FechaNacimiento);
                        cmd.Parameters.AddWithValue("@Direccion", registro.Direccion);
                        cmd.Parameters.AddWithValue("@genero", registro.Genero);
                        cmd.Parameters.AddWithValue("@EstadoCivil", registro.EstadoCivil);
                        cmd.Parameters.AddWithValue("@Movil", registro.Movil);
                        cmd.Parameters.AddWithValue("@Telefono", registro.Telefono);
                        cmd.Parameters.AddWithValue("@CorreoElectronico", registro.CorreoElectronico);

                        registro.ID = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al agregar el registro a la base de datos: " + ex.Message);
                }
                finally
                {
                    if (conexion.State == System.Data.ConnectionState.Open)
                    {
                        conexion.Close();
                    }
                }
            }
        }

        public async Task<List<Registro>> ObtenerRegistroAsync()
        {
            List<Registro> registros = new List<Registro>();

            using (SqlConnection conexion = new SqlConnection(conexionConDB))
            {
                try
                {
                    await conexion.OpenAsync();
                    using (SqlCommand cmd = new SqlCommand("SELECT * FROM Registro ORDER BY ID DESC", conexion))
                    {
                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            while (await reader.ReadAsync())
                            {
                                registros.Add(new Registro
                                {
                                    ID = Convert.ToInt32(reader["ID"]),
                                    Nombre = reader["Nombre"].ToString(),
                                    Apellido = reader["Apellido"].ToString(),
                                    FechaNacimiento = Convert.ToDateTime(reader["FechaNacimiento"]),
                                    Direccion = reader["Direccion"].ToString(),
                                    Genero = reader["Genero"].ToString(),
                                    EstadoCivil = reader["EstadoCivil"].ToString(),
                                    Movil = Convert.ToInt64(reader["Movil"]),
                                    Telefono = Convert.ToInt64(reader["Telefono"]),
                                    CorreoElectronico = reader["CorreoElectronico"].ToString(),
                                });
                            }
                        }
                    }
                    conexion.Close();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al obtener el registro de la base de datos: " + ex.Message);
                }     
            }

            return registros;
        }
        public void EditarRegistro(Registro registro)
        {
            using (SqlConnection conexion = new SqlConnection(conexionConDB))
            {
                try
                {
                    conexion.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE Registro SET Nombre = @Nombre, Apellido = @Apellido, FechaNacimiento = @FechaNacimiento, Direccion = @Direccion, genero = @Genero, EstadoCivil = @EstadoCivil, Movil = @Movil, Telefono = @Telefono, CorreoElectronico = @CorreoElectronico  WHERE ID = @ID", conexion)) 
                    {
                        cmd.Parameters.AddWithValue("@ID", registro.ID);
                        cmd.Parameters.AddWithValue("@Nombre", registro.Nombre);
                        cmd.Parameters.AddWithValue("@Apellido", registro.Apellido);
                        cmd.Parameters.AddWithValue("@FechaNacimiento", registro.FechaNacimiento);
                        cmd.Parameters.AddWithValue("@Direccion", registro.Direccion);
                        cmd.Parameters.AddWithValue("@genero", registro.Genero);
                        cmd.Parameters.AddWithValue("@EstadoCivil", registro.EstadoCivil);
                        cmd.Parameters.AddWithValue("@Movil", registro.Movil);
                        cmd.Parameters.AddWithValue("@Telefono", registro.Telefono);
                        cmd.Parameters.AddWithValue("@CorreoElectronico", registro.CorreoElectronico);
                        
                        cmd.ExecuteNonQuery();
                    }
                    conexion.Close();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al editar registro: " + ex.Message);
                }
                finally
                {
                    if (conexion.State == System.Data.ConnectionState.Open)
                    {
                        conexion.Close();
                    }
                }
            }
        }

        public void EliminarRegistro(int id)
        {
            using (SqlConnection conexion = new SqlConnection(conexionConDB))
            {
                try
                {
                    conexion.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Registro WHERE ID = @ID", conexion))
                    {
                        cmd.Parameters.AddWithValue("@ID", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al eliminar el registro: " + ex.Message);
                }
                finally
                {
                    if (conexion.State == System.Data.ConnectionState.Open)
                    {
                        conexion.Close();
                    }
                }
            }
        }
    }
}
