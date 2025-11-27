class SistemaLog
{
    public void LogFerido(object sender, DanoEventArgs e)
    {
        Console.WriteLine($"O inimigo foi Ferido! tomando {e.QuantidadeDano} de dano, lhe restando apenas {e.VidaRestante} de vida");
    }

    public void LogMorte(object sender, EventArgs e)
    {
        Console.WriteLine("O inimigo foi derrotado!!");
    }
}