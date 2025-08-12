using UnityEngine;
using UnityEngine.UI;

public class UIImageOneShotAnimator : MonoBehaviour
{
    public Image targetImage;              // 애니메이션 시킬 UI Image
    public Sprite[] animationFrames;       // 애니메이션 프레임 스프라이트 배열
    public float frameRate = 10f;          // 초당 프레임 속도

   
    [SerializeField] private GameObject Button;
    [SerializeField] private GameObject AudioMixer;

    private int currentFrame = 0;
    private float timer = 0f;
    private bool isAnimating = false;

    void OnEnable()
    {
        currentFrame = 0;
        timer = 0f;
        isAnimating = true;
        targetImage.sprite = animationFrames[currentFrame];
    }

    void Update()
    {
        if (!isAnimating) return;

        timer += Time.deltaTime;
        if (timer >= 1f / frameRate)
        {
            timer = 0f;
            currentFrame++;

            if (currentFrame >= animationFrames.Length)
            {
                isAnimating = false; // 애니메이션 종료
               
                Button.SetActive(true);
                AudioMixer.SetActive(true);
                return;
            }

            targetImage.sprite = animationFrames[currentFrame];
        }
    }
}
