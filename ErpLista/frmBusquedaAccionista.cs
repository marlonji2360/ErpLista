using ConsultaListaControl.Datos;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsultaListaControl
{
    public partial class frmBusquedaAccionista : Form
    {
        public frmBusquedaAccionista()
        {
            InitializeComponent();
        }

        private void ProcesoBusqueda()
        {
            
            
            dgvAccionista.DataSource = null;
            ListaAccionistas objetoCN3 = new ListaAccionistas();
            dgvAccionista.DataSource = objetoCN3.BuscarPorNombre(txtCodigo.Text);

            Bitacora bitacora = new Bitacora();
            bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8), "BUSQUEDA", "BUSQUEDA ACCIONISTA", "NOMBRE", txtCodigo.Text);

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == null || txtCodigo.Text == "")
            {
                MessageBox.Show("Campo de nombre está vacío");
            }
            else
            {
                ProcesoBusqueda();

            }
        }

        private void frmBusquedaAccionista_Load(object sender, EventArgs e)
        {
            Bitacora bitacora = new Bitacora();
            bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8), "INGRESO", "BUSQUEDA ACCIONISTA", "", "");
        }
    }
}
