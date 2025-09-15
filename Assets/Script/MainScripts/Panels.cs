using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Panels : MonoBehaviour
{
    [Header("Panels")]
    public GameObject MenuPanel;
    public GameObject LeaderBoardPanel;
    public GameObject RateUsPanel;
    public GameObject SettingPanel;
    public GameObject ExitPanel;
    public GameObject LevelSelectPanel;
    public GameObject ShopPanel;
    [Header("Buttons")]
    [Space]
    public GameObject BackButton;
    public GameObject ExitButton;
    public GameObject SettingButton;
    public GameObject RateUsButton;
    public GameObject LeaderBoardButton;
    public GameObject NoButton;
    public GameObject YesButton;
    public GameObject PlayButton;
    public GameObject ShopButton;
   

    [Header("GetSetText")]
    public TMP_Text GemCount;
    public TMP_Text CherryCount;

    public static int gemcount;
    public static int cherrycount;

    // Start is called before the first frame update
    void Start()
    {
        gemcount = PlayerPrefs.GetInt("gem", gemcount);
        cherrycount = PlayerPrefs.GetInt("cherry", cherrycount);

    }
   

    // Update is called once per frame
    void Update()
    {
        GemCount.text = gemcount.ToString();
        CherryCount.text = cherrycount.ToString();
    }
    public void Rate()
    {
        Time.timeScale = 0;
        MenuPanel.SetActive(false);
        RateUsPanel.SetActive(true);
    }
    public void Exit()
    {
        Time.timeScale = 0;
        MenuPanel.SetActive(false);
        ExitPanel.SetActive(true);


    }
    public void Setting()
    {
        Time.timeScale = 0;
        MenuPanel.SetActive(false);
        SettingPanel.SetActive(true);
    }
    public void Back()
    {
        SettingPanel.SetActive(false);
        RateUsPanel.SetActive(false);
        LeaderBoardPanel.SetActive(false);
        ExitPanel.SetActive(false);
        LevelSelectPanel.SetActive(false);
        ShopPanel.SetActive(false);
        MenuPanel.SetActive(true);
     
    }
    public void Lead()
    {
        Time.timeScale = 0;
        MenuPanel.SetActive(false);
        LeaderBoardPanel.SetActive(true);
    }
    public void Level()
    {
        Time.timeScale = 0;
        MenuPanel.SetActive(false);
        LevelSelectPanel.SetActive(true);
    }

    public void Yes()
    {
        Application.Quit();
    }
    public void No()
    {
        Back();
    }
    public void Shop()
    {
        Time.timeScale = 0;
        MenuPanel.SetActive(false);
        ShopPanel.SetActive(true);
    }

}
