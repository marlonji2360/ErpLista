namespace ErpLista
{
    partial class frmCargaCsv
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCargaCsv));
            this.txtFile = new System.Windows.Forms.Label();
            this.dgItems = new System.Windows.Forms.DataGridView();
            this.btnSelectFile = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.lblTipoCarga = new System.Windows.Forms.Label();
            this.cmbTipoCarga = new System.Windows.Forms.ComboBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.chkBoxTipoCarga = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).BeginInit();
            this.SuspendLayout();
            // 
            // txtFile
            // 
            this.txtFile.AutoSize = true;
            this.txtFile.BackColor = System.Drawing.Color.Black;
            this.txtFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFile.ForeColor = System.Drawing.Color.Red;
            this.txtFile.Location = new System.Drawing.Point(237, 148);
            this.txtFile.Name = "txtFile";
            this.txtFile.Size = new System.Drawing.Size(0, 25);
            this.txtFile.TabIndex = 100;
            // 
            // dgItems
            // 
            this.dgItems.AllowUserToAddRows = false;
            this.dgItems.AllowUserToDeleteRows = false;
            this.dgItems.AllowUserToOrderColumns = true;
            this.dgItems.BackgroundColor = System.Drawing.Color.White;
            this.dgItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgItems.Location = new System.Drawing.Point(16, 268);
            this.dgItems.Name = "dgItems";
            this.dgItems.ReadOnly = true;
            this.dgItems.Size = new System.Drawing.Size(772, 314);
            this.dgItems.TabIndex = 99;
            // 
            // btnSelectFile
            // 
            this.btnSelectFile.Location = new System.Drawing.Point(44, 148);
            this.btnSelectFile.Name = "btnSelectFile";
            this.btnSelectFile.Size = new System.Drawing.Size(75, 23);
            this.btnSelectFile.TabIndex = 98;
            this.btnSelectFile.Text = "Archivo";
            this.btnSelectFile.UseVisualStyleBackColor = true;
            this.btnSelectFile.Click += new System.EventHandler(this.btnSelectFile_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(16, 239);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(75, 23);
            this.btnGuardar.TabIndex = 101;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // lblTipoCarga
            // 
            this.lblTipoCarga.AutoSize = true;
            this.lblTipoCarga.Location = new System.Drawing.Point(39, 82);
            this.lblTipoCarga.Name = "lblTipoCarga";
            this.lblTipoCarga.Size = new System.Drawing.Size(82, 13);
            this.lblTipoCarga.TabIndex = 102;
            this.lblTipoCarga.Text = "Tipo de Archivo";
            // 
            // cmbTipoCarga
            // 
            this.cmbTipoCarga.FormattingEnabled = true;
            this.cmbTipoCarga.Items.AddRange(new object[] {
            "PUBLICACIONES",
            "INTERINSTITUCIONAL",
            "OFICIOS",
            "RTS",
            "VINCULADOS"});
            this.cmbTipoCarga.Location = new System.Drawing.Point(127, 77);
            this.cmbTipoCarga.Name = "cmbTipoCarga";
            this.cmbTipoCarga.Size = new System.Drawing.Size(237, 21);
            this.cmbTipoCarga.TabIndex = 103;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(234, 9);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(321, 31);
            this.lblTitulo.TabIndex = 124;
            this.lblTitulo.Text = "Carga de Archivos CSV";
            // 
            // chkBoxTipoCarga
            // 
            this.chkBoxTipoCarga.AutoSize = true;
            this.chkBoxTipoCarga.Location = new System.Drawing.Point(407, 81);
            this.chkBoxTipoCarga.Name = "chkBoxTipoCarga";
            this.chkBoxTipoCarga.Size = new System.Drawing.Size(113, 17);
            this.chkBoxTipoCarga.TabIndex = 125;
            this.chkBoxTipoCarga.Text = "¿Carga Completa?";
            this.chkBoxTipoCarga.UseVisualStyleBackColor = true;
            // 
            // frmCargaCsv
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 594);
            this.Controls.Add(this.chkBoxTipoCarga);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.cmbTipoCarga);
            this.Controls.Add(this.lblTipoCarga);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtFile);
            this.Controls.Add(this.dgItems);
            this.Controls.Add(this.btnSelectFile);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmCargaCsv";
            this.Text = "Carga Csv";
            ((System.ComponentModel.ISupportInitialize)(this.dgItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label txtFile;
        private System.Windows.Forms.DataGridView dgItems;
        private System.Windows.Forms.Button btnSelectFile;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Label lblTipoCarga;
        private System.Windows.Forms.ComboBox cmbTipoCarga;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.CheckBox chkBoxTipoCarga;
    }
}