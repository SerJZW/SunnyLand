using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelsManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject StartPanel;
    public GameObject PausePanel;
    public GameObject EndPanel;
    public GameObject DeathPanel;
    [Header("Buttons")]
    public GameObject PauseButton;
    public GameObject ResumeButton;
    public GameObject QuitButton;
    public GameObject RestartButton;
    // Start is called before the first frame update
    public void Start()
    {

    }

    // Update is called once per frame
    public void Update()
    {

    }
    public void Pause()
    {
        Time.timeScale = 0;
        StartPanel.SetActive(false);
        PausePanel.SetActive(true);
    }
    public void Resume()
    {
        Time.timeScale = 1;
        PausePanel.SetActive(false);
        StartPanel.SetActive(true);
    }
    public void Quit()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1.0f;
    }
    public void End()
    {
        Time.timeScale = 0;
        StartPanel.SetActive(false);
        EndPanel.SetActive(true);
    }
    public void Next()
    {
        SceneManager.LoadScene(2);
        Time.timeScale = 1.0f;
    }
    public void Next2()
    {
        SceneManager.LoadScene(3);
        Time.timeScale = 1.0f;
    }
    public void Death()
    {
        StartPanel.SetActive(false);
        DeathPanel.SetActive(true);
    }
    public void Retry()
    {

        SceneManager.LoadScene(1);
        Time.timeScale = 1.0f;
    }
    public void Retry2()
    {

        SceneManager.LoadScene(2);
        Time.timeScale = 1.0f;
    }
    public void Retry3()
    {

        SceneManager.LoadScene(3);
        Time.timeScale = 1.0f;
    }

}
