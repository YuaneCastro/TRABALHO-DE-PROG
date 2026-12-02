public class Program
{
    public static void Main(string[] args)
    {
       

       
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
