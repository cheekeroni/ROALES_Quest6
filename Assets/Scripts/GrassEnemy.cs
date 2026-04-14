using UnityEngine;

public class GrassEnemy : Enemy
{
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "FireBullet")
        {
            Destroy(gameObject);
        }
    }
}
