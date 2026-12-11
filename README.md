# Colónia em Marte

## Identificação do grupo
- Yuane Lucas Ferreira De Almeida Castro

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
