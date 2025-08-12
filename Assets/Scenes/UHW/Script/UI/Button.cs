using UnityEngine;
using UnityEngine.SceneManagement;

public class Button : MonoBehaviour
{
    [SerializeField] AudioSource _click;

    public void GoHome()
    {
        SceneManager.LoadScene("TitleScene");
        _click.Play();
    }
    public void Stage1()
    {
        SceneManager.LoadScene("Stage1");
        _click.Play();

    }
    public void Stage2()
    {
        SceneManager.LoadScene("Stage2");
        _click.Play();

    }
    public void Stage3()
    {
        SceneManager.LoadScene("Stage 3");
        _click.Play();

    }

    public void Stage4()
    {
        SceneManager.LoadScene("Stage 4");
        _click.Play();

    }
    public void Stage5()
    {
        SceneManager.LoadScene("5_Stage");
        _click.Play();

    }
    public void Stage6()
    {
        SceneManager.LoadScene("Stage6");
        _click.Play();

    }
    public void Stage7()
    {
        SceneManager.LoadScene("7_Stage");
        _click.Play();

    }
    public void Stage8()
    {
        SceneManager.LoadScene("Stage8");
        _click.Play();


    }

    public void GameStart()
    {
        SceneManager.LoadScene("StageUI");
        _click.Play();

    }
    public void Quit()
    {
        Application.Quit();
        _click.Play();

    }


}
