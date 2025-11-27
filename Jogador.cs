class Jogador
{
    public event EventHandler<int> InimigoAtacado;
    public void Atacar(Inimigo alvo, int dano)
    {
        alvo.Vida -= dano;
        Console.WriteLine("Ataque!!");

        InimigoAtacado?.Invoke(this, dano);

        alvo.VerificarVida(dano);

        Console.WriteLine("");

    }

}