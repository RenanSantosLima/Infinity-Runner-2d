using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemies : MonoBehaviour
{
    [SerializeField] private List<GameObject> enemiesList = new List<GameObject>();     //Lista de inimigos

    [SerializeField] private float spawnTimer;      //Tempo de spawnar um inimigo na cena
    private float timerCount;                       //Armazena o tempo decorrido, para spawnar o inimigo

    private void Start()
    {
        
    }

    private void Update()
    {
        timerCount += Time.deltaTime;

        if(timerCount >= spawnTimer)
        {
            //Cria um inimigo
            SpawnEnemy();
            timerCount = 0f;
        }
    }

    //Função responsavel por criar o inimigo na cena
    private void SpawnEnemy()
    {
        Instantiate(enemiesList[Random.Range(0, enemiesList.Count)], transform.position + new Vector3(0f, Random.Range(0f, 3f), 0f), transform.rotation);
    }




}
