namespace Pong
{
    public class Bola
    {
        private int xInicial;
        private int yInicial;
        private Random sorteio = new Random();

        public Bola(int x, int y, int tamanho)
        {
            X = x;
            Y = y;
            Tamanho = tamanho;
            xInicial = x;
            yInicial = y;
        }

        public int X { get; private set; }
        public int Y { get; private set; }
        public int Tamanho { get; private set; }
        public int VelocidadeX { get; private set; }
        public int VelocidadeY { get; private set; }

        public Rectangle Area
        {
            get { return new Rectangle(X, Y, Tamanho, Tamanho); }
        }

        public void Mover()
        {
            X += VelocidadeX;
            Y += VelocidadeY;
        }

        public void Lancar()
        {
            if (sorteio.Next(2) == 0)
            {
                VelocidadeX = -6;
            }
            else
            {
                VelocidadeX = 6;
            }

            do
            {
                VelocidadeY = sorteio.Next(-4, 5);
            }
            while (VelocidadeY == 0);
        }

        public void VoltarAoInicio()
        {
            X = xInicial;
            Y = yInicial;
            VelocidadeX = 0;
            VelocidadeY = 0;
        }

        public void RebaterNoTopo()
        {
            Y = 0;
            VelocidadeY = -VelocidadeY;
        }

        public void RebaterNoFundo(int alturaArea)
        {
            Y = alturaArea - Tamanho;
            VelocidadeY = -VelocidadeY;
        }

        public void RebaterNaRaquete(Raquete raquete)
        {
            if (VelocidadeX < 0)
            {
                X = raquete.X + raquete.Largura;
            }
            else
            {
                X = raquete.X - Tamanho;
            }

            VelocidadeX = -VelocidadeX;
        }
    }
}
