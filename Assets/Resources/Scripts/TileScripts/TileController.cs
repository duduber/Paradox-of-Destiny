using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TileController : MonoBehaviour
{
    [SerializeField] private Transform gameTransform;
    [SerializeField] private Transform piecePrefab;

    private List<Transform> pieces;
    private int emptyLocation;
    private int size;
    private bool shuffling = false;
    public static bool puzzleCompleted = false;
    public static bool puzzleSolvedFromGameScene = false; // Variável para verificar a origem da transição

    // Criação das peças do puzzle
    private void CreateGamePieces(float gapThickness)
    {
        float width = 1 / (float)size;
        for (int row = 0; row < size; row++)
        {
            for (int col = 0; col < size; col++)
            {
                Transform piece = Instantiate(piecePrefab, gameTransform);
                pieces.Add(piece);
                piece.localPosition = new Vector3(-1 + (2 * width * col) + width,
                                                  +1 - (2 * width * row) - width,
                                                  0);
                piece.localScale = ((2 * width) - gapThickness) * Vector3.one;
                piece.name = $"{(row * size) + col}";
                if ((row == size - 1) && (col == size - 1))
                {
                    emptyLocation = (size * size) - 1;
                    piece.gameObject.SetActive(false);
                }
                else
                {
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

    // Start é chamado antes da primeira atualização do quadro
    void Start()
    {
        pieces = new List<Transform>();
        size = 3;
        CreateGamePieces(0.01f);
        Shuffle(); // Embaralha o puzzle ao iniciar
    }

    // Update é chamado uma vez por frame
    void Update()
    {
        // Verifica se o puzzle foi completado
        if (!shuffling && CheckCompletion())
        {
            shuffling = true;
            puzzleCompleted = true;
            StartCoroutine(WaitAndLoadScene(0.5f, "Jogo")); // Carrega a cena "Jogo" quando o puzzle for completado
        }

        // Verifica o clique do jogador para mover as peças
        if (Input.GetMouseButtonDown(0))
        {
            RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
            if (hit)
            {
                for (int i = 0; i < pieces.Count; i++)
                {
                    if (pieces[i] == hit.transform)
                    {
                        if (SwapIfValid(i, -size, size)) { break; }
                        if (SwapIfValid(i, +size, size)) { break; }
                        if (SwapIfValid(i, -1, 0)) { break; }
                        if (SwapIfValid(i, +1, size - 1)) { break; }
                    }
                }
            }
        }
    }

    // Método para verificar se a troca é válida
    private bool SwapIfValid(int i, int offset, int colCheck)
    {
        if (((i % size) != colCheck) && ((i + offset) == emptyLocation))
        {
            (pieces[i], pieces[i + offset]) = (pieces[i + offset], pieces[i]);
            (pieces[i].localPosition, pieces[i + offset].localPosition) = ((pieces[i + offset].localPosition, pieces[i].localPosition));
            emptyLocation = i;
            return true;
        }
        return false;
    }

    // Verifica se o puzzle foi completado
    public bool CheckCompletion()
    {
        for (int i = 0; i < pieces.Count; i++)
        {
            if (pieces[i].name != $"{i}")
            {
                return false;
            }
        }
        return true;
    }

    private IEnumerator WaitAndLoadScene(float duration, string sceneName)
    {
        yield return new WaitForSeconds(duration);
        shuffling = false;
        puzzleSolvedFromGameScene = true; // Marca que a transição foi feita após o puzzle ser resolvido

        // Envia uma mensagem ao PuzzleCompletationController indicando que o puzzle foi completado
        PuzzleCompletationController puzzleController = FindObjectOfType<PuzzleCompletationController>();
        if (puzzleController != null)
        {
            puzzleController.PuzzleCompletado();
        }

        SceneManager.UnloadSceneAsync("Tile");
    }

    // Método para embaralhar as peças do puzzle
    private void Shuffle()
    {
        int count = 0;
        int last = -1;
        int shuffleAmount = size * size * size * 5;

        while (count < shuffleAmount)
        {
            int rnd = Random.Range(0, size * size);
            if (rnd == last) continue;
            last = rnd;

            if (SwapIfValid(rnd, -size, size)) { count++; }
            else if (SwapIfValid(rnd, +size, size)) { count++; }
            else if (SwapIfValid(rnd, -1, 0)) { count++; }
            else if (SwapIfValid(rnd, +1, size - 1)) { count++; }
        }

        // Garante que o buraco fica no canto inferior direito
        MoveEmptyToPosition((size * size) - 1);
    }


    // Força o buraco (tile vazio) para a posição final
    private void MoveEmptyToPosition(int finalPosition)
    {
        if (emptyLocation == finalPosition) return;

        (pieces[emptyLocation], pieces[finalPosition]) = (pieces[finalPosition], pieces[emptyLocation]);
        (pieces[emptyLocation].localPosition, pieces[finalPosition].localPosition) = (pieces[finalPosition].localPosition, pieces[emptyLocation].localPosition);
        emptyLocation = finalPosition;
    }



}

