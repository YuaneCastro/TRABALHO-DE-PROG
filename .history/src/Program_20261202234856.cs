public class Program
{
    public static void Main(string[] args)
    {
        Controlador controlador = new Controlador();
        // a professora disse que nao era necessario mostrar a mensagem no inicio
        // 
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
