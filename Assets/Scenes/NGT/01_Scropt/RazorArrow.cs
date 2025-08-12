using UnityEngine;

public class RazorArrow : MonoBehaviour
{
    [SerializeField] private Transform player;  // 플레이어 위치
    [SerializeField] private Transform laser;   // 레이저 위치
    [SerializeField] private RectTransform arrowUI; // 화살표 UI

    [SerializeField] private float minScale = 0.5f;
    [SerializeField] private float maxScale = 2f;
    private float maxDistance;
    private void Start()
    {
        maxDistance = Vector2.Distance(player.position, laser.position);
    }
    void Update()
    {
        float distance = Vector2.Distance(player.position, laser.position);

        // 비율 계산 (0 = 가까움, 1 = 멀음)
        float t = Mathf.Clamp01(distance / maxDistance);
        float scale = Mathf.Lerp(maxScale, minScale, t);

        arrowUI.localScale = Vector3.one * scale;
    }

}
