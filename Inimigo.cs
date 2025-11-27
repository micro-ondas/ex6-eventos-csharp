class Inimigo
{
    public int Vida { get; set; }


    public event EventHandler<DanoEventArgs> Ferido;
    public event EventHandler Morto;

    public Inimigo(int vida)
    {
        Vida = vida;
    }
    public void VerificarVida(int d)
    {
        if (Vida <= 0)
        {
            Morto?.Invoke(this, EventArgs.Empty);
            Ferido = null;
        }
        else
            Ferido?.Invoke(this, new DanoEventArgs(Vida, d));
    }

}