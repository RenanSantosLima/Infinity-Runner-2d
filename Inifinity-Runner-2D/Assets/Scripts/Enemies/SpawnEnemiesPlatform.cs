using System.Collections.Generic;
using UnityEngine;

public class SpawnEnemiesPlatform : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;                            //Prefab do inimigo
    private GameObject currentEnemy;
    [SerializeField] private List<Transform> points = new List<Transform>();    //Lista dos pontos de spawn

    private void Start()
    {
        CreateEnemy();
    }


    private void CreateEnemy()
    {
        //Sorteia um numero dentro do tmanaho da lista
        int pos = Random.Range(0, points.Count);
        GameObject e = Instantiate(enemyPrefab, points[pos].position, points[pos].rotation);
        currentEnemy = e;
    }


    //Função responsavel por spawnar um inimigo
    //se ele for destruido
    public void Spawn()
    {
        //Verifica se o inimigo foi destruido
        if(currentEnemy == null)
        {
            //Cria um novo inimigo
            CreateEnemy();
        }
    }


}
