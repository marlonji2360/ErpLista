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
    public partial class frmBusquedaGeneral : Form
    {
        Loading loading;
        public frmBusquedaGeneral()
        {
            InitializeComponent();
        }

        private void ProcesoBusquedaNombreEmpresa()
        {

            
                dgvGeneral.DataSource = null;
                DetalleListas objetoCN3 = new DetalleListas();
                dgvGeneral.DataSource = objetoCN3.BuscarxNombreEmpresa(txtCodigo.Text.ToUpper().Replace('Á', 'A').Replace('É', 'E').Replace('Í', 'I').Replace('Ó', 'O').Replace('Ú', 'U'));
                
                Bitacora bitacora = new Bitacora();
                bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8), "BUSQUEDA", "BUSQUEDA GENERAL", "NOMBRE PERSONA JURIDICA", txtCodigo.Text);


        }

        private void ProcesoBusquedaNumeroIdentificacion()
        {

            
                dgvGeneral.DataSource = null;
                DetalleListas objetoCN3 = new DetalleListas();
                dgvGeneral.DataSource = objetoCN3.BuscarXNombreDocumento(txtCodigo.Text);

            Bitacora bitacora = new Bitacora();
            bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8), "BUSQUEDA", "BUSQUEDA GENERAL", "NUMERO IDENTIFICACION", txtCodigo.Text);


        }

        private void ProcesoBusquedaNombreCompleto()
        {
            

            
                dgvGeneral.DataSource = null;
                DetalleListas objetoCN3 = new DetalleListas();
                dgvGeneral.DataSource = objetoCN3.BuscarxNombreCompleto(txtCodigo.Text.ToUpper().Replace('Á', 'A').Replace('É', 'E').Replace('Í', 'I').Replace('Ó', 'O').Replace('Ú', 'U').Replace(" ",""));
            Bitacora bitacora = new Bitacora();
            bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8), "BUSQUEDA", "BUSQUEDA GENERAL", "NOMBRE PERSONA INDIVIDUAL", txtCodigo.Text);




        }

        private void Mostrar()
        {
            loading = new Loading();
            loading.Show();
            this.SendToBack();
            loading.BringToFront();
            

        }

        private void Ocultar()
        {
            if (loading != null)
            {
                loading.Close();
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {


            if(cmbTipoBusqueda.Text== "NOMBRE PERSONA INDIVIDUAL")
            {
                Mostrar();
                ProcesoBusquedaNombreCompleto();                
                Ocultar();
            }
            else if (cmbTipoBusqueda.Text == "NOMBRE PERSONA JURIDICA")
            {
                Mostrar();
                ProcesoBusquedaNombreEmpresa();
                Ocultar();
            }
            else if (cmbTipoBusqueda.Text == "NÚMERO DE IDENTIFICACIÓN")
            {
                Mostrar();
                ProcesoBusquedaNumeroIdentificacion();
                Ocultar();
            }



        }

        private void frmBusquedaGeneral_Load(object sender, EventArgs e)
        {
            Bitacora bitacora = new Bitacora();
            bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8), "INGRESO", "BUSQUEDA GENERAL", "", "");
        }
    }
}
