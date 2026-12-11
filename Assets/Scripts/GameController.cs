using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour {
    public void Pausa() {
        SceneManager.LoadScene("Menu"); // Substitui pelo nome da cena do menu
    }
}