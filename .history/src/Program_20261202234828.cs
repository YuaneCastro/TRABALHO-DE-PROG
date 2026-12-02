public class Program
{
    public static void Main(string[] args)
    {
        Controlador controlador = new Controlador();
        // a professora disse 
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
