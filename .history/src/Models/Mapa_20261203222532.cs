public class Mapa
{
    //O MAPA E DE 8 LINHAS E 8 COLUNAS
    private char[,] _terreno = {};
    private Modulo[,] _modulos =new Modulo[8,8];

    public bool CoordenadaValida(string coordenada)
    {
        if(coordenada.Length!=2){
            return false;
        }
        char letra=coordenada[0];
        char numero=coordenada[1];
        if(letra<'A'||letra>'H'){
            return false;
        }
        if(numero<'1'||numero>'8'){
            return false;
        }
        return true;
    }
    // QUANDO O JOGADOR ESCOLHE UMA COORDENADA, ELA E CONVERTIDA PARA LINHA E COLUNA, POIS O MAPA E UM ARRAY DE 2 DIMENSOES
    //QUANDO FAZEMOS NUMERO-'1' ELE VAI RETORNAR O NUMERO DA LINHA, POIS O ARRAY COMECA NO 0, ENTÃO A LINHA 1 É A LINHA 0 DO ARRAY, A LINHA 2 É A LINHA 1 DO ARRAY E ASSIM POR DIANTE
    public int RetornarLinha(string coordenada)
    {
        char numero=coordenada[1];
        return numero-'1';
    }
    public int RetornarColuna(string coordenada)
    {
        char letra=coordenada[0];
        return letra-'A';
    }
}
