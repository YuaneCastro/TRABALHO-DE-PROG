public class Historico_Partida
{
    private int _numeroPartidas;
    private int _numeroVitorias;
    private int _numeroDerrotas;
    private int _numeroEmpates;
    public void ReturnI
    public void RegistrarVitoria()
    {
        _numeroPartidas++;
        _numeroVitorias++;
    }
    public void RegistrarDerrota()
    {
        _numeroPartidas++;
        _numeroDerrotas++;
    }
    public void RegistrarEmpate()
    {
        _numeroPartidas++;
        _numeroEmpates++;
    }
}