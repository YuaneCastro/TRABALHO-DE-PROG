public class Controlador
{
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

    private List<Jogador> Jogadores = new List<Jogador>();
    private List<Participante> Participantes = new List<Participante>();
    private Vista vista = new Vista();

    // nao tem um jogo ativo, entao a variavel é null
    private Jogo _jogo = null;

    public void ProcessarComando(string comando)
    {
        string[] comandos = comando.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        //Console.WriteLine("ESTA É A LISTA DE COMANDOS INICIAIS:\n|CRIAR JOGADOR| = 'RJ' + '<NOME_DO_JOADOR>'\n|LISTAR JOGADORES| = 'LJ'\n|INICIAR PARTIDA| = 'IJ' + '<NOME_DO_JOGADOR-1>'+ '<NOME_DO_JOGADOR-2>'+ ...\n\n\n|ATENCAO: O JOGO SO COMECA COM MINIMO 2 JOGADORES E NO MAXIMO 4 JOGADORES|\n");
        //Console.WriteLine("Digite o comando desejado:");

        switch (comandos[0])
        {
            case "RJ":
                RegistarJogador(comandos);
                break;
            case "LJ":
                ListarJogadoores(comandos);
                break;
            case "IJ":
                IniciarPartida(comandos);
                break;
            case "CM":
                //comando de movimento
                ConstruirModulo(comandos);
                break;
            case "TR":
                TrocarRecursos(comandos);
                break;
            case "TT":
                TerminarTurno(comandos);
                break;
            case "DM":
                DemolirModulo(comandos);
                break;
            case "DJ":
                DetalhesJogo(comandos);
                break;
            case "DS":
                Desistir(comandos);
                break;
            case "TJ":
                TerminarJogo(comandos);
                break;
            default:
                vista.MostrarInstrucaoInvalida();
                break;
        }
    }

    //RJ
    private void RegistarJogador(string[] comandos)
    {
        //criar jogador
        // se o total de espacos for difernte de dois entao exibe erro
        // porque o comando deve ter apenas o comando e o nome
        if (comandos.Length != 2)
        {
            vista.MostrarInstrucaoInvalida();
        }
        else
        {
            //verificar se o nome ja existe na lista de jogadores
            // se existir= entao a variavel é true/ exibe erro/ nao guarda ou add na lista
            // se nao existir a variavel permanece false/ adiciona-se um nome jogador a lista
            bool existe = false;
            foreach (Jogador existeJ in Jogadores)
            {
                if (existeJ.RetornarNome() == comandos[1])
                {
                    existe = true;
                }
            }
            if (existe)
            {
                vista.MostrarMensagem("Jogador existente.");
            }
            else
            {
                string nome = comandos[1];
                Jogadores.Add(new Jogador(nome));
                vista.MostrarMensagem("Jogador registado com sucesso.");
            }
        }
    }

    //LJ
    private void ListarJogadoores(string[] comandos)
    {
        //listar jogadores
        if (comandos.Length != 1)
        {
            vista.MostrarInstrucaoInvalida();
        }
        else
        {
            if (Jogadores.Count == 0)
            {
                vista.MostrarMensagem("Sem jogadores registados.");
            }
            else
            {
                //retornar
                //Nome n_partidas n_vitorias n_empates n_derrotas
                // ordenar de acordo ao numero de vitorias primeiro
                // depois qunato ao caractre
                //sempre do maior para o menor
                List<Jogador> JogadoresOrdenados = new List<Jogador>(Jogadores);
                JogadoresOrdenados.Sort(
                    (j1, j2) =>
                    {
                        int vitorias_j1 = j1.RetornarHistorico().RetornarNumeroVitorias();
                        int vitorias_j2 = j2.RetornarHistorico().RetornarNumeroVitorias();

                        if (vitorias_j1 > vitorias_j2)
                            return -1;

                        if (vitorias_j1 < vitorias_j2)
                            return 1;

                        return j1.RetornarNome().CompareTo(j2.RetornarNome());
                    }
                );
                for (int i = 0; i < JogadoresOrdenados.Count; i++)
                {
                    vista.MostrarJogador(
                        JogadoresOrdenados[i].RetornarNome(),
                        JogadoresOrdenados[i].RetornarHistorico().RetornarNumeroPartidas(),
                        JogadoresOrdenados[i].RetornarHistorico().RetornarNumeroVitorias(),
                        JogadoresOrdenados[i].RetornarHistorico().RetornarNumeroEmpates(),
                        JogadoresOrdenados[i].RetornarHistorico().RetornarNumeroDerrotas()
                    );
                }
            }
        }
    }

    //IJ
    private void IniciarPartida(string[] comandos)
    {
        //iniciar partida
        // VERIFIICA NUMERO DE JOGADORES SUFICIENTES
        if (comandos.Length < 3 || comandos.Length > 5)
        {
            vista.MostrarInstrucaoInvalida();
        }
        else if (_jogo != null)
        {
            vista.MostrarMensagem("Existe um jogo em curso.");
        }
        else
        {
            // VERIFICA SE TODOS OS NOMES EXISTEM
            // envio como parametro um nome e a lista de jogadores
            // ele procura o nome na lista
            // - se encontrar retorna o nome
            // - senao retorna um texto vazio e se for vazio  a variavel é false
            bool existem = true;
            for (int i = 1; i < comandos.Length; i++)
            {
                if (ProcurarJogador(Jogadores, comandos[i]) == null)
                {
                    existem = false;
                }
            }

            //VERIFICAR SE NAO ESTAO REPETITDOS
            // COMPARA O PRIMEIRO NOME COM OS PROXIMOS E SUCESSIVAMENTE
            bool repetidos = false;
            for (int i = 1; i < comandos.Length; i++)
            {
                for (int j = i + 1; j < comandos.Length; j++)
                {
                    if (comandos[i] == comandos[j])
                    {
                        repetidos = true;
                    }
                }
            }

            if (!existem)
            { // se nao exitem
                // nao esquecer que o if considera sempre o bool como true
                // se for falso( que nao existem)
                vista.MostrarMensagem("Jogador inexistente.");
            }
            else if (repetidos)
            { // nao esquecer que o if considera sempre o bool como true
                //como eles sao repetidos entao
                vista.MostrarMensagem("Jogador repetido.");
            }
            else
            {
                // se eles existirem e nao forem repetidos podemos criar
                // limmpo a lista de participantes e crio a nova com os jogadores
                Participantes.Clear();
                for (int i = 1; i < comandos.Length; i++)
                {
                    Jogador InfoJogador = ProcurarJogador(Jogadores, comandos[i]);
                    Participantes.Add(new Participante(InfoJogador, i));
                }
                // comecar jogo
                _jogo = new Jogo(Participantes);
                vista.MostrarMensagem("Jogo iniciado com sucesso.");
            }
        }
    }

    //CM
    private void ConstruirModulo(string[] comandos)
    {
        if (comandos.Length != 4)
        {
            vista.MostrarInstrucaoInvalida();
            return;
        }
        if (_jogo == null)
        {
            vista.MostrarMensagem("Não existe jogo em curso.");
            return;
        }
        Participante participante = _jogo.ProcurarParticipante(comandos[1]);
        if (participante == null)
        {
            vista.MostrarMensagem("Jogador não participa no jogo em curso.");
            return;
        }
        if (participante != _jogo.RetornarParticipanteDaVez())
        {
            vista.MostrarMensagem("Não é a vez do jogador.");
            return;
        }
        string tipo = comandos[2];
        string coordenada = comandos[3];
        Mapa mapa = _jogo.RetornarMapa();
        if (tipo != "S" && tipo != "X" && tipo != "H")
        {
            vista.MostrarMensagem("Tipo de módulo inexistente.");
            return;
        }
        if (mapa.CoordenadaValida(coordenada) == false)
        {
            vista.MostrarMensagem("Coordenada inválida.");
            return;
        }
        int linha = mapa.RetornarLinha(coordenada);
        int coluna = mapa.RetornarColuna(coordenada);
        int numeroBase = participante.RetornarNumeroBase();

        // erro 6 - so pode construir 2 vezes por turno
        if (_jogo.RetornarConstrucoesNoTurno() >= 2)
        {
            vista.MostrarMensagem("Limite de construções do turno atingido.");
            return;
        }
        //erro 7 - espaco ocupado
        //obter o numero da base
        int numeroBaseEspaco = mapa.RetornarNumeroBase(linha, coluna);
        // se for uma base
        // e se o numero da base for menor ou igual ao total de bases
        //e se o partecipante estiver a jovar (ativo)
        bool baseOcupada =
            mapa.RetornarNumeroBase(linha, coluna) != 0
            && numeroBaseEspaco <= _jogo.RetornarParticipantes().Count
            && _jogo.RetornarParticipantes()[numeroBaseEspaco - 1].EstaAtivo();
        // se o modulo nao for nulo ou se for uma base ocupada entao o espaco esta ocupado
        if (mapa.RetornarModulo(linha, coluna) != null || baseOcupada)
        {
            vista.MostrarMensagem("Espaço ocupado.");
            return;
        }
        // erro 8 - terreno invalido
        char terreno = mapa.RetornarTerreno(linha, coluna);
        bool terrenoValido = false;
        // se for um painel solar ou habitat
        // e o terreno for planicie entao o terreno e valido
        if ((tipo == "S" || tipo == "H") && terreno == 'P')
        {
            terrenoValido = true;
        }
        //se for um extrator
        //e o terreno for gelo ou minerio e valido
        if (tipo == "X" && (terreno == 'G' || terreno == 'M'))
        {
            terrenoValido = true;
        }
        if (terrenoValido == false)
        {
            vista.MostrarMensagem("Terreno incompatível.");
            return;
        }

        // erro 9 - se nao estiver nos campos validos
        if (mapa.LigadoAColonia(linha, coluna, numeroBase) == false)
        {
            vista.MostrarMensagem("Espaço não ligado à colónia.");
            return;
        }

        int custoEnergia = 0;
        int custoMetal = 0;
        if (tipo == "S")
        {
            custoMetal = 2;
        }
        else if (tipo == "X")
        {
            custoEnergia = 1;
            custoMetal = 2;
        }
        else
        {
            custoEnergia = 1;
            custoMetal = 3;
        }
        Recursos recursos = participante.RetornarRecursos();
        if (recursos.TemSuficiente(custoEnergia, 0, custoMetal) == false)
        {
            vista.MostrarMensagem("Recursos insuficientes.");
            return;
        }
        recursos.Gastar(custoEnergia, 0, custoMetal);
        mapa.ColocarModulo(linha, coluna, new Modulo(tipo[0], numeroBase));
        _jogo.RegistarConstrucao();
        vista.MostrarMensagem("Módulo construído.");
    }

    //TR
    private void TrocarRecursos(string[] comandos)
    {
        if (comandos.Length != 4)
        {
            vista.MostrarInstrucaoInvalida();
            return;
        }
        if (_jogo == null)
        {
            vista.MostrarMensagem("Não existe jogo em curso.");
            return;
        }
        Participante participante = _jogo.ProcurarParticipante(comandos[1]);
        if (participante == null)
        {
            vista.MostrarMensagem("Jogador não participa no jogo em curso.");
            return;
        }
        if (participante != _jogo.RetornarParticipanteDaVez())
        {
            vista.MostrarMensagem("Não é a vez do jogador.");
            return;
        }
        string entregue = comandos[2];
        string recebido = comandos[3];
        if (
            (entregue != "E" && entregue != "A" && entregue != "M")
            || (recebido != "E" && recebido != "A" && recebido != "M")
        )
        {
            vista.MostrarMensagem("Recurso inexistente.");
            return;
        }
        if (entregue == recebido)
        {
            vista.MostrarMensagem("Os recursos têm de ser diferentes.");
            return;
        }
        Recursos recursos = participante.RetornarRecursos();
        int energia = 0,
            agua = 0,
            metal = 0;
        if (entregue == "E")
        {
            energia = 3;
        }
        if (entregue == "A")
        {
            agua = 3;
        }
        if (entregue == "M")
        {
            metal = 3;
        }
        if (recursos.TemSuficiente(energia, agua, metal) == false)
        {
            vista.MostrarMensagem("Recursos insuficientes.");
            return;
        }
        recursos.Gastar(energia, agua, metal);
        if (recebido == "E")
        {
            recursos.Adicionar(1, 0, 0);
        }
        if (recebido == "A")
        {
            recursos.Adicionar(0, 1, 0);
        }
        if (recebido == "M")
        {
            recursos.Adicionar(0, 0, 1);
        }
        vista.MostrarMensagem("Troca efetuada.");
    }

    //TT
    private void TerminarTurno(string[] comandos)
    {
        if (comandos.Length != 2)
        {
            vista.MostrarInstrucaoInvalida();
            return;
        }
        if (_jogo == null)
        {
            vista.MostrarMensagem("Não existe jogo em curso.");
            return;
        }
        Participante participante = _jogo.ProcurarParticipante(comandos[1]);
        if (participante == null)
        {
            vista.MostrarMensagem("Jogador não participa no jogo em curso.");
            return;
        }
        if (participante != _jogo.RetornarParticipanteDaVez())
        {
            vista.MostrarMensagem("Não é a vez do jogador.");
            return;
        }
        Mapa mapa = _jogo.RetornarMapa();
        Recursos recursos = participante.RetornarRecursos();
        int numeroBase = participante.RetornarNumeroBase();

        int energia = 1,
            agua = 1,
            metal = 1,
            habitatsTotal = 0;
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                Modulo modulo = mapa.RetornarModulo(i, j);
                if (modulo != null && modulo.RetornarNumeroDono() == numeroBase)
                {
                    char tipo = modulo.RetornarTipo();
                    // geral material
                    if (tipo == 'S')
                    {
                        if (_jogo.RondaDeTempestade())
                        {
                            energia = energia + 1;
                        }
                        else
                        {
                            energia = energia + 2;
                        }
                    }
                    else if (tipo == 'X')
                    {
                        if (mapa.RetornarTerreno(i, j) == 'G')
                        {
                            agua = agua + 2;
                        }
                        else
                        {
                            metal = metal + 2;
                        }
                    }
                    else if (tipo == 'H')
                    {
                        habitatsTotal++;
                    }
                }
            }
        }

        recursos.Adicionar(energia, agua, metal);
        int habitatsAtivos = 0;
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                Modulo modulo = mapa.RetornarModulo(i, j);
                if (
                    modulo != null
                    && modulo.RetornarNumeroDono() == numeroBase
                    && modulo.RetornarTipo() == 'H'
                )
                {
                    if (recursos.TemSuficiente(1, 1, 0))
                    {
                        recursos.Gastar(1, 1, 0);
                        participante.GanharColono();
                        habitatsAtivos++;
                    }
                }
            }
        }

        string producao =
            "Turno terminado. Produção: E+"
            + energia
            + " A+"
            + agua
            + " M+"
            + metal
            + ". Habitats ativos: "
            + habitatsAtivos
            + " de "
            + habitatsTotal
            + ". ";
        // o jogo acaba quando se tem 15 ou mais colonos
        //teremos apenas um ganahdor
        if (participante.RetornarNumeroColonos() >= 15)
        {
            string nome = participante.RetornarJogador().RetornarNome();
            vista.MostrarMensagem(producao + "Jogo terminado. Vencedor: " + nome + ".");
            List<Participante> vencedores = new List<Participante>();
            vencedores.Add(participante);
            return;
        }
        _jogo.ReiniciarConstrucoes();
        _jogo.AvancarVez();
        string proximo = _jogo.RetornarParticipanteDaVez().RetornarJogador().RetornarNome();
        vista.MostrarMensagem(producao + "Novo turno do jogador " + proximo + ".");
    }

    //DJ
    private void DetalhesJogo(string[] comandos)
    {
        if (comandos.Length != 1)
        {
            vista.MostrarInstrucaoInvalida();
            return;
        }
        if (_jogo == null)
        {
            vista.MostrarMensagem("Não existe jogo em curso.");
            return;
        }
        Mapa mapa = _jogo.RetornarMapa();
        List<Participante> participantes = _jogo.RetornarParticipantes();
        for (int i = 0; i < 8; i++)
        {
            string texto = "" + (i + 1);
            for (int j = 0; j < 8; j++)
            {
                string espaco;
                Modulo modulo = mapa.RetornarModulo(i, j);
                int numeroBase = mapa.RetornarNumeroBase(i, j);
                // se o modulo existir pegamos o modulo + o numero do dono
                // exemplo:
                //modulo.RetornarTipo().ToString()  H
                //modulo.RetornarnumeroDono()  1
                //ESPACO ="H1"
                if (modulo != null)
                {
                    espaco = modulo.RetornarTipo().ToString() + modulo.RetornarNumeroDono();
                }
                else if (
                    numeroBase != 0
                    && numeroBase <= participantes.Count
                    && participantes[numeroBase - 1].EstaAtivo()
                )
                {
                    //verificamos se o numero da base for diferente de 0 pode indicar se um base
                    // e se o numero d base for menor ou igual ao numero de jogadores
                    // e o participante esta ativo entao é uma base(comeca de 0 ate count-1)
                    espaco = "B" + numeroBase;
                }
                else
                {
                    //exibicao dos terrenos
                    char terreno = mapa.RetornarTerreno(i, j);
                    if (terreno == 'G')
                    {
                        espaco = "~~";
                    }
                    else if (terreno == 'M')
                    {
                        espaco = "^^";
                    }
                    else if (terreno == 'C')
                    {
                        espaco = "##";
                    }
                    else
                    {
                        espaco = "--";
                    }
                }
                // o texto recebe a nova informacao do espaco
                texto = texto + " " + espaco;
            }
            vista.MostrarMensagem(texto);
        }
        string cabecalho = "Ronda " + _jogo.RetornarRonda();
        // se for rodada de tempestade
        if (_jogo.RondaDeTempestade())
        {
            cabecalho = cabecalho + " (tempestade)";
        }
        string nomeVez = _jogo.RetornarParticipanteDaVez().RetornarJogador().RetornarNome();
        vista.MostrarMensagem(cabecalho + " - Vez: " + nomeVez);
        foreach (Participante p in participantes)
        {
            if (p.EstaAtivo())
            {
                Recursos r = p.RetornarRecursos();
                vista.MostrarMensagem(
                    $"J{p.RetornarNumeroBase()} {p.RetornarJogador().RetornarNome()} - E:{r.RetornarEnergia()} A:{r.RetornarAgua()} M:{r.RetornarMetal()} - Colonos: {p.RetornarNumeroColonos()}"
                );
            }
        }
    }

    //DM
    private void DemolirModulo(string[] comandos)
    {
        if (comandos.Length != 3)
        {
            vista.MostrarInstrucaoInvalida();
            return;
        }
        if (_jogo == null)
        {
            vista.MostrarMensagem("Não existe jogo em curso.");
            return;
        }
        Participante participante = _jogo.ProcurarParticipante(comandos[1]);
        if (participante == null)
        {
            vista.MostrarMensagem("Jogador não participa no jogo em curso.");
            return;
        }
        if (participante != _jogo.RetornarParticipanteDaVez())
        {
            vista.MostrarMensagem("Não é a vez do jogador.");
            return;
        }
        Mapa mapa = _jogo.RetornarMapa();
        string coordenada = comandos[2];
        if (mapa.CoordenadaValida(coordenada) == false)
        {
            vista.MostrarMensagem("Coordenada inválida.");
            return;
        }
        int linha = mapa.RetornarLinha(coordenada);
        int coluna = mapa.RetornarColuna(coordenada);
        int numeroBase = participante.RetornarNumeroBase();

        Modulo modulo = mapa.RetornarModulo(linha, coluna);
        // se for vazio
        // ou nao pertence ao jogador
        if (modulo == null || modulo.RetornarNumeroDono() != numeroBase)
        {
            vista.MostrarMensagem("Não existe módulo do jogador nesse espaço.");
            return;
        }
        // remover e verificar se ficam módulos isolados
        mapa.RemoverModulo(linha, coluna);
        // se a quantidade de modulos ligados
        //for diferente do total de modulos do jogador
        // entao tem algo errado
        if (mapa.ContarModulosLigados(numeroBase) != mapa.ContarModulos(numeroBase))
        {
            mapa.ColocarModulo(linha, coluna, modulo); // repor modulo
            vista.MostrarMensagem("A demolição deixaria módulos isolados.");
            return;
        }
        // devolve o metal ao partecipante
        participante.RetornarRecursos().Adicionar(0, 0, 1);
        vista.MostrarMensagem("Módulo demolido.");
    }

    //DS------------
    private void Desistir(string[] comandos)
    {
        if (comandos.Length != 2)
        {
            vista.MostrarInstrucaoInvalida();
            return;
        }
        if (_jogo == null)
        {
            vista.MostrarMensagem("Não existe jogo em curso.");
            return;
        }
        Participante participante = _jogo.ProcurarParticipante(comandos[1]);
        if (participante == null)
        {
            vista.MostrarMensagem("Jogador não participa no jogo em curso.");
            return;
        }
        bool eraAVez = (participante == _jogo.RetornarParticipanteDaVez());
        Mapa mapa = _jogo.RetornarMapa();
        int numeroBase = participante.RetornarNumeroBase();
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                // se o modulo pertencer ao jogador apaga
                Modulo m = mapa.RetornarModulo(i, j);
                if (m != null && m.RetornarNumeroDono() == numeroBase)
                {
                    mapa.RemoverModulo(i, j);
                }
            }
        }
        participante.Desistir();
        if (eraAVez)
        {
            _jogo.ReiniciarConstrucoes();
            _jogo.AvancarVez();
        }
        // se tiver um jogador restante
        if (_jogo.RetornarNumeroJogadoresAtivos() == 1)
        {
            //pegamos o jogar restante
            Participante restante = null;
            foreach (Participante p in _jogo.RetornarParticipantes())
            {
                if (p.EstaAtivo())
                {
                    restante = p;
                }
            }
            vista.MostrarMensagem("Jogador desistiu. Jogo terminado. Vencedor: " + restante.RetornarJogador().RetornarNome() + ".");
            List<Participante> vencedores = new List<Participante>();
            vencedores.Add(restante);
            FinalizarJogo(vencedores);
            return;
        }
        vista.MostrarMensagem("Jogador desistiu.");
    }

    //TJ
    private void TerminarJogo(string[] comandos)
    {
        if (comandos.Length != 1)
        {
            vista.MostrarInstrucaoInvalida();
            return;
        }
        if (_jogo == null)
        {
            vista.MostrarMensagem("Não existe jogo em curso.");
            return;
        }

        // achar o maior numero de colonos
        int maximo = -1; // um numero abaixo do possivel de colonos
        foreach (Participante p in _jogo.RetornarParticipantes())
        {
            if (p.EstaAtivo() && p.RetornarNumeroColonos() > maximo)
            {
                maximo = p.RetornarNumeroColonos();
            }
        }
        // primeiro jogar com mais colonos
        List<Participante> vencedores = new List<Participante>();
        foreach (Participante p in _jogo.RetornarParticipantes())
        {
            if (p.EstaAtivo() && p.RetornarNumeroColonos() == maximo)
            {
                vencedores.Add(p);
            }
        }
        // se houver apenas uma pessoa com mais colonos
        if (vencedores.Count == 1)
        {
            vista.MostrarMensagem(
                "Jogo terminado. Vencedor: " + vencedores[0].RetornarJogador().RetornarNome() + "."
            );
        }
        else
        {
            // se houver mais de um na lista de vencedores
            // entao empate
            string nomes = "";
            for (int i = 0; i < vencedores.Count; i++)
            {
                if (i > 0)
                {
                    //adicionar virgula depois do ultimo nome
                    nomes = nomes + ", ";
                }
                nomes = nomes + vencedores[i].RetornarJogador().RetornarNome();
            }
            vista.MostrarMensagem("Jogo terminado. Empate: " + nomes + ".");
        }
        FinalizarJogo(vencedores);
    }

    // auxiliar
    private void FinalizarJogo(List<Participante> vencedores)
    {
        foreach (Participante p in _jogo.RetornarParticipantes())
        {
            // pegamos o historico de partida do jogador
            // verificamos se nao lista de vencedores contem o jogador
            // se sim true / senao false
            HistoricoPartida h = p.RetornarJogador().RetornarHistorico();
            bool ganhou = vencedores.Contains(p);
            // se ele esta na lista de vencedores
            // e ele e o unico nessa lsita
            if (ganhou && vencedores.Count == 1)
            {
                h.RegistrarVitoria();
            }
            else if (ganhou)
            {
                // se ele nao for o unico na lista de vencedores
                h.RegistrarEmpate();
            }
            else
            {
                h.RegistrarDerrota();
            }
        }
        _jogo = null;
    }
}
