using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ConsultaListaControl.Datos;
using ErpLista.Datos;

namespace ErpLista
{
    public partial class frmBusquedaRTS : Form
    {
        public frmBusquedaRTS()
        {
            InitializeComponent();
        }

        private void ProcesoBusqueda()
        {
            string campo;
            string tipo = "" ;

            campo = cmbTipoBusqueda.SelectedItem.ToString();

            /*
                NOMBRE JURIDICA
                NOMBRE COMPLETO
                NÚMERO DE IDENTIFICACIÓN
                NIT
                NÚMERO IDENTIFICACIÓN REP. LEG.
                NIT REP. LEG.
             
             */

            switch (campo)
            {

                case "NOMBRE JURIDICA":
                    campo = "NombreJuridica";
                    tipo = "NOMBRE JURIDICA";
                    break;
                case "NOMBRE COMPLETO":
                    campo = "NombreCompleto";
                    tipo = "NOMBRE COMPLETO";
                    break;
                case "NÚMERO DE IDENTIFICACIÓN":
                    campo = "NoIdentificacion";
                    tipo = "NUMERO DE IDENTIFICACION";
                    break;
                case "NIT":
                    campo = "Nit";
                    tipo = "NIT";
                    break;
                case "NÚMERO IDENTIFICACIÓN RL":
                    campo = "NoIdentificacionRL";
                    tipo = "NUMERO IDENTIFICACION RL";
                    break;
                case "NIT RL":
                    campo = "NIT_RL";
                    tipo = "NIT RL";
                    break;

            }
            dgvInterbancaria.DataSource = null;
            ListaRTS objetoCN3 = new ListaRTS();
            dgvInterbancaria.DataSource = objetoCN3.BuscarPorCampo(campo, txtCodigo.Text);

            Bitacora bitacora = new Bitacora();
            bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8), "BUSQUEDA", "BUSQUEDA RTS", tipo, txtCodigo.Text);

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {

            

            if (cmbTipoBusqueda.SelectedText == null)
            {
                MessageBox.Show("Seleccione un campo de búsqueda");
            }
            else
            {
                ProcesoBusqueda();

            }

        }

        private void frmBusquedaRTS_Load(object sender, EventArgs e)
        {
            Bitacora bitacora = new Bitacora();
            bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8), "INGRESO", "BUSQUEDA RTS", "", "");
        }
    }
}
