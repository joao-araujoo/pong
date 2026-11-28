namespace Pong
{
    public partial class FormularioPrincipal : Form
    {
        private Jogo jogo;
        private Thread threadDoJogo;
        private bool executando = true;

        public FormularioPrincipal()
        {
            InitializeComponent();
        }

        private void FormularioPrincipal_Load(object sender, EventArgs e)
        {
            Raquete raqueteEsquerda = new Raquete(raquete1.Left, raquete1.Top, raquete1.Width, raquete1.Height);
            Raquete raqueteDireita = new Raquete(raquete2.Left, raquete2.Top, raquete2.Width, raquete2.Height);
            Bola novaBola = new Bola(bola.Left, bola.Top, bola.Width);

            jogo = new Jogo(areaJogo.Width, areaJogo.Height, raqueteEsquerda, raqueteDireita, novaBola);
        }

        private void botaoIniciar_Click(object sender, EventArgs e)
        {
            jogo.Iniciar();

            if (threadDoJogo == null)
            {
                threadDoJogo = new Thread(() =>
                {
                    while (executando)
                    {
                        if (jogo.Estado == EstadoJogo.EmAndamento)
                        {
                            jogo.Atualizar();
                            BeginInvoke(new Action(() => AtualizarTela()));
                        }

                        Thread.Sleep(15);
                    }
                });

                threadDoJogo.Start();
            }

            AtualizarTela();
        }

        private void botaoPausar_Click(object sender, EventArgs e)
        {
            if (jogo.Estado == EstadoJogo.EmAndamento)
            {
                jogo.Pausar();
            }
            else if (jogo.Estado == EstadoJogo.Pausado)
            {
                jogo.Continuar();
            }

            AtualizarTela();
        }

        private void botaoReiniciar_Click(object sender, EventArgs e)
        {
            jogo.Reiniciar();
            AtualizarTela();
        }

        private void AtualizarTela()
        {
            bola.Location = new Point(jogo.Bola.X, jogo.Bola.Y);
            raquete1.Location = new Point(jogo.Jogador1.Raquete.X, jogo.Jogador1.Raquete.Y);
            raquete2.Location = new Point(jogo.Jogador2.Raquete.X, jogo.Jogador2.Raquete.Y);
            lblPlacar.Text = jogo.Jogador1.Nome + "   " + jogo.Jogador1.Pontos + " x " + jogo.Jogador2.Pontos + "   " + jogo.Jogador2.Nome;

            botaoIniciar.Enabled = (jogo.Estado == EstadoJogo.Parado);
            botaoPausar.Enabled = (jogo.Estado == EstadoJogo.EmAndamento || jogo.Estado == EstadoJogo.Pausado);

            if (jogo.Estado == EstadoJogo.Pausado)
            {
                botaoPausar.Text = "Continuar";
                lblMensagem.Text = "Pausado";
                lblMensagem.Visible = true;
            }
            else if (jogo.Estado == EstadoJogo.Encerrado)
            {
                botaoPausar.Text = "Pausar";
                lblMensagem.Text = jogo.Vencedor.Nome + " venceu!";
                lblMensagem.Visible = true;
            }
            else
            {
                botaoPausar.Text = "Pausar";
                lblMensagem.Visible = false;
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.W)
            {
                jogo.Jogador1.Raquete.ComecarASubir();
                return true;
            }

            if (keyData == Keys.S)
            {
                jogo.Jogador1.Raquete.ComecarADescer();
                return true;
            }

            if (keyData == Keys.Up)
            {
                jogo.Jogador2.Raquete.ComecarASubir();
                return true;
            }

            if (keyData == Keys.Down)
            {
                jogo.Jogador2.Raquete.ComecarADescer();
                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void FormularioPrincipal_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.W)
            {
                jogo.Jogador1.Raquete.PararDeSubir();
            }

            if (e.KeyCode == Keys.S)
            {
                jogo.Jogador1.Raquete.PararDeDescer();
            }

            if (e.KeyCode == Keys.Up)
            {
                jogo.Jogador2.Raquete.PararDeSubir();
            }

            if (e.KeyCode == Keys.Down)
            {
                jogo.Jogador2.Raquete.PararDeDescer();
            }
        }

        private void FormularioPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            executando = false;

            if (threadDoJogo != null)
            {
                threadDoJogo.Join();
            }
        }
    }
}
