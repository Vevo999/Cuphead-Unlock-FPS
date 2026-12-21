![Cuphead Unlock FPS: Cuphead e Mugman ao lado do título do mod](assets/cover.jpg)

# Cuphead Unlock FPS

[English](README.md) | **Português**

Mod que remove a trava de 60 FPS do Cuphead no Windows e no Linux com Proton, e mantém a velocidade original do jogo.

> **Estado:** os dois instaladores foram testados com o arquivo real do jogo. A suavização foi testada em simulação de 60 a 500 FPS, e a primeira versão rodou a cerca de 236 FPS em uma sessão real no Windows. Ainda não foram testados uma partida completa, o G-SYNC/FreeSync e o jogo pelo Proton ou no Steam Deck.

## O que o mod faz

- **Libera o FPS:** o jogo deixa de parar em 60.
- **Mantém o VSync desligado:** o mod o desliga na abertura e o mantém assim, mesmo que a opção do jogo diga o contrário. Com isso, o G-SYNC ou o FreeSync pode controlar o ritmo da tela.
- **Mantém a velocidade 1:1:** cerca de 65 trechos de chefes, projéteis e efeitos contavam quadros e acelerariam em FPS alto. Eles agora seguem o ritmo original de 60 passos por segundo.
- **Suaviza o movimento:** personagens, tiros e inimigos se movem a cada quadro desenhado. As colisões continuam calculadas como no original.
- **Libera animações feitas por código:** cerca de 20 movimentos presos a 12 ou 24 quadros por segundo, como rotações, balanços e créditos, passam a atualizar a cada quadro.

**O que ele não faz:** os desenhos feitos à mão continuam com cerca de 24 por segundo. O mod não cria desenhos novos entre um e outro. Ele também não consegue ligar o G-SYNC ou o FreeSync, porque essa opção pertence ao driver da placa de vídeo e ao monitor. Veja [G-SYNC e FreeSync](#g-sync-e-freesync).

## Instalar no Windows

Você precisa do Cuphead no Windows 10 ou 11. Não é preciso instalar mais nada.

1. Feche o Cuphead.
2. Baixe o **[CupheadUnlockFPS.exe](https://github.com/Vevo999/Cuphead-Unlock-FPS/releases/latest/download/CupheadUnlockFPS.exe)**.
3. Abra o programa. Ele encontra sozinho o jogo da Steam. Se não encontrar, clique em **Alterar...** e escolha a pasta que contém o `Cuphead.exe`.
4. Clique em **Instalar mod**, espere a mensagem "Pronto!" e abra o jogo normalmente.

O Windows pode mostrar o aviso azul "O Windows protegeu o computador", porque o programa não tem assinatura digital paga. Para continuar, clique em **Mais informações > Executar assim mesmo**. O programa é gerado pelo GitHub a partir do código desta página, e a [página de download](https://github.com/Vevo999/Cuphead-Unlock-FPS/releases/latest) traz a soma SHA-256 dele.

## Instalar no Linux e no Steam Deck

O Cuphead não tem versão nativa para Linux. Estes passos valem para a versão de Windows rodando pela Steam com o Proton, em sistemas de 64 bits (x86-64). No Steam Deck, entre antes no Modo Desktop.

1. Feche o Cuphead.
2. Abra um terminal (no Steam Deck, o Konsole), cole este comando e aperte Enter:

```bash
curl -fL -o ~/cuphead-unlock-fps https://github.com/Vevo999/Cuphead-Unlock-FPS/releases/latest/download/cuphead-unlock-fps-linux && chmod +x ~/cuphead-unlock-fps && ~/cuphead-unlock-fps
```

3. Digite `1` e aperte Enter para instalar. Depois, abra o jogo pela Steam como sempre.

Se o jogo não for encontrado, o programa pede a pasta. Na Steam, **Gerenciar > Explorar arquivos locais** mostra onde ela fica.

## Desinstalar

Abra o mesmo programa e escolha **Remover mod**. No Linux, rode `~/cuphead-unlock-fps` e digite `2`. O arquivo original volta da cópia salva na instalação. A opção **Verificar integridade dos arquivos do jogo** da Steam também o restaura.

## G-SYNC e FreeSync

Primeiro, ligue o G-SYNC, FreeSync ou Adaptive-Sync no menu do próprio monitor, se ele tiver essa opção.

**NVIDIA:** no Painel de Controle da NVIDIA, abra **Vídeo > Configurar G-SYNC**, marque **Ativar G-SYNC, compatível com G-SYNC** e escolha a opção que vale para **modo de janela e de tela cheia**. A tela cheia do Cuphead é, por padrão, uma janela sem bordas, então o modo só de tela cheia pode não funcionar.

**AMD:** no AMD Software, procure por **Tela** (Display), abra as configurações de tela e ligue o **AMD FreeSync**. Em **Jogos > Cuphead**, o FreeSync também pode ser ajustado só para este jogo.

**Limite o FPS:** o G-SYNC e o FreeSync só funcionam dentro da faixa do monitor. Com o VSync desligado, passar da taxa do monitor traz de volta os cortes na imagem. O mod não impõe limite, então use o limitador do driver ou o RivaTuner (RTSS) e fique pelo menos 3 FPS abaixo do monitor, como 141 FPS em 144 Hz. No Painel de Controle da NVIDIA, a opção fica em **Gerenciar as configurações em 3D > Taxa máxima de quadros**.

**Linux:** a taxa de atualização variável fica nas configurações de tela do sistema. No Steam Deck, o limite de quadros do menu de acesso rápido continua valendo.

**Tela cheia exclusiva (Windows, opcional, não testada com este mod):** na Steam, abra **Propriedades > Opções de inicialização** do Cuphead e digite:

```text
-window-mode exclusive
```

Com o VSync desligado, pequenos cortes ainda podem aparecer quando o tempo entre os quadros varia.

## Problemas comuns

- **O jogo continua no FPS do monitor:** veja se há VSync ou limite de FPS forçado no painel da placa de vídeo.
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

- `src/Helper`: suavização do movimento, ritmo de 60 Hz e VSync mantido desligado. É juntado à DLL do próprio jogo durante a instalação.
- `src/Installer`: encontra o jogo, faz o backup, aplica as alterações com Mono.Cecil e ILRepack e as desfaz.
- `src/Stubs`: assinaturas dos poucos tipos do Unity e do jogo usados pelo Helper, sem implementação.
- `test/smoke.sh`: verificação do instalador que o GitHub roda no Windows e no Linux.

## Créditos

Cuphead, seus personagens e sua arte pertencem ao [Studio MDHR](https://studiomdhr.com). A capa usa a arte oficial do estúdio, apenas para identificar o jogo, e será removida se ele pedir. O repositório não contém outros arquivos do jogo. Este é um mod de fã, não oficial, sem vínculo com o estúdio nem aprovação dele. Apoie os criadores comprando o jogo.

O instalador usa [Mono.Cecil](https://github.com/jbevain/cecil), [ILRepack](https://github.com/gluck/il-repack) e, no Linux, [.NET](https://github.com/dotnet/runtime). Veja [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
