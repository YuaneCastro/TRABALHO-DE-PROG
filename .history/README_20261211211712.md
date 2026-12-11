# Colónia em Marte

## Identificação do grupo
- Júnior Nkula Augusto Geraldo n.º 20260545
- Ridney Alfredo Miranda Da Fonseca n.º 20262475
- Ruben Filipe Cardoso Jaime Pinto n.º 20261954
- Yuane Lucas Ferreira De Almeida Castro n.º 20260883

## Descrição do projeto
O projeto consiste no desenvolvimento de um jogo de estratégia em C#, no qual os jogadores gerem uma colónia em Marte, constroem módulos, administram recursos e procuram aumentar o número de colonos, respeitando as regras estabelecidas no enunciado.

## Estrutura do projeto (MVC)
- Models: Jogador, HistoricoPartida, Recursos, Participante, Modulo, Mapa, Jogo
- Views: Vista (todas as escritas no ecrã)
- Controllers: Controlador (interpreta os comandos)
- Program.cs: ciclo de leitura; termina com linha em branco

## Decisões de implementação
- Utilização de duas matrizes de 8x8 para representar o mapa: uma para os terrenos fixos e outra para os módulos construídos.
- Separação entre a classe Jogador, que representa o registo permanente do jogador, e a classe Participante, que representa os seus dados durante uma partida.
- Verificação de módulos isolados antes de confirmar uma demolição, garantindo que a colónia permanece ligada à sua base.
- Utilização da arquitetura MVC, conforme indicado pela docente, para separar responsabilidades e facilitar a organização do código.

## Distribuição de tarefas

- Júnior Geraldo: DM, classe Mapa (terreno, adjacência, ligação da colónia)
- Ridney Da Fonseca: DJ, TR, DS, TJ, FinalizarJogo, Vista, Program.cs
- Ruben Pinto: RJ, LJ, IJ, classes Jogador, HistoricoPartida, Participante, Recursos
- Yuane Castro: TT, CM, classe Jogo (rondas, vez, tempestades), classe Modulo, testes e README