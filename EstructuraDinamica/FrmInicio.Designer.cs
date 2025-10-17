namespace EstructuraDinamica
{
    partial class FrmInicio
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
            this.btnPilas = new System.Windows.Forms.Button();
            this.btnPila2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnPilas
            // 
            this.btnPilas.Location = new System.Drawing.Point(38, 41);
            this.btnPilas.Name = "btnPilas";
            this.btnPilas.Size = new System.Drawing.Size(97, 52);
            this.btnPilas.TabIndex = 0;
            this.btnPilas.Text = "Pilas";
            this.btnPilas.UseVisualStyleBackColor = true;
            this.btnPilas.Click += new System.EventHandler(this.btnPilas_Click);
            // 
            // btnPila2
            // 
            this.btnPila2.Location = new System.Drawing.Point(38, 114);
            this.btnPila2.Name = "btnPila2";
            this.btnPila2.Size = new System.Drawing.Size(109, 122);
            this.btnPila2.TabIndex = 1;
            this.btnPila2.Text = "pila2";
            this.btnPila2.UseVisualStyleBackColor = true;
            this.btnPila2.Click += new System.EventHandler(this.btnPila2_Click);
            // 
            // FrmInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(431, 450);
            this.Controls.Add(this.btnPila2);
            this.Controls.Add(this.btnPilas);
            this.MaximizeBox = false;
            this.Name = "FrmInicio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Estructuras dinámicas";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnPilas;
        private System.Windows.Forms.Button btnPila2;
    }
}

