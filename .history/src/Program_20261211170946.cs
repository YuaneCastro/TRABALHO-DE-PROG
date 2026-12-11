public class Program
{
    public static void Main(string[] args)
    {
        Controlador controlador = new Controlador();
        // a professora disse que nao era necessario mostrar a mensagem no inicio
        // mas depois mudou de ideia
        //entao
        Vista vista = new Vista();
        vista.MostrarMensagem("oDigite o comando desejado:");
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
