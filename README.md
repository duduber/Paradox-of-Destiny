# Paradox of Destiny

**Beta 1.0** · Unity · C#

Paradox of Destiny é um jogo de aventura e mistério em 2D, desenvolvido em Unity e baseado na exploração, interação com objetos e resolução de puzzles.

O jogador explora diferentes divisões de uma casa misteriosa, encontra objetos, desbloqueia passagens e resolve enigmas para progredir na experiência.

## Sobre o projeto

O projeto foi desenvolvido em C# utilizando o motor Unity. Combina mecânicas clássicas de *point-and-click* com puzzles interativos, exploração e uma narrativa de mistério.

A experiência centra-se na observação do ambiente, na recolha e utilização de objetos e na descoberta de soluções para os diferentes desafios.

## Funcionalidades

- **Exploração:** navegação entre diferentes perspetivas e divisões.
- **Interação:** possibilidade de interagir com objetos presentes no cenário.
- **Inventário:** sistema de inventário com 5 espaços para guardar e selecionar objetos.
- **Puzzles:** enigmas que envolvem objetos, sequências, espelhos e mecanismos.
- **Objetos interativos:** baús, fechaduras, armários, portas e outros elementos.
- **Sistema de gravação:** gravação e carregamento automático do progresso.
- **Sistema de idiomas:** possibilidade de alterar o idioma do jogo.
- **Menu:** funcionalidades de pausa, continuação e saída.
- **Áudio:** efeitos sonoros para interações e elementos da interface.

## Idiomas disponíveis

O jogo contempla 11 idiomas:

| Idioma | Código |
|---|---|
| Português (Portugal) | PT |
| Português (Brasil) | BR |
| Inglês | EN |
| Espanhol | ES |
| Alemão | DE |
| Francês | FR |
| Grego | EL |
| Polaco | PL |
| Russo | RU |
| Japonês | JA |
| Chinês | ZH |

## Tecnologias utilizadas

- **Unity 6** — motor de desenvolvimento do jogo.
- **C#** — linguagem de programação.
- **Unity UI** — criação e gestão da interface.
- **TextMeshPro** — apresentação de texto.
- **JSON** — armazenamento dos dados de progresso e preferências.
- **Git e GitHub** — controlo de versões e gestão do projeto.

## Estrutura do projeto

```text
Paradox-of-Destiny/
│
├── Assets/
│   ├── Resources/
│   │   ├── Audio/             # Efeitos sonoros e música
│   │   ├── Materials/         # Materiais
│   │   ├── Prefab/            # Prefabs do jogo
│   │   └── Scripts/           # Scripts C#
│   │       ├── InventoryScripts/
│   │       ├── LegendaScripts/
│   │       ├── MenuScripts/
│   │       ├── MirrorScripts/
│   │       ├── ObjetosScripts/
│   │       ├── SaveScripts/
│   │       └── TileScripts/
│   │
│   ├── Scenes/
│   │   ├── Menu.unity
│   │   ├── Jogo.unity
│   │   └── Tile.unity
│   │
│   └── Settings/
│
├── Packages/
├── ProjectSettings/
├── .gitignore
└── README.md
```

## Como executar o projeto

### Requisitos

- Windows.
- Unity Hub.
- Unity 6.0.34f1.

### Instalação

1. Clonar o repositório:

   ```bash
   git clone https://github.com/duduber/Paradox-of-Destiny.git
   ```

2. Abrir o Unity Hub.
3. Selecionar **Add project from disk**.
4. Escolher a pasta do projeto.
5. Abrir com a versão Unity 6.0.34f1.
6. Aguardar a importação dos recursos.
7. Executar o jogo através do Unity Editor.

## Desenvolvimento futuro

Algumas melhorias e funcionalidades planeadas para versões futuras:

- Adicionar uma sequência cinematográfica introdutória para contextualizar a história.
- Melhorar a animação de abertura da porta no final do jogo.
- Melhorar a apresentação e o destaque dos objetos selecionados no inventário.
- Melhorar a legibilidade das legendas.
- Aperfeiçoar o menu principal e adicionar opções.
- Corrigir problemas identificados durante os testes.

## Estado do projeto

<ins>Beta 1.0 — Em desenvolvimento.</ins>

O projeto encontra-se em desenvolvimento, com várias mecânicas implementadas e melhorias planeadas para as próximas versões.

## Autor

**Guisado**

- GitHub: [@duduber](https://github.com/duduber)
- Repositório: [Paradox of Destiny](https://github.com/duduber/Paradox-of-Destiny)
# Paradox-of-Destiny