public class Historico_Partida
{
    private int _numeroPartidas;
    private int _numeroVitorias;
    private int _numeroDerrotas;
    private int _numeroEmpates;
    public Historico_Partida(int numeroPartidas, int numeroVitorias, int numeroDerrotas, int numeroEmpates)
    {
        _numeroPartidas = numeroPartidas;
        _numeroVitorias = numeroVitorias;
        _numeroDerrotas = numeroDerrotas;
        _numeroEmpates = numeroEmpates;
    }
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