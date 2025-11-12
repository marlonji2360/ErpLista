using ErpLista.Datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsultaListaControl.Datos
{
    internal class Bitacora
    {
        private Conexion conexion = new Conexion();

        public void IngresarBitacora(string P_USUARIO, string P_TIPO_ACCION, string P_MODULO, string P_TIPO_BUSQUEDA, string DATO_BUSCADO)
        {
            Conexion conexion = new Conexion();
            SqlCommand comando = new SqlCommand();
            comando.Connection = conexion.AbrirConexion();
            comando.CommandText = "Insertar_Bitacora";
            comando.CommandType = CommandType.StoredProcedure;
            //Parametros para ejecutar en el Store Procedure
            comando.Parameters.AddWithValue("@P_Usuario", P_USUARIO);
            comando.Parameters.AddWithValue("@P_Tipo_Accion", P_TIPO_ACCION);
            comando.Parameters.AddWithValue("@P_Modulo", P_MODULO);
            comando.Parameters.AddWithValue("@P_Tipo_Busqueda", P_TIPO_BUSQUEDA);
            comando.Parameters.AddWithValue("@P_Dato_Buscado", DATO_BUSCADO);
            


            comando.ExecuteNonQuery();

            comando.Parameters.Clear();
            conexion.CerrarConexion();
        }

    }
}
