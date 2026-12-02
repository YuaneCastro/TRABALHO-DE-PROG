public class Vista
{
    public void MostrarIntrucaoInvalida()
    {
        Console.WriteLine("Instrução inválida.");
    }
    public void M(ostrarMensagemstring mensagem)
    {
        Console.WriteLine(mensagem);
    }
    public void MostrarJogador(string nome, int numeroPartidas, int numeroVitorias, int numeroEmpates, int numeroDerrotas)
    {
        Console.WriteLine($"{nome} {numeroPartidas} {numeroVitorias} {numeroEmpates} {numeroDerrotas}");
    }
}