public class Participante:Jogador
{
    private Jogador _jogador;
    private int _numeroBase;
    private Recursos _recursos;
    private int _numeroColonos;
    private bool _ativo;
    public Participante(string nome)
    {
        _jogador = 
        _recursos = new Recursos();
        //_historicoPartida = new HistoricoPartida();
        _ativo = true;
    }
}