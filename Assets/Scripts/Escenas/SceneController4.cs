using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;
using TMPro;

public class SceneController4_Script : MonoBehaviour
{
    [SerializeField] private GameObject prefabEnemigo;
    [SerializeField] private GameObject objetoObjetivo;
    [SerializeField] private int puntosParaObjetivo = 1500;
    [SerializeField] private float tiempoEntreSpawns = 5f;
    [SerializeField] private TextMeshProUGUI textoPuntuacion;
    [SerializeField] private float margenIzquierdo = -8f;
    [SerializeField] private float margenDerecho = 8f;
    [SerializeField] private float margenInferior = -4f;
    [SerializeField] private float margenSuperior = 4f;
    [SerializeField] private int maximoEnemigosSimultaneos = 10;
    [SerializeField] private GameObject jugador;
    private bool objetivoActivado = false;

    private void Start()
    {
        if (objetoObjetivo != null)
        {
            objetoObjetivo.SetActive(false);
        }

        if (textoPuntuacion != null)
        {
            textoPuntuacion.text = "Puntos: " + Enemy_Controller.puntuacionTotal;
        }

        StartCoroutine(RutinaGenerarEnemigos());
    }

    private void Update()
    {
        if (!objetivoActivado && Enemy_Controller.puntuacionTotal >= puntosParaObjetivo)
        {
            objetivoActivado = true;
            if (objetoObjetivo != null)
            {
                objetoObjetivo.SetActive(true);
            }
        }
    }

    private IEnumerator RutinaGenerarEnemigos()
    {
        while (!objetivoActivado)
        {
            yield return new WaitForSeconds(tiempoEntreSpawns);

            if (objetivoActivado) yield break;

            if (maximoEnemigosSimultaneos <= 0 || transform.childCount < maximoEnemigosSimultaneos)
            {
                GenerarEnemigo();
            }
        }
    }

    private void GenerarEnemigo()
    {
        if (prefabEnemigo == null) return;

        float posX = Random.Range((jugador.transform.position.x + 10), (jugador.transform.position.x - 10));
        float posY = Random.Range((jugador.transform.position.y + 5), (jugador.transform.position.y - 5));
        Vector2 posicionAleatoria = new Vector2(posX, posY);

        GameObject nuevoEnemigo = Instantiate(prefabEnemigo, posicionAleatoria, Quaternion.identity, transform);

        Rigidbody2D rbEnemigo = nuevoEnemigo.GetComponent<Rigidbody2D>();
        if (rbEnemigo != null)
        {
            rbEnemigo.gravityScale = 0f;
        }

        Enemy_Controller scriptEnemigo = nuevoEnemigo.GetComponent<Enemy_Controller>();
        if (scriptEnemigo != null)
        {
            scriptEnemigo.AsignarTextoPuntuacion(textoPuntuacion);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Vector3 centro = new Vector3((margenIzquierdo + margenDerecho) / 2f, (margenInferior + margenSuperior) / 2f, 0f);
        Vector3 tamano = new Vector3(Mathf.Abs(margenDerecho - margenIzquierdo), Mathf.Abs(margenSuperior - margenInferior), 0f);
        Gizmos.DrawWireCube(centro, tamano);
    }
}
