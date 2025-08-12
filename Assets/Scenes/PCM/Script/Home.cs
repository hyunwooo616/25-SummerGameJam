using UnityEngine;
using UnityEngine.SceneManagement;

public class Home : MonoBehaviour
{
    public void OnClick()
    {
        UiManager.Instance.setting.SetActive(false);
        UiManager.Instance.gameOver.SetActive(false);
        UiManager.Instance.clear.SetActive(false);

        SceneManager.LoadScene(0);
    }
}