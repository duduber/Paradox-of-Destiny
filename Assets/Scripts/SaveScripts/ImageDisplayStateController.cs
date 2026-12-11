using UnityEngine;
// este código é para controlar o estado do ImageDisplay, para que o SaveManager possa salvar o último ImageDisplay ativos
public class ImageDisplayStateController : MonoBehaviour
{
    public GameObject[] imageDisplays;

    void Start()
    {
        string activeName = SaveManager.Instance.currentSave.ultimoImageDisplayAtivo;

        foreach (GameObject go in imageDisplays)
        {
            bool isActive = go.name == activeName;
            go.SetActive(isActive);
        }
    }
}
