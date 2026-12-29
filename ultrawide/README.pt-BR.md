![Cuphead Unlock FPS Ultrawide: título do mod ao lado de Cuphead e Mugman](assets/cover.jpg)

# Cuphead Unlock FPS Ultrawide

[English](README.md) | **Português** | [Versão só FPS](../README.pt-BR.md)

A edição ultrawide do Cuphead Unlock FPS. Ela preenche as laterais das telas 21:9 e 32:9 em todas as fases e cenas de história, sem esticar nem cortar o jogo, e inclui tudo o que a [versão só FPS](../README.pt-BR.md) faz.

> **Estado (versão 1.11.0):** ainda não foi confirmada com o jogo rodando. Uma versão anterior já foi vista funcionando em 21:9, na luta do Djimmi. A instalação foi testada com o arquivo real do jogo, e a imagem foi conferida em montagens feitas com o cenário do jogo, quase sempre em 3440x1440. Se algo ficar estranho, [abra uma issue](https://github.com/Vevo999/Cuphead-Unlock-FPS/issues) com o nome da fase e a sua resolução.

## Qual versão usar?

| Sua tela | Versão |
| --- | --- |
| 16:9 (1920x1080, 2560x1440, 3840x2160) | [Só FPS](../README.pt-BR.md) |
| 21:9 (2560x1080, 3440x1440) ou 32:9 (3840x1080, 5120x1440) | Esta |

Instale só uma delas. As duas liberam o FPS, mantêm a velocidade do jogo 1:1 e [limitam o FPS a 5% abaixo da taxa do monitor](../README.pt-BR.md#o-limite-de-fps). Em uma tela 16:9, esta versão mostra a mesma imagem do jogo original.

## Como funciona

O Cuphead foi desenhado para 16:9, por isso deixa barras pretas nas laterais de uma tela mais larga. Esticar a imagem deformaria os desenhos, e aproximar cortaria em cima e embaixo. Este mod mantém a altura e a proporção originais e abre a câmera para os lados.

Cada desenho da fase, como o céu, as árvores ou o chão, é continuado separadamente. As linhas tracejadas marcam a imagem 16:9 original:

![As três formas de preencher as laterais: cenário sobrando, continuação do mesmo desenho e espelho](assets/como-funciona.svg)

1. **Cenário sobrando.** Muitos desenhos passam das bordas da imagem original. O mod mostra primeiro essa parte.
2. **O mesmo desenho continua.** Onde a arte acaba, outra parte do mesmo desenho a continua, sem espelhar, com uma emenda suave e sinuosa. Fundos em movimento ganham mais pedaços verdadeiros e continuam correndo no sentido certo.
3. **Espelho.** Onde não foi encontrada uma boa emenda, aquele desenho continua refletido. Os dois lados do encontro são iguais, então não aparece uma linha. Em fundos animados, como o deserto do Djimmi, o reflexo acompanha cada quadro e se mistura aos poucos com outra parte do desenho.

O que emoldura a imagem, como as flores da frente ou uma mesa cortada pela borda, vai para a borda nova em vez de aparecer repetido.

Jogadores, tiros e vida nunca são duplicados. Chefes que a imagem original corta na borda, como o castelo da Baronesa, continuam com algo do próprio corpo, em vez de terminar em um buraco preto.

### Fase a fase

| Laterais | Onde |
| --- | --- |
| Cenário sobrando e desenhos que continuam, com espelho só em algumas partes | Todas as fases de chefe, os mausoléus, os tutoriais a pé e o castelo do Rei dos Jogos, menos as da próxima linha |
| Quase tudo em espelho, porque a sala é simétrica | Sally Stageplay, o Cavaleiro, os Peões e o Bispo |
| Cenário extra do próprio jogo, e espelho se ele acabar | As seis fases de correr e atirar |
| Cenário extra do próprio jogo | Os mapas das Ilhas Tinteiro 1 a 3 e da DLC |
| Laterais preenchidas, com as faixas pretas originais em cima e embaixo nas cenas que as têm | Cenas de história: o livro da abertura e do final, o Rei Dado, o Diabo, o Vovô Chaleira, o cofre, as cenas da DLC e os créditos |
| 16:9 original, com borda escura suave | Título, menus, lojas, o mapa do Inferno Tinteiro, a casa do Vovô Chaleira, a padaria do Chef Saltbaker, o portão do Rei Dado e o tutorial de avião |

Em 32:9 o cenário sobrando acaba antes, então as outras duas formas preenchem uma parte maior da tela, e as cenas de história mantêm barras escuras nas laterais. Esse formato foi bem menos conferido do que o 21:9.

### O que muda durante o jogo

A imagem mais larga não deve deixar o jogo mais fácil:

- **Paredes invisíveis:** elas abrem até a borda da imagem só onde o chefe consegue atingir você ali. Nas outras fases, ficam no lugar original.
  - Dos dois lados: Wally Warbles, Hilda Berg, Cala Maria, Esther Winchester, Djimmi, o robô do Dr. Kahl, Phear Lap, Goopy Le Grande, Chips Bettigan e Mangosteen.
  - Só do lado esquerdo: Capitão Brineybeard e Baronesa Von Bon Bon.
- **Atrás do chefe:** nas lutas de avião dessa lista, ficar atrás do chefe não é seguro. Ele atira para trás com um dos próprios tiros.
- **Ataques dos chefes:** os que surgiam, viravam ou sumiam na borda antiga agora fazem isso fora da imagem larga, sem aparecer. Alguns que esperam fora da tela voltam antes, para compensar o caminho maior.
- **Seus tiros:** vão mais longe antes de sumir. Os tiros teleguiados só miram inimigos dentro da imagem original.
- **Inimigos:** nas fases de correr e atirar, alguns reagem um pouco antes. Nas lutas da Moonshine Mob, do Glumstone e dos Howling Aces, alguns inimigos ainda voltam na borda original.
- **O que você pode notar:** objetos do fundo podem aparecer duas vezes, e em alguns pontos o espelho ainda é visível.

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
- **Já tenho uma versão ultrawide mais antiga.** Baixe o instalador novo e clique em **Instalar de novo**.
- **Funciona em outros formatos largos?** Sim. O mod lê o formato da janela do jogo e abre a imagem só até onde for preciso.

Para G-SYNC, FreeSync, limite de FPS e outros problemas, veja o [tutorial principal](../README.pt-BR.md).

## Para desenvolvedores

As duas versões saem do mesmo código. Acrescente `-p:Ultrawide=true` para gerar esta:

```bash
dotnet build src/Installer -c Release -f net472 -p:Ultrawide=true
dotnet publish src/Installer -c Release -f net8.0 -p:Ultrawide=true
```

Em `src/Helper`: `Wide.cs` abre a câmera, `Layers.cs` e `LayerTable.cs` continuam cada desenho, `Aside.cs` leva para a borda os que emolduram a imagem, `Bodies.cs` continua os chefes, `Walls.cs`, `Behind.cs` e `Edges.cs` mantêm as lutas equilibradas, `Cutscenes.cs` preenche as cenas de história e `SideScenery.cs` as fases de correr e atirar.

## Créditos

Cuphead, seus personagens e sua arte pertencem ao [Studio MDHR](https://studiomdhr.com). Este é um mod de fã, não oficial, sem vínculo com o estúdio nem aprovação dele. A capa usa a arte oficial do estúdio apenas para identificar o jogo. Apoie os criadores comprando o jogo. Ferramentas usadas: [THIRD-PARTY-NOTICES.md](../THIRD-PARTY-NOTICES.md).
