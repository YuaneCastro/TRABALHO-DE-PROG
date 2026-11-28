public class Participante
{
    private Jogador _jogador;
    private int _numeroBase;
    private Recursos _recursos;
    private int _numeroColonos;
    
    public Participante(string nome)
    {
       //_nome = nome;
        _recursos = new Recursos();
        //_historicoPartida = new HistoricoPartida();
    }
}