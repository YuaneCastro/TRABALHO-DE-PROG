public class Jogo
{
    private Mapa _mapa;
    private List<Participante> _participantes;
    private int _ronda;
    private int _vez;
    private int _construcoesNoTurno;

    public Jogo(List<Participante> participantes)
    {
        _mapa = new Mapa();
        _participantes = participantes;
        _ronda = 1;
        _vez = 0;
        _construcoesNoTurno = 0;
    }

    public Mapa RetornarMapa()
    {
        return _mapa;
    }

    public List<Participante> RetornarParticipantes()
    {
        return _participantes;
    }

    public int RetornarRonda()
    {
        return _ronda;
    }

    public int RetornarVez()
    {
        return _vez;
    }

    public int RetornarConstrucoesNoTurno()
    {
        return _construcoesNoTurno;
    }

    public Participante RetornarParticipanteDaVez()
    {
        return _participantes[_vez];
    }

    //A TEMPESTADE OCORRE DE 4 EM 4 RODADAS
    // SE DIVIDIRMOS O NUMERO DE RODADAS POR 4 E O RESTO ==0
    //DESCUBIRMOS QUANDO E RODADA DE TEMPESTADE
    //TRUE SE FOR RODADA DDE TEMPESTADE E FALSE SE NAO
    public bool RondaDeTempestade()
    {
        int resto = _ronda % 4;
        if (resto == 0)
        {
            return true;
        }
        return false;
    }

    public Participante ProcurarParticipante(string nome)
    {
        foreach (Participante p in _participantes)
        {
            // O IF Ja considera o estado ativo do participante
            // e verificamos se o nome corresponde ao nome do jogador do participante
            if (p.EstaAtivo() && p.RetornarJogador().RetornarNome() == nome)
            {
                return p;
            }
        }
        return null;
    }

    public void RegistarConstrucao()
    {
        _construcoesNoTurno++;
    }

    public void ReiniciarConstrucoes()
    {
        _construcoesNoTurno = 0;
    }

    public void AvancarVez()
    {
        int total = _participantes.Count;
        int proximo = _vez;
        do
        {
            proximo = proximo + 1;
            if (proximo == total)
            {
                proximo = 0;
                _ronda++;
                // a rodada passa do ultimo jogador ativo para o primeiro jogador
            }
            // se o jogador da vez estiver inativo, ele nao podera jogar
            // entao o jogo passa para o proximo jogador
            // precisamos executar ao menos uma vez para passar para o proximo jogador
        } while (_participantes[proximo].EstaAtivo() == false);
        _vez = proximo;
    }
    public int RetornarNumeroJogadoresAtivos()
{
    int total = 0;
    foreach (Participante p in _participantes)
    {
        if (p.EstaAtivo())
        {
            total++;
        }
    }
    return total;
}
    
}
