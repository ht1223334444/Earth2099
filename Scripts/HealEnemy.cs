using UnityEngine;

public class HealEnemy : Enemy
{
    [SerializeField] float healValue = 20f;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (player != null)
            {
                player.TakeDame(enterDamage);
            }
        }
    }


    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (player != null)
            {
                player.TakeDame(stayDamage);
            }
        }
    }

    public override void Die()
    {
        HealPlayer();
        base.Die();
    }

    void HealPlayer()
    {
        if (player != null)
        {
            player.Heal(healValue);
        }
    }
}
