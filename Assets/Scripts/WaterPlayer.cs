using UnityEngine;
using UnityEngine.UIElements;

public class WaterPlayer : Player
{
    public Bullet bulletPrefab;
    private float[] angles = { 0f, 30f, -30f };

    protected override void Attack()
    {
        // gecqua is so tuff and shoots a spread of 3 water bulletz yup
        foreach (float angle in angles)
        {
            if (lastDirection != Vector2.zero)
            {
                Vector2 direction = Quaternion.Euler(0, 0, angle) * lastDirection;

                Bullet newBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
                newBullet.SetDirection(direction);
            }
            // shoots right on default if the player hasn't moved yet, otherwise it will spawn a static bullet in place
            else
            {
                Vector2 direction = Quaternion.Euler(0, 0, angle) * Vector2.right;

                Bullet newBullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
                newBullet.SetDirection(direction);
            }
        }
    }

    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Grass")
        {
            Destroy(gameObject);
        }
    }
}
