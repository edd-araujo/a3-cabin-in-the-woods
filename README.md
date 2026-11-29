# Cabana na Floresta

Ambiente virtual imersivo e explorável em primeira pessoa, com modelos 3D feitos no **Blender** e o ambiente montado no **Unity**.

> **Status:** concluído. A versão 1.0.0 está disponível para download na [página de release](https://github.com/edd-araujo/a3-cabin-in-the-woods/releases/tag/v1.0.0).

## Sobre o projeto

Este projeto foi desenvolvido para a avaliação **A3** da disciplina **Computação Gráfica e Realidade Virtual**, da **UNIFACS – Universidade Salvador**. A proposta da avaliação é modelar elementos no Blender e montá-los no Unity, criando um ambiente virtual imersivo que possa ser explorado e demonstrado em sala.

O tema escolhido é uma **cabana aconchegante numa clareira de floresta de pinheiros ao entardecer**, em estilo **low-poly estilizado**. A luz quente da lareira e das janelas contrasta com o céu frio do entardecer.

| Informação   | Detalhe                                |
| ------------ | -------------------------------------- |
| Instituição  | UNIFACS – Universidade Salvador        |
| Disciplina   | Computação Gráfica e Realidade Virtual |
| Semestre     | 2026.2                                 |
| Apresentação | 03/12/2026                             |

## Integrantes

| Integrante                      | RA         | GitHub                                                     |
| ------------------------------- | ---------- | ---------------------------------------------------------- |
| Edioelson Júnior A. B. Teixeira | 1272318423 | [@edd-araujo](https://github.com/edd-araujo)               |
| Hanspeter Dietiker              | 1272313332 | [@hanspeterdietiker](https://github.com/hanspeterdietiker) |

## Tecnologias

| Ferramenta                          | Versão / uso                                                                         |
| ----------------------------------- | ------------------------------------------------------------------------------------ |
| **Unity**                           | **6.3 LTS — `6000.3.28f1`**                                                          |
| **Universal Render Pipeline (URP)** | renderização e pós-processamento                                                     |
| **Input System** (novo)             | teclado e mouse                                                                      |
| **Unity Test Framework**            | testes automatizados (Edit Mode e Play Mode)                                         |
| **Blender**                         | 5.3 — modelagem de todos os modelos 3D                                               |
| **C#**                              | scripts (backend **Mono**, para gerar builds de Windows e macOS em qualquer máquina) |
| **Git + Git LFS**                   | versionamento; arquivos binários (.blend, .fbx, imagens, áudio) vão pelo LFS         |

## O ambiente

O jogador chega pela trilha até uma cabana de madeira, iluminada por dentro, no meio de uma clareira cercada de pinheiros.

- **Exterior:** clareira com trilha de terra, pinheiros e rochas, um pequeno lago com deque de madeira e uma pilha de lenha ao lado da cabana.
- **Interior:** um cômodo único com lareira, cama, mesa com cadeiras, estante com livros, tapete e luminárias.
- **Interações:** abrir e fechar a porta, ligar e desligar as luminárias e acender e apagar a lareira, com dicas na tela ("Pressione E para…").
- **Som:** ambiente de floresta do lado de fora, fogo crepitando perto da lareira e música calma de vez em quando, com longos silêncios entre as faixas (continua tocando no menu de pausa).
- **Menus:** tela inicial e menu de pausa, com todos os textos em português.
- **Plataformas:** Windows e macOS.

### Controles

| Tecla       | Ação                                   |
| ----------- | -------------------------------------- |
| **W A S D** | Andar                                  |
| **Mouse**   | Olhar ao redor                         |
| **E**       | Interagir (porta, luminárias, lareira) |
| **Esc**     | Pausar                                 |

## Como executar

### Versão pronta (build)

- **Windows:** extraia a pasta inteira e abra o `.exe` (não copie só o `.exe`).
- **macOS:** abra o `.app`. Como o app não é assinado pela Apple, na primeira vez clique com o botão direito → **Abrir**, ou rode no Terminal:

  ```sh
  xattr -dr com.apple.quarantine "Cabana na Floresta.app"
  ```

### A partir do código-fonte

O guia completo de instalação (Git LFS, Blender, Unity Hub e editor) está em [`Docs/INSTALL.md`](Docs/INSTALL.md). Resumo:

1. Instale o **Git LFS** antes de clonar e rode `git lfs install` uma vez.
2. Clone e baixe os arquivos do LFS:

   ```sh
   gh repo clone edd-araujo/a3-cabin-in-the-woods
   cd a3-cabin-in-the-woods
   git lfs pull
   ```

   No Windows, clone perto da raiz do disco (ex.: `C:\Dev`) para não passar do limite de 260 caracteres nos caminhos.

3. No **Unity Hub**: _Projects → Add → Add project from disk_ e selecione a pasta clonada. Se o Hub pedir, instale a versão **6000.3.28f1**.
4. Abra a tela inicial `Assets/_Project/Scenes/MenuInicial.unity` e aperte **Play** (ou abra direto a cena principal `Assets/_Project/Scenes/Principal.unity`).

### Rodando os testes

No Unity: _Window → General → Test Runner_ → abas **EditMode** e **PlayMode** → **Run All**.

No Mac, pela linha de comando (com o projeto fechado no Unity), a partir da raiz do repositório:

```sh
UNITY=/Applications/Unity/Hub/Editor/6000.3.28f1/Unity.app/Contents/MacOS/Unity
"$UNITY" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults Logs/testes-EditMode.xml -logFile Logs/testes-EditMode.log
"$UNITY" -batchmode -projectPath . -runTests -testPlatform PlayMode -testResults Logs/testes-PlayMode.xml -logFile Logs/testes-PlayMode.log
```

O comando termina com código `0` se todos os testes passarem e `2` se algum falhar; os detalhes ficam no XML em `Logs/`. Os testes de Play Mode usam a cena mínima `Assets/_Project/Tests/PlayMode/CenaDeTeste.unity` (chão + jogador).

## Estrutura do repositório

```
├── Assets/
│   ├── _Project/           # tudo o que é nosso
│   │   ├── Art/Models/     # FBX exportados do Blender
│   │   ├── Audio/
│   │   ├── Materials/
│   │   ├── Prefabs/        # Cabana, Interior, Exterior, Jogador
│   │   ├── Scenes/
│   │   ├── Scripts/
│   │   ├── Shaders/        # shaders próprios (ex.: céu do entardecer)
│   │   ├── Tests/          # testes Edit Mode e Play Mode (+ cena mínima de teste)
│   │   └── Textures/
│   └── Settings/           # configurações do URP
├── Blender/                # arquivos-fonte .blend (fora de Assets)
├── Docs/                   # barema da A3 e guia de instalação
├── Packages/
└── ProjectSettings/
```
