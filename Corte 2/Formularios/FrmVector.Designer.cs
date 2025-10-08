namespace Corte_2
{
    partial class FrmVector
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.tbNotas = new System.Windows.Forms.TextBox();
            this.lblmsn = new System.Windows.Forms.Label();
            this.btnagregar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(96, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(278, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Leer10 notas y obtener los 3 primeros lugares";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(99, 62);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(36, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nota";
            // 
            // tbNotas
            // 
            this.tbNotas.Location = new System.Drawing.Point(186, 62);
            this.tbNotas.Name = "tbNotas";
            this.tbNotas.Size = new System.Drawing.Size(100, 22);
            this.tbNotas.TabIndex = 2;
            // 
            // lblmsn
            // 
            this.lblmsn.AutoSize = true;
            this.lblmsn.Location = new System.Drawing.Point(99, 119);
            this.lblmsn.Name = "lblmsn";
            this.lblmsn.Size = new System.Drawing.Size(100, 16);
            this.lblmsn.TabIndex = 3;
            this.lblmsn.Text = "Primero 3 notas";
            // 
            // btnagregar
            // 
            this.btnagregar.Location = new System.Drawing.Point(341, 59);
            this.btnagregar.Name = "btnagregar";
            this.btnagregar.Size = new System.Drawing.Size(75, 23);
            this.btnagregar.TabIndex = 4;
            this.btnagregar.Text = "Agregar";
            this.btnagregar.UseVisualStyleBackColor = true;
            this.btnagregar.Click += new System.EventHandler(this.btnagregar_Click);
            // 
            // FrmVector
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(494, 656);
            this.Controls.Add(this.btnagregar);
            this.Controls.Add(this.lblmsn);
            this.Controls.Add(this.tbNotas);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FrmVector";
            this.Text = "Vector";
            this.Load += new System.EventHandler(this.FrmVector_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbNotas;
        private System.Windows.Forms.Label lblmsn;
        private System.Windows.Forms.Button btnagregar;
    }
}