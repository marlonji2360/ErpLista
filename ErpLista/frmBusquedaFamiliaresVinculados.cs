using ConsultaListaControl.Datos;
using ErpLista;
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

namespace ConsultaListaControl
{
    public partial class frmBusquedaFamiliaresVinculados : Form
    {
        Loading loading;
        public frmBusquedaFamiliaresVinculados()
        {
            InitializeComponent();
        }
        private void Mostrar()
        {
            loading = new Loading();
            loading.Show();
            loading.BringToFront();

        }

        private void Ocultar()
        {
            if (loading != null)
            {
                loading.Close();
            }
        }
        private void ProcesoBusqueda()
        {

            string campo;
            string tipo = "";

            campo = cmbTipoBusqueda.SelectedItem.ToString();

            switch (campo)
            {
                case "ANTIGUEDAD":
                    campo = "ANTIGUEDAD";
                    tipo = "ANTIGUEDAD";
                    break;
                case "NOMBRE PERSONA VINCULADA":
                    campo = "NOMBRE_PERSONA_VINCULADA";
                    tipo = "NOMBRE PERSONA VINCULADA";
                    break;
                case "NOMBRE PLAZA":
                    campo = "NOMBRE_PLAZA";
                    tipo = "NOMBRE PLAZA";
                    break;
                case "NOMBRE":
                    campo = "NOMBRE_COMPLETO";
                    tipo = "NOMBRE";
                    break;
                case "NÚMERO DOCUMENTO":
                    campo = "NUM_DOCUMENTO";
                    tipo = "NÚMERO DOCUMENTO";
                    break;
                case "NIT":
                    campo = "NIT";
                    tipo = "NIT";
                    break;
            }
            dgvListaFam.DataSource = null;
            ListaFamiliaresVinculados objetoCN3 = new ListaFamiliaresVinculados();
            dgvListaFam.DataSource = objetoCN3.BuscarPorCampo(campo, txtCodigo.Text);

            Bitacora bitacora = new Bitacora();
            bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8), "BUSQUEDA", "BUSQUEDA FAMILIARES VINCULADOS", tipo, txtCodigo.Text);

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            ListaFamiliaresVinculados listas = new ListaFamiliaresVinculados();

            if (cmbTipoBusqueda.SelectedText == null)
            {
                MessageBox.Show("Seleccione un campo de búsqueda");
            }
            else
            {
                ProcesoBusqueda();

            }
        }

        private void frmBusquedaFamiliaresVinculados_Load(object sender, EventArgs e)
        {
            Bitacora bitacora = new Bitacora();
            bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8), "INGRESO", "BUSQUEDA FAMILIARES VINCULADOS", "", "");
        }
    }
}
