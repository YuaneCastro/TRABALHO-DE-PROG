public class Vista
{
    public void MostrarInstrucaoInvalida()
    {
        Console.WriteLine("Instrução inválida.");
    }

    public void MostrarMensagem(string mensagem)
    {
        Console.WriteLine(mensagem);
    }

    public void MostrarJogador(
        string nome,
        int numeroPartidas,
        int numeroVitorias,
        int numeroEmpates,
        int numeroDerrotas
    )
    {
        Console.WriteLine(
            $"{nome} {numeroPartidas} {numeroVitorias} {numeroEmpates} {numeroDerrotas}"
        );
    }

    public void MostrarLinhaMapa(string linha)
    {
        Console.WriteLine(linha);
    }
}
