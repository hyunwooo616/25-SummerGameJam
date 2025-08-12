using Unity.VisualScripting;
using UnityEngine;

public class UiDefenser : MonoBehaviour
{
    public static UiDefenser Instance;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        UiManager.Instance.gameOver.SetActive(false);
        UiManager.Instance.clear.SetActive(false);
    }
}
