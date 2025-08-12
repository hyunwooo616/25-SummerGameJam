using System.Collections;
using UnityEngine;

public class StarClearEffect : MonoBehaviour
{
    [SerializeField] private int starcount = 3;  // 최대 별 개수 (보통 3)
    private CoinManager coinManager;
    public GameObject[] stars;

    private void OnEnable()
    {
        // 자식 오브젝트들을 stars 배열에 등록하고 비활성화
        stars = new GameObject[transform.childCount];

        for (int i = 0; i < transform.childCount; i++)
        {
            GameObject star = transform.GetChild(i).gameObject;
            star.SetActive(false);
            stars[i] = star;
        }

        StartCoroutine(MakeStar());
    }

    private IEnumerator MakeStar()
    {
        // CoinManager 싱글톤 인스턴스 가져오기
        coinManager = CoinManager.instance;

        if (coinManager == null)
        {
            Debug.LogWarning("CoinManager not found!");
            yield break;
        }

        // 퍼펙트 대비 기록 비율 계산 (float으로 나눔)
        float ratio = (float)coinManager._record / coinManager._perfect;

        int starsToShow = 0;

        // 기록 비율에 따라 보여줄 별 개수 결정
        if (ratio >= 0.9f)
        {
            starsToShow = 3;
        }
        else if (ratio >= 0.66f)
        {
            starsToShow = 2;
        }
        else if (ratio >= 0.33f)
        {
            starsToShow = 1;
        }

        // 정해진 개수만큼 별 하나씩 켜기
        for (int i = 0; i < starsToShow && i < stars.Length; i++)
        {
            yield return new WaitForSeconds(0.5f);
            stars[i].SetActive(true);
        }
    }
}


