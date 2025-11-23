using UnityEngine;

public class BossEnemy : Enemy
{
    [SerializeField] GameObject bulletPrefabs;
    [SerializeField] Transform firePoint;
    [SerializeField] float nomalBulletSpeed = 20f;
    [SerializeField] float circleBulletSpeed = 20f;
    float hpValue = 50f;
    [SerializeField] GameObject miniEnemy;
    [SerializeField] float skillCoolDown = 3f;
    [SerializeField] float nextSkillTime = 2f;
    [SerializeField] GameObject usbPrefabs;
    protected override void Update()
    {
        base.Update();
        if (Time.time >= nextSkillTime)
        {
            UseSkill();
        }
    }

    public override void Die()
    {
        Instantiate(usbPrefabs, transform.position, Quaternion.identity);
        base.Die();
    }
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


    void FireNomalBullet()
    {
        if (player != null)
        {
            Vector3 directionToPlayer = player.transform.position - firePoint.position;
            directionToPlayer.Normalize();

            GameObject bullet = Instantiate(bulletPrefabs, firePoint.position, Quaternion.identity);
            EnemyBullet enemyBullet = bullet.GetComponent<EnemyBullet>();
            enemyBullet.SetMoveDirection(directionToPlayer * nomalBulletSpeed);
            Debug.Log("direction : " + directionToPlayer);
        }
    }

    void FireBulletCircle()
    {
        const float bulletCount = 12;
        float angleStep = 360 / bulletCount;
        for (int i = 0; i < bulletCount; i++)
        {
            float angle = (i * angleStep) * Mathf.Deg2Rad;
            Vector3 bulletDirection = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0);
            GameObject bullet = Instantiate(bulletPrefabs, transform.position, Quaternion.identity);
            EnemyBullet enemyBullet = bullet.GetComponent<EnemyBullet>();
            enemyBullet.SetMoveDirection(bulletDirection);
        }
    }

    void SelfHeal(float hpAmmount)
    {
        currentHp = Mathf.Min(currentHp + hpAmmount, maxHp);
        UpdateHpBar();
    }

    void GenMiniEnemy()
    {
        Instantiate(miniEnemy, transform.position, Quaternion.identity);
    }

    void Telepost()
    {
        if (player != null)
        {
            transform.position = player.transform.position;
        }
    }

    void ChooseRandomSkill()
    {
        int randomSkill = Random.Range(0, 5);
        switch (randomSkill)
        {
            case 0:
                FireNomalBullet();
                break;
            case 1:
                FireBulletCircle();
                break;
            case 2:
                SelfHeal(hpValue);
                break;
            case 3:
                GenMiniEnemy();
                break;
            case 4:
                Telepost();
                break;
        }
    }

    void UseSkill()
    {
        nextSkillTime = Time.time + skillCoolDown;
        ChooseRandomSkill();
    }
}
