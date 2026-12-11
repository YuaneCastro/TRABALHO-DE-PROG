public class Jogador
{
    private string _nome;
    private HistoricoPartida _historicoPartida;

    public Jogador(string nome)
    {
        _nome = nome;
        _historicoPartida = new HistoricoPartida();
    }

    public HistoricoPartida RetornarHistorico()
    {
        return _historicoPartida;
    }

    public string RetornarNome()
    {
        return _nome;
    }
}
