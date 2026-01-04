using UnityEngine;

public class FlyEnemy : Enemy
{
    private Rigidbody2D rb;
    [SerializeField] private float speed;

    private Player player;                  //Referencia do player

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>(); //Referencia do player
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, 5f);
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = Vector2.left * speed;
    }

    protected override void OnTriggerEnter2D(Collider2D collider)
    {
        base.OnTriggerEnter2D(collider);
        if(collider.CompareTag("Player"))
        {
            player.OnHit(damage);
        }
    }

}
