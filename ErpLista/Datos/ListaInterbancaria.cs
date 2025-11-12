using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErpLista.Datos
{
    internal class ListaInterbancaria
    {
        private Conexion conexion = new Conexion();

        SqlDataReader leer;
        DataTable tabla = new DataTable();
        SqlCommand comando = new SqlCommand();

        public DataTable Mostrar()
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandTimeout = 60000;
            comando.CommandText = "Mostrar_Lista_Interbancaria";
            comando.CommandType = CommandType.StoredProcedure;
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.CerrarConexion();
            return tabla;
        }

        public void EliminarTodo()
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandTimeout = 60000;
            comando.CommandText = "delete from dbo.Lista_Interbancaria";
            comando.CommandType = CommandType.Text;
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.CerrarConexion();

        }

        public DataTable BuscarPorCampo(string campo, string valor)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandTimeout = 60000;

            comando.CommandText = "select * from dbo.Lista_Interbancaria where " + campo + " like " + "'%" + valor.ToUpper().Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U") + "%'";


            comando.CommandType = CommandType.Text;
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.CerrarConexion();
            return tabla;
        }

        public void IngresarInterbancaria(
                                        string P_Fecha,
                                        string P_TipoOperacion,
                                        string P_CodInstitucion,
                                        string P_TipoInformacion,
                                        string P_PosibleDelito,
                                        string P_TipoProducto,
                                        string P_PaisInformacion,
                                        string P_NombreComunicacion,
                                        string P_FechaInformacion,
                                        string P_TipoPersona,
                                        string P_TipoIdentificacion,
                                        string P_DescripcionOtraIdentificacion,
                                        string P_OrdenCedula,
                                        string P_NoIdentificacion,
                                        string P_NIT,
                                        string P_ID,
                                        string P_Nacionalidad,
                                        string P_FechaNacimiento,
                                        string P_PrimerApellido,
                                        string P_SegundoApellido,
                                        string P_ApellidoCasada,
                                        string P_PrimerNombre,
                                        string P_SegundoNombre,
                                        string P_NombreJuridica,
                                        string P_NombreCompleto,
                                        string P_TipoIdentificacionRL,
                                        string P_DescOtraIdentificacionRL,
                                        string P_OrdenCedulaRL,
                                        string P_NoIdentificacionRL,
                                        string P_NIT_RL,
                                        string P_NacionalidadRL,
                                        string P_FechaNacimientoRL,
                                        string P_PrimerApellidoRL,
                                        string P_SegundoApellidoRL,
                                        string P_ApellidoCasadaRL,
                                        string P_PrimerNombreRL,
                                        string P_SegundoNombreRL,
                                        string P_CUENTA,
                                        string P_Usuario_Creacion
                                )
        {

            Conexion conexion = new Conexion();
            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "Insertar_Lista_Rts";
            comando.CommandType = CommandType.StoredProcedure;
            //Parametros para ejecutar en el Store Procedure

            comando.Parameters.AddWithValue("@P_Fecha", P_Fecha);
            comando.Parameters.AddWithValue("@P_TipoOperacion", P_TipoOperacion);
            comando.Parameters.AddWithValue("@P_CodInstitucion", P_CodInstitucion);
            comando.Parameters.AddWithValue("@P_TipoInformacion", P_TipoInformacion);
            comando.Parameters.AddWithValue("@P_PosibleDelito", P_PosibleDelito);
            comando.Parameters.AddWithValue("@P_TipoProducto", P_TipoProducto);
            comando.Parameters.AddWithValue("@P_PaisInformacion", P_PaisInformacion);
            comando.Parameters.AddWithValue("@P_NombreComunicacion", P_NombreComunicacion);
            comando.Parameters.AddWithValue("@P_FechaInformacion", P_FechaInformacion);
            comando.Parameters.AddWithValue("@P_TipoPersona", P_TipoPersona);
            comando.Parameters.AddWithValue("@P_TipoIdentificacion", P_TipoIdentificacion);
            comando.Parameters.AddWithValue("@P_DescripcionOtraIdentificacion", P_DescripcionOtraIdentificacion);
            comando.Parameters.AddWithValue("@P_OrdenCedula", P_OrdenCedula);
            comando.Parameters.AddWithValue("@P_NoIdentificacion", P_NoIdentificacion);
            comando.Parameters.AddWithValue("@P_NIT", P_NIT);
            comando.Parameters.AddWithValue("@P_ID", P_ID);
            comando.Parameters.AddWithValue("@P_Nacionalidad", P_Nacionalidad);
            comando.Parameters.AddWithValue("@P_FechaNacimiento", P_FechaNacimiento);
            comando.Parameters.AddWithValue("@P_PrimerApellido", P_PrimerApellido);
            comando.Parameters.AddWithValue("@P_SegundoApellido", P_SegundoApellido);
            comando.Parameters.AddWithValue("@P_ApellidoCasada", P_ApellidoCasada);
            comando.Parameters.AddWithValue("@P_PrimerNombre", P_PrimerNombre);
            comando.Parameters.AddWithValue("@P_SegundoNombre", P_SegundoNombre);
            comando.Parameters.AddWithValue("@P_NombreJuridica", P_NombreJuridica);
            comando.Parameters.AddWithValue("@P_NombreCompleto", P_NombreCompleto);
            comando.Parameters.AddWithValue("@P_TipoIdentificacionRL", P_TipoIdentificacionRL);
            comando.Parameters.AddWithValue("@P_DescOtraIdentificacionRL", P_DescOtraIdentificacionRL);
            comando.Parameters.AddWithValue("@P_OrdenCedulaRL", P_OrdenCedulaRL);
            comando.Parameters.AddWithValue("@P_NoIdentificacionRL", P_NoIdentificacionRL);
            comando.Parameters.AddWithValue("@P_NIT_RL", P_NIT_RL);
            comando.Parameters.AddWithValue("@P_NacionalidadRL", P_NacionalidadRL);
            comando.Parameters.AddWithValue("@P_FechaNacimientoRL", P_FechaNacimientoRL);
            comando.Parameters.AddWithValue("@P_PrimerApellidoRL", P_PrimerApellidoRL);
            comando.Parameters.AddWithValue("@P_SegundoApellidoRL", P_SegundoApellidoRL);
            comando.Parameters.AddWithValue("@P_ApellidoCasadaRL", P_ApellidoCasadaRL);
            comando.Parameters.AddWithValue("@P_PrimerNombreRL", P_PrimerNombreRL);
            comando.Parameters.AddWithValue("@P_SegundoNombreRL", P_SegundoNombreRL);
            comando.Parameters.AddWithValue("@P_CUENTA", P_CUENTA);
            comando.Parameters.AddWithValue("@P_Usuario_Creacion", P_Usuario_Creacion);            



            comando.ExecuteNonQuery();

            comando.Parameters.Clear();
            conexion.CerrarConexion();

        }
    }
}
