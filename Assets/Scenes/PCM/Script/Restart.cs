using UnityEngine;
using UnityEngine.SceneManagement;

public class Restart : MonoBehaviour
{
   
    public void OnClick()
    {
        UiManager.Instance.gameOver.SetActive(false);
        UiManager.Instance.clear.SetActive(false);
   
       SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
       
    }
    private void Update()
    {
       
    }

}
