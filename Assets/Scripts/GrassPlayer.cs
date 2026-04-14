using UnityEngine;

public class GrassPlayer : Player
{
    public Bullet bulletPrefab;

    protected override void Attack()
    {
        Bullet newBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Fire")
        {
            Destroy(gameObject);
        }
    }
}
