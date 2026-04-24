namespace BDServidor
{
    partial class Cliente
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
            rtbHistorial = new RichTextBox();
            txtNombre = new TextBox();
            txtIP = new TextBox();
            txtPuerto = new TextBox();
            txtMensaje = new TextBox();
            btnIniciar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnEnviar = new Button();
            label5 = new Label();
            SuspendLayout();
            // 
            // rtbHistorial
            // 
            rtbHistorial.Font = new Font("Nirmala Text", 12F);
            rtbHistorial.Location = new Point(12, 214);
            rtbHistorial.Name = "rtbHistorial";
            rtbHistorial.Size = new Size(739, 233);
            rtbHistorial.TabIndex = 0;
            rtbHistorial.Text = "";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Nirmala Text", 12F);
            txtNombre.Location = new Point(208, 69);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(276, 45);
            txtNombre.TabIndex = 1;
            // 
            // txtIP
            // 
            txtIP.Font = new Font("Nirmala Text", 12F);
            txtIP.Location = new Point(81, 153);
            txtIP.Name = "txtIP";
            txtIP.Size = new Size(191, 45);
            txtIP.TabIndex = 2;
            // 
            // txtPuerto
            // 
            txtPuerto.Font = new Font("Nirmala Text", 12F);
            txtPuerto.Location = new Point(424, 153);
            txtPuerto.Name = "txtPuerto";
            txtPuerto.Size = new Size(164, 45);
            txtPuerto.TabIndex = 3;
            // 
            // txtMensaje
            // 
            txtMensaje.Font = new Font("Nirmala Text", 12F);
            txtMensaje.Location = new Point(143, 484);
            txtMensaje.Name = "txtMensaje";
            txtMensaje.Size = new Size(474, 45);
            txtMensaje.TabIndex = 4;
            // 
            // btnIniciar
            // 
            btnIniciar.BackColor = Color.FromArgb(108, 99, 255);
            btnIniciar.FlatStyle = FlatStyle.Flat;
            btnIniciar.Font = new Font("Nirmala Text", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIniciar.Location = new Point(598, 59);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(119, 54);
            btnIniciar.TabIndex = 5;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = false;
            btnIniciar.Click += btnIniciar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Nirmala Text", 12F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(0, 212, 255);
            label1.Location = new Point(143, 116);
            label1.Name = "label1";
            label1.Size = new Size(30, 28);
            label1.TabIndex = 6;
            label1.Text = "IP";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Nirmala Text", 12F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(0, 212, 255);
            label2.Location = new Point(468, 116);
            label2.Name = "label2";
            label2.Size = new Size(76, 28);
            label2.TabIndex = 7;
            label2.Text = "Puerto";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Nirmala Text", 12F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(0, 212, 255);
            label3.Location = new Point(304, 38);
            label3.Name = "label3";
            label3.Size = new Size(89, 28);
            label3.TabIndex = 8;
            label3.Text = "Nombre";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Nirmala Text", 12F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(0, 212, 255);
            label4.Location = new Point(334, 450);
            label4.Name = "label4";
            label4.Size = new Size(91, 28);
            label4.TabIndex = 9;
            label4.Text = "Mensaje";
            // 
            // btnEnviar
            // 
            btnEnviar.BackColor = Color.FromArgb(0, 192, 0);
            btnEnviar.Font = new Font("Nirmala Text", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEnviar.Location = new Point(319, 549);
            btnEnviar.Name = "btnEnviar";
            btnEnviar.Size = new Size(117, 51);
            btnEnviar.TabIndex = 10;
            btnEnviar.Text = "Enviar";
            btnEnviar.UseVisualStyleBackColor = false;
            btnEnviar.Click += btnEnviar_Click_1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Nirmala Text", 12F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(0, 212, 255);
            label5.Location = new Point(304, 1);
            label5.Name = "label5";
            label5.Size = new Size(78, 28);
            label5.TabIndex = 11;
            label5.Text = "Cliente";
            // 
            // Cliente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 17, 23);
            ClientSize = new Size(763, 612);
            Controls.Add(label5);
            Controls.Add(btnEnviar);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnIniciar);
            Controls.Add(txtMensaje);
            Controls.Add(txtPuerto);
            Controls.Add(txtIP);
            Controls.Add(txtNombre);
            Controls.Add(rtbHistorial);
            Name = "Cliente";
            Text = "Cliente";
            FormClosed += Cliente_FormClosed;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtbHistorial;
        private TextBox txtNombre;
        private TextBox txtIP;
        private TextBox txtPuerto;
        private TextBox txtMensaje;
        private Button btnIniciar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnEnviar;
        private Label label5;
    }
}