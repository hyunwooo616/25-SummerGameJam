using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Life : MonoBehaviour
{
    public bool IsAlive;
    public bool IsFinish;
    [SerializeField] private BackImPact backImPact;
    [SerializeField] private Animator _animator;

    private bool hasDied = false; // Dead가 중복 실행되지 않도록

    private void Awake()
    {
        IsAlive = true;
        IsFinish = false;
        hasDied = false;
    }

    private void Update()
    {
        if (!IsAlive && !hasDied)
        {
            Dead();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Trap"))
        {
            Dead();
        }
        else if (other.CompareTag("Finish"))
        {


            IsFinish = true;
            backImPact.Active = false;
        }
    }

    private void Dead()
    {
        if (hasDied) return; // 이미 Dead() 호출되었으면 무시

        hasDied = true;
        IsAlive = false;

        _animator.SetBool("IsDead", true);
        backImPact.Active = false;
        UiManager.Instance.gameOver.SetActive(true);
        UiManager.Instance.gameOver.GetComponent<GameOverGlitch>().PlayGlitch();
    }
}