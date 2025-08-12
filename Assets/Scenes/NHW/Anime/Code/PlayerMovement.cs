using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private Animator animator;
    [SerializeField] private BackImPact backImPact;
    [SerializeField] private Landing landing;
    [SerializeField] AudioSource sfx;
    [SerializeField] private AudioClip Dash;
    [SerializeField] private Life life;


    private bool cansound;
    
    private Vector2 moveDir;
    private Vector2 targetPos;
    private bool isMoving = false;
    private bool leftDash;
    private bool rightDash;
    private bool downDash;
    private bool upDash;
    private bool left = false;
    private bool right = false;
    private bool down = true;
    private bool up = false;
    public Action Particle;

    private void Awake()
    {
        Particle += landing.ParticlePlay;
    }

    private void OnDestroy()
    {
        Particle -= landing.ParticlePlay;
    }

    private void Update()
    {
        // 스페이스바 누르면 대시 애니메이션 종료


        if (!isMoving)
        {
            if (life.IsAlive == false)
            {
                targetPos = transform.position; // 현재 위치 고정
                isMoving = false;               // 이동 중단
                return;
            }
            if (life.IsFinish == true)
            {
                // 현재 위치 고정
                isMoving = false;               // 이동 중단
                return;
            }
            moveDir = Vector2.zero;
            // 방향키 입력
            if (Input.GetKeyDown(KeyCode.W))
            { if (!up)
                {
                    up = true;
                    down = false;
                    left = false;
                    right = false;
                    
                    upDash = true;
                    downDash = false;
                    leftDash = false;
                    rightDash = false;
                    moveDir = Vector2.up;
                }
            }
            else if (Input.GetKeyDown(KeyCode.S))
            {
                if (!down)
                {
                    up = false;
                    down = true;
                    left = false;
                    right = false;
                    
                    upDash = false;
                    downDash = true;
                    leftDash = false;
                    rightDash = false;
                    moveDir = Vector2.down;
                }
            }
            else if (Input.GetKeyDown(KeyCode.A))
            {
                if (!left)
                {
                    up = false;
                    down = false;
                    left = true;
                    right = false;
                    
                    upDash = false;
                    downDash = false;
                    leftDash = true;
                    rightDash = false;
                    moveDir = Vector2.left;
                }
            }
            else if (Input.GetKeyDown(KeyCode.D))
            {
                if (!right)
                {
                    up = false;
                    down = false;
                    left = false;
                    right = true;
                    
                    upDash = false;
                    downDash = false;
                    leftDash = false;
                    rightDash = true;
                    moveDir = Vector2.right;
                }
            }

            if (moveDir != Vector2.zero)
            {
                if (life.IsAlive)
                {
                    
                sfx.PlayOneShot(Dash) ;
                backImPact.Active = true;
                Vector2 currentPos = transform.position;
                Vector2 checkPos = currentPos + moveDir;

                int maxSteps = 100; // 무한 루프 방지
                int steps = 0;

                // 벽이 나올 때까지 이동할 위치 계산
                while (!Physics2D.OverlapPoint(checkPos, wallLayer) && steps < maxSteps)
                {
                    currentPos = checkPos;
                    checkPos += moveDir;
                    steps++;
                }

                // 이동 시작
                targetPos = currentPos;
                isMoving = true;
                animator?.SetBool("NowDash", true);
                }
                
            }
        }
        else
        {
            // 캐릭터 이동
            transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
            if (Vector2.Distance(transform.position, targetPos) < 0.5f)
            {
                
                
            }

            if (Vector2.Distance(transform.position, targetPos) < 0.01f)
            {
                
                transform.position = targetPos;
                isMoving = false;
                
                animator?.SetBool("NowDash", false);
                backImPact.Active = false;
                
                if (upDash)
                {
                    transform.rotation = Quaternion.Euler(0, 0, 180f);
                    upDash = false;
                }
                else if (downDash)
                {
                    transform.rotation = Quaternion.Euler(0, 0, 0f);
                    downDash = false;
                }
                else if (leftDash)
                {
                    transform.rotation = Quaternion.Euler(0, 0, 270f);
                    leftDash = false;
                }
                else if (rightDash)
                {
                    transform.rotation = Quaternion.Euler(0, 0, 90f);
                    rightDash = false;
                }
               

                ConFlictParticle();
            }
        }
    }

    private void ConFlictParticle()
    {
            Particle.Invoke();
    }
    private void Anime()
    {
        animator.SetBool("NowDash", true);
    }
}