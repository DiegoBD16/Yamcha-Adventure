using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Boss_Controller : MonoBehaviour
{
    [Header("Estadísticas del Boss")]
    [SerializeField] private float vidaMaxima = 200f;
    private float vidaActual;
    [SerializeField] private float velocidadMovimiento = 3f;
    [SerializeField] private float distanciaCambioAtaque = 4f; 
    [SerializeField] private float distanciaMinimaAtaque = 1.2f;
    [SerializeField] private float tiempoEsperaInicial = 5f; 
    [SerializeField] private float tiempoEntreAtaques = 3f; 

    [Header("Referencias UI y Jugador")]
    [SerializeField] private Slider sliderVidaBoss; 
    private Transform jugador;

    [Header("Al Morir")]
    [SerializeField] private GameObject objetoAActivar; // <--- Arrastra aquí el GameObject que quieres activar y mover

    [Header("Audio (SFX)")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clipAtaqueCorto;  
    [SerializeField] private AudioClip clipAtaqueLargo;  
    [SerializeField] private AudioClip clipDanio;        

    [Header("Control Interno")]
    private Rigidbody2D cuerpo;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private bool estaAtacando = false;
    private bool enCooldownAtaque = false; 
    private bool estaMuerto = false;
    private bool esInvulnerable = false;
    private bool puedeMoverse = false; 

    void Start()
    {
        vidaActual = vidaMaxima;
        cuerpo = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (cuerpo != null)
        {
            cuerpo.gravityScale = 0f; 
            cuerpo.freezeRotation = true; 
            cuerpo.mass = 5000f; 
        }

        if (sliderVidaBoss != null)
        {
            sliderVidaBoss.maxValue = vidaMaxima;
            sliderVidaBoss.value = vidaActual;
        }

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        GameObject objJugador = GameObject.FindGameObjectWithTag("Player");
        if (objJugador != null)
        {
            jugador = objJugador.transform;
        }

        StartCoroutine(EsperarAlInicio());
    }

    private IEnumerator EsperarAlInicio()
    {
        puedeMoverse = false;
        if (cuerpo != null)
        {
            cuerpo.linearVelocity = Vector2.zero;
        }
        animator.SetBool("moviendose", false);

        yield return new WaitForSeconds(tiempoEsperaInicial);

        puedeMoverse = true;
    }

    void Update()
    {
        if (estaMuerto || !puedeMoverse || jugador == null || estaAtacando) return;

        float distanciaAlJugador = Vector2.Distance(transform.position, jugador.position);

        VoltearHaciaJugador();

        if (enCooldownAtaque)
        {
            PerseguirSinAtacar();
            return;
        }

        if (distanciaAlJugador <= distanciaMinimaAtaque)
        {
            DetenerMovimientoFisico();
            animator.SetBool("moviendose", false);
            StartCoroutine(EjecutarAtaque("attack", 1.5f, clipAtaqueCorto)); 
        }
        else if (distanciaAlJugador > distanciaMinimaAtaque && distanciaAlJugador <= distanciaCambioAtaque)
        {
            PerseguirYAtacar("attack", 1.5f, clipAtaqueCorto);
        }
        else
        {
            PerseguirYAtacar("longAttack", 2.0f, clipAtaqueLargo);
        }
    }

    private void PerseguirYAtacar(string tipoAtaque, float duracionAnimacion, AudioClip clipSonido)
    {
        Vector2 direccion = (jugador.position - transform.position).normalized;
        cuerpo.linearVelocity = direccion * velocidadMovimiento;
        animator.SetBool("moviendose", true);

        float distanciaAlJugador = Vector2.Distance(transform.position, jugador.position);
        if (distanciaAlJugador <= distanciaCambioAtaque + 0.5f)
        {
            DetenerMovimientoFisico();
            animator.SetBool("moviendose", false);
            StartCoroutine(EjecutarAtaque(tipoAtaque, duracionAnimacion, clipSonido));
        }
    }

    private void PerseguirSinAtacar()
    {
        Vector2 direccion = (jugador.position - transform.position).normalized;
        cuerpo.linearVelocity = direccion * velocidadMovimiento;
        animator.SetBool("moviendose", true);
    }

    private void DetenerMovimientoFisico()
    {
        if (cuerpo != null)
        {
            cuerpo.linearVelocity = Vector2.zero;
        }
    }

    private void VoltearHaciaJugador()
    {
        if (jugador.position.x < transform.position.x)
        {
            spriteRenderer.flipX = true; 
            animator.SetBool("right", false); 
        }
        else
        {
            spriteRenderer.flipX = false; 
            animator.SetBool("right", true);  
        }
    }

    private IEnumerator EjecutarAtaque(string triggerAtaque, float duracion, AudioClip clipSonido)
    {
        estaAtacando = true;
        DetenerMovimientoFisico();
        animator.SetBool("moviendose", false);

        animator.SetTrigger(triggerAtaque);

        if (audioSource != null && clipSonido != null)
        {
            audioSource.PlayOneShot(clipSonido);
        }

        yield return new WaitForSeconds(duracion);

        estaAtacando = false;

        enCooldownAtaque = true;
        yield return new WaitForSeconds(tiempoEntreAtaques);
        enCooldownAtaque = false;
    }

    public void RecibirDanio()
    {
        if (estaMuerto || esInvulnerable) return;

        vidaActual -= 25f;

        if (sliderVidaBoss != null)
        {
            sliderVidaBoss.value = vidaActual;
        }

        if (audioSource != null && clipDanio != null)
        {
            audioSource.PlayOneShot(clipDanio);
        }

        animator.SetTrigger("danio");

        if (cuerpo != null)
        {
            cuerpo.linearVelocity = Vector2.zero;
        }

        if (vidaActual <= 0f)
        {
            MorirBoss();
        }
        else
        {
            StartCoroutine(RutinaInvulnerabilidadTemporal());
        }
    }

    private IEnumerator RutinaInvulnerabilidadTemporal()
    {
        esInvulnerable = true;
        yield return new WaitForSeconds(0.2f); 
        esInvulnerable = false;
    }

    private void MorirBoss()
    {
        estaMuerto = true;
        DetenerMovimientoFisico();
        cuerpo.simulated = false;
        animator.SetBool("moviendose", false);

        // Si hay un objeto asignado, lo movemos a la posición del Boss y lo activamos
        if (objetoAActivar != null)
        {
            objetoAActivar.transform.position = transform.position;
            objetoAActivar.transform.rotation = transform.rotation;
            objetoAActivar.SetActive(true);
        }

        Debug.Log("¡El Boss ha sido derrotado y el objeto ha sido activado en su posición!");

        // Desactiva el Boss
        gameObject.SetActive(false); 
    }
}