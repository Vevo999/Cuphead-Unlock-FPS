![Cuphead Unlock FPS Ultrawide: título do mod ao lado de Cuphead e Mugman](assets/cover.jpg)

# Cuphead Unlock FPS Ultrawide

[English](README.md) | **Português** | [Versão só FPS](../README.pt-BR.md)

A edição ultrawide do Cuphead Unlock FPS. Ela preenche melhor telas 21:9 e 32:9 sem esticar nem cortar o jogo, e inclui tudo o que a [versão só FPS](../README.pt-BR.md) faz.

> **Estado:** ainda não foi testada com o jogo rodando. Os instaladores foram testados com o arquivo real do jogo, e a imagem foi conferida em montagens feitas com o cenário do jogo. Se algo ficar estranho, [abra uma issue](https://github.com/Vevo999/Cuphead-Unlock-FPS/issues) com o nome da fase e a sua resolução.

## Qual versão usar?

| Sua tela | Versão |
| --- | --- |
| 16:9 (1920x1080, 2560x1440, 3840x2160) | [Só FPS](../README.pt-BR.md) |
| 21:9 (2560x1080, 3440x1440) ou 32:9 (3840x1080, 5120x1440) | Esta |

Instale só uma delas. As duas liberam o FPS, mantêm a velocidade do jogo 1:1 e [limitam o FPS a 5% abaixo da taxa do monitor](../README.pt-BR.md#o-limite-de-fps). Em uma tela 16:9, esta versão mostra a mesma imagem do jogo original.

## Como funciona

O Cuphead foi desenhado para 16:9, por isso deixa barras pretas nas laterais de uma tela mais larga. Esticar a imagem deformaria os desenhos, e aproximar cortaria em cima e embaixo. Este mod mantém a altura e a proporção originais e abre a câmera para os lados.

O que aparece ali depende da fase. As linhas tracejadas marcam a imagem 16:9 original:

![As três formas de preencher as laterais: cenário sobrando, espelho e escurecimento](assets/como-funciona.svg)

1. **Cenário sobrando.** Muitas fases têm desenho além das bordas da imagem original. O mod mostra essa parte e para a câmera onde o desenho termina, para nunca aparecer uma borda vazia.
2. **Espelho.** Onde o desenho acaba, o mod o continua refletido. Os dois lados do encontro são iguais, então não aparece uma linha de emenda. Só o cenário é refletido: chefes, jogadores, tiros e vida não são duplicados, e continuam passando por cima da parte refletida.
3. **Escurecimento.** Em algumas fases o reflexo repete rostos ou objetos grandes. Nelas, as laterais escurecem suavemente até o preto.

### Fase a fase

| Laterais | Onde |
| --- | --- |
| Cenário sobrando, com pouco ou nenhum espelho em 21:9 | As seis fases de correr e atirar, os mapas das Ilhas Tinteiro 1 a 3 e da DLC, Wally Warbles, Grim Matchstick, Hilda Berg, Ribby e Croaks, Goopy Le Grande, o robô do Dr. Kahl, Beppi, Tipsy Troop, Phear Lap, Mr. Chimes, os mausoléus, o tutorial da Chalice e o castelo do Rei dos Jogos |
| Espelho | Tutorial, a Horta (The Root Pack), Cagney Carnation, Capitão Brineybeard, Rumor Honeybottoms, Werner Werman, Cala Maria, Sally Stageplay, Pip e Dot, Pirouletta, Rei Dado, o Diabo, Esther Winchester, Moonshine Mob, Chef Saltbaker, e o Cavaleiro, os Peões, a Torre e o Bispo |
| Escurecimento | Baronesa Von Bon Bon, o trem fantasma (Phantom Express), Chips Bettigan, Mr. Wheezy, Hopus Pocus, Mangosteen, Mortimer Freeze e a Rainha |
| Escurecimento, porque não deu para conferir o cenário | Djimmi, The Howling Aces, Glumstone e o cemitério |
| 16:9 original, com barras pretas | Título, menus, lojas, cenas de história, o mapa do Inferno Tinteiro, a casa do Vovô Chaleira, a padaria do Chef Saltbaker, o portão do Rei Dado e o tutorial de avião |

Em 32:9 o cenário sobrando acaba antes, e o espelho cobre uma parte maior da tela.

### O que muda durante o jogo

- **Jogadores:** as paredes invisíveis ficam no lugar original, então não dá para andar nem voar até a área extra.
- **Tiros e inimigos:** mais da fase conta como visível. Seus tiros vão mais longe antes de sumir, e nas fases de correr e atirar alguns inimigos reagem um pouco antes. Em três lutas em que inimigos voltam ao chegar na borda da imagem, essa borda continua no lugar original.
- **Inimigos à espera:** alguns ficam logo fora da imagem original até chegar a vez deles. O mod os esconde até que se movam.
- **Câmera:** em algumas fases, e perto do começo e do fim das fases de correr e atirar, ela acompanha você um pouco menos, para não sair do desenho.
- **Vida e cartas:** ficam nos cantos da imagem da fase, antes da parte espelhada ou escura.
- **O que você pode notar:** perto do encontro, objetos do fundo podem aparecer duas vezes, e fundos em movimento correm no sentido contrário na parte espelhada.

## Instalar no Windows

Você precisa do Cuphead no Windows 10 ou 11. Não é preciso instalar mais nada.

1. Feche o Cuphead.
2. Baixe o **[CupheadUnlockFPS-Ultrawide.exe](https://github.com/Vevo999/Cuphead-Unlock-FPS/raw/main/ultrawide/download/CupheadUnlockFPS-Ultrawide.exe)**.
3. Abra o programa. Ele encontra sozinho o jogo da Steam. Se não encontrar, clique em **Alterar...** e escolha a pasta que contém o `Cuphead.exe`.
4. Clique em **Instalar mod** (ou **Instalar de novo**, se você já usa a versão só FPS) e espere a mensagem "Pronto!".
5. Abra o jogo e escolha nas opções a resolução da sua tela, como 3440x1440.

O Windows pode mostrar o aviso azul "O Windows protegeu o computador", porque o programa não tem assinatura digital paga. Para continuar, clique em **Mais informações > Executar assim mesmo**. A soma de verificação está em [SHA256SUMS.txt](download/SHA256SUMS.txt).

## Instalar no Linux e no Steam Deck

Estes passos valem para a versão de Windows do jogo rodando pela Steam com o Proton, em sistemas de 64 bits (x86-64). Eles não foram testados com o jogo rodando pelo Proton. A tela do Steam Deck é 16:10, então nele esta versão só faz sentido com um monitor ultrawide conectado.

1. Feche o Cuphead.
2. Abra um terminal, cole este comando e aperte Enter:

```bash
curl -fL -o ~/cuphead-unlock-fps-ultrawide https://github.com/Vevo999/Cuphead-Unlock-FPS/raw/main/ultrawide/download/cuphead-unlock-fps-ultrawide-linux && chmod +x ~/cuphead-unlock-fps-ultrawide && ~/cuphead-unlock-fps-ultrawide
```

3. Digite `1` e aperte Enter para instalar. Depois, abra o jogo pela Steam e escolha nas opções a resolução da sua tela.

## Trocar de versão ou desinstalar

- **Voltar para a versão só FPS:** abra o [instalador só FPS](../README.pt-BR.md#instalar-no-windows) e clique em **Instalar de novo**. Não é preciso remover esta versão antes.
- **Remover o mod:** abra o programa e clique em **Remover mod**. No Linux, rode `~/cuphead-unlock-fps-ultrawide` e digite `2`. O arquivo original do jogo volta.

## Testar em uma tela 16:9

Na Steam, abra **Propriedades > Geral > Opções de inicialização** do Cuphead e cole:

```text
-screen-fullscreen 0 -screen-width 2560 -screen-height 1080
```

O jogo abre em uma janela 21:9. Depois, apague essa linha e escolha a sua resolução de sempre nas opções do jogo.

## Dúvidas comuns

- **Ainda vejo barras pretas em uma fase.** Confira se o jogo está usando a resolução da sua tela e procure a fase na tabela acima.
- **Posso escolher entre espelho e escurecimento?** No instalador, não. A escolha é feita por fase em [`src/Helper/Wide.cs`](../src/Helper/Wide.cs).
- **Funciona em outros formatos largos?** Sim. O mod lê o formato da janela do jogo e abre a imagem só até onde for preciso.

Para G-SYNC, FreeSync, limite de FPS e outros problemas, veja o [tutorial principal](../README.pt-BR.md).

## Para desenvolvedores

As duas versões saem do mesmo código. Acrescente `-p:Ultrawide=true` para gerar esta:

```bash
dotnet build src/Installer -c Release -f net472 -p:Ultrawide=true
dotnet publish src/Installer -c Release -f net8.0 -p:Ultrawide=true
```

`src/Helper/Wide.cs` guarda os limites e a escolha de cada fase. `src/Helper/SideScenery.cs` desenha as laterais.

## Créditos

Cuphead, seus personagens e sua arte pertencem ao [Studio MDHR](https://studiomdhr.com). Este é um mod de fã, não oficial, sem vínculo com o estúdio nem aprovação dele. A capa usa a arte oficial do estúdio apenas para identificar o jogo. Apoie os criadores comprando o jogo. Ferramentas usadas: [THIRD-PARTY-NOTICES.md](../THIRD-PARTY-NOTICES.md).
