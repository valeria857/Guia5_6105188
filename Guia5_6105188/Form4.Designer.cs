namespace Guia5_6105188
{
    partial class Form4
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
            this.txtLibro = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAño = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtGenero = new System.Windows.Forms.TextBox();
            this.btnVolverL = new System.Windows.Forms.Button();
            this.btnLimpiarL = new System.Windows.Forms.Button();
            this.btnIngresarL = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(26, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(82, 24);
            this.label1.TabIndex = 3;
            this.label1.Text = "LIBROS";
            // 
            // txtLibro
            // 
            this.txtLibro.Location = new System.Drawing.Point(103, 63);
            this.txtLibro.Name = "txtLibro";
            this.txtLibro.Size = new System.Drawing.Size(269, 20);
            this.txtLibro.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 66);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Nombre Libro";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(27, 106);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(98, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Año de publicación";
            // 
            // txtAño
            // 
            this.txtAño.Location = new System.Drawing.Point(131, 99);
            this.txtAño.Name = "txtAño";
            this.txtAño.Size = new System.Drawing.Size(59, 20);
            this.txtAño.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(217, 106);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 13);
            this.label4.TabIndex = 9;
            this.label4.Text = "Genero";
            // 
            // txtGenero
            // 
            this.txtGenero.Location = new System.Drawing.Point(266, 99);
            this.txtGenero.Name = "txtGenero";
            this.txtGenero.Size = new System.Drawing.Size(106, 20);
            this.txtGenero.TabIndex = 10;
            // 
            // btnVolverL
            // 
            this.btnVolverL.Location = new System.Drawing.Point(297, 146);
            this.btnVolverL.Name = "btnVolverL";
            this.btnVolverL.Size = new System.Drawing.Size(75, 23);
            this.btnVolverL.TabIndex = 14;
            this.btnVolverL.Text = "Volver";
            this.btnVolverL.UseVisualStyleBackColor = true;
            this.btnVolverL.Click += new System.EventHandler(this.btnVolverL_Click);
            // 
            // btnLimpiarL
            // 
            this.btnLimpiarL.Location = new System.Drawing.Point(93, 146);
            this.btnLimpiarL.Name = "btnLimpiarL";
            this.btnLimpiarL.Size = new System.Drawing.Size(75, 23);
            this.btnLimpiarL.TabIndex = 13;
            this.btnLimpiarL.Text = "Limpiar";
            this.btnLimpiarL.UseVisualStyleBackColor = true;
            this.btnLimpiarL.Click += new System.EventHandler(this.btnLimpiarL_Click);
            // 
            // btnIngresarL
            // 
            this.btnIngresarL.Location = new System.Drawing.Point(12, 146);
            this.btnIngresarL.Name = "btnIngresarL";
            this.btnIngresarL.Size = new System.Drawing.Size(75, 23);
            this.btnIngresarL.TabIndex = 12;
            this.btnIngresarL.Text = "Ingresar";
            this.btnIngresarL.UseVisualStyleBackColor = true;
            this.btnIngresarL.Click += new System.EventHandler(this.btnIngresarL_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(174, 146);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(75, 23);
            this.btnEliminar.TabIndex = 15;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(393, 184);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnVolverL);
            this.Controls.Add(this.btnLimpiarL);
            this.Controls.Add(this.btnIngresarL);
            this.Controls.Add(this.txtGenero);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtAño);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtLibro);
            this.Controls.Add(this.label1);
            this.Name = "Form4";
            this.Text = "Form4";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtLibro;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAño;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtGenero;
        private System.Windows.Forms.Button btnVolverL;
        private System.Windows.Forms.Button btnLimpiarL;
        private System.Windows.Forms.Button btnIngresarL;
        private System.Windows.Forms.Button btnEliminar;
    }
}