using UnityEngine;

public class MusicManager : MonoBehaviour
{
    private static MusicManager instance;

    void Awake()
    {
        // Garante que só existe um MusicManager
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Mantém o GameObject ao mudar de cenas
        }
        else
        {
            Destroy(gameObject); // Evita duplicados
        }
    }
}
