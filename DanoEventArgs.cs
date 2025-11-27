class DanoEventArgs : EventArgs
{
    public int QuantidadeDano { get; }
    public int VidaRestante { get; }




    public DanoEventArgs(int vida, int dano)
    {
        VidaRestante = vida;
        QuantidadeDano = dano;
    }

}