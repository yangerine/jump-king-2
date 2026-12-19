using UnityEngine;

public class CameraCheck : MonoBehaviour
{
    [SerializeField] private Camera camera;
    [SerializeField] private Collider2D upperCheck;
    [SerializeField] private Collider2D lowerCheck;

    [SerializeField] private float cameraDistance;


    private void OnTriggerEnter2D(Collider2D collision) 
    {
        if (collision == upperCheck)
        {
            camera.transform.position = new Vector3(camera.transform.position.x,
                                    camera.transform.position.y + cameraDistance, camera.transform.position.z);
            //Debug.LogError("cam up");
        }
        else if (collision == lowerCheck)
        {
            camera.transform.position = new Vector3(camera.transform.position.x,
                                    camera.transform.position.y - cameraDistance, camera.transform.position.z);
        }
    }

}
