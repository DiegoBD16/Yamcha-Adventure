using UnityEngine;

public class Player_Attack_Script : MonoBehaviour
{
    public float fuerzaEmpuje = 10f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Ignoramos al propio jugador
        if (collision.CompareTag("Player")) return;

        // 1. COMPROBACIÓN PARA ENEMIGOS NORMALES
        Enemy_Controller enemigo = collision.GetComponentInParent<Enemy_Controller>();
        if (enemigo != null)
        {
            Rigidbody2D rb = enemigo.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 forceDirection = (enemigo.transform.position - transform.position).normalized;
                rb.mass = 1;
                rb.AddForce(forceDirection * fuerzaEmpuje, ForceMode2D.Impulse);
            }

            enemigo.Morir();
            return; // Salimos para que no siga buscando
        }

        // 2. COMPROBACIÓN PARA EL BOSS
        Boss_Controller boss = collision.GetComponentInParent<Boss_Controller>();
        if (boss != null)
        {
            Rigidbody2D rb = boss.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 forceDirection = (boss.transform.position - transform.position).normalized;
                rb.mass = 1;
                rb.AddForce(forceDirection * (fuerzaEmpuje * 0.5f), ForceMode2D.Impulse); // Un empuje un poco menor al ser un jefe pesado
            }

            // Llamamos a la función de daño del Boss (le quita 25 y activa el trigger "danio")
            boss.RecibirDanio();
        }
    }
}