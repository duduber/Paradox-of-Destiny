using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

// Este script gere o estado de um puzzle do tipo "tile" e o que acontece após a sua resolução.
// Também controla a exibição de uma chave, atualização visual de UI e interação com o sistema de save/load.
public class PuzzleCompletationController : MonoBehaviour
{
    // Elementos visuais da interface e da cena
    public Image imageToChange;             // Imagem a ser alterada para o sprite de "completo"
    public Sprite completedSprite;          // Sprite a aplicar após completar o puzzle
    public GameObject gameObjectToShow;     // Objeto a ser ativado quando o puzzle for resolvido (ex: luz, porta, símbolo)
    public Button tileButton;               // Botão que abre o puzzle (será desativado após conclusão)
    public GameObject jogoUI;               // Objeto que contém a UI da cena principal
    public Camera mainCamera;               // Câmara principal, reativada após sair da cena "Tile"

    // Objetos de lógica da chave
    public GameObject objetoA;              // Objeto que determina se a chave deve aparecer (condição lógica)
    public GameObject objetoB;              // Objeto da chave (fica visível quando o puzzle é resolvido)

    // Estados internos
    private bool jogadorSaiuPeloBotao = false; // Indica se o jogador saiu do puzzle carregando no botão
    private bool puzzleFoiCompletado = false;  // Estado principal do puzzle (true = resolvido)
    private bool chaveApanhada = false;        // Usado no sistema de save/load para saber se a chave já foi recolhida

    // Verificação inicial para garantir que os objetos foram atribuídos
    void Awake()
    {
        if (objetoA == null || objetoB == null)
        {
            Debug.LogWarning("Objetos não atribuídos.");
            enabled = false; // Desativa o script se faltar alguma referência importante
            return;
        }
    }

    // Ao iniciar, certifica-se de que a câmara principal está atribuída corretamente
    void Start()
    {
        mainCamera = Camera.main;
    }

    // Chamado quando o jogador sai da cena Tile através de um botão (sem resolver o puzzle)
    public void JogadorSaiuPeloBotao()
    {
        jogadorSaiuPeloBotao = true;
        ReativarJogoUI(); // Volta à UI da cena principal
    }

    // Chamado quando o puzzle é resolvido com sucesso
    public void PuzzleCompletado()
    {
        puzzleFoiCompletado = true;

        // Atualiza a imagem com o sprite de "completo"
        imageToChange.sprite = completedSprite;

        // Mostra o objeto definido como reação ao sucesso (ex: porta, luz, ícone)
        gameObjectToShow.SetActive(true);

        // Desativa o botão que abre o puzzle para que não seja usado novamente
        if (tileButton != null)
        {
            tileButton.interactable = false;
            tileButton.gameObject.SetActive(false);
        }

        // Só ativa a chave se ainda não tiver sido apanhada antes
        if (!chaveApanhada && objetoB != null)
            objetoB.SetActive(true);

        // Reativa a interface principal e câmara
        ReativarJogoUI();
    }

    // Reativa a interface da cena "Jogo" e a câmara, após o puzzle ser resolvido ou cancelado
    private void ReativarJogoUI()
    {
        // Fecha a cena "Tile" (onde está o puzzle)
        SceneManager.UnloadSceneAsync("Tile");

        // Reativa a interface da cena principal
        if (jogoUI != null)
            jogoUI.SetActive(true);

        // Reativa a câmara principal
        if (mainCamera != null)
            mainCamera.gameObject.SetActive(true);
    }

    // Verifica em tempo real (a cada frame) se objetoA está ativo e sincroniza o estado de objetoB
    void Update()
    {
        // Apenas antes de o puzzle ser resolvido — após isso, já não deve mexer na chave
        if (!puzzleFoiCompletado && objetoA != null && objetoB != null)
        {
            objetoB.SetActive(objetoA.activeSelf);
        }
    }

    // Método para o sistema externo (como save) saber se o puzzle já foi resolvido
    public bool PuzzleFoiCompletado()
    {
        return puzzleFoiCompletado;
    }

    // Aplica o estado de puzzle completo (usado ao carregar um save)
    public void AplicarEstadoPuzzleCompleto()
    {
        puzzleFoiCompletado = true;

        imageToChange.sprite = completedSprite;
        gameObjectToShow.SetActive(true);

        if (tileButton != null)
        {
            tileButton.interactable = false;
            tileButton.gameObject.SetActive(false);
        }

        // Mostra a chave se ainda não foi recolhida
        if (!chaveApanhada && objetoB != null)
            objetoB.SetActive(true);
    }

    // -------- MÉTODOS PARA INTEGRAR COM O SISTEMA DE SAVE/LOAD -------- //

    // Marca que a chave foi apanhada durante o jogo (ex: ao clicar nela)
    public void ChaveFoiApanhadaNoJogo()
    {
        chaveApanhada = true;

        // Esconde a chave da cena
        if (objetoB != null)
            objetoB.SetActive(false);
    }

    // Retorna o estado da chave (foi apanhada ou não)
    public bool ChaveFoiApanhada()
    {
        return chaveApanhada;
    }

    // Aplica o estado "chave já apanhada" ao carregar o jogo
    public void EsconderChave()
    {
        chaveApanhada = true;

        if (objetoB != null)
            objetoB.SetActive(false);
    }
}
