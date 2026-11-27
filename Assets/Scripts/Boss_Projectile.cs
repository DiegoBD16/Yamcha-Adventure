using UnityEngine;

public class Boss_Projectile : MonoBehaviour
{
    [SerializeField] private float velocidad = 10f;
    [SerializeField] private float tiempoDeVida = 5f; 
    private Rigidbody2D rbProyectil;
    private Vector2 direccionMovimiento;
    private bool inicializado = false;

    void Awake()
    {
        rbProyectil = GetComponent<Rigidbody2D>();
        if (rbProyectil != null)
        {
            rbProyectil.bodyType = RigidbodyType2D.Dynamic;
            rbProyectil.gravityScale = 0f; 
            rbProyectil.freezeRotation = true;
        }
    }

    public void Inicializar(Vector2 direccion)
    {
        direccionMovimiento = direccion.normalized;
        inicializado = true;

        float angulo = Mathf.Atan2(direccionMovimiento.y, direccionMovimiento.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angulo));

        if (rbProyectil != null)
        {
            rbProyectil.linearVelocity = direccionMovimiento * velocidad;
        }

        Destroy(gameObject, tiempoDeVida);
    }

    void FixedUpdate()
    {
        if (!inicializado) return;

        if (rbProyectil != null)
        {
            rbProyectil.linearVelocity = direccionMovimiento * velocidad;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Enemigo"))
        {
            return;
        }

        if (collision.CompareTag("Ground"))
        {
            Destroy(gameObject);
            return;
        }

        Player_Script jugador = collision.GetComponent<Player_Script>();
        if (jugador == null)
        {
            jugador = collision.GetComponentInParent<Player_Script>();
        }

        if (jugador != null)
        {
            jugador.RecibirDanio();
            Destroy(gameObject);
        }
    }
}