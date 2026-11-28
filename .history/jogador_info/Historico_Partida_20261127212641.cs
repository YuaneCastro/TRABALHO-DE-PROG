public class Historico_Partida
{
    private int _numeroPartidas;
    private int _numeroVitorias;
    private int _numeroDerrotas;
    private int _numeroEmpates;
    public void ReturnHistorico()
    {
        Console.WriteLine($"Número de partidas: {_numeroPartidas}");
        Console.WriteLine($"Número de vitórias: {_numeroVitorias}");
        Console.WriteLine($"Número de derrotas: {_numeroDerrotas}");
        Console.WriteLine($"Número de empates: {_numeroEmpates}");
    }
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