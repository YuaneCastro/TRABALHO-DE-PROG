public class Participante
{
    private Jogador _jogador;
    private int _numeroBase;
    private Recursos _recursos;
    private int _numeroColonos;
    private bool _ativo;
    public Participante(Jogador jogador, int numeroBase)
    {
        _jogador = new Jogador(nome);
        _recursos = new Recursos();
        _numeroBase = numeroBase;
        //_historicoPartida = new HistoricoPartida();
        _ativo = true;
    }
}