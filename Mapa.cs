public class Mapa
{
    private string[,] _mapa = new string[8, 8];

    //construtor inicializar o mapa
    public Mapa()
    {
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                _mapa[i, j] = " ";
            }
        }
    }

}
