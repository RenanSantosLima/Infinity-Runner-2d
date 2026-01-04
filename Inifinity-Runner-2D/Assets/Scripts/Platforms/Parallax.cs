using UnityEngine;

public class Parallax : MonoBehaviour
{
    [SerializeField] private Transform cam;
    [SerializeField] private float parallaxFactor;

    private float startPos;
    private float length;

    private void Start()
    {
        startPos = transform.position.x;
        length = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    private void Update()
    {
        //Calcula o limite do backgound para reposiionar
        float reposition = cam.transform.position.x * (1 - parallaxFactor);
        //Calcula a distancia para movimentar
        float distance = cam.transform.position.x * parallaxFactor;

        transform.position = new Vector3(startPos + distance, transform.position.y, transform.position.z);

        if(reposition > startPos + length)
        {
            startPos += length;
        }
    }
}
