using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class GeneradorObstaculos_Script : MonoBehaviour
{
    [Header("Configuración de Obstáculos")]
    [SerializeField] private GameObject prefabObstaculo; 
    [SerializeField] private float tiempoEntreObstaculos = 4f; 
    [SerializeField] private float alturaSobreJugador = 15f;   
    [SerializeField] private float rangoXAleatorio = 5f;      
    [SerializeField] private Slider barraSaludJugador;        

    private Transform jugadorTransform;

    private void Start()
    {
        // Buscar al jugador en la escena automáticamente
        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador != null)
        {
            jugadorTransform = objJugador.transform;
            
            if (barraSaludJugador == null)
            {
                barraSaludJugador = objJugador.GetComponentInChildren<Slider>();
            }
        }

        // Iniciamos la rutina para que comiencen a caer asteroides
        StartCoroutine(RutinaGenerarObstaculos());
    }

    private IEnumerator RutinaGenerarObstaculos()
    {
        while (true)
        {
            yield return new WaitForSeconds(tiempoEntreObstaculos);

            if (jugadorTransform != null)
            {
                GenerarObstaculoCaida();
            }
        }
    }

    private void GenerarObstaculoCaida()
    {
        if (prefabObstaculo == null || jugadorTransform == null) return;

        // Calcula la posición X aleatoria entre -5 y 5 respecto al jugador actual
        float offsetX = Random.Range(-rangoXAleatorio, rangoXAleatorio);
        float spawnX = jugadorTransform.position.x + offsetX;
        
        // Calcula la posición Y a 15 unidades de altura por encima del jugador
        float spawnY = jugadorTransform.position.y + alturaSobreJugador;

        Vector2 posicionSpawn = new Vector2(spawnX, spawnY);

        // Instancia el obstáculo
        GameObject nuevoObstaculo = Instantiate(prefabObstaculo, posicionSpawn, Quaternion.identity);

        // Aseguramos el Rigidbody2D para que caiga por gravedad
        Rigidbody2D rbObstaculo = nuevoObstaculo.GetComponent<Rigidbody2D>();
        if (rbObstaculo == null)
        {
            rbObstaculo = nuevoObstaculo.AddComponent<Rigidbody2D>();
        }
        
        rbObstaculo.bodyType = RigidbodyType2D.Dynamic;
        rbObstaculo.gravityScale = 0.7f;                 
        rbObstaculo.linearVelocity = Vector2.zero;     

        // Aseguramos que tenga un Collider
        Collider2D col = nuevoObstaculo.GetComponent<Collider2D>();
        if (col == null)
        {
            nuevoObstaculo.AddComponent<BoxCollider2D>();
        }

        // Añadimos el script de daño al asteroide si no lo tiene
        ObstaculoDanino scriptDanio = nuevoObstaculo.GetComponent<ObstaculoDanino>();
        if (scriptDanio == null)
        {
            scriptDanio = nuevoObstaculo.AddComponent<ObstaculoDanino>();
        }
    }
}

// --- CLASE AUXILIAR PARA EL DAÑO DEL ASTEROIDE ---
public class ObstaculoDanino : MonoBehaviour
{
    private void Start()
    {
        // Se autodestruye a los 10 segundos por seguridad si no choca con nada
        Destroy(gameObject, 10f); 
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        VerificarColision(collision.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        VerificarColision(collision.gameObject);
    }

    private void VerificarColision(GameObject objetoChocado)
    {
        if (objetoChocado.CompareTag("Player"))
        {
            // Llama directamente a la función de daño del jugador
            Player_Script player = objetoChocado.GetComponent<Player_Script>();
            if (player != null)
            {
                player.RecibirDanio();
            }

            // Destruye el asteroide al impactar
            Destroy(gameObject);
        }
        else if (objetoChocado.layer != LayerMask.NameToLayer("Ignore Raycast"))
        {
            // Si toca el suelo o plataformas, se destruye poco después
            Destroy(gameObject, 1.5f); 
        }
    }
}