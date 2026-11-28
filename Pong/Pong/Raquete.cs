namespace Pong
{
    public class Raquete
    {
        private int velocidade = 7;
        private int yInicial;
        private bool subindo;
        private bool descendo;

        public Raquete(int x, int y, int largura, int altura)
        {
            X = x;
            Y = y;
            Largura = largura;
            Altura = altura;
            yInicial = y;
        }

        public int X { get; private set; }
        public int Y { get; private set; }
        public int Largura { get; private set; }
        public int Altura { get; private set; }

        public Rectangle Area
        {
            get { return new Rectangle(X, Y, Largura, Altura); }
        }

        public void ComecarASubir()
        {
            subindo = true;
        }

        public void PararDeSubir()
        {
            subindo = false;
        }

        public void ComecarADescer()
        {
            descendo = true;
        }

        public void PararDeDescer()
        {
            descendo = false;
        }

        public void Parar()
        {
            subindo = false;
            descendo = false;
        }

        public void Mover(int alturaArea)
        {
            if (subindo)
            {
                Y -= velocidade;
            }

            if (descendo)
            {
                Y += velocidade;
            }

            if (Y < 0)
            {
                Y = 0;
            }

            if (Y > alturaArea - Altura)
            {
                Y = alturaArea - Altura;
            }
        }

        public void VoltarAoInicio()
        {
            Y = yInicial;
        }
    }
}
