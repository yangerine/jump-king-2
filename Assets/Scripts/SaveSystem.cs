using UnityEngine;

public class SaveSystem : MonoBehaviour
{
    private float lastXpos;
    private float lastYpos;
    private Vector3 cameraPos;

    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Camera cam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadGame();
    }

    private void Update()
    {
        lastXpos = rb.position.x;
        lastYpos = rb.position.y;
        //cameraPos = cam.transform.position;
    }

    public void SaveGame()
    {
        PlayerPrefs.SetFloat("xPos", lastXpos);
        PlayerPrefs.SetFloat("yPos", lastYpos);

        PlayerPrefs.Save();
    }

    public void LoadGame()
    {
        lastXpos = PlayerPrefs.GetFloat("xPos");
        lastYpos = PlayerPrefs.GetFloat("yPos");
    }

}
