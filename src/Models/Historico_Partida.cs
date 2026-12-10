public class HistoricoPartida
{
    private int _numeroPartidas;
    private int _numeroVitorias;
    private int _numeroDerrotas;
    private int _numeroEmpates;
    
    //OBTER OS DADOS
    public int RetornarNumeroPartidas()
    {
        return _numeroPartidas;
    }
    public int RetornarNumeroVitorias()
    {
        return _numeroVitorias;
    }
    public int RetornarNumeroEmpates()
    {
        return _numeroEmpates;
    }
    public int RetornarNumeroDerrotas()
    {
        return _numeroDerrotas;
    }
    
    //ALTERAR OS DADOS
    public void RegistrarVitoria()
    {
        _numeroPartidas++;
        _numeroVitorias++;
    }
    public void RegistrarDerrota()
    {
        _numeroPartidas++;
        _numeroDerrotas++;
    }
    public void RegistrarEmpate()
    {
        _numeroPartidas++;
        _numeroEmpates++;
    }
    
}