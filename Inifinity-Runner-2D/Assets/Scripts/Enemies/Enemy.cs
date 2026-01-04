using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Health Settings:")]
    [SerializeField] private int health;
    public int damage;

    public virtual void ApplyDamage(int dmg)
    {
        health -= dmg;

        if(health <= 0)
        {
            Destroy(gameObject);
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D collider)
    {
        if(collider.CompareTag("Bullet"))
        {
            int dmg = collider.GetComponent<Projectile>().damage;
            collider.GetComponent<Projectile>().Explosion();
            ApplyDamage(dmg);
        }
    }




}
