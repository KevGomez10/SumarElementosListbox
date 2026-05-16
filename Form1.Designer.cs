namespace SumarElementosListbox
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbxCondicion = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbtOnp = new System.Windows.Forms.RadioButton();
            this.rbtAfp = new System.Windows.Forms.RadioButton();
            this.textColaborador = new System.Windows.Forms.TextBox();
            this.textSueldo = new System.Windows.Forms.TextBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lsbColaboradores = new System.Windows.Forms.ListBox();
            this.lsbCondicion = new System.Windows.Forms.ListBox();
            this.lsbBasico = new System.Windows.Forms.ListBox();
            this.lsbDescuento = new System.Windows.Forms.ListBox();
            this.lsbS_Neto = new System.Windows.Forms.ListBox();
            this.label10 = new System.Windows.Forms.Label();
            this.lblPlanilla = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(170, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "REMUNERACIONES MAYO 2026";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "COLABORADOR:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 68);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(96, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "SUELDO BASICO:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 96);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "CONDICION:";
            // 
            // cbxCondicion
            // 
            this.cbxCondicion.FormattingEnabled = true;
            this.cbxCondicion.Location = new System.Drawing.Point(110, 96);
            this.cbxCondicion.Name = "cbxCondicion";
            this.cbxCondicion.Size = new System.Drawing.Size(128, 21);
            this.cbxCondicion.TabIndex = 4;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbtAfp);
            this.groupBox1.Controls.Add(this.rbtOnp);
            this.groupBox1.Location = new System.Drawing.Point(323, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(338, 117);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "SISTEMA DE PENSIONES";
            // 
            // rbtOnp
            // 
            this.rbtOnp.AutoSize = true;
            this.rbtOnp.Location = new System.Drawing.Point(24, 51);
            this.rbtOnp.Name = "rbtOnp";
            this.rbtOnp.Size = new System.Drawing.Size(77, 17);
            this.rbtOnp.TabIndex = 0;
            this.rbtOnp.TabStop = true;
            this.rbtOnp.Text = "ONP (13%)";
            this.rbtOnp.UseVisualStyleBackColor = true;
            // 
            // rbtAfp
            // 
            this.rbtAfp.AutoSize = true;
            this.rbtAfp.Location = new System.Drawing.Point(222, 51);
            this.rbtAfp.Name = "rbtAfp";
            this.rbtAfp.Size = new System.Drawing.Size(74, 17);
            this.rbtAfp.TabIndex = 1;
            this.rbtAfp.TabStop = true;
            this.rbtAfp.Text = "AFP (11%)";
            this.rbtAfp.UseVisualStyleBackColor = true;
            // 
            // textColaborador
            // 
            this.textColaborador.Location = new System.Drawing.Point(110, 43);
            this.textColaborador.Name = "textColaborador";
            this.textColaborador.Size = new System.Drawing.Size(128, 20);
            this.textColaborador.TabIndex = 6;
            // 
            // textSueldo
            // 
            this.textSueldo.Location = new System.Drawing.Point(110, 69);
            this.textSueldo.Name = "textSueldo";
            this.textSueldo.Size = new System.Drawing.Size(128, 20);
            this.textSueldo.TabIndex = 7;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(204, 176);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 23);
            this.btnAgregar.TabIndex = 8;
            this.btnAgregar.Text = "AGREGAR";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // btnQuitar
            // 
            this.btnQuitar.Location = new System.Drawing.Point(323, 176);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(159, 23);
            this.btnQuitar.TabIndex = 9;
            this.btnQuitar.Text = "QUITAR DE PLANILLA";
            this.btnQuitar.UseVisualStyleBackColor = true;
            this.btnQuitar.Click += new System.EventHandler(this.btnQuitar_Click);
            // 
            // btnCerrar
            // 
            this.btnCerrar.Location = new System.Drawing.Point(519, 176);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 23);
            this.btnCerrar.TabIndex = 10;
            this.btnCerrar.Text = "CERRAR";
            this.btnCerrar.UseVisualStyleBackColor = true;
            this.btnCerrar.Click += new System.EventHandler(this.btnCerrar_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(48, 232);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(103, 13);
            this.label5.TabIndex = 11;
            this.label5.Text = "COLABORADORES";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(233, 232);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "CONDICION";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(360, 232);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(93, 13);
            this.label7.TabIndex = 13;
            this.label7.Text = "SUELDO BASICO";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(516, 232);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(74, 13);
            this.label8.TabIndex = 14;
            this.label8.Text = "DESCUENTO";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(655, 232);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(84, 13);
            this.label9.TabIndex = 15;
            this.label9.Text = "SUELDO NETO";
            this.label9.Click += new System.EventHandler(this.label9_Click);
            // 
            // lsbColaboradores
            // 
            this.lsbColaboradores.FormattingEnabled = true;
            this.lsbColaboradores.Location = new System.Drawing.Point(42, 248);
            this.lsbColaboradores.Name = "lsbColaboradores";
            this.lsbColaboradores.Size = new System.Drawing.Size(120, 147);
            this.lsbColaboradores.TabIndex = 16;
            // 
            // lsbCondicion
            // 
            this.lsbCondicion.FormattingEnabled = true;
            this.lsbCondicion.Location = new System.Drawing.Point(204, 248);
            this.lsbCondicion.Name = "lsbCondicion";
            this.lsbCondicion.Size = new System.Drawing.Size(120, 147);
            this.lsbCondicion.TabIndex = 17;
            // 
            // lsbBasico
            // 
            this.lsbBasico.FormattingEnabled = true;
            this.lsbBasico.Location = new System.Drawing.Point(347, 248);
            this.lsbBasico.Name = "lsbBasico";
            this.lsbBasico.Size = new System.Drawing.Size(120, 147);
            this.lsbBasico.TabIndex = 18;
            // 
            // lsbDescuento
            // 
            this.lsbDescuento.FormattingEnabled = true;
            this.lsbDescuento.Location = new System.Drawing.Point(496, 248);
            this.lsbDescuento.Name = "lsbDescuento";
            this.lsbDescuento.Size = new System.Drawing.Size(120, 147);
            this.lsbDescuento.TabIndex = 19;
            // 
            // lsbS_Neto
            // 
            this.lsbS_Neto.FormattingEnabled = true;
            this.lsbS_Neto.Location = new System.Drawing.Point(640, 248);
            this.lsbS_Neto.Name = "lsbS_Neto";
            this.lsbS_Neto.Size = new System.Drawing.Size(120, 147);
            this.lsbS_Neto.TabIndex = 20;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(518, 428);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(113, 13);
            this.label10.TabIndex = 21;
            this.label10.Text = "TOTAL DE PLANILLA";
            // 
            // lblPlanilla
            // 
            this.lblPlanilla.AutoSize = true;
            this.lblPlanilla.Location = new System.Drawing.Point(637, 428);
            this.lblPlanilla.Name = "lblPlanilla";
            this.lblPlanilla.Size = new System.Drawing.Size(25, 13);
            this.lblPlanilla.TabIndex = 22;
            this.lblPlanilla.Text = "111";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblPlanilla);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.lsbS_Neto);
            this.Controls.Add(this.lsbDescuento);
            this.Controls.Add(this.lsbBasico);
            this.Controls.Add(this.lsbCondicion);
            this.Controls.Add(this.lsbColaboradores);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnQuitar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.textSueldo);
            this.Controls.Add(this.textColaborador);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cbxCondicion);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.Text = "Formulario Remuneraciones";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbxCondicion;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbtAfp;
        private System.Windows.Forms.RadioButton rbtOnp;
        private System.Windows.Forms.TextBox textColaborador;
        private System.Windows.Forms.TextBox textSueldo;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ListBox lsbColaboradores;
        private System.Windows.Forms.ListBox lsbCondicion;
        private System.Windows.Forms.ListBox lsbBasico;
        private System.Windows.Forms.ListBox lsbDescuento;
        private System.Windows.Forms.ListBox lsbS_Neto;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblPlanilla;
    }
}

