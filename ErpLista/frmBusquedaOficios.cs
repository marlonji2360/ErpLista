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
    public partial class frmBusquedaOficios : Form
    {
        Loading loading;
        public frmBusquedaOficios()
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

        private void ProcesoBusquedaOficio()
        {
            string campo;
            string tipo = "";

            campo = cmbTipoBusqueda.SelectedItem.ToString();

            switch (campo)
            {
                case "NÚMERO DE OFICIO":
                    campo = "NUM_OFICIO";
                    tipo = "NUMERO DE OFICIO";
                    break;
                case "CÓDIGO DE CLIENTE":
                    campo = "C_CLIENTE";
                    tipo = "CODIGO DE CLIENTE";
                    break;
                case "NOMBRE COMPLETO":
                    campo = "N_COMPLETO";
                    tipo = "NOMBRE COMPLETO";
                    break;
                case "NÚMERO DE IDENTIFICACIÓN":
                    campo = "NUM_REGISTRO";
                    tipo = "NUMERO DE IDENTIFICACION";
                    break;                
            }
            dgvOficios.DataSource = null;
            ListasOficios objetoCN3 = new ListasOficios();
            dgvOficios.DataSource = objetoCN3.BuscarPorCampo(campo, txtCodigo.Text);

            Bitacora bitacora = new Bitacora();
            bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8), "BUSQUEDA", "BUSQUEDA OFICIOS", tipo, txtCodigo.Text);

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            ListasOficios listasOficios = new ListasOficios();

            if(cmbTipoBusqueda.SelectedText==null)
            {
                MessageBox.Show("Seleccione un campo de búsqueda");
            }
            else
            {
                ProcesoBusquedaOficio();
                
            }
        }

        private void frmBusquedaOficios_Load(object sender, EventArgs e)
        {
            Bitacora bitacora = new Bitacora();
            bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8), "INGRESO", "BUSQUEDA OFICIOS", "", "");
        }
    }
}
