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
    
    //Em C#, os caracteres têm códigos numéricos. Quando subtraímos um carácter de outro, o resultado é um número inteiro.
    //Podemos imaginar que 'A' = 1 e o que esta na variavel letra é C, cosidere C=3. A diferença é 3 - 1 = 2 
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
