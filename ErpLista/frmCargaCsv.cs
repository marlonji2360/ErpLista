using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.FileIO;
using ErpLista.Datos;
using System.Data.OleDb;
using System.IO;
using ConsultaListaControl.Datos;

namespace ErpLista
{
    public partial class frmCargaCsv : Form
    {
        Loading loading;
        public frmCargaCsv()
        {
            InitializeComponent();
        }

        private void Mostrar()
        {
            loading = new Loading();
            loading.Show();
        }

        private void Ocultar()
        {
            if (loading != null)
            {
                loading.Close();
            }
        }

        

        private void PlayNotificationSound()
        {
            bool found = false;
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"AppEvents\Schemes\Apps\.Default\Notification.Default\.Current"))
                {
                    if (key != null)
                    {
                        Object o = key.GetValue(null); // pass null to get (Default)
                        if (o != null)
                        {
                            SoundPlayer theSound = new SoundPlayer((String)o);
                            theSound.Play();
                            found = true;
                        }
                    }
                }
            }
            catch
            { }
            if (!found)
                SystemSounds.Beep.Play(); // consolation prize
        }

        

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            if (cmbTipoCarga.Text == "PUBLICACIONES")
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Excel Archivo | * .xlsx";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Mostrar();
                        string strPath = ofd.FileName;
                        String connStr = "Provider = Microsoft.ACE.OLEDB.12.0;Data Source=" + strPath + ";Extended Properties = 'Excel 12.0 Xml;HDR = NO;IMEX=1;READONLY=TRUE'";
                        OleDbConnection conn = new OleDbConnection(connStr);
                        conn.Open();

                        // Volver a la arquitectura de Excel, incluido el nombre, el tipo, la creación del tiempo y la hora de modificación de cada tabla de hojas, etc.
                        DataTable dtSheetName = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "Table" });

                        /// Contiene el número de cadenas del nombre de la tabla en Excel


                        OleDbDataAdapter myCommand = null;
                        DataTable dt = new DataTable();
                        // Datos de consulta del nombre de la tabla especificado, primero puede enumerar todos los nombres de las tablas a la selección de usuarios
                        //string strExcel = "select * from [" + strTableNames[9] + "]";
                        string strExcel = "select Códigocliente AS CODIGO_CLIENTE," +
                                            "IIF(TipodePersona='JURIDICO','',PrimerNombre) AS PRIMER_NOMBRE, " +
                                            "IIF(TipodePersona='JURIDICO','',SegundoNombre) AS SEGUNDO_NOMBRE, " +
                                            "IIF(TipodePersona='JURIDICO','',PrimerApellido) AS PRIMER_APELLIDO, " +
                                            "IIF(TipodePersona='JURIDICO','',SegundoApellido) AS SEGUNDO_APELLIDO, " +
                                            "IIF(TipodePersona='JURIDICO','',ApellidoCasada) AS APELLIDO_CASADA, " +
                                            "TipodeDocumento AS TIPO_DOCUMENTO, '' AS NO_ORDEN,  " +
                                            "NoDeDocumentoDeIdentificación AS NO_REGISTRO, " +
                                            "'' AS MUNICIPALIDAD,  " +
                                            "FechadeNacimientoConstitución AS FEC_NACIMIENTO, " +
                                            "NIT AS NIT, '' " +
                                            "AS ES_LUCRATIVA, " +
                                            "'' AS ES_ESTATAL, " +
                                            "IIF(TipodePersona='JURIDICO',Nombrecompleto,'') AS NOMBRE_COMERCIAL, " +
                                            "'' AS RAZÓN_SOCIAL_REP, " +
                                            "'' AS DIRECCION, " +
                                            "'' AS CODIGO_ACTIVIDAD, " +
                                            "'' AS CODIGO_CLIENTE_REP, " +
                                            "'' AS PRIMER_NOMBRE_REP, " +
                                            "'' AS SEGUNDO_NOMBRE_REP, " +
                                            "'' AS PRIMER_APELLIDO_REP, " +
                                            "'' AS SEGUNDO_APELLIDO_REP, " +
                                            "'' AS APELLIDO_CASADA_REP, " +
                                            "'' AS NUMERO_ID_REP, " +
                                            "COD_INVENT AS ORIGEN, " +
                                            "LTRIM(F74) AS MOTIVO, " +
                                            "Links as LINK, " +
                                            "'S' as RESTRINGIDO " +
                                            "from [" + "'Persona individual$'" + "] " +
                                            "where COD_INVENT is not null ";
                        myCommand = new OleDbDataAdapter(strExcel, connStr);
                        myCommand.Fill(dt);
                        dgItems.DataSource = dt;
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message);
                    }
                    Ocultar();
                }
                /*OpenFileDialog dialog = new OpenFileDialog();
                dialog.ShowDialog();
                string SourceURl = "";
                if (dialog.FileName != "")
                {
                    if (dialog.FileName.EndsWith(".csv"))
                    {
                        DataTable dtNew = new DataTable();
                        dtNew = GetDataTabletFromCSVFile(dialog.FileName);
                        if (Convert.ToString(dtNew.Columns[0]).ToLower() != "codigo_cliente")
                        {
                            PlayNotificationSound();
                            MessageBox.Show("Formato Csv incorrecto");
                            return;
                        }
                        txtFile.Text = dialog.SafeFileName;
                        SourceURl = dialog.FileName;
                        if (dtNew.Rows != null && dtNew.Rows.ToString() != String.Empty)
                        {
                            dgItems.DataSource = dtNew;
                        }

                        Mostrar();
                        CheckForIllegalCrossThreadCalls = false;
                        Task oTask = new Task(ProcesoCargarCsv);

                        oTask.Start();
                        await oTask;
                    }
                    else
                    {
                        PlayNotificationSound();
                        MessageBox.Show("Archivo CSV inválido.", "Carga Csv", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                Ocultar();*/
            }

            else if (cmbTipoCarga.Text == "OFICIOS")
            {

                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Excel Archivo | * .xlsm";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Mostrar();
                        string strPath = ofd.FileName;
                        String connStr = "Provider = Microsoft.ACE.OLEDB.12.0;Data Source=" + strPath + ";Extended Properties = 'Excel 12.0 Xml;HDR = NO;IMEX=1;READONLY=TRUE'";
                        OleDbConnection conn = new OleDbConnection(connStr);
                        conn.Open();

                        // Volver a la arquitectura de Excel, incluido el nombre, el tipo, la creación del tiempo y la hora de modificación de cada tabla de hojas, etc.
                        DataTable dtSheetName = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "Table" });

                        /// Contiene el número de cadenas del nombre de la tabla en Excel


                        OleDbDataAdapter myCommand = null;
                        DataTable dt = new DataTable();
                        // Datos de consulta del nombre de la tabla especificado, primero puede enumerar todos los nombres de las tablas a la selección de usuarios
                        //string strExcel = "select * from [" + strTableNames[9] + "]";
                        string strExcel = "select * from [" + "OFICIOS_IVE$" + "] ";
                        myCommand = new OleDbDataAdapter(strExcel, connStr);
                        myCommand.Fill(dt);
                        dgItems.DataSource = dt;
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message);
                    }
                    Ocultar();
                }

                /*OpenFileDialog dialog = new OpenFileDialog();
                dialog.ShowDialog();
                string SourceURl = "";
                if (dialog.FileName != "")
                {
                    if (dialog.FileName.EndsWith(".csv"))
                    {
                        DataTable dtNew = new DataTable();
                        dtNew = GetDataTabletFromCSVFile(dialog.FileName);
                        if (Convert.ToString(dtNew.Columns[0]).ToLower() != "num")
                        {
                            PlayNotificationSound();
                            MessageBox.Show("Formato Csv incorrecto");
                            return;
                        }
                        txtFile.Text = dialog.SafeFileName;
                        SourceURl = dialog.FileName;
                        if (dtNew.Rows != null && dtNew.Rows.ToString() != String.Empty)
                        {
                            dgItems.DataSource = dtNew;
                        }

                        Mostrar();
                        CheckForIllegalCrossThreadCalls = false;
                        Task oTask = new Task(ProcesoCargarCsv);

                        oTask.Start();
                        await oTask;
                    }
                    else
                    {
                        PlayNotificationSound();
                        MessageBox.Show("Archivo CSV inválido.", "Carga Csv", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                Ocultar();*/
            }

            else if (cmbTipoCarga.Text == "INTERINSTITUCIONAL")
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.ShowDialog();
                //string SourceURl = "";
                if (dialog.FileName != "")
                {
                    if (dialog.FileName.EndsWith(".csv"))
                    {

                        using (StreamWriter fileWrite = new StreamWriter(@"c:\temp\temp.txt"))
                        {
                            using (StreamReader fielRead = new StreamReader(dialog.FileName))
                            {
                                String line;

                                while ((line = fielRead.ReadLine()) != null)
                                {


                                    fileWrite.WriteLine(line.Replace("\"", "").Replace(";;", "").Replace("|3|1|", "|3|").Replace("|1|3|", "|3|").Replace("|3|4|", "|3|").Replace("|1|4|", "|1|").Replace("|1|6|", "|1|").Replace("|3|3|", "|3|").Replace("|4|3|", "|3|"));




                                }
                                fielRead.Close();
                            }
                            fileWrite.Close();
                        }

                        //aqui se renombrea el archivo temporal
                        //File.Delete(dialog.FileName);
                        //File.Delete(@"c:\temp\temp.txt");
                        File.Delete(@"c:\temp\interbancaria.csv");
                        File.Move(@"c:\temp\temp.txt", @"c:\temp\interbancaria.csv");
                    }
                    DataTable dtNew = new DataTable();
                    dtNew = GetDataTabletFromCSVFile(@"c:\temp\interbancaria.csv");
                    /*if (Convert.ToString(dtNew.Columns[0]).ToLower() != "fecha")
                    {
                        PlayNotificationSound();
                        MessageBox.Show("Formato Csv incorrecto");
                        return;
                    }*/

                    txtFile.Text = @"c:\temp\interbancaria.csv";
                    if (dtNew.Rows != null && dtNew.Rows.ToString() != String.Empty)
                    {
                        dgItems.DataSource = dtNew;
                    }
                    ProcesoCargarCsv();
                }
                /*

                         OpenFileDialog dialog = new OpenFileDialog();
                         dialog.ShowDialog();
                         string SourceURl = "";
                         if (dialog.FileName != "")
                         {
                             if (dialog.FileName.EndsWith(".csv"))
                             {
                                 DataTable dtNew = new DataTable();
                                 dtNew = GetDataTabletFromCSVFile(dialog.FileName);
                                 if (Convert.ToString(dtNew.Columns[0]).ToLower() != "fecha")
                                 {
                                     PlayNotificationSound();
                                     MessageBox.Show("Formato Csv incorrecto");
                                     return;
                                 }
                                 txtFile.Text = dialog.SafeFileName;
                                 SourceURl = dialog.FileName;
                                 if (dtNew.Rows != null && dtNew.Rows.ToString() != String.Empty)
                                 {
                                     dgItems.DataSource = dtNew;
                                 }

                                 Mostrar();
                                 CheckForIllegalCrossThreadCalls = false;
                                 Task oTask = new Task(ProcesoCargarCsv);

                                 oTask.Start();
                                 await oTask;
                             }
                             else
                             {
                                 PlayNotificationSound();
                                 MessageBox.Show("Archivo CSV inválido.", "Carga Csv", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                             }
                         }
                         */
                Ocultar();

            }
            else if (cmbTipoCarga.Text == "RTS")
            {

                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Excel Archivo | * .xlsx";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Mostrar();
                        string strPath = ofd.FileName;
                        String connStr = "Provider = Microsoft.ACE.OLEDB.12.0;Data Source=" + strPath + ";Extended Properties = 'Excel 12.0 Xml;HDR = NO;IMEX=1;READONLY=TRUE'";
                        OleDbConnection conn = new OleDbConnection(connStr);
                        conn.Open();

                        // Volver a la arquitectura de Excel, incluido el nombre, el tipo, la creación del tiempo y la hora de modificación de cada tabla de hojas, etc.
                        DataTable dtSheetName = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "Table" });

                        /// Contiene el número de cadenas del nombre de la tabla en Excel


                        OleDbDataAdapter myCommand = null;
                        DataTable dt = new DataTable();
                        // Datos de consulta del nombre de la tabla especificado, primero puede enumerar todos los nombres de las tablas a la selección de usuarios
                        //string strExcel = "select * from [" + strTableNames[9] + "]";
                        string strExcel = "select * from [" + "Hoja1$" + "] ";
                        myCommand = new OleDbDataAdapter(strExcel, connStr);
                        myCommand.Fill(dt);
                        dgItems.DataSource = dt;
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message);
                    }
                    Ocultar();
                }
                /*OpenFileDialog dialog = new OpenFileDialog();
                dialog.ShowDialog();
                string SourceURl = "";
                if (dialog.FileName != "")
                {
                    if (dialog.FileName.EndsWith(".csv"))
                    {
                        DataTable dtNew = new DataTable();
                        dtNew = GetDataTabletFromCSVFile(dialog.FileName);
                        if (Convert.ToString(dtNew.Columns[0]).ToLower() != "fecha")
                        {
                            PlayNotificationSound();
                            MessageBox.Show("Formato Csv incorrecto");
                            return;
                        }
                        txtFile.Text = dialog.SafeFileName;
                        SourceURl = dialog.FileName;
                        if (dtNew.Rows != null && dtNew.Rows.ToString() != String.Empty)
                        {
                            dgItems.DataSource = dtNew;
                        }

                        Mostrar();
                        CheckForIllegalCrossThreadCalls = false;
                        Task oTask = new Task(ProcesoCargarCsv);

                        oTask.Start();
                        await oTask;
                    }
                    else
                    {
                        PlayNotificationSound();
                        MessageBox.Show("Archivo CSV inválido.", "Carga Csv", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                Ocultar();
                */
            }
            else if (cmbTipoCarga.Text == "VINCULADOS")
            {

                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Excel Archivo | * .xlsx";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        Mostrar();
                        string strPath = ofd.FileName;
                        String connStr = "Provider = Microsoft.ACE.OLEDB.12.0;Data Source=" + strPath + ";Extended Properties = 'Excel 12.0 Xml;HDR = NO;IMEX=1;READONLY=TRUE'";
                        OleDbConnection conn = new OleDbConnection(connStr);
                        conn.Open();

                        // Volver a la arquitectura de Excel, incluido el nombre, el tipo, la creación del tiempo y la hora de modificación de cada tabla de hojas, etc.
                        DataTable dtSheetName = conn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "Table" });

                        /// Contiene el número de cadenas del nombre de la tabla en Excel


                        OleDbDataAdapter myCommand = null;
                        DataTable dt = new DataTable();
                        // Datos de consulta del nombre de la tabla especificado, primero puede enumerar todos los nombres de las tablas a la selección de usuarios
                        //string strExcel = "select * from [" + strTableNames[9] + "]";
                        string strExcel = "select * from [" + "Hoja1$" + "] ";
                        myCommand = new OleDbDataAdapter(strExcel, connStr);
                        myCommand.Fill(dt);
                        dgItems.DataSource = dt;
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message);
                    }
                    Ocultar();
                }
            }

        }

        public static DataTable GetDataTabletFromCSVFile(string csv_file_path)
        {
            int contador = 0;
            int contadorMalas =0;
            DataTable csvData = new DataTable();
            try
            {
                if (csv_file_path.EndsWith(".csv"))
                {
                    using (Microsoft.VisualBasic.FileIO.TextFieldParser csvReader = new Microsoft.VisualBasic.FileIO.TextFieldParser(csv_file_path))
                    {
                        csvReader.SetDelimiters(new string[] {
                    "|"
                });
                        csvReader.HasFieldsEnclosedInQuotes = true;
                        //read column  
                        string[] colFields = csvReader.ReadFields();
                        foreach (string column in colFields)
                        {
                            DataColumn datecolumn = new DataColumn(column);
                            datecolumn.AllowDBNull = true;
                            csvData.Columns.Add(datecolumn);
                        }
                        while (!csvReader.EndOfData)
                        {
                            string[] fieldData = csvReader.ReadFields();
                            for (int i = 0; i < fieldData.Length; i++)
                            {
                                if (fieldData[i] == "")
                                {
                                    fieldData[i] = null;
                                }
                                
                            }
                            if(colFields.Length==fieldData.Length)
                            {
                                csvData.Rows.Add(fieldData);
                                contador++;
                            }
                            else
                            {
                                contadorMalas++;
                            }
                            
                        }
                        MessageBox.Show("Registros encontrados "+ contadorMalas);
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show("Exception "+contador + ex);
            }
            return csvData;
        }

        private void ProcesoCargarCsv()
        {

            try
            {

                int ImportedRecord = 0;
                foreach (DataGridViewRow row in dgItems.Rows)
                {
                    
                        ImportedRecord += 1;
                    
                }
                if (dgItems.Rows.Count == 0)
                {
                    
                    PlayNotificationSound();
                    MessageBox.Show("No hay información en el archivo", "Carga Csv", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }


            }
            catch (Exception ex)
            {
                PlayNotificationSound();
                MessageBox.Show("Exception " + ex);
            }
            
        }

        private void ProcesoEliminarPublicaciones()
        {
            DetalleListas detalleListas = new DetalleListas();
            detalleListas.EliminarTodo();
        }

        private void ProcesoEliminarOficios()
        {
            ListasOficios listasOficios = new ListasOficios();
            listasOficios.EliminarTodo();
        }

        private void ProcesoEliminarInterbancaria()
        {
            ListaInterbancaria listaInterbancaria = new ListaInterbancaria();
            listaInterbancaria.EliminarTodo();
        }

        private void ProcesoEliminarRTS()
        {
            ListaRTS listaRTS = new ListaRTS();
            listaRTS.EliminarTodo();
        }

        private void ProcesoEliminarFamiliares()
        {
            ListaFamiliaresVinculados listaFamiliares = new ListaFamiliaresVinculados();
            listaFamiliares.EliminarTodo();
        }

        private async void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbTipoCarga.Text == "PUBLICACIONES")
            {
                if(chkBoxTipoCarga.Checked==true)
                {
                    DialogResult dialogResult = MessageBox.Show("¿Desea eliminar todos los registros?", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dialogResult == DialogResult.Yes)
                    {
                        ProcesoEliminarPublicaciones();
                    }
                    else if (dialogResult == DialogResult.No)
                    {
                        //do something else
                    }
                }
                Mostrar();
                CheckForIllegalCrossThreadCalls = false;
                Task oTask = new Task(ProcesoIngresoPublicaciones);

                oTask.Start();
                await oTask;
            }
            else if (cmbTipoCarga.Text == "OFICIOS")
            {
                if (chkBoxTipoCarga.Checked == true)
                {
                    DialogResult dialogResult = MessageBox.Show("¿Desea eliminar todos los registros?", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dialogResult == DialogResult.Yes)
                    {
                        ProcesoEliminarOficios();
                    }
                    else if (dialogResult == DialogResult.No)
                    {
                        //do something else
                    }
                }

                Mostrar();
                CheckForIllegalCrossThreadCalls = false;
                Task oTask = new Task(ProcesoIngresoOficios);

                oTask.Start();
                await oTask;

            }

            else if (cmbTipoCarga.Text == "INTERINSTITUCIONAL")
            {
                if (chkBoxTipoCarga.Checked == true)
                {
                    DialogResult dialogResult = MessageBox.Show("¿Desea eliminar todos los registros?", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dialogResult == DialogResult.Yes)
                    {
                        ProcesoEliminarInterbancaria();
                    }
                    else if (dialogResult == DialogResult.No)
                    {
                        //do something else
                    }
                }

                Mostrar();
                CheckForIllegalCrossThreadCalls = false;
                Task oTask = new Task(ProcesoIngresosInterbancaria);

                oTask.Start();
                await oTask;

            }
            else if (cmbTipoCarga.Text == "RTS")
            {
                if (chkBoxTipoCarga.Checked == true)
                {
                    DialogResult dialogResult = MessageBox.Show("¿Desea eliminar todos los registros?", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dialogResult == DialogResult.Yes)
                    {
                        ProcesoEliminarRTS();
                    }
                    else if (dialogResult == DialogResult.No)
                    {
                        //do something else
                    }
                }

                Mostrar();
                CheckForIllegalCrossThreadCalls = false;
                Task oTask = new Task(ProcesoIngresosRTS);

                oTask.Start();
                await oTask;

            }
            else if (cmbTipoCarga.Text == "VINCULADOS")
            {
                if (chkBoxTipoCarga.Checked == true)
                {
                    DialogResult dialogResult = MessageBox.Show("¿Desea eliminar todos los registros?", "Advertencia", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dialogResult == DialogResult.Yes)
                    {
                        ProcesoEliminarFamiliares();
                    }
                    else if (dialogResult == DialogResult.No)
                    {
                        //do something else
                    }
                }

                Mostrar();
                CheckForIllegalCrossThreadCalls = false;
                Task oTask = new Task(ProcesoIngresosFamiliares);

                oTask.Start();
                await oTask;

            }
            else
            {
                PlayNotificationSound();
                MessageBox.Show("Ingrese un tipo de carga");
            }


            
        }

        private void ProcesoIngresoPublicaciones()
        {
            btnGuardar.Enabled = false;
            DataTable dtItem = (DataTable)(dgItems.DataSource);

            string P_CODIGO_CLIENTE = "";
	        string P_PRIMER_NOMBRE = "";
	        string P_SEGUNDO_NOMBRE = "";
	        string P_PRIMER_APELLIDO = "";
	        string P_SEGUNDO_APELLIDO = "";
	        string P_APELLIDO_CASADA = "";
	        string P_TIPO_DOCUMENTO = "";
	        string P_NO_ORDEN = "";
	        string P_NO_REGISTRO = "";
	        string P_MUNICIPALIDAD = "";
            string P_FEC_NACIMIENTO = "";
	        string P_NIT = "";
	        string P_ES_LUCRATIVA = "";
	        string P_ES_ESTATAL = "";
	        string P_NOMBRE_COMERCIAL = "";
	        string P_RAZÓN_SOCIAL_REP = "";
	        string P_DIRECCION = "";
	        string P_CODIGO_ACTIVIDAD = "";
	        string P_CODIGO_CLIENTE_REP = "";
	        string P_PRIMER_NOMBRE_REP = "";
	        string P_SEGUNDO_NOMBRE_REP = "";
	        string P_PRIMER_APELLIDO_REP = "";
	        string P_SEGUNDO_APELLIDO_REP = "";
	        string P_APELLIDO_CASADA_REP = "";
	        string P_NUMERO_ID_REP = "";
	        string P_ORIGEN = "";
	        string P_MOTIVO = "";
	        string P_LINK = "";
	        string P_RESTRINGIDO = "";	
	        string P_USUARIO_CARGA = "";


            int count = 0;

            DetalleListas detalleLista = new DetalleListas();

            foreach (DataRow dr in dtItem.Rows)
            {

                 P_CODIGO_CLIENTE = Convert.ToString(dr["CODIGO_CLIENTE"]);
                 P_PRIMER_NOMBRE = Convert.ToString(dr["PRIMER_NOMBRE"]);
                 P_SEGUNDO_NOMBRE = Convert.ToString(dr["SEGUNDO_NOMBRE"]);
                 P_PRIMER_APELLIDO = Convert.ToString(dr["PRIMER_APELLIDO"]);
                 P_SEGUNDO_APELLIDO = Convert.ToString(dr["SEGUNDO_APELLIDO"]);
                 P_APELLIDO_CASADA = Convert.ToString(dr["APELLIDO_CASADA"]);
                 P_TIPO_DOCUMENTO = Convert.ToString(dr["TIPO_DOCUMENTO"]);
                 P_NO_ORDEN = Convert.ToString(dr["NO_ORDEN"]);
                 P_NO_REGISTRO = Convert.ToString(dr["NO_REGISTRO"]);
                 P_MUNICIPALIDAD = Convert.ToString(dr["MUNICIPALIDAD"]);
                 P_FEC_NACIMIENTO = Convert.ToString(dr["FEC_NACIMIENTO"]);
                 P_NIT = Convert.ToString(dr["NIT"]);
                 P_ES_LUCRATIVA = Convert.ToString(dr["ES_LUCRATIVA"]);
                 P_ES_ESTATAL = Convert.ToString(dr["ES_ESTATAL"]);
                 P_NOMBRE_COMERCIAL = Convert.ToString(dr["NOMBRE_COMERCIAL"]);
                 P_RAZÓN_SOCIAL_REP = Convert.ToString(dr["RAZÓN_SOCIAL_REP"]);
                 P_DIRECCION = Convert.ToString(dr["DIRECCION"]);
                 P_CODIGO_ACTIVIDAD = Convert.ToString(dr["CODIGO_ACTIVIDAD"]);
                 P_CODIGO_CLIENTE_REP = Convert.ToString(dr["CODIGO_CLIENTE_REP"]);
                 P_PRIMER_NOMBRE_REP = Convert.ToString(dr["PRIMER_NOMBRE_REP"]);
                 P_SEGUNDO_NOMBRE_REP = Convert.ToString(dr["SEGUNDO_NOMBRE_REP"]);
                 P_PRIMER_APELLIDO_REP = Convert.ToString(dr["PRIMER_APELLIDO_REP"]);
                 P_SEGUNDO_APELLIDO_REP = Convert.ToString(dr["SEGUNDO_APELLIDO_REP"]);
                 P_APELLIDO_CASADA_REP = Convert.ToString(dr["APELLIDO_CASADA_REP"]);
                 P_NUMERO_ID_REP = Convert.ToString(dr["NUMERO_ID_REP"]);
                 P_ORIGEN = Convert.ToString(dr["ORIGEN"]);
                 P_MOTIVO = Convert.ToString(dr["MOTIVO"]);
                 P_LINK = Convert.ToString(dr["LINK"]);
                 P_RESTRINGIDO = Convert.ToString(dr["RESTRINGIDO"]);
                 P_USUARIO_CARGA = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8);

                detalleLista.IngresarDetalleLista(  P_CODIGO_CLIENTE ,
                                                     P_PRIMER_NOMBRE ,
                                                     P_SEGUNDO_NOMBRE ,
                                                     P_PRIMER_APELLIDO ,
                                                     P_SEGUNDO_APELLIDO ,
                                                     P_APELLIDO_CASADA ,
                                                     P_TIPO_DOCUMENTO ,
                                                     P_NO_ORDEN ,
                                                     P_NO_REGISTRO ,
                                                     P_MUNICIPALIDAD ,
                                                     P_FEC_NACIMIENTO ,
                                                     P_NIT ,
                                                     P_ES_LUCRATIVA ,
                                                     P_ES_ESTATAL ,
                                                     P_NOMBRE_COMERCIAL ,
                                                     P_RAZÓN_SOCIAL_REP ,
                                                     P_DIRECCION ,
                                                     P_CODIGO_ACTIVIDAD ,
                                                     P_CODIGO_CLIENTE_REP ,
                                                     P_PRIMER_NOMBRE_REP ,
                                                     P_SEGUNDO_NOMBRE_REP ,
                                                     P_PRIMER_APELLIDO_REP ,
                                                     P_SEGUNDO_APELLIDO_REP ,
                                                     P_APELLIDO_CASADA_REP ,
                                                     P_NUMERO_ID_REP ,
                                                     P_ORIGEN ,
                                                     P_MOTIVO ,
                                                     P_LINK ,
                                                     P_RESTRINGIDO,
                                                     P_USUARIO_CARGA
                                                );


                count++;
            }
            Ocultar();
            PlayNotificationSound();
            MessageBox.Show("Importación exitosa, Total registros insertados : " + count + "", "Carga Csv", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
        }


        private void ProcesoIngresoOficios()
        {
            btnGuardar.Enabled = false;
            DataTable dtItem = (DataTable)(dgItems.DataSource);

            string P_NUM = "";
            string P_AÑO = "";
            string P_NUM_OFICIO = "";
            string P_EMPRESA= "";
            string P_F_INGRESO= "";
            string P_F_OFICIO= "";
            string P_F_VENCIMIENTO= "";
            string P_DIAS_ENTREGA = "";
            string P_F_PRORROGA= "";
            string P_COD_RESPUESTA= "";
            string P_F_RESPUESTA= "";
            string P_DIAS_RESPUESTA = "";
            string P_P_REQUERIDAS= "";
            string P_COINCIDENCIAS= "";
            string P_OBSERVACIONES= "";
            string P_T_PERSONA= "";
            string P_C_CLIENTE= "";
            string P_P_NOMBRE= "";
            string P_S_NOMBRE= "";
            string P_P_APELLIDO= "";
            string P_S_APELLIDO= "";
            string P_A_CASADA= "";
            string P_N_COMPLETO= "";
            string P_T_DOCUMENTO= "";
            string P_NUM_ORDEN= "";
            string P_NUM_REGISTRO= "";
            string P_OTROS= "";
            string P_DPI= "";
            string P_NIT= "";
            string P_PASAPORTE= "";
            string P_CEDULA= "";
            string P_ORIGEN= "";
            string P_MOTIVO= "";
            string P_RELACIONADO= "";
            string P_USUARIO_CARGA = "";


            int count =0;

            ListasOficios listasOficios = new ListasOficios();

            foreach (DataRow dr in dtItem.Rows)
            {

                P_NUM = Convert.ToString(dr["NUM"]);
                P_AÑO = Convert.ToString(dr["AÑO"]);
                P_NUM_OFICIO = Convert.ToString(dr["NUM_OFICIO"]);
                P_EMPRESA = Convert.ToString(dr["EMPRESA"]);
                P_F_INGRESO = Convert.ToString(dr["F_INGRESO"]);
                P_F_OFICIO = Convert.ToString(dr["F_OFICIO"]);
                P_F_VENCIMIENTO = Convert.ToString(dr["F_VENCIMIENTO"]);
                P_DIAS_ENTREGA = Convert.ToString(dr["DIAS_ENTREGA"]);
                P_F_PRORROGA = Convert.ToString(dr["F_PRORROGA"]);
                P_COD_RESPUESTA = Convert.ToString(dr["COD_RESPUESTA"]);
                P_F_RESPUESTA = Convert.ToString(dr["F_RESPUESTA"]);
                P_DIAS_RESPUESTA = Convert.ToString(dr["DIAS_RESPUESTA"]);
                P_P_REQUERIDAS = Convert.ToString(dr["P_REQUERIDAS"]);
                P_COINCIDENCIAS = Convert.ToString(dr["COINCIDENCIAS"]);
                P_OBSERVACIONES = Convert.ToString(dr["OBSERVACIONES"]);
                P_T_PERSONA = Convert.ToString(dr["T_PERSONA"]);
                P_C_CLIENTE = Convert.ToString(dr["C_CLIENTE"]);
                P_P_NOMBRE = Convert.ToString(dr["P_NOMBRE"]);
                P_S_NOMBRE = Convert.ToString(dr["S_NOMBRE"]);
                P_P_APELLIDO = Convert.ToString(dr["P_APELLIDO"]);
                P_S_APELLIDO = Convert.ToString(dr["S_APELLIDO"]);
                P_A_CASADA = Convert.ToString(dr["A_CASADA"]);
                P_N_COMPLETO = Convert.ToString(dr["N_COMPLETO"]);
                P_T_DOCUMENTO = Convert.ToString(dr["T_DOCUMENTO"]);
                //P_NUM_ORDEN = Convert.ToString(dr["NUM_ORDEN"]);
                P_NUM_REGISTRO = Convert.ToString(dr["NUM_REGISTRO"]);
                P_OTROS = Convert.ToString(dr["OTROS"]);
                P_DPI = Convert.ToString(dr["DPI"]);
                P_NIT = Convert.ToString(dr["NIT"]);
                P_PASAPORTE = Convert.ToString(dr["PASAPORTE"]);
                P_CEDULA = Convert.ToString(dr["CEDULA"]);
                //P_ORIGEN = Convert.ToString(dr["ORIGEN"]);
                //P_MOTIVO = Convert.ToString(dr["MOTIVO"]);
                P_RELACIONADO = Convert.ToString(dr["RELACIONADO (S/N)"]);
                
                

                listasOficios.IngresarOficios(
                                                 P_NUM ,
                                                 P_AÑO ,
                                                 P_NUM_OFICIO ,
                                                 P_EMPRESA ,
                                                 P_F_INGRESO ,
                                                 P_F_OFICIO ,
                                                 P_F_VENCIMIENTO ,
                                                 P_DIAS_ENTREGA ,
                                                 P_F_PRORROGA ,
                                                 P_COD_RESPUESTA ,
                                                 P_F_RESPUESTA ,
                                                 P_DIAS_RESPUESTA ,
                                                 P_P_REQUERIDAS ,
                                                 P_COINCIDENCIAS ,
                                                 P_OBSERVACIONES ,
                                                 P_T_PERSONA ,
                                                 P_C_CLIENTE ,
                                                 P_P_NOMBRE ,
                                                 P_S_NOMBRE ,
                                                 P_P_APELLIDO ,
                                                 P_S_APELLIDO ,
                                                 P_A_CASADA ,
                                                 P_N_COMPLETO ,
                                                 P_T_DOCUMENTO ,
                                                 P_NUM_ORDEN ,
                                                 P_NUM_REGISTRO ,
                                                 P_OTROS ,
                                                 P_DPI ,
                                                 P_NIT ,
                                                 P_PASAPORTE ,
                                                 P_CEDULA ,
                                                 P_ORIGEN ,
                                                 P_MOTIVO ,
                                                 P_RELACIONADO ,
                                                 P_USUARIO_CARGA = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8)
                                                );


                count++;
            }
            Ocultar();
            PlayNotificationSound();
            MessageBox.Show("Importación exitosa, Total registros insertados : " + count + "", "Carga Csv", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }


        private void ProcesoIngresosInterbancaria()
        {
            btnGuardar.Enabled = false;
            DataTable dtItem = (DataTable)(dgItems.DataSource);

            string P_Fecha = "";
            string P_TipoOperacion = "";
            string P_CodInstitucion = "";
            string P_TipoInformacion = "";
            string P_PosibleDelito = "";
            string P_TipoProducto = "";
            string P_PaisInformacion = "";
            string P_NombreComunicacion = "";
            string P_FechaInformacion = "";
            string P_TipoPersona = "";
            string P_TipoIdentificacion = "";
            string P_DescripcionOtraIdentificacion = "";
            string P_OrdenCedula = "";
            string P_NoIdentificacion = "";
            string P_NIT = "";
            string P_ID = "";
            string P_Nacionalidad = "";
            string P_FechaNacimiento = "";
            string P_PrimerApellido = "";
            string P_SegundoApellido = "";
            string P_ApellidoCasada = "";
            string P_PrimerNombre = "";
            string P_SegundoNombre = "";
            string P_NombreJuridica = "";
            string P_NombreCompleto = "";
            string P_TipoIdentificacionRL = "";
            string P_DescOtraIdentificacionRL = "";
            string P_OrdenCedulaRL = "";
            string P_NoIdentificacionRL = "";
            string P_NIT_RL = "";
            string P_NacionalidadRL = "";
            string P_FechaNacimientoRL = "";
            string P_PrimerApellidoRL = "";
            string P_SegundoApellidoRL = "";
            string P_ApellidoCasadaRL = "";
            string P_PrimerNombreRL = "";
            string P_SegundoNombreRL = "";
            string P_CUENTA = "";
            string P_Usuario_Creacion = "";


            int count = 0;

            ListaInterbancaria listaInterbancaria = new ListaInterbancaria();

            foreach (DataRow dr in dtItem.Rows)
            {

                P_Fecha = Convert.ToString(dr["Fecha"]);
                P_TipoOperacion = Convert.ToString(dr["TipoOperacion"]);
                P_CodInstitucion = Convert.ToString(dr["CodInstitucion"]);
                P_TipoInformacion = Convert.ToString(dr["TipoInformacion"]);
                P_PosibleDelito = Convert.ToString(dr["PosibleDelito"]);
                P_TipoProducto = Convert.ToString(dr["TipoProducto"]);
                P_PaisInformacion = Convert.ToString(dr["PaisInformacion"]);
                P_NombreComunicacion = Convert.ToString(dr["NombreComunicacion"]);
                P_FechaInformacion = Convert.ToString(dr["FechaInformacion"]);
                P_TipoPersona = Convert.ToString(dr["TipoPersona"]);
                P_TipoIdentificacion = Convert.ToString(dr["TipoIdentificacion"]);
                P_DescripcionOtraIdentificacion = Convert.ToString(dr["DescripcionOtraIdentificacion"]);
                P_OrdenCedula = Convert.ToString(dr["OrdenCedula"]);
                P_NoIdentificacion = Convert.ToString(dr["NoIdentificacion"]);
                P_NIT = Convert.ToString(dr["NIT"]);
                P_ID = Convert.ToString(dr["ID"]);
                P_Nacionalidad = Convert.ToString(dr["Nacionalidad"]);
                P_FechaNacimiento = Convert.ToString(dr["FechaNacimiento"]);
                P_PrimerApellido = Convert.ToString(dr["PrimerApellido"]);
                P_SegundoApellido = Convert.ToString(dr["SegundoApellido"]);
                P_ApellidoCasada = Convert.ToString(dr["ApellidoCasada"]);
                P_PrimerNombre = Convert.ToString(dr["PrimerNombre"]);
                P_SegundoNombre = Convert.ToString(dr["SegundoNombre"]);
                P_NombreJuridica = Convert.ToString(dr["NombreJuridica"]);
                P_NombreCompleto = Convert.ToString(dr["NombreCompleto"]);
                P_TipoIdentificacionRL = Convert.ToString(dr["TipoIdentificacionRL"]);
                P_DescOtraIdentificacionRL = Convert.ToString(dr["DescOtraIdentificacionRL"]);
                P_OrdenCedulaRL = Convert.ToString(dr["OrdenCedulaRL"]);
                P_NoIdentificacionRL = Convert.ToString(dr["NoIdentificacionRL"]);
                P_NIT_RL = Convert.ToString(dr["NIT_RL"]);
                P_NacionalidadRL = Convert.ToString(dr["NacionalidadRL"]);
                P_FechaNacimientoRL = Convert.ToString(dr["FechaNacimientoRL"]);
                P_PrimerApellidoRL = Convert.ToString(dr["PrimerApellidoRL"]);
                P_SegundoApellidoRL = Convert.ToString(dr["SegundoApellidoRL"]);
                P_ApellidoCasadaRL = Convert.ToString(dr["ApellidoCasadaRL"]);
                P_PrimerNombreRL = Convert.ToString(dr["PrimerNombreRL"]);
                P_SegundoNombreRL = Convert.ToString(dr["SegundoNombreRL"]);
                P_CUENTA = Convert.ToString(dr["CUENTA"]);




                listaInterbancaria.IngresarInterbancaria(
                                                P_Fecha,
                                                P_TipoOperacion,
                                                P_CodInstitucion,
                                                P_TipoInformacion,
                                                P_PosibleDelito,
                                                P_TipoProducto,
                                                P_PaisInformacion,
                                                P_NombreComunicacion,
                                                P_FechaInformacion,
                                                P_TipoPersona,
                                                P_TipoIdentificacion,
                                                P_DescripcionOtraIdentificacion,
                                                P_OrdenCedula,
                                                P_NoIdentificacion,
                                                P_NIT,
                                                P_ID,
                                                P_Nacionalidad,
                                                P_FechaNacimiento,
                                                P_PrimerApellido,
                                                P_SegundoApellido,
                                                P_ApellidoCasada,
                                                P_PrimerNombre,
                                                P_SegundoNombre,
                                                P_NombreJuridica,
                                                P_NombreCompleto,
                                                P_TipoIdentificacionRL,
                                                P_DescOtraIdentificacionRL,
                                                P_OrdenCedulaRL,
                                                P_NoIdentificacionRL,
                                                P_NIT_RL,
                                                P_NacionalidadRL,
                                                P_FechaNacimientoRL,
                                                P_PrimerApellidoRL,
                                                P_SegundoApellidoRL,
                                                P_ApellidoCasadaRL,
                                                P_PrimerNombreRL,
                                                P_SegundoNombreRL,
                                                P_CUENTA,
                                                 P_Usuario_Creacion = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8)
                                                );


                count++;
            }
            Ocultar();
            PlayNotificationSound();
            MessageBox.Show("Importación exitosa, Total registros insertados : " + count + "", "Carga Csv", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void ProcesoIngresosRTS()
        {
            btnGuardar.Enabled = false;
            DataTable dtItem = (DataTable)(dgItems.DataSource);

            string P_Fecha = "";
            string P_TipoOperacion = "";
            string P_CodInstitucion = "";
            string P_TipoInformacion = "";
            string P_PosibleDelito = "";
            string P_TipoProducto = "";
            string P_PaisInformacion = "";
            string P_NombreComunicacion = "";
            string P_FechaInformacion = "";
            string P_TipoPersona = "";
            string P_TipoIdentificacion = "";
            string P_DescripcionOtraIdentificacion = "";
            string P_OrdenCedula = "";
            string P_NoIdentificacion = "";
            string P_NIT = "";
            string P_ID = "";
            string P_Nacionalidad = "";
            string P_FechaNacimiento = "";
            string P_PrimerApellido = "";
            string P_SegundoApellido = "";
            string P_ApellidoCasada = "";
            string P_PrimerNombre = "";
            string P_SegundoNombre = "";
            string P_NombreJuridica = "";
            string P_NombreCompleto = "";
            string P_TipoIdentificacionRL = "";
            string P_DescOtraIdentificacionRL = "";
            string P_OrdenCedulaRL = "";
            string P_NoIdentificacionRL = "";
            string P_NIT_RL = "";
            string P_NacionalidadRL = "";
            string P_FechaNacimientoRL = "";
            string P_PrimerApellidoRL = "";
            string P_SegundoApellidoRL = "";
            string P_ApellidoCasadaRL = "";
            string P_PrimerNombreRL = "";
            string P_SegundoNombreRL = "";
            string P_CUENTA = "";
            string P_Usuario_Creacion = "";


            int count = 0;

            ListaRTS listaRTS = new ListaRTS();

            foreach (DataRow dr in dtItem.Rows)
            {

                P_Fecha = Convert.ToString(dr["Fecha"]);
                P_TipoOperacion = Convert.ToString(dr["TipoOperacion"]);
                P_CodInstitucion = Convert.ToString(dr["CodInstitucion"]);
                P_TipoInformacion = Convert.ToString(dr["TipoInformacion"]);
                P_PosibleDelito = Convert.ToString(dr["PosibleDelito"]);
                P_TipoProducto = Convert.ToString(dr["TipoProducto"]);
                P_PaisInformacion = Convert.ToString(dr["PaisInformacion"]);
                P_NombreComunicacion = Convert.ToString(dr["NombreComunicacion"]);
                P_FechaInformacion = Convert.ToString(dr["FechaInformacion"]);
                P_TipoPersona = Convert.ToString(dr["TipoPersona"]);
                P_TipoIdentificacion = Convert.ToString(dr["TipoIdentificacion"]);
                P_DescripcionOtraIdentificacion = Convert.ToString(dr["DescripcionOtraIdentificacion"]);
                P_OrdenCedula = Convert.ToString(dr["OrdenCedula"]);
                P_NoIdentificacion = Convert.ToString(dr["NoIdentificacion"]);
                P_NIT = Convert.ToString(dr["NIT"]);                
                P_Nacionalidad = Convert.ToString(dr["Nacionalidad"]);
                P_FechaNacimiento = Convert.ToString(dr["FechaNacimiento"]);
                P_PrimerApellido = Convert.ToString(dr["PrimerApellido"]);
                P_SegundoApellido = Convert.ToString(dr["SegundoApellido"]);
                P_ApellidoCasada = Convert.ToString(dr["ApellidoCasada"]);
                P_PrimerNombre = Convert.ToString(dr["PrimerNombre"]);
                P_SegundoNombre = Convert.ToString(dr["SegundoNombre"]);
                P_NombreJuridica = Convert.ToString(dr["NombreJuridica"]);
                P_NombreCompleto = P_PrimerNombre + " " + P_SegundoNombre + " " + P_PrimerApellido + " " + P_SegundoApellido + " "+ P_ApellidoCasada;
                P_TipoIdentificacionRL = Convert.ToString(dr["TipoIdentificacionRL"]);
                P_DescOtraIdentificacionRL = Convert.ToString(dr["DescOtraIdentificacionRL"]);
                P_OrdenCedulaRL = Convert.ToString(dr["OrdenCedulaRL"]);
                P_NoIdentificacionRL = Convert.ToString(dr["NoIdentificacionRL"]);
                P_NIT_RL = Convert.ToString(dr["NIT_RL"]);
                P_NacionalidadRL = Convert.ToString(dr["NacionalidadRL"]);
                P_FechaNacimientoRL = Convert.ToString(dr["FechaNacimientoRL"]);
                P_PrimerApellidoRL = Convert.ToString(dr["PrimerApellidoRL"]);
                P_SegundoApellidoRL = Convert.ToString(dr["SegundoApellidoRL"]);
                P_ApellidoCasadaRL = Convert.ToString(dr["ApellidoCasadaRL"]);
                P_PrimerNombreRL = Convert.ToString(dr["PrimerNombreRL"]);
                P_SegundoNombreRL = Convert.ToString(dr["SegundoNombreRL"]);
                




                listaRTS.IngresarRTS(
                                                P_Fecha,
                                                P_TipoOperacion,
                                                P_CodInstitucion,
                                                P_TipoInformacion,
                                                P_PosibleDelito,
                                                P_TipoProducto,
                                                P_PaisInformacion,
                                                P_NombreComunicacion,
                                                P_FechaInformacion,
                                                P_TipoPersona,
                                                P_TipoIdentificacion,
                                                P_DescripcionOtraIdentificacion,
                                                P_OrdenCedula,
                                                P_NoIdentificacion,
                                                P_NIT,
                                                P_ID,
                                                P_Nacionalidad,
                                                P_FechaNacimiento,
                                                P_PrimerApellido,
                                                P_SegundoApellido,
                                                P_ApellidoCasada,
                                                P_PrimerNombre,
                                                P_SegundoNombre,
                                                P_NombreJuridica,
                                                P_NombreCompleto,
                                                P_TipoIdentificacionRL,
                                                P_DescOtraIdentificacionRL,
                                                P_OrdenCedulaRL,
                                                P_NoIdentificacionRL,
                                                P_NIT_RL,
                                                P_NacionalidadRL,
                                                P_FechaNacimientoRL,
                                                P_PrimerApellidoRL,
                                                P_SegundoApellidoRL,
                                                P_ApellidoCasadaRL,
                                                P_PrimerNombreRL,
                                                P_SegundoNombreRL,
                                                P_CUENTA,
                                                 P_Usuario_Creacion = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8)
                                                );


                count++;
            }
            Ocultar();
            PlayNotificationSound();
            MessageBox.Show("Importación exitosa, Total registros insertados : " + count + "", "Carga Csv", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }

        private void ProcesoIngresosFamiliares()
        {
            btnGuardar.Enabled = false;
            DataTable dtItem = (DataTable)(dgItems.DataSource);

            int P_NO;
            string P_ANTIGUEDAD = "";
            string P_NOMBRE_PERSONA_VINCULADA = "";
            string P_NOMBRE_PLAZA = "";
            string P_DIRECCION = "";
            string P_PRIMER_APELLIDO = "";
            string P_SEGUNDO_APELLIDO = "";
            string P_APELLIDO_CASADA = "";
            string P_PRIMER_NOMBRE = "";
            string P_SEGUNDO_NOMBRE = "";
            string P_TERCER_NOMBRE = "";
            string P_NOMBRE_COMPLETO = "";
            string P_PARENTESCO = "";
            string P_NUM_DOCUMENTO = "";
            string P_NIT = "";            
            string P_Usuario_Ingreso = "";


            int count = 0;

            ListaFamiliaresVinculados listaFamiliares = new ListaFamiliaresVinculados();

            foreach (DataRow dr in dtItem.Rows)
            {

                P_NO = Convert.ToInt32(dr["NO"]);
                P_ANTIGUEDAD = Convert.ToString(dr["ANTIGUEDAD"]);
                P_NOMBRE_PERSONA_VINCULADA = Convert.ToString(dr["NOMBRE_PERSONA_VINCULADA"]);
                P_NOMBRE_PLAZA = Convert.ToString(dr["NOMBRE_PLAZA"]);
                P_DIRECCION = Convert.ToString(dr["DIRECCION"]);
                P_PRIMER_APELLIDO = Convert.ToString(dr["PRIMER_APELLIDO"]);
                P_SEGUNDO_APELLIDO = Convert.ToString(dr["SEGUNDO_APELLIDO"]);
                P_APELLIDO_CASADA = Convert.ToString(dr["APELLIDO_CASADA"]);
                P_PRIMER_NOMBRE = Convert.ToString(dr["PRIMER_NOMBRE"]);
                P_SEGUNDO_NOMBRE = Convert.ToString(dr["SEGUNDO_NOMBRE"]);
                P_TERCER_NOMBRE = Convert.ToString(dr["TERCER_NOMBRE"]);
                P_NOMBRE_COMPLETO = Convert.ToString(dr["NOMBRE_COMPLETO"]);
                P_PARENTESCO = Convert.ToString(dr["PARENTESCO"]);
                P_NUM_DOCUMENTO = Convert.ToString(dr["NUM_DOCUMENTO"]);
                P_NIT = Convert.ToString(dr["NIT"]);
                
                





                listaFamiliares.IngresarFamiliares(
                                                P_NO,
                                                P_ANTIGUEDAD,
                                                P_NOMBRE_PERSONA_VINCULADA,
                                                P_NOMBRE_PLAZA,
                                                P_DIRECCION,
                                                P_PRIMER_APELLIDO,
                                                P_SEGUNDO_APELLIDO,
                                                P_APELLIDO_CASADA,
                                                P_PRIMER_NOMBRE,
                                                P_SEGUNDO_NOMBRE,
                                                P_TERCER_NOMBRE,
                                                P_NOMBRE_COMPLETO,
                                                P_PARENTESCO,
                                                P_NUM_DOCUMENTO,
                                                P_NIT,
                                                P_Usuario_Ingreso = System.Security.Principal.WindowsIdentity.GetCurrent().Name.Substring(8)
                                                );


                count++;
            }
            Ocultar();
            PlayNotificationSound();
            MessageBox.Show("Importación exitosa, Total registros insertados : " + count + "", "Carga Csv", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }


    }
}
