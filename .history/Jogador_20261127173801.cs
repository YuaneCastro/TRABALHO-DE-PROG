public class Jogador
{
    private string _nome;
    private int _numeroBase;
    private Recursos _recursos;
    private Historico_Partida P;

    public Jogador(string nome)
    {
        _nome = nome;
        historicoPartida = new Historico_Partida();
    }
}