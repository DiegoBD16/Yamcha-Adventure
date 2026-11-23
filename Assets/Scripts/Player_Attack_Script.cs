using UnityEngine;

public class Player_Attack_Script : MonoBehaviour
{
    public float fuerzaEmpuje = 10f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Ignoramos al propio jugador por si el collider del ataque toca su propio cuerpo
        if (collision.CompareTag("Player")) return;

        // Buscamos el script del enemigo en el objeto golpeado o en su padre
        Enemy_Controller enemigo = collision.GetComponentInParent<Enemy_Controller>();
        
        // Si lo que golpeamos NO es un enemigo (ej. suelo, pared, moneda), salimos sin error
        if (enemigo == null) return;

        // Aplicamos el empuje usando el Rigidbody2D del enemigo
        Rigidbody2D rb = enemigo.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            Vector2 forceDirection = (enemigo.transform.position - transform.position).normalized;
            rb.mass = 1;
            rb.AddForce(forceDirection * fuerzaEmpuje, ForceMode2D.Impulse);
        }

        enemigo.Morir();
    }
}
