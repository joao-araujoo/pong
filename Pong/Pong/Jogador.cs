namespace Pong
{
    public class Jogador
    {
        public Jogador(string nome, Raquete raquete)
        {
            Nome = nome;
            Raquete = raquete;
        }

        public string Nome { get; private set; }
        public Raquete Raquete { get; private set; }
        public int Pontos { get; private set; }

        public void MarcarPonto()
        {
            Pontos++;
        }

        public void ZerarPontos()
        {
            Pontos = 0;
        }
    }
}
