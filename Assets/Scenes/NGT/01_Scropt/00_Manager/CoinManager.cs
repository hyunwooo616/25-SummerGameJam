using UnityEngine;
using UnityEngine.SceneManagement;

public class CoinManager : MonoBehaviour
{
    public static CoinManager instance;
    public int _record;
    public int _perfect;
    private int sceneIndex;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        // 여기서 sceneIndex를 초기화해야 오류 없음!
        sceneIndex = SceneManager.GetActiveScene().buildIndex;
    }

    private void Start()
    {
        RecordCalcul();
    }

    public void RecordCalcul()
    {
        switch (sceneIndex)
        {
            case 2:
                _perfect = 740;
                break;
            case 3:
                _perfect = 2200;
                break;
            case 4:
                _perfect = 3160;
                break;
            case 5:
                _perfect = 3470;
                break;
            case 6:
                _perfect = 2650;
                break;
            case 7:
                _perfect = 3650;
                break;
            case 8:
                _perfect = 3760;
                break;
            case 9:
                _perfect = 4540;
                break;
        }
    }
}

