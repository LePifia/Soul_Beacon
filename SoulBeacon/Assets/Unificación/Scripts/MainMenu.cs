using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{

    [Header("Panels")]
    public GameObject settingPanel;
    public GameObject creditsPanel;




    private void Start()
    {
        settingPanel.SetActive(false);
        creditsPanel.SetActive(false);
    }


    public void Continue()
    {

    }


    public void GameStart()
    {
        SceneManager.LoadScene("MainGame");
    }


    public void Settings()
    {
        settingPanel.SetActive(true);
    }


    public void Quit()
    {

        //De momento pongo un debug para ver que funciona
        Debug.Log("HAS SALIDO PERRO");
        Application.Quit();
    }


    public void Credtis()
    {
        creditsPanel.SetActive(true);
    }


    public void GoBack()
    {
        settingPanel.SetActive(false);
        creditsPanel.SetActive(false);
    }
}
