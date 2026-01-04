using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Rigidbody2D rb;
    [SerializeField] private float speed;

    public int damage;

    [SerializeField] private GameObject expPrefab;      //Prefab da explosão

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, 5f);
    }


    private void FixedUpdate()
    {
        rb.linearVelocity = Vector2.right * speed;
    }

    //Função resposavel pela explosão
    public void Explosion()
    {
        GameObject e = Instantiate(expPrefab, transform.position, transform.rotation);     //Cria o efito de esplosão
        Destroy(e, 0.3f);   //tempo da animação da explosão
        Destroy(gameObject);
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.layer == 6)
        {
            //Explode o projetil
            Explosion();
        }
    }



}
