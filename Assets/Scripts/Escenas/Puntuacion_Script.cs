using UnityEngine;
using UnityEngine.SceneManagement;

public class Puntuacion_Script : MonoBehaviour
{
    // Esto asegura que el objeto persista entre escenas para escuchar cuándo cambias de nivel
    private void Awake()
    {
        // Evitamos duplicados si vuelves a entrar a una escena donde ya existe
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
        // Nos suscribimos al evento de cambio de escena
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        // Nos des suscribimos para evitar errores de memoria
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // AQUÍ ELIGES: Si el nombre de la escena cargada es tu Menú Principal, reseteamos los puntos.
        // (Cambia "MainMenu" por el nombre exacto de tu escena de menú)
        if (scene.name == "MainMenu")
        {
            Enemy_Controller.puntuacionTotal = 0;
            Debug.Log("Puntuación reiniciada a 0 al volver al menú principal.");
        }
    }
}