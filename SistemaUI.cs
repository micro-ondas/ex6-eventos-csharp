class SistemaUI
{
    public void UIVidaRestante(object sender, DanoEventArgs e)
    {
        Console.WriteLine($"Vida Restante: {e.VidaRestante}");
    }

    public void UIDanoCausado(object sender, int dano)
    {
        Console.WriteLine($"Dano do Ataque: {dano}");
    }

}