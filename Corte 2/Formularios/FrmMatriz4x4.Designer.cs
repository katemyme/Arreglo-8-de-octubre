namespace Corte_2.Formularios
{
    partial class FrmMatriz4x4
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
            this.tbDato4x4 = new System.Windows.Forms.TextBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.lblMatriz = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(32, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Dato : ";
            // 
            // tbDato4x4
            // 
            this.tbDato4x4.Location = new System.Drawing.Point(35, 64);
            this.tbDato4x4.Name = "tbDato4x4";
            this.tbDato4x4.Size = new System.Drawing.Size(100, 22);
            this.tbDato4x4.TabIndex = 1;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(175, 62);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(75, 23);
            this.btnAgregar.TabIndex = 2;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            // 
            // lblMatriz
            // 
            this.lblMatriz.Location = new System.Drawing.Point(35, 105);
            this.lblMatriz.Name = "lblMatriz";
            this.lblMatriz.Size = new System.Drawing.Size(311, 244);
            this.lblMatriz.TabIndex = 3;
            this.lblMatriz.Text = "Matriz";
            this.lblMatriz.Click += new System.EventHandler(this.lblMatriz_Click);
            // 
            // FrmMatriz4x4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblMatriz);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.tbDato4x4);
            this.Controls.Add(this.label1);
            this.Name = "FrmMatriz4x4";
            this.Text = "FrmMatriz4x4";
            this.Load += new System.EventHandler(this.FrmMatriz4x4_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbDato4x4;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Label lblMatriz;
    }
}