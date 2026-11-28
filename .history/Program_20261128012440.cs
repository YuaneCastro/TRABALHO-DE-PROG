public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine(
            "=================================================\n        Bem-vindo ao jogo de colonização!\n================================================="
        );
        string Instrucao = "";
        string? comando;
        do
        {
            Console.WriteLine(
                "ESTA É A LISTA DE COMANDOS INICIAIS:\n|CRIAR JOGADOR| = 'RJ' + '<NOME_DO_JOADOR>'\n|LISTAR JOGADORES| = 'LJ'\n|INICIAR PARTIDA| = 'IJ' + '<NOME_DO_JOGADOR-1>'+ '<NOME_DO_JOGADOR-2>'+ ...\n\n\n|ATENCAO: O JOGO SO COMECA COM MINIMO 2 JOGADORES E NO MAXIMO 4 JOGADORES|\n"
            );
            Console.WriteLine("Digite o comando desejado:");
            comando = Console.ReadLine();
            comando = comando.Replace("@", " ");
            comando = comando.Replace("'", " ");
            comando = comando.Replace("\"", " ");
            string[] comandos = comando.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            Instrucao = comandos[0];
            switch (Instrucao)
            {
                case "RJ":
                    //criar jogador
                    break;
                case "LJ":
                    //listar jogadores
                    break;
                case "IJ":
                    //iniciar partida
                    break;
                default:
                    Console.WriteLine("Instrução inválida.");
                    break;
            }
        } while (Instrucao != "RJ" && Instrucao != "LJ" && Instrucao != "IJ");
    }
}
