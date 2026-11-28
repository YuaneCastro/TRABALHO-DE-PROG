public class Program{
    public static void Main(string[] args){
        
        Console.WriteLine("=================================================\n        Bem-vindo ao jogo de colonização!\n=================================================");
        string linha;
        do{
        Console.WriteLine("ESTA É A LISTA DE COMANDOS INICIAIS:");
        Console.WriteLine("|CRIAR JOGADOR| = 'RJ' + '<NOME_DO_JOADOR>'");
        Console.WriteLine("|LISTAR JOGADORES| = 'LJ'");
        Console.WriteLine("|INICIAR PARTIDA| = 'IJ' + '<NOME_DO_JOGADOR-1>'+ '<NOME_DO_JOGADOR-2>'+ ...");
    
        Console.WriteLine("\n\n|ATENCAO: O JOGO SO COMECA COM MINIMO 2 JOGADORES E NO MAXIMO 4 JOGADORES|\nDigite o comando desejado:");
        linha = Console.ReadLine();
        string[] comandos=linha.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if(comandos[0]=="RJ"){
            if(comandos.Length==2){
                string nomeJogador=comandos[1];
                Participante participante=new Participante(nomeJogador);
                Console.WriteLine($"Jogador {nomeJogador} criado com sucesso!");
            }else{
                Console.WriteLine("Comando inválido. Use: RJ <NOME_DO_JOGADOR>");
            }
        }while();
        
    }
}
