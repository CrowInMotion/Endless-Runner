
using UnityEngine;

public class CameraTargetController : MonoBehaviour
{
    public Transform player;

    private float furthestX;


    //This script is attached to the camera target
    //It is used to allow the camera to follow the player while preventing the camera from moving left
    void Start()
    {
        furthestX = player.position.x;
    }

    void LateUpdate()
    {
        if (player)
        {
            furthestX = Mathf.Max(furthestX, player.position.x);

            transform.position = new Vector3(furthestX, transform.position.y, transform.position.z);
        }
    }
}
