![Cuphead Unlock FPS: Cuphead e Mugman ao lado do título do mod](assets/cover.jpg)

# Cuphead Unlock FPS

[English](README.md) | **Português**

Mod que remove a trava de 60 FPS do Cuphead no Windows e no Linux com Proton, e mantém a velocidade original do jogo.

> **Estado:** os dois instaladores foram testados com o arquivo real do jogo. A suavização foi testada em simulação de 30 a 500 FPS, e a primeira versão rodou a cerca de 236 FPS em uma sessão real no Windows. Ainda não foram testados uma partida completa, o limite de FPS dentro do jogo, o G-SYNC/FreeSync e o jogo pelo Proton ou no Steam Deck. **O ultrawide ainda não foi testado com o jogo rodando:** ele só foi conferido em montagens feitas com o cenário do jogo.

## O que o mod faz

- **Libera o FPS:** o jogo deixa de parar em 60. Ele roda 5% abaixo da taxa do seu monitor, seja ela qual for. Veja [O limite de FPS](#o-limite-de-fps).
- **Mantém o VSync desligado:** o mod o desliga na abertura e o mantém assim, mesmo que a opção do jogo diga o contrário. Com isso, o G-SYNC ou o FreeSync pode controlar o ritmo da tela.
- **Mantém a velocidade 1:1:** cerca de 65 trechos de chefes, projéteis e efeitos contavam quadros e acelerariam em FPS alto. Eles agora seguem o ritmo original de 60 passos por segundo.
- **Suaviza o movimento:** personagens, tiros e inimigos se movem a cada quadro desenhado. As colisões continuam calculadas como no original.
- **Libera animações feitas por código:** cerca de 20 movimentos presos a 12 ou 24 quadros por segundo, como rotações, balanços e créditos, passam a atualizar a cada quadro.
- **Funciona em telas ultrawide:** a maioria das fases e dos mapas usa a tela inteira, sem esticar nem cortar. Veja [Ultrawide](#ultrawide).

**O que ele não faz:** os desenhos feitos à mão continuam com cerca de 24 por segundo. O mod não cria desenhos novos entre um e outro. Ele também não consegue ligar o G-SYNC ou o FreeSync, porque essa opção pertence ao driver da placa de vídeo e ao monitor. Veja [G-SYNC e FreeSync](#g-sync-e-freesync).

## Instalar no Windows

Você precisa do Cuphead no Windows 10 ou 11. Não é preciso instalar mais nada.

1. Feche o Cuphead.
2. Baixe o **[CupheadUnlockFPS.exe](https://github.com/Vevo999/Cuphead-Unlock-FPS/raw/main/download/CupheadUnlockFPS.exe)**.
3. Abra o programa. Ele encontra sozinho o jogo da Steam. Se não encontrar, clique em **Alterar...** e escolha a pasta que contém o `Cuphead.exe`.
4. Clique em **Instalar mod**, espere a mensagem "Pronto!" e abra o jogo normalmente.

O Windows pode mostrar o aviso azul "O Windows protegeu o computador", porque o programa não tem assinatura digital paga. Para continuar, clique em **Mais informações > Executar assim mesmo**. O programa é gerado a partir do código desta página e testado pelo GitHub no Windows a cada mudança. A soma SHA-256 dele está em [SHA256SUMS.txt](download/SHA256SUMS.txt).

## Instalar no Linux e no Steam Deck

O Cuphead não tem versão nativa para Linux. Estes passos valem para a versão de Windows rodando pela Steam com o Proton, em sistemas de 64 bits (x86-64). No Steam Deck, entre antes no Modo Desktop.

1. Feche o Cuphead.
2. Abra um terminal (no Steam Deck, o Konsole), cole este comando e aperte Enter:

```bash
curl -fL -o ~/cuphead-unlock-fps https://github.com/Vevo999/Cuphead-Unlock-FPS/raw/main/download/cuphead-unlock-fps-linux && chmod +x ~/cuphead-unlock-fps && ~/cuphead-unlock-fps
```

3. Digite `1` e aperte Enter para instalar. Depois, abra o jogo pela Steam como sempre.

Se o jogo não for encontrado, o programa pede a pasta. Na Steam, **Gerenciar > Explorar arquivos locais** mostra onde ela fica.

## Desinstalar

Abra o mesmo programa e escolha **Remover mod**. No Linux, rode `~/cuphead-unlock-fps` e digite `2`. O arquivo original volta da cópia salva na instalação. A opção **Verificar integridade dos arquivos do jogo** da Steam também o restaura.

## Ultrawide

Em telas mais largas que 16:9, como 21:9 e 32:9, o mod mostra mais nas laterais. Tudo mantém a proporção, e nada do que o jogo original mostra é cortado. Em telas 16:9 nada muda.

- **Onde o jogo tem cenário sobrando,** o mod mostra esse cenário. Isso vale para a maior parte das fases de correr e atirar, os mapas das Ilhas Tinteiro 1 a 3 e da DLC e alguns chefes.
- **Onde o cenário acaba,** o mod o continua espelhado. Os dois lados do encontro são iguais, então não aparece uma linha de emenda. Chefes, jogadores, tiros e vida não são espelhados.
- **Onde o espelho ficaria estranho,** por repetir rostos ou objetos grandes, as laterais escurecem suavemente até o preto. É assim na Baronesa, no trem fantasma, no Mortimer Freeze, em quatro chefes do Rei Dado e na Rainha do xadrez, e também em quatro fases cujo cenário não deu para conferir.
- **O que continua em 16:9:** título, menus, lojas, cenas de história, o mapa do Inferno Tinteiro, a casa do Vovô Chaleira, a padaria do Chef Saltbaker, o portão do Rei Dado e o tutorial de avião. Eles foram desenhados para esse formato.

As paredes invisíveis em volta dos jogadores ficam no lugar original. Os tiros podem ir mais longe antes de sumir, porque mais da fase está visível. Perto do encontro, objetos do fundo podem aparecer duas vezes, e fundos em movimento correm no sentido contrário na parte espelhada.

## O limite de FPS

O G-SYNC e o FreeSync fazem o monitor esperar cada quadro, mas só até a taxa máxima dele. Se o jogo passar disso, eles param de atuar e a imagem aparece cortada. O mod mantém o jogo 5% abaixo desse limite, para que eles continuem ativos.

O mod lê a taxa do monitor em que o jogo está e arredonda o limite para baixo:

| Monitor | Limite de FPS |
| --- | --- |
| 60 Hz | 57 |
| 75 Hz | 71 |
| 120 Hz | 114 |
| 144 Hz | 136 |
| 165 Hz | 156 |
| 240 Hz | 228 |
| 360 Hz | 342 |

Ele confere de novo a cada segundo. Assim, o limite acompanha o jogo quando ele vai para outro monitor e se adapta se a taxa mudar. A velocidade do jogo é a mesma com qualquer limite, mesmo abaixo de 60 FPS.

**Como funciona:** o mod tem um limitador próprio, porque o do Unity não foi feito para isso. Cada quadro é agendado a partir do anterior, logo antes de aparecer na tela. O mod espera com um timer de alta resolução do Windows e completa a última fração de milissegundo com um relógio preciso. Isso mantém regular o tempo entre os quadros, o que importa tanto quanto o número de FPS.

**Medição:** em um teste automático no Windows, fora do jogo, 97% a 98% dos quadros ficaram a até 0,1 ms do tempo ideal, com limites de 57 a 342 FPS. Ainda não houve comparação com o RivaTuner ou o Special K dentro do jogo.

**Use só um limitador.** Desligue o limite do Cuphead no RivaTuner (RTSS), no Special K e no driver da placa de vídeo, ou deixe-o acima dos valores da tabela. Dois limitadores com valores próximos podem deixar os quadros irregulares.

## G-SYNC e FreeSync

Primeiro, ligue o G-SYNC, FreeSync ou Adaptive-Sync no menu do próprio monitor, se ele tiver essa opção.

**NVIDIA:** no Painel de Controle da NVIDIA, abra **Vídeo > Configurar G-SYNC**, marque **Ativar G-SYNC, compatível com G-SYNC** e escolha a opção que vale para **modo de janela e de tela cheia**. A tela cheia do Cuphead é, por padrão, uma janela sem bordas, então o modo só de tela cheia pode não funcionar.

**AMD:** no AMD Software, procure por **Tela** (Display), abra as configurações de tela e ligue o **AMD FreeSync**. Em **Jogos > Cuphead**, o FreeSync também pode ser ajustado só para este jogo.

**Linux:** a taxa de atualização variável fica nas configurações de tela do sistema. No Steam Deck, o limite de quadros do menu de acesso rápido continua valendo.

**Tela cheia exclusiva (Windows, opcional, não testada com este mod):** na Steam, abra **Propriedades > Opções de inicialização** do Cuphead e digite:

```text
-window-mode exclusive
```

Com o VSync desligado, pequenos cortes ainda podem aparecer quando o tempo entre os quadros varia.

## Problemas comuns

- **O FPS fica um pouco abaixo da taxa do monitor:** é o esperado. Veja [O limite de FPS](#o-limite-de-fps).
- **O FPS não bate com a tabela:** veja se outro programa ou o driver da placa de vídeo também limita o jogo, e se o Windows está usando a taxa máxima do monitor.
- **A opção VSync volta para desligado:** é o esperado. O mod a mantém assim.
- **"Esta versão do jogo não é compatível":** o arquivo do jogo é de outra versão ou foi alterado por outro mod. O mod foi feito para a versão em Unity 2017.4.9. Verifique os arquivos do jogo na Steam e tente de novo.
- **"Não foi possível alterar o arquivo do jogo":** feche o Cuphead por completo e tente de novo.
- **O mod sumiu depois de uma atualização:** a Steam restaurou o arquivo original. Abra o programa e instale de novo.

## Para desenvolvedores

Quem só quer jogar não precisa desta parte. Com o SDK do .NET 8, no Windows ou no Linux, e sem nenhum arquivo do jogo:

```bash
dotnet build src/Installer -c Release -f net472      # programa para Windows
dotnet publish src/Installer -c Release -f net8.0    # programa para Linux
```

- `src/Helper`: suavização do movimento, ritmo de 60 Hz, limitador de quadros e VSync mantido desligado. É juntado à DLL do próprio jogo durante a instalação.
- `src/Installer`: encontra o jogo, faz o backup, aplica as alterações com Mono.Cecil e ILRepack e as desfaz.
- `src/Stubs`: assinaturas dos poucos tipos do Unity e do jogo usados pelo Helper, sem implementação.
- `test/Pacing`: mede a regularidade do limitador de quadros, fora do jogo.
- `test/smoke.sh`: verificação do instalador que o GitHub roda no Windows e no Linux.

## Créditos

Cuphead, seus personagens e sua arte pertencem ao [Studio MDHR](https://studiomdhr.com). A capa usa a arte oficial do estúdio, apenas para identificar o jogo. O repositório não contém outros arquivos do jogo. Este é um mod de fã, não oficial, sem vínculo com o estúdio nem aprovação dele. Apoie os criadores comprando o jogo.

O instalador usa [Mono.Cecil](https://github.com/jbevain/cecil), [ILRepack](https://github.com/gluck/il-repack) e, no Linux, [.NET](https://github.com/dotnet/runtime). Veja [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
