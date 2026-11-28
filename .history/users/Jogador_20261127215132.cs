public class Jogador
{
    private string _nome;
   
    private HistoricoPartida _historicoPartida;

    public Jogador(string nome)
    {
        _nome = nome;
        _recursos = new Recursos();
        _historicoPartida = new HistoricoPartida();
    }
}