using UnityEngine;

public class Player : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;


    [Header("Move Settings:")]
    [SerializeField] private float speed;           //Velocidade do player


    [Header("Jump Settings:")]
    [SerializeField] private float jumpForce;       //Froça do pulo
    private bool isJumping;                         //Se verdadeira, está pulando

    [Header("Attack Settings:")]
    [SerializeField] private GameObject bulletPrefab;   //Prefab do projetil
    [SerializeField] private Transform firePoint;       //Posição do disparo

    [Header("Health Settings:")]
    [SerializeField] private int health;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        Jump();

        Fire();//Dispara o projetil
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(speed, rb.linearVelocity.y);
    }


    private void Jump()
    {
        if(Input.GetKeyDown(KeyCode.Space) && !isJumping)
        {
            rb.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
            anim.SetBool("Jumping", true);
            isJumping = true;
        }
    }

    //Função responsavel por disparar o projetil
    private void Fire()
    {
        if(Input.GetKeyDown(KeyCode.Z))
        {
            //Cria a bullet
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        }
    }

    /*------------------------------- MOBILE INPUTS ------------------------------------------------*/
    public void JumpMobile()
    {
        if(!isJumping)
        {
            rb.AddForce(new Vector2(0, jumpForce), ForceMode2D.Impulse);
            anim.SetBool("Jumping", true);
            isJumping = true;
        }
    }

    public void FireMobile()
    {
        //Cria a bullet
        Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
    }
    /*----------------------------------------------------------------------------------------------*/

    //Função resposavel pelo dano no player
    public void OnHit(int damage)
    {
        health -= damage;

        //VErifica se a vida é menor ou ingual a 0
        if(health <= 0)
        {
            GameManager.instance.ShowGameOver();
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.layer == 6)
        {
            anim.SetBool("Jumping", false);
            isJumping = false;
        }
    }



}
