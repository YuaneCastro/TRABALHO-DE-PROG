public class Program
{
    public static void Main(string[] args)
    {
        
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

       
        while (true)
        {
            Console.WriteLine("Digite o comando desejado:");
            string? comando = Console.ReadLine();
            if (comando == null || comando.Trim() == "")
            {
                return;
            }
            
        }
    }
}
