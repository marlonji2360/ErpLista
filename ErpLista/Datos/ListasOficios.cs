using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ErpLista.Datos
{
    internal class ListasOficios
    {
        private Conexion conexion = new Conexion();

        SqlDataReader leer;
        DataTable tabla = new DataTable();
        SqlCommand comando = new SqlCommand();

        public DataTable Mostrar()
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandTimeout = 60000;
            comando.CommandText = "Mostrar_Listas_Oficios";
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
            comando.CommandText = "delete from dbo.Listas_Oficios";
            comando.CommandType = CommandType.Text;
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.CerrarConexion();

        }

        public DataTable BuscarPorCampo(string campo, string valor)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandTimeout = 60000;            

            comando.CommandText = "select * from dbo.Listas_Oficios where " + campo + " like " + "'%" + valor.ToUpper().Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U") + "%'";
            

            comando.CommandType = CommandType.Text;
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.CerrarConexion();
            return tabla;
        }

        public void IngresarOficios(
                                        string P_NUM ,
                                        string P_AÑO ,
                                        string P_NUM_OFICIO ,
                                        string P_EMPRESA ,
                                        string P_F_INGRESO ,
                                        string P_F_OFICIO ,
                                        string P_F_VENCIMIENTO ,
                                        string P_DIAS_ENTREGA ,
                                        string P_F_PRORROGA ,
                                        string P_COD_RESPUESTA ,
                                        string P_F_RESPUESTA ,
                                        string P_DIAS_RESPUESTA ,
                                        string P_P_REQUERIDAS ,
                                        string P_COINCIDENCIAS ,
                                        string P_OBSERVACIONES ,
                                        string P_T_PERSONA ,
                                        string P_C_CLIENTE ,
                                        string P_P_NOMBRE ,
                                        string P_S_NOMBRE ,
                                        string P_P_APELLIDO ,
                                        string P_S_APELLIDO ,
                                        string P_A_CASADA ,
                                        string P_N_COMPLETO ,
                                        string P_T_DOCUMENTO ,
                                        string P_NUM_ORDEN ,
                                        string P_NUM_REGISTRO ,
                                        string P_OTROS ,
                                        string P_DPI ,
                                        string P_NIT ,
                                        string P_PASAPORTE ,
                                        string P_CEDULA ,
                                        string P_ORIGEN ,
                                        string P_MOTIVO ,
                                        string P_RELACIONADO ,
                                        string P_USUARIO_CARGA 
                                )
        {

            Conexion conexion = new Conexion();
            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "Insertar_Listas_Oficios";
            comando.CommandType = CommandType.StoredProcedure;
            //Parametros para ejecutar en el Store Procedure
            comando.Parameters.AddWithValue("@P_NUM", P_NUM);
            comando.Parameters.AddWithValue("@P_AÑO", P_AÑO);
            comando.Parameters.AddWithValue("@P_NUM_OFICIO", P_NUM_OFICIO);
            comando.Parameters.AddWithValue("@P_EMPRESA", P_EMPRESA);
            comando.Parameters.AddWithValue("@P_F_INGRESO", P_F_INGRESO);
            comando.Parameters.AddWithValue("@P_F_OFICIO", P_F_OFICIO);
            comando.Parameters.AddWithValue("@P_F_VENCIMIENTO", P_F_VENCIMIENTO);
            comando.Parameters.AddWithValue("@P_DIAS_ENTREGA", P_DIAS_ENTREGA);
            comando.Parameters.AddWithValue("@P_F_PRORROGA", P_F_PRORROGA);
            comando.Parameters.AddWithValue("@P_COD_RESPUESTA", P_COD_RESPUESTA);
            comando.Parameters.AddWithValue("@P_F_RESPUESTA", P_F_RESPUESTA);
            comando.Parameters.AddWithValue("@P_DIAS_RESPUESTA", P_DIAS_RESPUESTA);
            comando.Parameters.AddWithValue("@P_P_REQUERIDAS", P_P_REQUERIDAS);
            comando.Parameters.AddWithValue("@P_COINCIDENCIAS", P_COINCIDENCIAS);
            comando.Parameters.AddWithValue("@P_OBSERVACIONES", P_OBSERVACIONES);
            comando.Parameters.AddWithValue("@P_T_PERSONA", P_T_PERSONA);
            comando.Parameters.AddWithValue("@P_C_CLIENTE", P_C_CLIENTE);
            comando.Parameters.AddWithValue("@P_P_NOMBRE", P_P_NOMBRE);
            comando.Parameters.AddWithValue("@P_S_NOMBRE", P_S_NOMBRE);
            comando.Parameters.AddWithValue("@P_P_APELLIDO", P_P_APELLIDO);
            comando.Parameters.AddWithValue("@P_S_APELLIDO", P_S_APELLIDO);
            comando.Parameters.AddWithValue("@P_A_CASADA", P_A_CASADA);
            comando.Parameters.AddWithValue("@P_N_COMPLETO", P_N_COMPLETO);
            comando.Parameters.AddWithValue("@P_T_DOCUMENTO", P_T_DOCUMENTO);
            comando.Parameters.AddWithValue("@P_NUM_ORDEN", P_NUM_ORDEN);
            comando.Parameters.AddWithValue("@P_NUM_REGISTRO", P_NUM_REGISTRO);
            comando.Parameters.AddWithValue("@P_OTROS", P_OTROS);
            comando.Parameters.AddWithValue("@P_DPI", P_DPI);
            comando.Parameters.AddWithValue("@P_NIT", P_NIT);
            comando.Parameters.AddWithValue("@P_PASAPORTE", P_PASAPORTE);
            comando.Parameters.AddWithValue("@P_CEDULA", P_CEDULA);
            comando.Parameters.AddWithValue("@P_ORIGEN", P_ORIGEN);
            comando.Parameters.AddWithValue("@P_MOTIVO", P_MOTIVO);
            comando.Parameters.AddWithValue("@P_RELACIONADO", P_RELACIONADO);
            comando.Parameters.AddWithValue("@P_USUARIO_CARGA", P_USUARIO_CARGA);


            comando.ExecuteNonQuery();

            comando.Parameters.Clear();
            conexion.CerrarConexion();

        }
    }
}
