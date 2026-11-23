using UnityEngine;

public class Fondo_Script : MonoBehaviour
{
    [Header("Velocidad de movimiento continuo en X")]
    [SerializeField] private float velocidadAutomaticaX = 0.05f; 

    private Material material;
    private float desplazamientoX;

    private void Awake()
    {
        material = GetComponent<SpriteRenderer>().material;
    }

    private void Update()
    {
        // Acumulamos el movimiento constante solo en el eje X
        desplazamientoX += velocidadAutomaticaX * Time.deltaTime;

        // Aplicamos el offset dejando el eje Y fijo a 0 (o al valor inicial)
        material.mainTextureOffset = new Vector2(desplazamientoX, 0f);
    }
}