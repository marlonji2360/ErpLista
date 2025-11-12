using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ConsultaListaControl;
using ConsultaListaControl.Datos;
using ErpLista.Datos;

namespace ErpLista
{
    public partial class frmMenuPrincipal : Form
    {
        public frmMenuPrincipal()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            frmBusquedaLista frmBusquedaLista = new frmBusquedaLista();
            frmBusquedaLista.Show();
        }

        private void btnCargarCsv_Click(object sender, EventArgs e)
        {
            frmCargaCsv frmCargaCsv = new frmCargaCsv();
            frmCargaCsv.Show();
        }

        private void btnBusquedaOficios_Click(object sender, EventArgs e)
        {
            frmBusquedaOficios frmBusquedaO = new frmBusquedaOficios();
            frmBusquedaO.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmBusquedaInterbancaria frmInter = new frmBusquedaInterbancaria();
            frmInter.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmBusquedaGeneral frmGeneral = new frmBusquedaGeneral();
            frmGeneral.Show();
        }

        private void btnBusquedaRTS_Click(object sender, EventArgs e)
        {
            frmBusquedaRTS frmBusquedaRTS = new frmBusquedaRTS();
            frmBusquedaRTS.Show();
        }

        private void frmMenuPrincipal_Load(object sender, EventArgs e)
        {

            Bitacora bitacora = new Bitacora();
            bitacora.IngresarBitacora(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8),"INGRESO","MENU PRINCIPAL","","");


            if(System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8)=="marlon_jimenez"|| System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8)=="jimmy_perez")
            {
                btnCargarCsv.Enabled = true;
            }
            else
            {
                btnCargarCsv.Enabled = true;
            }
        }

        private void btnAccionistas_Click(object sender, EventArgs e)
        {
            frmBusquedaAccionista frmAccionista = new frmBusquedaAccionista();
            frmAccionista.Show();
        }

        private void btnFamiliares_Click(object sender, EventArgs e)
        {
            frmBusquedaFamiliaresVinculados frmFamilia = new frmBusquedaFamiliaresVinculados();
            frmFamilia.Show();
        }
    }
}
