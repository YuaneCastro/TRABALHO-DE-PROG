public class Program{
    public static void Main(string[] args){
        
        Console.WriteLine("=================================================\n        Bem-vindo ao jogo de colonização!\n=================================================");
        string linha;
        while(true){}
            do{
                Console.WriteLine("Digite o comando desejado:");
                linha = Console.ReadLine();
                string[] comandos=linha.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (comandos[0] == "RJ" || comandos[0] == "LJ" || comandos[0] == "IJ")
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Instrução inválida.");
                }
        Console.WriteLine("ESTA É A LISTA DE COMANDOS INICIAIS:");
        Console.WriteLine("|CRIAR JOGADOR| = 'RJ' + '<NOME_DO_JOADOR>'");
        Console.WriteLine("|LISTAR JOGADORES| = 'LJ'");
        Console.WriteLine("|INICIAR PARTIDA| = 'IJ' + '<NOME_DO_JOGADOR-1>'+ '<NOME_DO_JOGADOR-2>'+ ...");
    
        Console.WriteLine("\n\n|ATENCAO: O JOGO SO COMECA COM MINIMO 2 JOGADORES E NO MAXIMO 4 JOGADORES|\nDigite o comando desejado:");
        linha = Console.ReadLine();
        string[] comandos=linha.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (comandos[0] == "RJ" || comandos[0] == "LJ" || comandos[0] == "IJ")
            {

            }
            else
            {
                Console.WriteLine("Instrução inválida.");
            }
        }while(true);
        
    }
}
