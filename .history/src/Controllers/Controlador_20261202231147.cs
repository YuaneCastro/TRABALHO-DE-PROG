public class Controlador
{
     void exibirErro()
        {
            Console.WriteLine("Instrução inválida.");
        }
        Jogador ProcurarJogador(List<Jogador> jogadores, string nome)
        {
            foreach (Jogador jogador in jogadores)
            {
                if (jogador.RetornarNome() == nome)
                {
                    return jogador;
                }
            }
            return null;
        }
    List<Jogador> Jogadores = new List<Jogador>();
            List<Participante> Participantes = new List<Participante>();
            
            public void ProcessarComando(string comando){
                
            }
}