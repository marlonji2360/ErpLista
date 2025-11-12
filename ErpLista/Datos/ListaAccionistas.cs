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
    internal class ListaAccionistas
    {
        private Conexion conexion = new Conexion();

        SqlDataReader leer;
        DataTable tabla = new DataTable();
        SqlCommand comando = new SqlCommand();

        public DataTable BuscarPorNombre(string valor)
        {
            comando.Connection = conexion.AbrirConexion();
            comando.CommandTimeout = 60000;

            comando.CommandText = "SELECT Nombre , FechaNacimiento, FechaDifucion, Referencia, 'SI' as Accionista FROM dbo.Lista_Accionistas WHERE Nombre = " + "'" + valor.ToUpper().Replace("Á", "A").Replace("É", "E").Replace("Í", "I").Replace("Ó", "O").Replace("Ú", "U") + "'";


            comando.CommandType = CommandType.Text;
            leer = comando.ExecuteReader();
            tabla.Load(leer);
            conexion.CerrarConexion();
            return tabla;
        }
    }
}
