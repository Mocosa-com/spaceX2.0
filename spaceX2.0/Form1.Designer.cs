namespace spaceX2._0
{
    partial class nameMision
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.nombreMision = new System.Windows.Forms.TextBox();
            this.fechaLanzamiento = new System.Windows.Forms.DateTimePicker();
            this.tipoMision = new System.Windows.Forms.ComboBox();
            this.detallesMision = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dateLanzamiento = new System.Windows.Forms.Label();
            this.tipemision = new System.Windows.Forms.Label();
            this.tripuAsignados = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Agregar = new System.Windows.Forms.Button();
            this.numTripulantes = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numTripulantes)).BeginInit();
            this.SuspendLayout();
            // 
            // nombreMision
            // 
            this.nombreMision.Location = new System.Drawing.Point(36, 76);
            this.nombreMision.Name = "nombreMision";
            this.nombreMision.Size = new System.Drawing.Size(100, 20);
            this.nombreMision.TabIndex = 0;
            this.nombreMision.TextChanged += new System.EventHandler(this.nombreMision_TextChanged);
            // 
            // fechaLanzamiento
            // 
            this.fechaLanzamiento.Location = new System.Drawing.Point(194, 76);
            this.fechaLanzamiento.Name = "fechaLanzamiento";
            this.fechaLanzamiento.Size = new System.Drawing.Size(200, 20);
            this.fechaLanzamiento.TabIndex = 1;
            // 
            // tipoMision
            // 
            this.tipoMision.FormattingEnabled = true;
            this.tipoMision.Items.AddRange(new object[] {
            "Orbital",
            "Interplanetaria",
            "Prueba",
            "Exploracion"});
            this.tipoMision.Location = new System.Drawing.Point(36, 143);
            this.tipoMision.Name = "tipoMision";
            this.tipoMision.Size = new System.Drawing.Size(121, 21);
            this.tipoMision.TabIndex = 3;
            this.tipoMision.SelectedIndexChanged += new System.EventHandler(this.tipoMision_SelectedIndexChanged);
            // 
            // detallesMision
            // 
            this.detallesMision.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.detallesMision.ForeColor = System.Drawing.Color.MidnightBlue;
            this.detallesMision.FormattingEnabled = true;
            this.detallesMision.Location = new System.Drawing.Point(12, 272);
            this.detallesMision.Name = "detallesMision";
            this.detallesMision.Size = new System.Drawing.Size(317, 95);
            this.detallesMision.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label1.Location = new System.Drawing.Point(33, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Nombre de la mision";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // dateLanzamiento
            // 
            this.dateLanzamiento.AutoSize = true;
            this.dateLanzamiento.ForeColor = System.Drawing.Color.MidnightBlue;
            this.dateLanzamiento.Location = new System.Drawing.Point(191, 60);
            this.dateLanzamiento.Name = "dateLanzamiento";
            this.dateLanzamiento.Size = new System.Drawing.Size(115, 13);
            this.dateLanzamiento.TabIndex = 7;
            this.dateLanzamiento.Text = "Fecha de Lanzamiento";
            // 
            // tipemision
            // 
            this.tipemision.AutoSize = true;
            this.tipemision.ForeColor = System.Drawing.Color.MidnightBlue;
            this.tipemision.Location = new System.Drawing.Point(33, 126);
            this.tipemision.Name = "tipemision";
            this.tipemision.Size = new System.Drawing.Size(75, 13);
            this.tipemision.TabIndex = 8;
            this.tipemision.Text = "Tipo de mision";
            // 
            // tripuAsignados
            // 
            this.tripuAsignados.AutoSize = true;
            this.tripuAsignados.ForeColor = System.Drawing.Color.MidnightBlue;
            this.tripuAsignados.Location = new System.Drawing.Point(191, 126);
            this.tripuAsignados.Name = "tripuAsignados";
            this.tripuAsignados.Size = new System.Drawing.Size(110, 13);
            this.tripuAsignados.TabIndex = 9;
            this.tripuAsignados.Text = "Tripulantes asignados";
            this.tripuAsignados.Click += new System.EventHandler(this.label2_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label2.Location = new System.Drawing.Point(12, 256);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(117, 13);
            this.label2.TabIndex = 10;
            this.label2.Text = "Detalles sobre la mision";
            this.label2.Click += new System.EventHandler(this.label2_Click_1);
            // 
            // Agregar
            // 
            this.Agregar.Location = new System.Drawing.Point(154, 186);
            this.Agregar.Name = "Agregar";
            this.Agregar.Size = new System.Drawing.Size(75, 23);
            this.Agregar.TabIndex = 11;
            this.Agregar.Text = "Agregar";
            this.Agregar.UseVisualStyleBackColor = true;
            this.Agregar.Click += new System.EventHandler(this.button1_Click);
            // 
            // numTripulantes
            // 
            this.numTripulantes.Location = new System.Drawing.Point(194, 143);
            this.numTripulantes.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numTripulantes.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numTripulantes.Name = "numTripulantes";
            this.numTripulantes.Size = new System.Drawing.Size(120, 20);
            this.numTripulantes.TabIndex = 13;
            this.numTripulantes.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nameMision
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.numTripulantes);
            this.Controls.Add(this.Agregar);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tripuAsignados);
            this.Controls.Add(this.tipemision);
            this.Controls.Add(this.dateLanzamiento);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.detallesMision);
            this.Controls.Add(this.tipoMision);
            this.Controls.Add(this.fechaLanzamiento);
            this.Controls.Add(this.nombreMision);
            this.Name = "nameMision";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.nameMision_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numTripulantes)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox nombreMision;
        private System.Windows.Forms.DateTimePicker fechaLanzamiento;
        private System.Windows.Forms.ComboBox tipoMision;
        private System.Windows.Forms.ListBox detallesMision;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label dateLanzamiento;
        private System.Windows.Forms.Label tipemision;
        private System.Windows.Forms.Label tripuAsignados;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button Agregar;
        private System.Windows.Forms.NumericUpDown numTripulantes;
    }
}

