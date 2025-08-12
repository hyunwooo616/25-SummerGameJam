using UnityEngine;

public class ClearPanel : MonoBehaviour
{
   


    private void OnTriggerEnter2D(Collider2D collision)
    {
        UiManager.Instance.clear.SetActive(true); // UI 활성화
        UiManager.Instance.clear.GetComponent<GameOverGlitch>().PlayGlitch(); // 이펙트 수동 실행

    }
}
