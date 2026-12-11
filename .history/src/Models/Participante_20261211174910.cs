public class Participante
{
    private Jogador _jogador;
    private int _numeroBase;
    private Recursos _recursos;
    private int _numeroColonos;
    private bool _ativo;

    public Participante(Jogador jogador, int numeroBase)
    {
        _jogador = jogador;
        _recursos = new Recursos();
        _numeroBase = numeroBase;
        _numeroColonos = 0;
        _ativo = true;
    }

    public Jogador RetornarJogador()
    {
        return _jogador;
    }

    public bool EstaAtivo()
    {
        return _ativo;
    }

    public int RetornarNumeroBase()
    {
        return _numeroBase;
    }

    public Recursos RetornarRecursos()
    {
        return _recursos;
    }

    public int RetornarNumeroColonos()
    {
        return _numeroColonos;
    }

    public void GanharColono()
    {
        _numeroColonos++;
    }

    public void Desistir()
    {
        _ativo = false;
    }
}
