using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    private Transform player;

    [SerializeField] private float speed;
    [SerializeField] private float offset;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void LateUpdate()
    {
        Vector3 newPosCam = new Vector3(player.position.x + offset, 0f, transform.position.z);
        transform.position = Vector3.Slerp(transform.position, newPosCam, speed * Time.deltaTime);
    }
    
}
