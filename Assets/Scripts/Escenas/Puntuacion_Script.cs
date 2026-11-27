using UnityEngine;
using UnityEngine.SceneManagement;

public class Puntuacion_Script : MonoBehaviour
{
    private void Awake()
    {
        int numControladores = FindObjectsByType<Puntuacion_Script>(FindObjectsSortMode.None).Length;
        if (numControladores > 1)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "MainMenu")
        {
            Enemy_Controller.puntuacionTotal = 0;
            Debug.Log("Puntuación reiniciada a 0 al volver al menú principal.");
        }
    }
}