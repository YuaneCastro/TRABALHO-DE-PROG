public class Program
{
    public static void Main(string[] args)
    {
        Controlador controlador = new Controlador();
        // a professora disse que nao era necessario mostrar a mensagem de boas vindas, mas eu achei que era uma boa ideia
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
