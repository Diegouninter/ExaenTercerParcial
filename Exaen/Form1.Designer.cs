namespace Exaen
{
    partial class Botaciones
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
            this.dgvrepublicanos = new System.Windows.Forms.DataGridView();
            this.dgvdemocratas = new System.Windows.Forms.DataGridView();
            this.btncalcular = new System.Windows.Forms.Button();
            this.btnagregarR = new System.Windows.Forms.Button();
            this.btneliinarR = new System.Windows.Forms.Button();
            this.btnagregarD = new System.Windows.Forms.Button();
            this.btneliinarD = new System.Windows.Forms.Button();
            this.cbestados = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblResultado = new System.Windows.Forms.Label();
            this.pbRep = new System.Windows.Forms.PictureBox();
            this.pbDem = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvrepublicanos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvdemocratas)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDem)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvrepublicanos
            // 
            this.dgvrepublicanos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvrepublicanos.Location = new System.Drawing.Point(120, 327);
            this.dgvrepublicanos.Name = "dgvrepublicanos";
            this.dgvrepublicanos.RowHeadersWidth = 62;
            this.dgvrepublicanos.RowTemplate.Height = 28;
            this.dgvrepublicanos.Size = new System.Drawing.Size(346, 225);
            this.dgvrepublicanos.TabIndex = 0;
            // 
            // dgvdemocratas
            // 
            this.dgvdemocratas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvdemocratas.Location = new System.Drawing.Point(1003, 327);
            this.dgvdemocratas.Name = "dgvdemocratas";
            this.dgvdemocratas.RowHeadersWidth = 62;
            this.dgvdemocratas.RowTemplate.Height = 28;
            this.dgvdemocratas.Size = new System.Drawing.Size(346, 225);
            this.dgvdemocratas.TabIndex = 1;
            // 
            // btncalcular
            // 
            this.btncalcular.Location = new System.Drawing.Point(628, 243);
            this.btncalcular.Name = "btncalcular";
            this.btncalcular.Size = new System.Drawing.Size(192, 33);
            this.btncalcular.TabIndex = 2;
            this.btncalcular.Text = "Calclar";
            this.btncalcular.UseVisualStyleBackColor = true;
            this.btncalcular.Click += new System.EventHandler(this.btncalcular_Click);
            // 
            // btnagregarR
            // 
            this.btnagregarR.Location = new System.Drawing.Point(170, 616);
            this.btnagregarR.Name = "btnagregarR";
            this.btnagregarR.Size = new System.Drawing.Size(192, 33);
            this.btnagregarR.TabIndex = 3;
            this.btnagregarR.Text = "Agregar Republicanos";
            this.btnagregarR.UseVisualStyleBackColor = true;
            this.btnagregarR.Click += new System.EventHandler(this.btnagregarR_Click);
            // 
            // btneliinarR
            // 
            this.btneliinarR.Location = new System.Drawing.Point(170, 675);
            this.btneliinarR.Name = "btneliinarR";
            this.btneliinarR.Size = new System.Drawing.Size(192, 33);
            this.btneliinarR.TabIndex = 4;
            this.btneliinarR.Text = "Eliinar de Republicanos";
            this.btneliinarR.UseVisualStyleBackColor = true;
            this.btneliinarR.Click += new System.EventHandler(this.btneliinarR_Click);
            // 
            // btnagregarD
            // 
            this.btnagregarD.Location = new System.Drawing.Point(1067, 616);
            this.btnagregarD.Name = "btnagregarD";
            this.btnagregarD.Size = new System.Drawing.Size(192, 33);
            this.btnagregarD.TabIndex = 5;
            this.btnagregarD.Text = "Agregar Deocratas";
            this.btnagregarD.UseVisualStyleBackColor = true;
            this.btnagregarD.Click += new System.EventHandler(this.btnagregarD_Click);
            // 
            // btneliinarD
            // 
            this.btneliinarD.Location = new System.Drawing.Point(1067, 675);
            this.btneliinarD.Name = "btneliinarD";
            this.btneliinarD.Size = new System.Drawing.Size(192, 33);
            this.btneliinarD.TabIndex = 6;
            this.btneliinarD.Text = "Eliinar de Democratas";
            this.btneliinarD.UseVisualStyleBackColor = true;
            this.btneliinarD.Click += new System.EventHandler(this.btneliinarD_Click);
            // 
            // cbestados
            // 
            this.cbestados.FormattingEnabled = true;
            this.cbestados.Location = new System.Drawing.Point(628, 190);
            this.cbestados.Name = "cbestados";
            this.cbestados.Size = new System.Drawing.Size(192, 28);
            this.cbestados.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Red;
            this.label1.Location = new System.Drawing.Point(225, 294);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(106, 20);
            this.label1.TabIndex = 8;
            this.label1.Text = "Republicanos";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.label2.Location = new System.Drawing.Point(1115, 294);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 20);
            this.label2.TabIndex = 9;
            this.label2.Text = "Democratas";
            // 
            // lblResultado
            // 
            this.lblResultado.AutoSize = true;
            this.lblResultado.ForeColor = System.Drawing.Color.Black;
            this.lblResultado.Location = new System.Drawing.Point(646, 124);
            this.lblResultado.Name = "lblResultado";
            this.lblResultado.Size = new System.Drawing.Size(156, 20);
            this.lblResultado.TabIndex = 10;
            this.lblResultado.Text = "Aun no hay Ganador";
            // 
            // pbRep
            // 
            this.pbRep.Location = new System.Drawing.Point(120, 57);
            this.pbRep.Name = "pbRep";
            this.pbRep.Size = new System.Drawing.Size(346, 219);
            this.pbRep.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbRep.TabIndex = 11;
            this.pbRep.TabStop = false;
            // 
            // pbDem
            // 
            this.pbDem.Location = new System.Drawing.Point(1003, 57);
            this.pbDem.Name = "pbDem";
            this.pbDem.Size = new System.Drawing.Size(346, 219);
            this.pbDem.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbDem.TabIndex = 12;
            this.pbDem.TabStop = false;
            // 
            // Botaciones
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1467, 748);
            this.Controls.Add(this.pbDem);
            this.Controls.Add(this.pbRep);
            this.Controls.Add(this.lblResultado);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbestados);
            this.Controls.Add(this.btneliinarD);
            this.Controls.Add(this.btnagregarD);
            this.Controls.Add(this.btneliinarR);
            this.Controls.Add(this.btnagregarR);
            this.Controls.Add(this.btncalcular);
            this.Controls.Add(this.dgvdemocratas);
            this.Controls.Add(this.dgvrepublicanos);
            this.Name = "Botaciones";
            this.Text = "Botaciones";
            this.Load += new System.EventHandler(this.Botaciones_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvrepublicanos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvdemocratas)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbRep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbDem)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvrepublicanos;
        private System.Windows.Forms.DataGridView dgvdemocratas;
        private System.Windows.Forms.Button btncalcular;
        private System.Windows.Forms.Button btnagregarR;
        private System.Windows.Forms.Button btneliinarR;
        private System.Windows.Forms.Button btnagregarD;
        private System.Windows.Forms.Button btneliinarD;
        private System.Windows.Forms.ComboBox cbestados;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblResultado;
        private System.Windows.Forms.PictureBox pbRep;
        private System.Windows.Forms.PictureBox pbDem;
    }
}

