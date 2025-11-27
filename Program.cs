class Program
{
    static void Main(string[] args)
    {

        var j = new Jogador();
        var i = new Inimigo(12);
        var s = new SistemaSom();
        var u = new SistemaUI();
        var l = new SistemaLog();


        j.InimigoAtacado += s.SomAtaque;
        j.InimigoAtacado += u.UIDanoCausado;



        i.Ferido += l.LogFerido;
        i.Ferido += u.UIVidaRestante;

        i.Morto += l.LogMorte;
        i.Morto += s.SomMorte;



        Console.Clear();
        j.Atacar(i, 10);
        j.Atacar(i, 1);
        j.Atacar(i, 10);


    }
}