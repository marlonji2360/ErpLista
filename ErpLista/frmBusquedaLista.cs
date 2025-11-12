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
    public partial class frmBusquedaLista : Form
    {
        public frmBusquedaLista()
        {
            InitializeComponent();
        }

        private void ProcesoBusqueda()
        {
            string campo;
            string tipo = "";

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

                case "CÓDIGO DE CLIENTE":
                    campo = "CODIGO_CLIENTE";
                    tipo = "CODIGO DE CLIENTE";
                    break;
                case "CÓDIGO DE INVENTARIO":
                    campo = "ORIGEN";
                    tipo = "CODIGO DE INVENTARIO";
                    break;
                case "NOMBRE PERSONA INDIVIDUAL":
                    campo = "NOMBRE_COMPLETO";
                    tipo = "NOMBRE PERSONA INDIVIDUAL";
                    break;
                case "NOMBRE COMERCIAL":
                    campo = "NOMBRE_COMERCIAL";
                    tipo = "NOMBRE COMERCIAL";
                    break;
                case "RAZON SOCIAL":
                    campo = "RAZÓN_SOCIAL_REP";
                    tipo = "RAZON SOCIAL";
                    break;
                case "NÚMERO DE IDENTIFICACIÓN":
                    campo = "NO_ORDEN";
                    tipo = "NUMERO DE IDENTIFICACION";
                    break;
                

            }
            dgvListas.DataSource = null;
            DetalleListas detalleListas = new DetalleListas();
            dgvListas.DataSource = detalleListas.BuscarPorCampo(campo, txtCodigo.Text);
            //txtMotivo.Text = dgvListas.CurrentRow.Cells["MOTIVO"].Value.ToString();
            //txtLink.Text = dgvListas.CurrentRow.Cells["LINK"].Value.ToString();

            Bitacora bitacora = new Bitacora();
            bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8), "BUSQUEDA", "BUSQUEDA PUBLICACIONES", tipo, txtCodigo.Text);

        }

        private void frmBusquedaLista_Load(object sender, EventArgs e)
        {
            dgvListas.DataSource = null;
            DetalleListas objDetalleListas = new DetalleListas();
            dgvListas.DataSource = objDetalleListas.Mostrar();

            Bitacora bitacora = new Bitacora();
            bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8), "INGRESO", "BUSQUEDA PUBLICACIONES", "", "");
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

        private void btnVisualizar_Click(object sender, EventArgs e)
        {
            if (dgvListas.SelectedRows.Count > 0)
            {
                txtMotivo.Text = dgvListas.CurrentRow.Cells["MOTIVO"].Value.ToString();
                txtLink.Text = dgvListas.CurrentRow.Cells["LINK"].Value.ToString();
            }
            else
            {
                MessageBox.Show("Seleccione una fila del resultado de la búsqueda");
            }
            
        }
    }
}
