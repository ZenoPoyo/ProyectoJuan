namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtCodigoBarras = new TextBox();
            dgvCarrito = new DataGridView();
            label1 = new Label();
            lblTotal = new Label();
            btnImprimir = new Button();
            btnEliminar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).BeginInit();
            SuspendLayout();
            // 
            // txtCodigoBarras
            // 
            txtCodigoBarras.Location = new Point(12, 32);
            txtCodigoBarras.Name = "txtCodigoBarras";
            txtCodigoBarras.Size = new Size(125, 27);
            txtCodigoBarras.TabIndex = 0;
            // 
            // dgvCarrito
            // 
            dgvCarrito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCarrito.Location = new Point(128, 205);
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.RowHeadersWidth = 51;
            dgvCarrito.Size = new Size(607, 194);
            dgvCarrito.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(196, 20);
            label1.TabIndex = 2;
            label1.Text = "Escanea o escribe el código:";
            label1.Click += label1_Click;
            // 
            // lblTotal
            // 
            lblTotal.Location = new Point(128, 182);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(196, 20);
            lblTotal.TabIndex = 3;
            lblTotal.Text = "Total: $ 0.00";
            // 
            // btnImprimir
            // 
            btnImprimir.Location = new Point(12, 65);
            btnImprimir.Name = "btnImprimir";
            btnImprimir.Size = new Size(117, 29);
            btnImprimir.TabIndex = 4;
            btnImprimir.Text = "Imprimir ticket";
            btnImprimir.UseVisualStyleBackColor = true;
            btnImprimir.Click += btnImprimir_Click_1;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(12, 409);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(142, 29);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar Producto";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnEliminar);
            Controls.Add(btnImprimir);
            Controls.Add(lblTotal);
            Controls.Add(label1);
            Controls.Add(dgvCarrito);
            Controls.Add(txtCodigoBarras);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCodigoBarras;
        private DataGridView dgvCarrito;
        private Label label1;
        private Label lblTotal;
        private Button btnImprimir;
        private Button btnEliminar;
    }
}
