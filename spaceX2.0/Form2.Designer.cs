namespace spaceX2._0
{
    partial class Form2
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
            this.nombreCompleto = new System.Windows.Forms.Label();
            this.fullName = new System.Windows.Forms.TextBox();
            this.informacionTripulantes = new System.Windows.Forms.ListBox();
            this.rolMision = new System.Windows.Forms.ComboBox();
            this.Age = new System.Windows.Forms.Label();
            this.Rol = new System.Windows.Forms.Label();
            this.Nacionalidadt = new System.Windows.Forms.Label();
            this.nacionalidad = new System.Windows.Forms.ComboBox();
            this.agregarTri = new System.Windows.Forms.Button();
            this.eliminarTri = new System.Windows.Forms.Button();
            this.terminar = new System.Windows.Forms.Button();
            this.edad = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.edad)).BeginInit();
            this.SuspendLayout();
            // 
            // nombreCompleto
            // 
            this.nombreCompleto.AutoSize = true;
            this.nombreCompleto.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.nombreCompleto.Location = new System.Drawing.Point(26, 31);
            this.nombreCompleto.Name = "nombreCompleto";
            this.nombreCompleto.Size = new System.Drawing.Size(91, 13);
            this.nombreCompleto.TabIndex = 0;
            this.nombreCompleto.Text = "Nombre Completo";
            this.nombreCompleto.Click += new System.EventHandler(this.label1_Click);
            // 
            // fullName
            // 
            this.fullName.Location = new System.Drawing.Point(29, 47);
            this.fullName.Name = "fullName";
            this.fullName.Size = new System.Drawing.Size(142, 20);
            this.fullName.TabIndex = 2;
            // 
            // informacionTripulantes
            // 
            this.informacionTripulantes.FormattingEnabled = true;
            this.informacionTripulantes.Location = new System.Drawing.Point(29, 174);
            this.informacionTripulantes.Name = "informacionTripulantes";
            this.informacionTripulantes.Size = new System.Drawing.Size(320, 95);
            this.informacionTripulantes.TabIndex = 5;
            // 
            // rolMision
            // 
            this.rolMision.FormattingEnabled = true;
            this.rolMision.Items.AddRange(new object[] {
            "Comandante",
            "Piloto",
            "Ingeniero",
            "Cientifíco",
            "Especialista en misión"});
            this.rolMision.Location = new System.Drawing.Point(228, 120);
            this.rolMision.Name = "rolMision";
            this.rolMision.Size = new System.Drawing.Size(121, 21);
            this.rolMision.TabIndex = 6;
            // 
            // Age
            // 
            this.Age.AutoSize = true;
            this.Age.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Age.Location = new System.Drawing.Point(225, 31);
            this.Age.Name = "Age";
            this.Age.Size = new System.Drawing.Size(32, 13);
            this.Age.TabIndex = 7;
            this.Age.Text = "Edad";
            // 
            // Rol
            // 
            this.Rol.AutoSize = true;
            this.Rol.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Rol.Location = new System.Drawing.Point(225, 89);
            this.Rol.Name = "Rol";
            this.Rol.Size = new System.Drawing.Size(81, 13);
            this.Rol.TabIndex = 8;
            this.Rol.Text = "Rol en la mision";
            // 
            // Nacionalidadt
            // 
            this.Nacionalidadt.AutoSize = true;
            this.Nacionalidadt.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.Nacionalidadt.Location = new System.Drawing.Point(26, 89);
            this.Nacionalidadt.Name = "Nacionalidadt";
            this.Nacionalidadt.Size = new System.Drawing.Size(69, 13);
            this.Nacionalidadt.TabIndex = 9;
            this.Nacionalidadt.Text = "Nacionalidad";
            // 
            // nacionalidad
            // 
            this.nacionalidad.FormattingEnabled = true;
            this.nacionalidad.Items.AddRange(new object[] {
            "Estados Unidos",
            "Rusia",
            "China",
            "España",
            "Francia",
            "Alemania",
            "Japón",
            "Canada",
            "Italia"});
            this.nacionalidad.Location = new System.Drawing.Point(29, 120);
            this.nacionalidad.Name = "nacionalidad";
            this.nacionalidad.Size = new System.Drawing.Size(121, 21);
            this.nacionalidad.TabIndex = 10;
            // 
            // agregarTri
            // 
            this.agregarTri.Location = new System.Drawing.Point(145, 145);
            this.agregarTri.Name = "agregarTri";
            this.agregarTri.Size = new System.Drawing.Size(75, 23);
            this.agregarTri.TabIndex = 11;
            this.agregarTri.Text = "Agregar";
            this.agregarTri.UseVisualStyleBackColor = true;
            // 
            // eliminarTri
            // 
            this.eliminarTri.Location = new System.Drawing.Point(39, 285);
            this.eliminarTri.Name = "eliminarTri";
            this.eliminarTri.Size = new System.Drawing.Size(75, 23);
            this.eliminarTri.TabIndex = 12;
            this.eliminarTri.Text = "Eliminar";
            this.eliminarTri.UseVisualStyleBackColor = true;
            this.eliminarTri.Click += new System.EventHandler(this.eliminarTri_Click_1);
            // 
            // terminar
            // 
            this.terminar.Location = new System.Drawing.Point(145, 285);
            this.terminar.Name = "terminar";
            this.terminar.Size = new System.Drawing.Size(75, 23);
            this.terminar.TabIndex = 13;
            this.terminar.Text = "Terminar";
            this.terminar.UseVisualStyleBackColor = true;
            // 
            // edad
            // 
            this.edad.Location = new System.Drawing.Point(228, 48);
            this.edad.Name = "edad";
            this.edad.Size = new System.Drawing.Size(120, 20);
            this.edad.TabIndex = 14;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.edad);
            this.Controls.Add(this.terminar);
            this.Controls.Add(this.eliminarTri);
            this.Controls.Add(this.agregarTri);
            this.Controls.Add(this.nacionalidad);
            this.Controls.Add(this.Nacionalidadt);
            this.Controls.Add(this.Rol);
            this.Controls.Add(this.Age);
            this.Controls.Add(this.rolMision);
            this.Controls.Add(this.informacionTripulantes);
            this.Controls.Add(this.fullName);
            this.Controls.Add(this.nombreCompleto);
            this.Name = "Form2";
            this.Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)(this.edad)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label nombreCompleto;
        private System.Windows.Forms.TextBox fullName;
        private System.Windows.Forms.ListBox informacionTripulantes;
        private System.Windows.Forms.ComboBox rolMision;
        private System.Windows.Forms.Label Age;
        private System.Windows.Forms.Label Rol;
        private System.Windows.Forms.Label Nacionalidadt;
        private System.Windows.Forms.ComboBox nacionalidad;
        private System.Windows.Forms.Button agregarTri;
        private System.Windows.Forms.Button eliminarTri;
        private System.Windows.Forms.Button terminar;
        private System.Windows.Forms.NumericUpDown edad;
    }
}