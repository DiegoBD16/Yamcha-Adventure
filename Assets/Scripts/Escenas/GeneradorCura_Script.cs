using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class GeneradorItems_Script : MonoBehaviour
{
    [Header("Configuración de Obstáculos")]
    [SerializeField] private GameObject prefabItem; 
    [SerializeField] private float tiempoEntreItems = 4f; 
    [SerializeField] private float alturaSobreJugador = 15f;   
    [SerializeField] private float rangoXAleatorio = 5f;      
    [SerializeField] private Slider barraSaludJugador;        

    private Transform jugadorTransform;

    private void Start()
    {
        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador != null)
        {
            jugadorTransform = objJugador.transform;
            
            if (barraSaludJugador == null)
            {
                barraSaludJugador = objJugador.GetComponentInChildren<Slider>();
            }
        }

        StartCoroutine(RutinaGenerarItems());
    }

    private IEnumerator RutinaGenerarItems()
    {
        while (true)
        {
            yield return new WaitForSeconds(tiempoEntreItems);

            if (jugadorTransform != null)
            {
                GenerarItemCaida();
            }
        }
    }

    private void GenerarItemCaida()
    {
        if (prefabItem == null || jugadorTransform == null) return;

        float offsetX = Random.Range(-rangoXAleatorio, rangoXAleatorio);
        float spawnX = jugadorTransform.position.x + offsetX;
        float spawnY = jugadorTransform.position.y + alturaSobreJugador;

        Vector2 posicionSpawn = new Vector2(spawnX, spawnY);
        GameObject nuevoItem = Instantiate(prefabItem, posicionSpawn, Quaternion.identity);
        Rigidbody2D rbItem = nuevoItem.GetComponent<Rigidbody2D>();
        if (rbItem == null)
        {
            rbItem = nuevoItem.AddComponent<Rigidbody2D>();
        }
        
        rbItem.bodyType = RigidbodyType2D.Dynamic;
        rbItem.gravityScale = 0.3f;                 
        rbItem.linearVelocity = Vector2.zero;     

        // Aseguramos que tenga un Collider
        Collider2D col = nuevoItem.GetComponent<Collider2D>();
        if (col == null)
        {
            nuevoItem.AddComponent<BoxCollider2D>();
        }

        ItemVida scriptDanio = nuevoItem.GetComponent<ItemVida>();
        if (scriptDanio == null)
        {
            scriptDanio = nuevoItem.AddComponent<ItemVida>();
        }
    }
}

// --- CLASE AUXILIAR PARA EL DAÑO DEL ASTEROIDE ---
public class ItemVida : MonoBehaviour
{
    private void Start()
    {
        Destroy(gameObject, 5f); 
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
            Player_Script player = objetoChocado.GetComponent<Player_Script>();
            Destroy(gameObject);
        }
        else if (objetoChocado.layer != LayerMask.NameToLayer("Ignore Raycast"))
        {
            Destroy(gameObject, 1.5f); 
        }
    }
}