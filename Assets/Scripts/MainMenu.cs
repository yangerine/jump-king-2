using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UIElements;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private InputSystemUIInputModule InputUI;

    [Header("Visilibity list")]
    [SerializeField] private GameObject gameObjectHide;
    [Tooltip("Show")]
    [SerializeField] private GameObject[] gameObjectsShow;
    [SerializeField] private GameObject SettingMenu;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObjectHide.SetActive(true);
        SettingMenu.SetActive(false);

        foreach (var item in gameObjectsShow)
        {
            item.SetActive(false);
        }
    }


    // Update is called once per frame
    void Update()
    {
        if (InputUI.leftClick.action.IsPressed())
        {
            gameObjectHide.SetActive(false) ;
            foreach (var item in gameObjectsShow)
            {
                item.SetActive(true);
            }
        }
    }

    public void OnNewGameButtonPress()
    {
        SceneManager.LoadScene("InGameScene");
    }

    public void OnContinueButtonPess()
    {
        Debug.Log("Load Scene: Last Loaded Scene");
    }

    public void OnOtherBabeButtonPress()
    {
        Debug.Log("You need to rescue the first Babe.");
    }

    public void OnSettingButtonPress()
    {
        Debug.Log("Load Scene: Setting");
        SettingMenu.SetActive(true);

    }

    public void OnShopButtonPress()
    {
        Debug.Log("Load Scene: Shop");
    }

    public void OnExitButtonPress()
    {
        if (SettingMenu.activeInHierarchy)
        {
            SettingMenu.SetActive(false);
        }
    }
}
