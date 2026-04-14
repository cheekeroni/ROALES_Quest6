using UnityEngine;

public class FireEnemy : Enemy
{
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "WaterBullet")
        {
            Destroy(gameObject);
        }
    }
}
