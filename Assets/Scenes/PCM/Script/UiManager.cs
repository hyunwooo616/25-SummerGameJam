using UnityEngine;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{
    public static UiManager Instance;

    public GameObject gameOver;
    public GameObject clear;
    public GameObject setting;
    public GameObject UiSound;
    public GameObject BGM;
    public AudioSource _myAudio;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        if (Instance == null)
        {
            // 최초 생성 시
            Instance = this;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        

    }


    public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 씬에 따라 UI 다시 찾아서 연결
        if (gameOver == null)
            gameOver = GameObject.Find("GameOver");

        if (clear == null)
            clear = GameObject.Find("Clear");

        if (setting == null)
            setting = GameObject.Find("Uisets");

        if (UiSound == null)
            UiSound = GameObject.Find("UiSound");
        if (BGM == null)
            BGM = GameObject.Find("Bgm");

    }


}