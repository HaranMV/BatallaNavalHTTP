namespace BatallaNaval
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
            txtPuerto = new TextBox();
            btnIniciar = new Button();
            btnDetener = new Button();
            lstLog = new ListBox();
            lblEstado = new Label();
            SuspendLayout();
            // 
            // txtPuerto
            // 
            txtPuerto.Location = new Point(12, 26);
            txtPuerto.Name = "txtPuerto";
            txtPuerto.ReadOnly = true;
            txtPuerto.Size = new Size(100, 23);
            txtPuerto.TabIndex = 0;
            txtPuerto.Text = "8080";
            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(155, 17);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(87, 48);
            btnIniciar.TabIndex = 1;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // btnDetener
            // 
            btnDetener.Location = new Point(288, 17);
            btnDetener.Name = "btnDetener";
            btnDetener.Size = new Size(90, 48);
            btnDetener.TabIndex = 2;
            btnDetener.Text = "Detener";
            btnDetener.UseVisualStyleBackColor = true;
            btnDetener.Click += btnDetener_Click;
            // 
            // lstLog
            // 
            lstLog.FormattingEnabled = true;
            lstLog.Location = new Point(12, 91);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(782, 304);
            lstLog.TabIndex = 4;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.ForeColor = Color.Red;
            lblEstado.Location = new Point(423, 34);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(100, 15);
            lblEstado.TabIndex = 3;
            lblEstado.Text = "Servidor detenido";
            lblEstado.Click += lblEstado_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(806, 450);
            Controls.Add(lstLog);
            Controls.Add(lblEstado);
            Controls.Add(btnDetener);
            Controls.Add(btnIniciar);
            Controls.Add(txtPuerto);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPuerto;
        private Button btnIniciar;
        private Button btnDetener;
        private ListBox lstLog;
        private Label lblEstado;
    }
}
