public class Participante
{
    private Jogador _jogador;
    private int _numeroBase;
    private Recursos _recursos;
    private int _numeroColonos;
    private bool _ativo;
    public Participante(string nome, nu)
    {
        _jogador = new Jogador(nome);
        _recursos = new Recursos();
        //_historicoPartida = new HistoricoPartida();
        _ativo = true;
    }
}