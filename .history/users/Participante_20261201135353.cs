public class Participante
{
    private Jogador _jogador;
    private int _numeroBase;
    private Recursos _recursos;
    private int _numeroColonos;
    private bool _ativo;
    public Participante(string nome, int numeroBase)
    {
        _jogador = new Jogador(nome);
        _recursos = new Recursos();
        _numeroBase = Participantes.Clear()
        //_historicoPartida = new HistoricoPartida();
        _ativo = true;
    }
}