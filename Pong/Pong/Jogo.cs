namespace Pong
{
    public enum EstadoJogo
    {
        Parado,
        EmAndamento,
        Pausado,
        Encerrado
    }

    public class Jogo
    {
        private object trava = new object();

        public Jogo(int larguraArea, int alturaArea, Raquete raqueteEsquerda, Raquete raqueteDireita, Bola bola)
        {
            LarguraArea = larguraArea;
            AlturaArea = alturaArea;
            Jogador1 = new Jogador("Jogador 1", raqueteEsquerda);
            Jogador2 = new Jogador("Jogador 2", raqueteDireita);
            Bola = bola;
            PontosParaVencer = 5;
            Estado = EstadoJogo.Parado;
        }

        public int LarguraArea { get; private set; }
        public int AlturaArea { get; private set; }
        public int PontosParaVencer { get; private set; }
        public Jogador Jogador1 { get; private set; }
        public Jogador Jogador2 { get; private set; }
        public Bola Bola { get; private set; }
        public EstadoJogo Estado { get; private set; }
        public Jogador Vencedor { get; private set; }

        public void Iniciar()
        {
            lock (trava)
            {
                if (Estado == EstadoJogo.Parado)
                {
                    Estado = EstadoJogo.EmAndamento;
                    Bola.Lancar();
                }
            }
        }

        public void Pausar()
        {
            lock (trava)
            {
                if (Estado == EstadoJogo.EmAndamento)
                {
                    Estado = EstadoJogo.Pausado;
                }
            }
        }

        public void Continuar()
        {
            lock (trava)
            {
                if (Estado == EstadoJogo.Pausado)
                {
                    Estado = EstadoJogo.EmAndamento;
                }
            }
        }

        public void Reiniciar()
        {
            lock (trava)
            {
                Jogador1.ZerarPontos();
                Jogador2.ZerarPontos();
                Vencedor = null;
                Bola.VoltarAoInicio();
                Jogador1.Raquete.VoltarAoInicio();
                Jogador2.Raquete.VoltarAoInicio();
                Jogador1.Raquete.Parar();
                Jogador2.Raquete.Parar();
                Estado = EstadoJogo.Parado;
            }
        }

        public void Atualizar()
        {
            lock (trava)
            {
                if (Estado != EstadoJogo.EmAndamento)
                {
                    return;
                }

                Jogador1.Raquete.Mover(AlturaArea);
                Jogador2.Raquete.Mover(AlturaArea);
                Bola.Mover();

                VerificarColisaoComBordas();
                VerificarColisaoComRaquetes();
                VerificarPonto();
            }
        }

        private void VerificarColisaoComBordas()
        {
            if (Bola.Y <= 0)
            {
                Bola.RebaterNoTopo();
            }
            else if (Bola.Y + Bola.Tamanho >= AlturaArea)
            {
                Bola.RebaterNoFundo(AlturaArea);
            }
        }

        private void VerificarColisaoComRaquetes()
        {
            if (Bola.VelocidadeX < 0 && Bola.Area.IntersectsWith(Jogador1.Raquete.Area))
            {
                Bola.RebaterNaRaquete(Jogador1.Raquete);
            }
            else if (Bola.VelocidadeX > 0 && Bola.Area.IntersectsWith(Jogador2.Raquete.Area))
            {
                Bola.RebaterNaRaquete(Jogador2.Raquete);
            }
        }

        private void VerificarPonto()
        {
            if (Bola.X + Bola.Tamanho < 0)
            {
                MarcarPonto(Jogador2);
            }
            else if (Bola.X > LarguraArea)
            {
                MarcarPonto(Jogador1);
            }
        }

        private void MarcarPonto(Jogador jogador)
        {
            jogador.MarcarPonto();
            Bola.VoltarAoInicio();

            if (jogador.Pontos >= PontosParaVencer)
            {
                Vencedor = jogador;
                Estado = EstadoJogo.Encerrado;
            }
            else
            {
                Bola.Lancar();
            }
        }
    }
}
