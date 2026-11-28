namespace Pong
{
    partial class FormularioPrincipal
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
            painelControles = new Panel();
            botaoIniciar = new Button();
            botaoPausar = new Button();
            botaoReiniciar = new Button();
            lblPlacar = new Label();
            areaJogo = new Panel();
            linhaCentral = new PictureBox();
            raquete1 = new PictureBox();
            raquete2 = new PictureBox();
            bola = new PictureBox();
            lblMensagem = new Label();
            painelControles.SuspendLayout();
            areaJogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)linhaCentral).BeginInit();
            ((System.ComponentModel.ISupportInitialize)raquete1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)raquete2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bola).BeginInit();
            SuspendLayout();
            // 
            // painelControles
            // 
            painelControles.BackColor = Color.FromArgb(30, 30, 30);
            painelControles.Controls.Add(lblPlacar);
            painelControles.Controls.Add(botaoReiniciar);
            painelControles.Controls.Add(botaoPausar);
            painelControles.Controls.Add(botaoIniciar);
            painelControles.Dock = DockStyle.Top;
            painelControles.Location = new Point(0, 0);
            painelControles.Name = "painelControles";
            painelControles.Size = new Size(800, 56);
            painelControles.TabIndex = 0;
            // 
            // botaoIniciar
            // 
            botaoIniciar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            botaoIniciar.Location = new Point(12, 12);
            botaoIniciar.Name = "botaoIniciar";
            botaoIniciar.Size = new Size(110, 32);
            botaoIniciar.TabIndex = 0;
            botaoIniciar.TabStop = false;
            botaoIniciar.Text = "Iniciar";
            botaoIniciar.UseVisualStyleBackColor = true;
            botaoIniciar.Click += botaoIniciar_Click;
            // 
            // botaoPausar
            // 
            botaoPausar.Enabled = false;
            botaoPausar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            botaoPausar.Location = new Point(130, 12);
            botaoPausar.Name = "botaoPausar";
            botaoPausar.Size = new Size(110, 32);
            botaoPausar.TabIndex = 1;
            botaoPausar.TabStop = false;
            botaoPausar.Text = "Pausar";
            botaoPausar.UseVisualStyleBackColor = true;
            botaoPausar.Click += botaoPausar_Click;
            // 
            // botaoReiniciar
            // 
            botaoReiniciar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            botaoReiniciar.Location = new Point(248, 12);
            botaoReiniciar.Name = "botaoReiniciar";
            botaoReiniciar.Size = new Size(110, 32);
            botaoReiniciar.TabIndex = 2;
            botaoReiniciar.TabStop = false;
            botaoReiniciar.Text = "Reiniciar";
            botaoReiniciar.UseVisualStyleBackColor = true;
            botaoReiniciar.Click += botaoReiniciar_Click;
            // 
            // lblPlacar
            // 
            lblPlacar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPlacar.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblPlacar.ForeColor = Color.White;
            lblPlacar.Location = new Point(400, 12);
            lblPlacar.Name = "lblPlacar";
            lblPlacar.Size = new Size(388, 32);
            lblPlacar.TabIndex = 3;
            lblPlacar.Text = "Jogador 1   0 x 0   Jogador 2";
            lblPlacar.TextAlign = ContentAlignment.MiddleRight;
            // 
            // areaJogo
            // 
            areaJogo.BackColor = Color.Black;
            areaJogo.Controls.Add(lblMensagem);
            areaJogo.Controls.Add(bola);
            areaJogo.Controls.Add(raquete2);
            areaJogo.Controls.Add(raquete1);
            areaJogo.Controls.Add(linhaCentral);
            areaJogo.Dock = DockStyle.Fill;
            areaJogo.Location = new Point(0, 56);
            areaJogo.Name = "areaJogo";
            areaJogo.Size = new Size(800, 500);
            areaJogo.TabIndex = 1;
            // 
            // linhaCentral
            // 
            linhaCentral.BackColor = Color.FromArgb(70, 70, 70);
            linhaCentral.Location = new Point(398, 0);
            linhaCentral.Name = "linhaCentral";
            linhaCentral.Size = new Size(4, 500);
            linhaCentral.TabIndex = 0;
            linhaCentral.TabStop = false;
            // 
            // raquete1
            // 
            raquete1.BackColor = Color.White;
            raquete1.Location = new Point(25, 205);
            raquete1.Name = "raquete1";
            raquete1.Size = new Size(15, 90);
            raquete1.TabIndex = 1;
            raquete1.TabStop = false;
            // 
            // raquete2
            // 
            raquete2.BackColor = Color.White;
            raquete2.Location = new Point(760, 205);
            raquete2.Name = "raquete2";
            raquete2.Size = new Size(15, 90);
            raquete2.TabIndex = 2;
            raquete2.TabStop = false;
            // 
            // bola
            // 
            bola.BackColor = Color.White;
            bola.Location = new Point(393, 243);
            bola.Name = "bola";
            bola.Size = new Size(15, 15);
            bola.TabIndex = 3;
            bola.TabStop = false;
            // 
            // lblMensagem
            // 
            lblMensagem.BackColor = Color.FromArgb(50, 50, 50);
            lblMensagem.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblMensagem.ForeColor = Color.White;
            lblMensagem.Location = new Point(220, 220);
            lblMensagem.Name = "lblMensagem";
            lblMensagem.Size = new Size(360, 60);
            lblMensagem.TabIndex = 4;
            lblMensagem.Text = "Pausado";
            lblMensagem.TextAlign = ContentAlignment.MiddleCenter;
            lblMensagem.Visible = false;
            // 
            // FormularioPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 556);
            Controls.Add(areaJogo);
            Controls.Add(painelControles);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            KeyPreview = true;
            MaximizeBox = false;
            Name = "FormularioPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Pong";
            FormClosing += FormularioPrincipal_FormClosing;
            Load += FormularioPrincipal_Load;
            KeyUp += FormularioPrincipal_KeyUp;
            painelControles.ResumeLayout(false);
            areaJogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)linhaCentral).EndInit();
            ((System.ComponentModel.ISupportInitialize)raquete1).EndInit();
            ((System.ComponentModel.ISupportInitialize)raquete2).EndInit();
            ((System.ComponentModel.ISupportInitialize)bola).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel painelControles;
        private Button botaoIniciar;
        private Button botaoPausar;
        private Button botaoReiniciar;
        private Label lblPlacar;
        private Panel areaJogo;
        private PictureBox linhaCentral;
        private PictureBox raquete1;
        private PictureBox raquete2;
        private PictureBox bola;
        private Label lblMensagem;
    }
}
