using System.Collections.Generic;
using UnityEngine;

public class SpawnPlatform : MonoBehaviour
{
    [SerializeField] private List<GameObject> platforms = new List<GameObject>();       //Armazena os prefabs das plataformas usdadas
    private List<Transform> currentPlatforms = new List<Transform>();                   //Armazena as plataformas geradas na cena

    private Transform player;           //Armazena as informações do player
    private Transform currentPlatformPoint;  //Plataform atual
    private int platformIndex;          //Identifica a plataforma
    private float offset;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        //Criando as plataformas no jogo
        for(int i = 0; i < platforms.Count; i++)
        {
            Transform p = Instantiate(platforms[i], new Vector2(i * 30, -4.5f), transform.rotation).transform;
            currentPlatforms.Add(p);
            offset += 30f;
        }

        //Armazenando o ponto final da plataforma atual
        currentPlatformPoint = currentPlatforms[platformIndex].GetComponent<Platform>().finalPoint;
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        //Calcula a distancia do player da plataforma atual
        float distance = player.position.x - currentPlatformPoint.position.x;

        //Se a distancia for maior que 1, 
        //recicla a plataforma (manda para frente)
        if(distance > 1)
        {
            //Recicla a plataforma
            Recycle(currentPlatforms[platformIndex].gameObject);
            platformIndex++;

            //Verifica se o platformIndex é maior 
            //que a lista currentPlatoforms
            if(platformIndex > currentPlatforms.Count - 1)
            {
                platformIndex = 0;
            }

            //Armazenando o ponto final da plataforma atual
            currentPlatformPoint = currentPlatforms[platformIndex].GetComponent<Platform>().finalPoint;
        }
    }

    //Função responsavel por reciclar a plataforma
    private void Recycle(GameObject platfrom)
    {
        platfrom.transform.position = new Vector2(offset, -4.5f);   //Reposiciona a plataforma
        
        if(platfrom.GetComponent<Platform>().spawnObj != null)
        {
            platfrom.GetComponent<Platform>().spawnObj.Spawn();         //Verifica se fio destruido o inimigo
        }
        
        offset += 30f;
    }

}
