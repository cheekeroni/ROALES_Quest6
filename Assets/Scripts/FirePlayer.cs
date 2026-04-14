using UnityEngine;

public class FirePlayer : Player
{
    public Bullet bulletPrefab;

    protected override void Attack()
    {
        if (lastDirection != Vector2.zero)
        {
            Bullet newBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
            newBullet.SetDirection(lastDirection);
        }
        // shoots right on default if the player hasn't moved yet, otherwise it will spawn a static bullet in place
        else
        {
            Bullet newBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        }

    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Water")
        {
            Destroy(gameObject);
        }
    }
}
