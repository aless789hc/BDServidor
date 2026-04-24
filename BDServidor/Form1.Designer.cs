namespace BDServidor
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
            button1 = new Button();
            btnCliente = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            button1.BackColor = Color.FromArgb(108, 99, 255);
            button1.Font = new Font("Nirmala Text", 12F, FontStyle.Bold);
            button1.Location = new Point(54, 141);
            button1.Name = "button1";
            button1.Size = new Size(146, 51);
            button1.TabIndex = 0;
            button1.Text = "Servidor\r\n  ";
            button1.TextAlign = ContentAlignment.BottomCenter;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btnCliente
            // 
            btnCliente.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            btnCliente.BackColor = Color.FromArgb(28, 31, 46);
            btnCliente.FlatStyle = FlatStyle.Flat;
            btnCliente.Font = new Font("Nirmala Text", 12F, FontStyle.Bold);
            btnCliente.ForeColor = Color.DarkTurquoise;
            btnCliente.ImageAlign = ContentAlignment.BottomCenter;
            btnCliente.Location = new Point(345, 141);
            btnCliente.Name = "btnCliente";
            btnCliente.Size = new Size(152, 51);
            btnCliente.TabIndex = 1;
            btnCliente.Text = "Cliente \r\n ";
            btnCliente.TextAlign = ContentAlignment.BottomCenter;
            btnCliente.UseVisualStyleBackColor = false;
            btnCliente.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Nirmala UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(221, 48);
            label1.Name = "label1";
            label1.Size = new Size(92, 46);
            label1.TabIndex = 2;
            label1.Text = "Chat";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(153, 94);
            label2.Name = "label2";
            label2.Size = new Size(225, 20);
            label2.TabIndex = 3;
            label2.Text = "____________________________________";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 17, 23);
            ClientSize = new Size(549, 246);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCliente);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Menu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button btnCliente;
        private Label label1;
        private Label label2;
    }
}
