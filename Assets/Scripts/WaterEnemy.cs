using UnityEngine;

public class WaterEnemy : Enemy
{
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "GrassBullet")
        {
            Destroy(gameObject);
        }
    }
}
