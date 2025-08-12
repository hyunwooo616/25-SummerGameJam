using UnityEngine;
using DG.Tweening;

public class GameOverGlitch : MonoBehaviour
{
    public AudioSource audioSource;
    private CanvasGroup canvasGroup;

    [SerializeField] private AudioClip clip;                 // 효과음
    [SerializeField] private Vector3 size = Vector3.one;     // 최종 스케일

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();

        // 혹시 AudioSource가 Play On Awake 상태라면 강제 정지
        if (audioSource != null)
        {
            audioSource.Stop();
        }
    }

    private void OnEnable()
    {
        if (canvasGroup != null)
        {
            transform.localScale = Vector3.zero;
            canvasGroup.alpha = 0f;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }

        // 자동 실행 제거 → 수동으로 PlayGlitch() 호출해야 함
        // PlayGlitch();
    }

    public void PlayGlitch()
    {
        if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();

        Sequence seq = DOTween.Sequence();

        // 페이드 인 + 팝업 애니메이션
        seq.Append(canvasGroup.DOFade(1f, 0.3f));
        seq.Join(transform.DOScale(size, 0.3f).SetEase(Ease.OutBack));

        // 효과음 및 glitch 이펙트 실행
        seq.AppendCallback(() =>
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
            GlitchEffect();
        });

        seq.Play();
    }

    private void GlitchEffect()
    {
        // 화면 흔들기
        transform.DOShakePosition(0.2f, strength: 10f, vibrato: 20, randomness: 90, snapping: false, fadeOut: true);

        // 알파 깜빡임
        Sequence glitchSeq = DOTween.Sequence();
        glitchSeq.Append(canvasGroup.DOFade(0.3f, 0.05f));
        glitchSeq.Append(canvasGroup.DOFade(1f, 0.05f));
        glitchSeq.Append(canvasGroup.DOFade(0.2f, 0.05f));
        glitchSeq.Append(canvasGroup.DOFade(1f, 0.05f));
        glitchSeq.Play();
    }
}
