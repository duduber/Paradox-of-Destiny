using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Este script gere um puzzle tipo "slide" (peças que se movem até formar uma imagem ou sequência).
// O puzzle é carregado numa cena separada ("Tile") e, quando resolvido, comunica com a cena principal ("Jogo").
public class TileController : MonoBehaviour
{
    [SerializeField] private Transform gameTransform; // Objeto-pai onde as peças serão instanciadas
    [SerializeField] private Transform piecePrefab;   // Prefab de uma peça do puzzle (deve ter Mesh + Collider)

    private List<Transform> pieces;       // Lista de todas as peças do puzzle
    private int emptyLocation;            // Índice da peça invisível (buraco)
    private int size;                     // Tamanho do puzzle (ex: 3 = 3x3)

    private bool shuffling = false;       // Impede que o puzzle finalize enquanto estiver a embaralhar

    public static bool puzzleCompleted = false;             // Flag global que pode ser lida de outras cenas
    public static bool puzzleSolvedFromGameScene = false;   // Define se o puzzle foi resolvido a partir da cena principal (usado para controlo externo)

    // Este método cria todas as peças com as suas posições e cortes de imagem
    private void CreateGamePieces(float gapThickness)
    {
        float width = 1f / size; // Define o tamanho relativo de cada peça

        // Percorre linhas e colunas da grelha
        for (int row = 0; row < size; row++)
        {
            for (int col = 0; col < size; col++)
            {
                // Instancia uma nova peça e adiciona à lista
                Transform piece = Instantiate(piecePrefab, gameTransform);
                pieces.Add(piece);

                // Calcula posição local com base no tamanho
                piece.localPosition = new Vector3(
                    -1 + (2 * width * col) + width,
                    +1 - (2 * width * row) - width,
                    0
                );

                // Define o tamanho da peça com um pequeno espaço (gap) entre elas
                piece.localScale = ((2 * width) - gapThickness) * Vector3.one;

                // Dá um nome à peça com base na sua posição lógica (útil para verificar solução)
                piece.name = $"{(row * size) + col}";

                // Última peça (canto inferior direito) será o espaço vazio (invisível)
                if ((row == size - 1) && (col == size - 1))
                {
                    emptyLocation = (size * size) - 1;
                    piece.gameObject.SetActive(false);
                }
                else
                {
                    // Define UVs da peça para cortar a imagem corretamente
                    float gap = gapThickness / 2;
                    Mesh mesh = piece.GetComponent<MeshFilter>().mesh;
                    Vector2[] uv = new Vector2[4];

                    uv[0] = new Vector2((width * col) + gap, 1 - ((width * (row + 1)) - gap));
                    uv[1] = new Vector2((width * (col + 1)) - gap, 1 - ((width * (row + 1)) - gap));
                    uv[2] = new Vector2((width * col) + gap, 1 - ((width * row) + gap));
                    uv[3] = new Vector2((width * (col + 1)) - gap, 1 - ((width * row) + gap));

                    mesh.uv = uv;
                }
            }
        }
    }

    // Inicializa o puzzle ao iniciar a cena
    void Start()
    {
        pieces = new List<Transform>();
        size = 3; // Tamanho do puzzle (3x3)

        CreateGamePieces(0.01f); // Cria as peças com espaçamento mínimo
        Shuffle();               // Embaralha a posição inicial
    }

    // Atualiza a lógica do puzzle a cada frame
    void Update()
    {
        // Se o puzzle estiver resolvido e não está a embaralhar, faz transição
        if (!shuffling && CheckCompletion())
        {
            shuffling = true;
            puzzleCompleted = true;
            StartCoroutine(WaitAndLoadScene(0.5f, "Jogo")); // Volta para a cena principal
        }

        // Se o jogador clicar, verifica se clicou numa peça
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
            if (hit)
            {
                for (int i = 0; i < pieces.Count; i++)
                {
                    if (pieces[i] == hit.transform)
                    {
                        // Verifica se a peça está ao lado do buraco
                        if (SwapIfValid(i, -size, size)) break; // Cima
                        if (SwapIfValid(i, +size, size)) break; // Baixo
                        if (SwapIfValid(i, -1, 0)) break;       // Esquerda
                        if (SwapIfValid(i, +1, size - 1)) break;// Direita
                    }
                }
            }
        }
    }

    // Verifica se uma troca é válida (ex: peça ao lado do buraco)
    private bool SwapIfValid(int i, int offset, int colCheck)
    {
        // Verifica se a peça está alinhada corretamente para trocar
        if ((i % size) != colCheck && (i + offset) == emptyLocation)
        {
            // Troca os elementos na lista
            (pieces[i], pieces[i + offset]) = (pieces[i + offset], pieces[i]);

            // Troca as posições físicas no mundo
            (pieces[i].localPosition, pieces[i + offset].localPosition) =
                (pieces[i + offset].localPosition, pieces[i].localPosition);

            emptyLocation = i;
            return true;
        }
        return false;
    }

    // Verifica se as peças estão todas na ordem correta
    public bool CheckCompletion()
    {
        for (int i = 0; i < pieces.Count; i++)
        {
            if (pieces[i].name != $"{i}")
                return false;
        }
        return true;
    }

    // Espera e depois comunica que o puzzle foi resolvido, descarregando a cena "Tile"
    private IEnumerator WaitAndLoadScene(float duration, string sceneName)
    {
        yield return new WaitForSeconds(duration);

        shuffling = false;
        puzzleSolvedFromGameScene = true; // Marca que o puzzle foi resolvido

        // Comunica ao PuzzleCompletationController que o puzzle foi resolvido
        PuzzleCompletationController puzzleController = FindObjectOfType<PuzzleCompletationController>();
        if (puzzleController != null)
            puzzleController.PuzzleCompletado();

        // Descarrega a cena "Tile"
        SceneManager.UnloadSceneAsync("Tile");
    }

    // Embaralha as peças de forma válida
    private void Shuffle()
    {
        int count = 0;
        int last = -1;
        int shuffleAmount = size * size * size * 5; // Número de movimentos para baralhar

        while (count < shuffleAmount)
        {
            int rnd = Random.Range(0, size * size);
            if (rnd == last) continue;
            last = rnd;

            if (SwapIfValid(rnd, -size, size)) count++;
            else if (SwapIfValid(rnd, +size, size)) count++;
            else if (SwapIfValid(rnd, -1, 0)) count++;
            else if (SwapIfValid(rnd, +1, size - 1)) count++;
        }

        // Garante que o buraco termina no canto inferior direito
        MoveEmptyToPosition((size * size) - 1);
    }

    // Move o buraco para a última posição (canto inferior direito)
    private void MoveEmptyToPosition(int finalPosition)
    {
        if (emptyLocation == finalPosition) return;

        // Troca a peça na lista e no espaço
        (pieces[emptyLocation], pieces[finalPosition]) = (pieces[finalPosition], pieces[emptyLocation]);
        (pieces[emptyLocation].localPosition, pieces[finalPosition].localPosition) =
            (pieces[finalPosition].localPosition, pieces[emptyLocation].localPosition);

        emptyLocation = finalPosition;
    }
}
