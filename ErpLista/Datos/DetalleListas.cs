using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErpLista.Datos
{
    internal class DetalleListas
    {
        private Conexion conexion = new Conexion();

        SqlDataReader leer;
        DataTable tabla = new DataTable();
        SqlCommand comando = new SqlCommand();


        public DataTable Mostrar()
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandTimeout = 60000;
            comando.CommandText = "MostrarDetalleListas";
            comando.CommandType = CommandType.StoredProcedure;
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.CerrarConexion();
            return tabla;
        }

        public DataTable Buscar(string P_Origen)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandTimeout = 60000;
            comando.CommandText = "BuscarDetalleListas";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@P_ORIGEN", P_Origen);
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            comando.Parameters.Clear();
            conexion.CerrarConexion();
            return tabla;
        }

        public DataTable BuscarxNombreCompleto(string P_Origen)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandTimeout = 60000;
            comando.CommandText = "BuscarXNombreCompleto";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@P_valor", P_Origen);
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            comando.Parameters.Clear();
            conexion.CerrarConexion();
            return tabla;
        }

        public DataTable BuscarxNombreEmpresa(string P_Origen)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandTimeout = 60000;
            comando.CommandText = "BuscarXNombreEmpresa";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@P_valor", P_Origen);
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            comando.Parameters.Clear();
            conexion.CerrarConexion();
            return tabla;
        }

        public DataTable BuscarXNombreDocumento(string P_Origen)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandTimeout = 60000;
            comando.CommandText = "BuscarXNombreDocumento";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("@P_valor", P_Origen);
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            comando.Parameters.Clear();
            conexion.CerrarConexion();
            return tabla;
        }

        public DataTable BuscarPorCampo(string campo, string valor)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandTimeout = 60000;

            if (campo=="NOMBRE_COMPLETO")
            {
                comando.CommandText = "select * from dbo.Detalla_Listas where PRIMER_APELLIDO + ' ' + SEGUNDO_APELLIDO + ' ' + APELLIDO_CASADA + ' ' + PRIMER_NOMBRE + ' ' + SEGUNDO_NOMBRE like '%"+ valor.ToUpper().Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U") + "%'";
            }
            else
            {
                comando.CommandText = "select * from dbo.Detalla_Listas where " + campo + " like " + "'%" + valor.ToUpper().Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U") + "%'";
            }            


            comando.CommandType = CommandType.Text;
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.CerrarConexion();
            return tabla;
        }

        public void IngresarDetalleLista(string P_CODIGO_CLIENTE ,
                                            string P_PRIMER_NOMBRE ,
                                            string P_SEGUNDO_NOMBRE ,
                                            string P_PRIMER_APELLIDO ,
                                            string P_SEGUNDO_APELLIDO ,
                                            string P_APELLIDO_CASADA ,
                                            string P_TIPO_DOCUMENTO ,
                                            string P_NO_ORDEN ,
                                            string P_NO_REGISTRO ,
                                            string P_MUNICIPALIDAD ,
                                            string P_FEC_NACIMIENTO ,
                                            string P_NIT ,
                                            string P_ES_LUCRATIVA ,
                                            string P_ES_ESTATAL ,
                                            string P_NOMBRE_COMERCIAL ,
                                            string P_RAZÓN_SOCIAL_REP ,
                                            string P_DIRECCION ,
                                            string P_CODIGO_ACTIVIDAD ,
                                            string P_CODIGO_CLIENTE_REP ,
                                            string P_PRIMER_NOMBRE_REP ,
                                            string P_SEGUNDO_NOMBRE_REP ,
                                            string P_PRIMER_APELLIDO_REP ,
                                            string P_SEGUNDO_APELLIDO_REP ,
                                            string P_APELLIDO_CASADA_REP ,
                                            string P_NUMERO_ID_REP ,
                                            string P_ORIGEN ,
                                            string P_MOTIVO ,
                                            string P_LINK ,
                                            string P_RESTRINGIDO ,
                                            string P_USUARIO_CARGA )
        {
            Conexion conexion = new Conexion();
            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "InsertarDetalleListas";
            comando.CommandType = CommandType.StoredProcedure;
            //Parametros para ejecutar en el Store Procedure
            comando.Parameters.AddWithValue("@P_CODIGO_CLIENTE", P_CODIGO_CLIENTE);
            comando.Parameters.AddWithValue("@P_PRIMER_NOMBRE", P_PRIMER_NOMBRE);
            comando.Parameters.AddWithValue("@P_SEGUNDO_NOMBRE", P_SEGUNDO_NOMBRE);
            comando.Parameters.AddWithValue("@P_PRIMER_APELLIDO", P_PRIMER_APELLIDO);
            comando.Parameters.AddWithValue("@P_SEGUNDO_APELLIDO", P_SEGUNDO_APELLIDO);
            comando.Parameters.AddWithValue("@P_APELLIDO_CASADA", P_APELLIDO_CASADA);
            comando.Parameters.AddWithValue("@P_TIPO_DOCUMENTO", P_TIPO_DOCUMENTO);
            comando.Parameters.AddWithValue("@P_NO_ORDEN", P_NO_ORDEN);
            comando.Parameters.AddWithValue("@P_NO_REGISTRO", P_NO_REGISTRO);
            comando.Parameters.AddWithValue("@P_MUNICIPALIDAD", P_MUNICIPALIDAD);
            comando.Parameters.AddWithValue("@P_FEC_NACIMIENTO", P_FEC_NACIMIENTO);
            comando.Parameters.AddWithValue("@P_NIT", P_NIT);
            comando.Parameters.AddWithValue("@P_ES_LUCRATIVA", P_ES_LUCRATIVA);
            comando.Parameters.AddWithValue("@P_ES_ESTATAL", P_ES_ESTATAL);
            comando.Parameters.AddWithValue("@P_NOMBRE_COMERCIAL", P_NOMBRE_COMERCIAL);
            comando.Parameters.AddWithValue("@P_RAZÓN_SOCIAL_REP", P_RAZÓN_SOCIAL_REP);
            comando.Parameters.AddWithValue("@P_DIRECCION", P_DIRECCION);
            comando.Parameters.AddWithValue("@P_CODIGO_ACTIVIDAD", P_CODIGO_ACTIVIDAD);
            comando.Parameters.AddWithValue("@P_CODIGO_CLIENTE_REP", P_CODIGO_CLIENTE_REP);
            comando.Parameters.AddWithValue("@P_PRIMER_NOMBRE_REP", P_PRIMER_NOMBRE_REP);
            comando.Parameters.AddWithValue("@P_SEGUNDO_NOMBRE_REP", P_SEGUNDO_NOMBRE_REP);
            comando.Parameters.AddWithValue("@P_PRIMER_APELLIDO_REP", P_PRIMER_APELLIDO_REP);
            comando.Parameters.AddWithValue("@P_SEGUNDO_APELLIDO_REP", P_SEGUNDO_APELLIDO_REP);
            comando.Parameters.AddWithValue("@P_APELLIDO_CASADA_REP", P_APELLIDO_CASADA_REP);
            comando.Parameters.AddWithValue("@P_NUMERO_ID_REP", P_NUMERO_ID_REP);
            comando.Parameters.AddWithValue("@P_ORIGEN", P_ORIGEN);
            comando.Parameters.AddWithValue("@P_MOTIVO", P_MOTIVO);
            comando.Parameters.AddWithValue("@P_LINK", P_LINK);
            comando.Parameters.AddWithValue("@P_RESTRINGIDO", P_RESTRINGIDO);
            comando.Parameters.AddWithValue("@P_USUARIO_CARGA", P_USUARIO_CARGA);
            


            comando.ExecuteNonQuery();

            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }

        public void EliminarTodo()
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandTimeout = 60000;
            comando.CommandText = "delete from dbo.Detalla_Listas";
            comando.CommandType = CommandType.Text;
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.CerrarConexion();
            
        }
    }
}
