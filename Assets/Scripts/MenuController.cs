using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour {
    public void Continuar() {
        SceneManager.LoadScene("Jogo"); // Substitui pelo nome da cena
    }

    public void Sair() {
        Application.Quit(); // Fecha o jogo
    }
}
