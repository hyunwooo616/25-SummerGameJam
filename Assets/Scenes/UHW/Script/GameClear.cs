using UnityEngine;

public class GameClear : MonoBehaviour
{
    [SerializeField] private int _sceneNum;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {

            PlayerPrefs.SetInt("Stage" + _sceneNum, 1);
            PlayerPrefs.Save(); // 저장 보장
        }

    }
}
