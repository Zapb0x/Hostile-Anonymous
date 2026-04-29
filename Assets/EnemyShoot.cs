using UnityEngine;

public class EnemyShoot : MonoBehaviour 
{
    [SerializeField] private float attackCooldown;
    [SerializeField] private Transform EnemyFirepoint;
    [SerializeField] private GameObject[] Bullet;
    private float cooldownTimer;

    private void Attack()
    {
        cooldownTimer = 0;
        Bullet[FindBullet()].transform.position = EnemyFirepoint.position;
        Bullet[FindBullet()].GetComponent<EnemyProjectile>().SetDirection(Mathf.Sign(transform.localScale.x));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Attack();
    }

    private int FindBullet()
    {
        for (int i = 0; i < Bullet.Length; i++)
        {
            if (!Bullet[i].activeInHierarchy)
                return i;
        }
        return 0;
    }
    private void Update()
    {
        cooldownTimer += Time.deltaTime;

        if (cooldownTimer >= attackCooldown)
            Attack();
    }

}
