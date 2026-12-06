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
    //QUANDO FAZEMOS NUMERO-'1' ELE VAI RETORNAR O NUMERO DA LINHA
    //PORQUE O C# CONSIDERA O '1' COMO O NUMERO 49, ENTÃO SE SUBTRAIRMOS 49 DE 49, VAI DAR 0, QUE É A LINHA 0 DO ARRAY
    //QUANDO FAZEMOS LETRA-'A' ELE VAI RETORNAR O NUMERO DA COLUNA
    //PORQUE O C# CONSIDERA O 'A' COMO O NUMERO 65, ENTÃO SE SUBTRAIRMOS 65 DE 65, VAI DAR 0, QUE É A COLUNA 0 DO ARRAY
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
