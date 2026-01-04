using UnityEngine;

public class BombEnemy : Enemy
{
    [SerializeField] private GameObject bombPrefab;     //Prefab da bomba
    [SerializeField] private Transform firePoint;       //Ponto do disparo

    [SerializeField] private float throwTime;           //Tempo para disparar a bombam
    private float throwCount;                           //Armazena o tempo para disparo

    private Player player;                              //Referencia do player

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();
    }


    private void Update()
    {
        throwCount += Time.deltaTime;

        //VErifica se deu o tempo do disparo
        if(throwCount >= throwTime)
        {
            //Faz o disparo
            Instantiate(bombPrefab, firePoint.position, firePoint.rotation);
            //reinicia o tempo
            throwCount = 0f;
        }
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
