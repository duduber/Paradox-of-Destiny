using UnityEngine;
//este codigo é para salvar o estado do jogo quando o jogador fecha o jogo
public class SaveOnQuit : MonoBehaviour
{
    public GameObject[] imageDisplays;

    void OnApplicationQuit()
    {
        foreach (GameObject go in imageDisplays)
        {
            if (go.activeSelf)
            {
                SaveManager.Instance.currentSave.ultimoImageDisplayAtivo = go.name;

                break;
            }
        }

        foreach (GameObject go in imageDisplays)
            go.SetActive(true);

        SaveManager.Instance.SaveGame();
    }
}
