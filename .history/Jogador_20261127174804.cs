public class Jogador
{
    private string _nome;
    private int _numeroBase;
    private Recursos _recursos;
    private int _numeroColonos;
    private Historico_Partida _historicoPartida;

    public Jogador(string nome)
    {
        _nome = nome;
        _recursos = new Recursos();
        _historicoPartida = new Historico_Partida();
    }
}