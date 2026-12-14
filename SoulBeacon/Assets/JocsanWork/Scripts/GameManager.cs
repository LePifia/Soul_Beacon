using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public GameState CurrentState { get; private set; }

    public TextMeshProUGUI numerosRandomtext;
    float numeros;
    [Header("Game UI")]
    [SerializeField] private GameObject pausePanel;


    private void Awake()
    {
        instance = this;
    }


    private void Start()
    {
        pausePanel.SetActive(false);
        StartGame();
    }


    private void Update()
    {
        //Esto solo es para comprobar que funciona lo el tiempo cuando pausamos
        numeros += 1f * Time.deltaTime;
        numerosRandomtext.text = numeros.ToString();
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseGame();
        }
    }


    public void ChangeState(GameState newState)
    {
        CurrentState = newState;


        //Que no avance el tiempo si el estado del juego no es jugando
        if (newState == GameState.Playing)
        {
            Time.timeScale = 1f;
        }
        else
        {
            Time.timeScale = 0f;
        }


        //Que aparezca el panel de pausa si el estado es igual a pausado
        if (newState == GameState.Paused)
        {
            pausePanel.SetActive(true);
            Debug.Log("Paused");
        }
        else
        {
            pausePanel.SetActive(false);
            Debug.Log("Playing");
        }
    }


    public void StartGame()
    {
        ChangeState(GameState.Playing);
    }


    public void PauseGame()
    {
        ChangeState(GameState.Paused);
    }


    public void ResumeGame()
    {
        ChangeState(GameState.Playing);
    }

    public void GoMainMenu()
    {
        SceneManager.LoadScene("MainMenu");
    }


}