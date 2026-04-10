namespace proyectoRar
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
            btnSeleccionar = new Button();
            lstArchivos = new ListBox();
            lblRutaDestino = new Label();
            txtDestino = new TextBox();
            btnCompremir = new Button();
            SuspendLayout();
            // 
            // btnSeleccionar
            // 
            btnSeleccionar.BackgroundImageLayout = ImageLayout.Center;
            btnSeleccionar.Location = new Point(0, 0);
            btnSeleccionar.Name = "btnSeleccionar";
            btnSeleccionar.Size = new Size(75, 23);
            btnSeleccionar.TabIndex = 0;
            btnSeleccionar.Text = "Selecionar Archivo/carpeta \r\n";
            btnSeleccionar.UseVisualStyleBackColor = true;
            btnSeleccionar.Click += button1_Click;
            // 
            // lstArchivos
            // 
            lstArchivos.Anchor = AnchorStyles.Bottom;
            lstArchivos.FormattingEnabled = true;
            lstArchivos.Location = new Point(0, 29);
            lstArchivos.Name = "lstArchivos";
            lstArchivos.Size = new Size(237, 94);
            lstArchivos.TabIndex = 1;
            // 
            // lblRutaDestino
            // 
            lblRutaDestino.AutoSize = true;
            lblRutaDestino.Location = new Point(0, 210);
            lblRutaDestino.Name = "lblRutaDestino";
            lblRutaDestino.Size = new Size(92, 15);
            lblRutaDestino.TabIndex = 2;
            lblRutaDestino.Text = "ruta de destino: ";
            lblRutaDestino.Click += label1_Click;
            // 
            // txtDestino
            // 
            txtDestino.Location = new Point(88, 207);
            txtDestino.Name = "txtDestino";
            txtDestino.Size = new Size(100, 23);
            txtDestino.TabIndex = 3;
            txtDestino.Text = "\"cambiar\"";
            // 
            // btnCompremir
            // 
            btnCompremir.Enabled = false;
            btnCompremir.Location = new Point(0, 409);
            btnCompremir.Name = "btnCompremir";
            btnCompremir.Size = new Size(114, 47);
            btnCompremir.TabIndex = 4;
            btnCompremir.Text = "Comprimir(.zip)";
            btnCompremir.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCompremir);
            Controls.Add(txtDestino);
            Controls.Add(lblRutaDestino);
            Controls.Add(lstArchivos);
            Controls.Add(btnSeleccionar);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSeleccionar;
        private ListBox lstArchivos;
        private Label lblRutaDestino;
        private TextBox txtDestino;
        private Button btnCompremir;
    }
}
