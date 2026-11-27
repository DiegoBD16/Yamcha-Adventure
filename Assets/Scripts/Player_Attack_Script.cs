using UnityEngine;

public class Player_Attack_Script : MonoBehaviour
{
    public float fuerzaEmpuje = 10f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) return;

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
            return;
        }
        Boss_Controller boss = collision.GetComponentInParent<Boss_Controller>();
        if (boss != null)
        {
            Rigidbody2D rb = boss.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 forceDirection = (boss.transform.position - transform.position).normalized;
                rb.mass = 1;
                rb.AddForce(forceDirection * (fuerzaEmpuje * 0.5f), ForceMode2D.Impulse); 
            }
            boss.RecibirDanio();
        }
    }
}