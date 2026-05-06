namespace CronometroApp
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
            components = new System.ComponentModel.Container();
            lblTempo = new Label();
            btnIniciar = new Button();
            btnPausar = new Button();
            btnResetar = new Button();
            timer1 = new System.Windows.Forms.Timer(components);

            timer1.Interval = 100;
            timer1.Tick += timer1_Tick;

            SuspendLayout();
            SuspendLayout();
            // 
            // lblTempo
            // 
            lblTempo.AutoSize = true;
            lblTempo.Location = new Point(362, 106);
            lblTempo.Name = "lblTempo";
            lblTempo.Size = new Size(63, 20);
            lblTempo.TabIndex = 0;
            lblTempo.Text = "00:00:00";
            lblTempo.TextAlign = ContentAlignment.MiddleLeft;

            // 
            // btnIniciar
            // 
            btnIniciar.Location = new Point(108, 299);
            btnIniciar.Name = "btnIniciar";
            btnIniciar.Size = new Size(75, 23);
            btnIniciar.TabIndex = 1;
            btnIniciar.Text = "Iniciar";
            btnIniciar.UseVisualStyleBackColor = true;
            btnIniciar.Click += btnIniciar_Click; 
            // btnPausar
            // 
            btnPausar.Location = new Point(362, 299);
            btnPausar.Name = "btnPausar";
            btnPausar.Size = new Size(75, 23);
            btnPausar.TabIndex = 2;
            btnPausar.Text = "Pausar";
            btnPausar.UseVisualStyleBackColor = true;
            btnPausar.Click += btnPausar_Click;
            // 
            // btnResetar
            // 
            btnResetar.Location = new Point(586, 299);
            btnResetar.Name = "btnResetar";
            btnResetar.Size = new Size(75, 23);
            btnResetar.TabIndex = 3;
            btnResetar.Text = "Resetar";
            btnResetar.UseVisualStyleBackColor = true;
            btnResetar.Click += btnResetar_Click;

            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(btnResetar);
            Controls.Add(btnPausar);
            Controls.Add(btnIniciar);
            Controls.Add(lblTempo);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTempo;
        private Button btnIniciar;
        private Button btnPausar;
        private Button btnResetar;
        private System.Windows.Forms.Timer timer1;
    }
}
