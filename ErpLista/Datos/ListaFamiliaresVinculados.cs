using ErpLista.Datos;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsultaListaControl.Datos
{
    internal class ListaFamiliaresVinculados
    {
        private Conexion conexion = new Conexion();

        SqlDataReader leer;
        DataTable tabla = new DataTable();
        SqlCommand comando = new SqlCommand();

        public DataTable Mostrar()
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandTimeout = 60000;
            comando.CommandText = "Mostrar_Lista_Familiares_Vinculados";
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
            comando.CommandText = "delete from dbo.Lista_Familiares_Vin";
            comando.CommandType = CommandType.Text;
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.CerrarConexion();

        }

        public DataTable BuscarPorCampo(string campo, string valor)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandTimeout = 60000;

            comando.CommandText = "select * from dbo.Lista_Familiares_Vin where replace(replace(replace(replace(replace(replace(replace(UPPER(" + campo + "),'Á','A'),'É','E'),'Í','I'),'Ó','O'),'Ú','U'),'-',''),' ','') like " + "'%" + valor.ToUpper().Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U").Replace(" ","") + "%'";


            comando.CommandType = CommandType.Text;
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.CerrarConexion();
            return tabla;
        }

        public void IngresarFamiliares(
                                        int P_NO,
                                        string P_ANTIGUEDAD,
                                        string P_NOMBRE_PERSONA_VINCULADA,
                                        string P_NOMBRE_PLAZA,
                                        string P_DIRECCION,
                                        string P_PRIMER_APELLIDO,
                                        string P_SEGUNDO_APELLIDO,
                                        string P_APELLIDO_CASADA,
                                        string P_PRIMER_NOMBRE,
                                        string P_SEGUNDO_NOMBRE,
                                        string P_TERCER_NOMBRE,
                                        string P_NOMBRE_COMPLETO,
                                        string P_PARENTESCO,
                                        string P_NUM_DOCUMENTO,
                                        string P_NIT,
                                        string P_USUARIO_INGRESO                                       
                                )
        {

            Conexion conexion = new Conexion();
            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "Insertar_Lista_Familiares_Vinculados";
            comando.CommandType = CommandType.StoredProcedure;
            //Parametros para ejecutar en el Store Procedure
            comando.Parameters.AddWithValue("@P_NO", P_NO);
            comando.Parameters.AddWithValue("@P_ANTIGUEDAD", P_ANTIGUEDAD);
            comando.Parameters.AddWithValue("@P_NOMBRE_PERSONA_VINCULADA", P_NOMBRE_PERSONA_VINCULADA);
            comando.Parameters.AddWithValue("@P_NOMBRE_PLAZA", P_NOMBRE_PLAZA);
            comando.Parameters.AddWithValue("@P_DIRECCION", P_DIRECCION);
            comando.Parameters.AddWithValue("@P_PRIMER_APELLIDO", P_PRIMER_APELLIDO);
            comando.Parameters.AddWithValue("@P_SEGUNDO_APELLIDO", P_SEGUNDO_APELLIDO);
            comando.Parameters.AddWithValue("@P_APELLIDO_CASADA", P_APELLIDO_CASADA);
            comando.Parameters.AddWithValue("@P_PRIMER_NOMBRE", P_PRIMER_NOMBRE);
            comando.Parameters.AddWithValue("@P_SEGUNDO_NOMBRE", P_SEGUNDO_NOMBRE);
            comando.Parameters.AddWithValue("@P_TERCER_NOMBRE", P_TERCER_NOMBRE);
            comando.Parameters.AddWithValue("@P_NOMBRE_COMPLETO", P_NOMBRE_COMPLETO);
            comando.Parameters.AddWithValue("@P_PARENTESCO", P_PARENTESCO);
            comando.Parameters.AddWithValue("@P_NUM_DOCUMENTO", P_NUM_DOCUMENTO);
            comando.Parameters.AddWithValue("@P_NIT", P_NIT);
            comando.Parameters.AddWithValue("@P_USUARIO_INGRESO", P_USUARIO_INGRESO);
            

            comando.ExecuteNonQuery();

            comando.Parameters.Clear();
            conexion.CerrarConexion();

        }
    }
}
