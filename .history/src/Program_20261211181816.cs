public class Program
{
    public static void Main(string[] args)
    {
        Controlador controlador = new Controlador();
        Vista vista = new Vista();
        vista.MostrarMensagem("Digite o comando desejado:");
        while (true)
        {
            string? comando = Console.ReadLine();
            if (comando == null || comando.Trim() == "")
            {
                return;
            }
            controlador.ProcessarComando(comando);
        }
    }
}
