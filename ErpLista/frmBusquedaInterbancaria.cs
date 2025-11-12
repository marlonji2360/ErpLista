using ConsultaListaControl.Datos;
using ErpLista.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ErpLista
{
    public partial class frmBusquedaInterbancaria : Form
    {
        public frmBusquedaInterbancaria()
        {
            InitializeComponent();
        }

        private void ProcesoBusqueda()
        {
            string campo;
            string tipo = ""; ;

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
               
                case "NOMBRE PERSONA JURIDICA":
                    campo = "NombreJuridica";
                    tipo = "NOMBRE PERSONA JURIDICA";
                    break;
                case "NOMBRE PERSONA INDIVIDUAL":
                    campo = "NombreCompleto";
                    tipo = "NOMBRE PERSONA INDIVIDUAL";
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
                    tipo = "NUMERO DE IDENTIFICACION RL";
                    break;
                case "NIT RL":
                    campo = "NIT_RL";
                    tipo = "NIT RL";
                    break;

            }
            dgvInterbancaria.DataSource = null;
            ListaInterbancaria objetoCN3 = new ListaInterbancaria();
            dgvInterbancaria.DataSource = objetoCN3.BuscarPorCampo(campo, txtCodigo.Text);

            Bitacora bitacora = new Bitacora();
            bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8), "BUSQUEDA", "BUSQUEDA INTERINSTITUCIONAL", tipo, txtCodigo.Text);

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {

            ListaInterbancaria listaInterbancaria = new ListaInterbancaria();

            if (cmbTipoBusqueda.SelectedText == null)
            {
                MessageBox.Show("Seleccione un campo de búsqueda");
            }
            else
            {
                ProcesoBusqueda();

            }

        }

        private void frmBusquedaInterbancaria_Load(object sender, EventArgs e)
        {
            Bitacora bitacora = new Bitacora();
            bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8), "INGRESO", "BUSQUEDA INTERINSTITUCIONAL", "", "");
        }
    }
}
