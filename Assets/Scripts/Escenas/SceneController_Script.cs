using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
public class SceneController_Script : MonoBehaviour
{
    void Update()
    {
        SalirDelJuego();
    }
    void SalirDelJuego()
    {
        if (Keyboard.current.escapeKey.isPressed)
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
    
}
