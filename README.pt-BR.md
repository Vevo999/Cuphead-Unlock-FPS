![Cuphead Unlock FPS: título do mod ao lado de um rolo de filme com uma bola quicando](assets/cover.jpg)

# Cuphead Unlock FPS

[English](README.md) | **Português**

Mod que remove a trava de 60 FPS do Cuphead no Windows e mantém a velocidade original do jogo.

> **Estado:** o código da DLL gerada foi validado e a suavização foi testada em simulação de 60 a 500 FPS. Em uma sessão real com a primeira versão, o jogo rodou a cerca de 236 FPS. Ainda faltam uma partida completa e a verificação com G-SYNC/FreeSync.

## O que o mod faz

- **Libera o FPS:** o jogo deixa de parar em 60.
- **Mantém o VSync desligado:** o mod o desliga na abertura e o mantém assim, mesmo que a opção do jogo diga o contrário. Com isso, o G-SYNC ou o FreeSync pode controlar o ritmo da tela.
- **Mantém a velocidade 1:1:** cerca de 65 trechos de chefes, projéteis e efeitos contavam quadros e acelerariam em FPS alto. Eles agora seguem o ritmo original de 60 passos por segundo.
- **Suaviza o movimento:** personagens, tiros e inimigos se movem a cada quadro desenhado. As colisões continuam calculadas como no original.
- **Libera animações feitas por código:** cerca de 20 movimentos presos a 12 ou 24 quadros por segundo, como rotações, balanços e créditos, passam a atualizar a cada quadro.

**O que ele não faz:** os desenhos feitos à mão continuam com cerca de 24 por segundo. O mod não cria desenhos novos entre um e outro. Ele também não consegue ligar o G-SYNC ou o FreeSync, porque essa opção pertence ao driver da placa de vídeo e ao monitor. Veja [G-SYNC e FreeSync](#g-sync-e-freesync).

## Tutorial

O repositório não inclui arquivos do jogo. Você gera a DLL a partir da sua própria cópia do Cuphead.

### 1. Prepare o ambiente

No Windows, abra o PowerShell como administrador, instale o WSL com Ubuntu 24.04 e reinicie o computador se for pedido:

```powershell
wsl --install -d Ubuntu-24.04
```

Depois, no terminal do Ubuntu:

```bash
sudo apt update
sudo apt install -y git curl unzip dotnet-sdk-8.0 mono-complete
```

### 2. Baixe o projeto

```bash
git clone https://github.com/Vevo999/Cuphead-Unlock-FPS.git
cd Cuphead-Unlock-FPS
```

Você também pode usar **Code > Download ZIP** na página do projeto.

### 3. Gere a DLL

Na Steam, clique com o botão direito no Cuphead e escolha **Gerenciar > Explorar arquivos locais** para ver a pasta do jogo. No WSL, `C:\` vira `/mnt/c/`:

```bash
./build.sh "/mnt/c/Program Files (x86)/Steam/steamapps/common/Cuphead/Cuphead_Data/Managed"
```

A `Assembly-CSharp.dll` usada precisa ser a **original**. Se você já instalou o mod, indique o backup como segundo argumento:

```bash
M="/mnt/c/Program Files (x86)/Steam/steamapps/common/Cuphead/Cuphead_Data/Managed"
./build.sh "$M" "$M/Assembly-CSharp.dll.bak"
```

O resultado fica em `build/out/Assembly-CSharp.dll`.

### 4. Instale

1. Feche o jogo.
2. Em `Cuphead_Data\Managed`, renomeie `Assembly-CSharp.dll` para `Assembly-CSharp.dll.bak`.
3. Copie a DLL gerada para essa pasta. No terminal do Ubuntu, `explorer.exe build/out` abre a pasta onde ela está.
4. Abra o jogo. O mod já desliga o VSync.

## G-SYNC e FreeSync

Primeiro, ligue o G-SYNC, FreeSync ou Adaptive-Sync no menu do próprio monitor, se ele tiver essa opção.

**NVIDIA:** no Painel de Controle da NVIDIA, abra **Vídeo > Configurar G-SYNC**, marque **Ativar G-SYNC, compatível com G-SYNC** e escolha a opção que vale para **modo de janela e de tela cheia**. A tela cheia do Cuphead é, por padrão, uma janela sem bordas, então o modo só de tela cheia pode não funcionar.

**AMD:** no AMD Software, procure por **Tela** (Display), abra as configurações de tela e ligue o **AMD FreeSync**. Em **Jogos > Cuphead**, o FreeSync também pode ser ajustado só para este jogo.

**Limite o FPS:** o G-SYNC e o FreeSync só funcionam dentro da faixa do monitor. Com o VSync desligado, passar da taxa do monitor traz de volta os cortes na imagem. O mod não impõe limite, então use o limitador do driver ou o RivaTuner (RTSS) e fique pelo menos 3 FPS abaixo do monitor, como 141 FPS em 144 Hz. No Painel de Controle da NVIDIA, a opção fica em **Gerenciar as configurações em 3D > Taxa máxima de quadros**.

**Tela cheia exclusiva (opcional, não testada com este mod):** na Steam, abra **Propriedades > Opções de inicialização** do Cuphead e digite:

```text
-window-mode exclusive
```

Com o VSync desligado, pequenos cortes ainda podem aparecer quando o tempo entre os quadros varia.

### Desinstalar

Apague a `Assembly-CSharp.dll` nova e renomeie `Assembly-CSharp.dll.bak` para `Assembly-CSharp.dll`. A verificação de arquivos da Steam também restaura a original.

## Problemas comuns

- **O jogo continua no FPS do monitor:** veja se há VSync ou limite de FPS forçado no painel da placa de vídeo.
- **A opção VSync volta para desligado:** é o esperado. O mod a mantém assim.
- **O gerador para com um erro:** a DLL já está modificada ou é de outra versão do jogo. O mod foi feito para a versão em Unity 2017.4.9.
- **O mod sumiu depois de uma atualização:** a Steam restaurou a DLL original. Gere a DLL de novo a partir dela.

## Estrutura do código

- `src/Helper/CupheadFps.cs`: suavização do movimento, ritmo de 60 Hz e VSync mantido desligado, embutidos na DLL final.
- `src/Patcher/Program.cs`: aplica as alterações com Mono.Cecil.
- `build.sh`: compila, aplica e junta tudo.

## Créditos

Cuphead, seus personagens e sua arte pertencem ao [Studio MDHR](https://studiomdhr.com). O repositório não inclui esse material. Este é um mod de fã, não oficial, sem vínculo com o estúdio nem aprovação dele. Apoie os criadores comprando o jogo.
