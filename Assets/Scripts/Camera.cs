using UnityEngine;

public class Camera : MonoBehaviour
{
    [SerializeField] private Camera camera;
    [SerializeField] private GameObject player;
    [SerializeField] private Collider2D upperCheck;
    [SerializeField] private Collider2D lowerCheck;

    private float nextPosition = 10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

}
