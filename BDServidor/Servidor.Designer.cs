namespace BDServidor
{
    partial class Servidor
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
            label1 = new Label();
            rtbHistorial = new RichTextBox();
            txtPuerto = new TextBox();
            btnIniciar = new Button();
            label2 = new Label();
            txtMensaje = new TextBox();
            btnEnviar = new Button();
            label3 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Nirmala Text", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 212, 255);
            label1.Location = new Point(177, 69);
            label1.Name = "label1";
            label1.Size = new Size(76, 28);
            label1.TabIndex = 0;
            label1.Text = "Puerto";
            // 
            // rtbHistorial
            // 
            rtbHistorial.Font = new Font("Nirmala Text", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtbHistorial.Location = new Point(25, 125);
            rtbHistorial.Name = "rtbHistorial";
            rtbHistorial.Size = new Size(753, 279);
            rtbHistorial.TabIndex = 1;
            rtbHistorial.Text = "";
            // 
            // txtPuerto
            // 
            txtPuerto.Font = new Font("Nirmala Text", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtPuerto.ForeColor = Color.FromArgb(28, 31, 46);
            txtPuerto.Location = new Point(282, 61);
            txtPuerto.Name = "txtPuerto";
            txtPuerto.Size = new Size(139, 45);
            txtPuerto.TabIndex = 2;
            // 
            // btnIniciar
            // 
            btnIniciar.BackColor = Color.FromArgb(108, 98, 255);
            btnIniciar.Font = new Font("Nirmala Text", 12F, FontStyle.Bold);
            btnIniciar.Location = new Point(549, 51);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(128, 55);
            btnIniciar.TabIndex = 3;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Nirmala Text", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(0, 212, 255);
            label2.Location = new Point(51, 419);
            label2.Name = "label2";
            label2.Size = new Size(91, 28);
            label2.TabIndex = 4;
            label2.Text = "Mensaje";
            // 
            // txtMensaje
            // 
            txtMensaje.Font = new Font("Nirmala Text", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtMensaje.ForeColor = Color.FromArgb(28, 31, 46);
            txtMensaje.Location = new Point(150, 419);
            txtMensaje.Name = "txtMensaje";
            txtMensaje.Size = new Size(332, 45);
            txtMensaje.TabIndex = 5;
            // 
            // btnEnviar
            // 
            btnEnviar.BackColor = Color.FromArgb(0, 192, 0);
            btnEnviar.Font = new Font("Nirmala Text", 12F, FontStyle.Bold);
            btnEnviar.Location = new Point(526, 410);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(128, 54);
            btnEnviar.TabIndex = 6;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = false;
            btnEnviar.Click += btnEnviar_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Nirmala Text", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(0, 212, 255);
            label3.Location = new Point(352, 9);
            label3.Name = "label3";
            label3.Size = new Size(92, 28);
            label3.TabIndex = 7;
            label3.Text = "Servidor";
            // 
            // Servidor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 17, 23);
            ClientSize = new Size(800, 507);
            Controls.Add(label3);
            Controls.Add(btnEnviar);
            Controls.Add(txtMensaje);
            Controls.Add(label2);
            Controls.Add(btnIniciar);
            Controls.Add(txtPuerto);
            Controls.Add(rtbHistorial);
            Controls.Add(label1);
            Name = "Servidor";
            Text = "Servidor";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private RichTextBox rtbHistorial;
        private TextBox txtPuerto;
        private Button btnIniciar;
        private Label label2;
        private TextBox txtMensaje;
        private Button btnEnviar;
        private Label label3;
    }
}