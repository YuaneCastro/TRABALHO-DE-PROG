public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine(
            "=================================================\n        Bem-vindo ao jogo de colonização!\n================================================="
        );

        while (true)
        {
            string comando = "";
            string? linha;
            do
            {
                Console.WriteLine("ESTA É A LISTA DE COMANDOS INICIAIS:\n|CRIAR JOGADOR| = 'RJ' + '<NOME_DO_JOADOR>'\n|LISTAR JOGADORES| = 'LJ'\n|INICIAR PARTIDA| = 'IJ' + '<NOME_DO_JOGADOR-1>'+ '<NOME_DO_JOGADOR-2>'+ ...\n\n\n|ATENCAO: O JOGO SO COMECA COM MINIMO 2 JOGADORES E NO MAXIMO 4 JOGADORES|\n");
                Console.WriteLine("Digite o comando desejado:");
                linha = Console.ReadLine();
                linha = linha.Replace("@", " ");
                linha = linha.Replace("'", " ");
                linha = linha.Replace("\"", " ");
                string[] comandos = linha.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                comando = comandos[0];
                switch(comando)
                {
                    case "RJ":
                        if (comandos.Length < 2)
                        {
                            Console.WriteLine("Erro: Nome do jogador não fornecido.");
                            break;
                        }
                        string nomeJogador = comandos[1];
                        // Chamar método para criar jogador com o nome fornecido
                        Console.WriteLine($"Jogador '{nomeJogador}' criado com sucesso!");
                        break;
                    case "LJ":
                        // Chamar método para listar jogadores
                        Console.WriteLine("Listando jogadores...");
                        break;
                    case "IJ":
                        if (comandos.Length < 3)
                        {
                            Console.WriteLine("Erro: É necessário fornecer pelo menos dois nomes de jogadores para iniciar a partida.");
                            break;
                        }
                        string[] nomesJogadores = comandos.Skip(1).ToArray();
                        // Chamar método para iniciar partida com os nomes fornecidos
                        Console.WriteLine($"Iniciando partida com os jogadores: {string.Join(", ", nomesJogadores)}");
                        break;
                    default:
                        Console.WriteLine("Comando inválido. Tente novamente.");
                        break;

                }
            } while (comando != "RJ" || comando != "LJ" || comando != "IJ");
        }
    }
}
