public class Program
{
    public static void Main(string[] args)
    {
        Controlador controlador = new Controlador();
        while (true)
        {
            //Console.WriteLine("Digite o comando desejado:");
            string? comando = Console.ReadLine();
            if (comando == null || comando.Trim() == "")
            {
                return;
            }
            controlador.ProcessarComando(comando);
        }
    }
}
