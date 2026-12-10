public class Mapa
{
    //O MAPA E DE 8 LINHAS E 8 COLUNAS
    private char[,] _terreno =
    {
        { 'P', 'G', 'P', 'M', 'M', 'P', 'G', 'P' },
        { 'M', 'P', 'P', 'P', 'C', 'P', 'P', 'M' }, // linha 2 (B2 = Base 1, G2 = Base 3)
        { 'P', 'P', 'G', 'P', 'P', 'G', 'P', 'P' },
        { 'C', 'P', 'M', 'P', 'G', 'M', 'P', 'C' },
        { 'C', 'P', 'M', 'G', 'P', 'M', 'P', 'C' },
        { 'P', 'P', 'G', 'P', 'P', 'G', 'P', 'P' },
        { 'M', 'P', 'P', 'C', 'P', 'P', 'P', 'M' }, // linha 7 (B7 = Base 4, G7 = Base 2)
        { 'P', 'G', 'P', 'M', 'M', 'P', 'G', 'P' },
    };
    private Modulo[,] _modulos = new Modulo[8, 8];

    public char RetornarTerreno(int linha, int coluna)
    {
        return _terreno[linha, coluna];
    }

    public Modulo RetornarModulo(int linha, int coluna)
    {
        return _modulos[linha, coluna];
    }

    public void ColocarModulo(int linha, int coluna, Modulo modulo)
    {
        _modulos[linha, coluna] = modulo;
    }

    public void RemoverModulo(int linha, int coluna)
    {
        _modulos[linha, coluna] = null;
    }

    public bool CoordenadaValida(string coordenada)
    {
        if (coordenada.Length != 2)
        {
            return false;
        }
        char letra = coordenada[0];
        char numero = coordenada[1];
        if (letra < 'A' || letra > 'H')
        {
            return false;
        }
        if (numero < '1' || numero > '8')
        {
            return false;
        }
        return true;
    }

    // QUANDO O JOGADOR ESCOLHE UMA COORDENADA, ELA E CONVERTIDA PARA LINHA E COLUNA, POIS O MAPA E UM ARRAY DE 2 DIMENSOES
    // se for 1 sera =0 porque as posicoes da matriz comecao em 0 e nao em 1, assim acontece no A

    public int RetornarLinha(string coordenada)
    {
        switch (coordenada[1])
        {
            case '1':
                return 0;
            case '2':
                return 1;
            case '3':
                return 2;
            case '4':
                return 3;
            case '5':
                return 4;
            case '6':
                return 5;
            case '7':
                return 6;
            case '8':
                return 7;
            default:
                return -1;
        }
    }

    public int RetornarColuna(string coordenada)
    {
        switch (coordenada[0])
        {
            case 'A':
                return 0;
            case 'B':
                return 1;
            case 'C':
                return 2;
            case 'D':
                return 3;
            case 'E':
                return 4;
            case 'F':
                return 5;
            case 'G':
                return 6;
            case 'H':
                return 7;
            default:
                return -1;
        }
    }

    public int RetornarNumeroBase(int linha, int coluna)
    {
        //Devolve 1 a 4 se for posição de Base, senao 0.
        if (linha == 1 && coluna == 1)
        {
            return 1; // B2
        }
        if (linha == 6 && coluna == 6)
        {
            return 2; // G7
        }
        if (linha == 1 && coluna == 6)
        {
            return 3; // G2
        }
        if (linha == 6 && coluna == 1)
        {
            return 4; // B7
        }
        return 0;
    }

    public bool VerificarEspacoOcupado(int linha, int coluna, int numeroJogadores)
    {
        Modulo modulo = _modulos[linha, coluna];
        // se o modulo nao estiver vazio, entao tem algo
        if (modulo != null)
        {
            return true;
        }
        //como a base nao esta dentro da matriz modulo
        //precisamos verificar se oo espcao nao e um base
        // se for uma base ele retorna de 1 a 4
        // se for um espaco normal retorna 0
        int numerobase = RetornarNumeroBase(linha, coluna);
        if (numerobase != 0 && numerobase <= numeroJogadores)
        {
            // esta a ser ocupado por uma base
            return true;
        }
        // nao esta a ser ocupado
        return false;
    }

    public bool PertenceAoJogador(int linha, int coluna, int numerojogador)
    {
        // verificar se esta fora do mapa
        if (linha < 0 || linha > 7 || coluna < 0 || coluna > 7)
        {
            return false;
        }

        //verifica se a posicao e a base do joagdor
        if (RetornarNumeroBase(linha, coluna) == numerojogador)
        {
            return true;
        }

        // se nao estiver vazia
        // e o numero do dono do modulo == numero do jogador
        // entao pertence ao jogador
        Modulo modulo = _modulos[linha, coluna];
        if (modulo != null && modulo.RetornarnumeroDono() == numerojogador)
        {
            return true;
        }
        // nao pertence ao jogador
        return false;
    }

    // ela serve para verificar se o espaco celecionado e valido
    // se forem espacos na diagonal nao e valido
    //apenas se tiver um auxiiar cima/baixo/esquerda/direita
    //do espaco que pertença ao jogador
    public bool LigadoAColonia(int linha, int coluna, int numeroJogador)
    {
        //em cima
        if (PertenceAoJogador(linha - 1, coluna, numeroJogador))
        {
            return true;
        }
        //em baixo
        if (PertenceAoJogador(linha + 1, coluna, numeroJogador))
        {
            return true;
        }
        //a esquerda
        if (PertenceAoJogador(linha, coluna - 1, numeroJogador))
        {
            return true;
        }
        //a direita
        if (PertenceAoJogador(linha, coluna + 1, numeroJogador))
        {
            return true;
        }
        return false;
    }

    // Quantos módulos do jogador estão ligados à Base
    public int ContarModulosLigados(int numeroJogador)
    {
        //identifica quais posicoes possuem uma ligacao cima baixo esquerda direta
        bool[,] ligado = new bool[8, 8];

        //encontrar a base de acordo a linha e coluna
        // e sera o ponto de partida
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                if (RetornarNumeroBase(i, j) == numeroJogador)
                {
                    ligado[i, j] = true;
                }
            }
        }

        //a variavel vai sevir para identifcar
        int total = 0;
        bool houveMudanca = true;
        while (houveMudanca)
        {
            houveMudanca = false;

            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Modulo m = _modulos[i, j];
                    // se o modulo nao estiver vazio
                    // e o numero do dono for igual ao numero do jogador
                    // e se nao estiver ligado
                    // entao ligar modulo
                    if (
                        m != null
                        && m.RetornarnumeroDono() == numeroJogador
                        && ligado[i, j] == false
                    )
                    {
                        if (
                            PosicaoLigada(ligado, i - 1, j)
                            || PosicaoLigada(ligado, i + 1, j)
                            || PosicaoLigada(ligado, i, j - 1)
                            || PosicaoLigada(ligado, i, j + 1)
                        )
                        {
                            ligado[i, j] = true;
                            houveMudanca = true;
                            total++;
                        }
                    }
                }
            }
        }
        return total;
    }
    public int ContarModulos(int numeroJogador)
{
    int total = 0;
    for (int i = 0; i < 8; i++)
    {
        for (int j = 0; j < 8; j++)
        {
            Modulo m = _modulos[i, j];
            if (m != null && m.RetornarNumeroDono() == numeroJogador)
            {
                total++;
            }
        }
    }
    return total;
}
    //funcao auxiliar
    //verifica se  a posicao esta no mapa
    //e esta ligada a base
    private bool PosicaoLigada(bool[,] ligado, int linha, int coluna)
    {
        if (linha < 0 || linha > 7 || coluna < 0 || coluna > 7)
        {
            return false;
        }
        return ligado[linha, coluna];
    }
}
