using UnityEngine;

public class Bomb : MonoBehaviour
{
    private Rigidbody2D rb;

    [SerializeField] private float xAxis;   //Força do eixo x
    [SerializeField] private float yAxis;   //Força do eixo y
    [SerializeField] private int damage;

    private Player player;                  //Referencia do player

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
        rb = GetComponent<Rigidbody2D>();
        rb.AddForce(new Vector2(xAxis, yAxis), ForceMode2D.Impulse);

        Destroy(gameObject, 5f);
    }


    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.CompareTag("Player"))
        {
            player.OnHit(damage);
        }
    }



}
