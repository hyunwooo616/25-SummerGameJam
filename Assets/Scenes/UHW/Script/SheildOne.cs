using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SheildOne : MonoBehaviour
{
    private Animator animator;
    private bool sheildBreaked= false;
    private BoxCollider2D _bxcol;
    [SerializeField]private AudioSource _Die;
    [SerializeField]private AudioSource _SheildBreak;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        _bxcol = GetComponent<BoxCollider2D>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            if(!sheildBreaked)
            {
                StartCoroutine(SheildBreake());
                sheildBreaked = true;
                _SheildBreak.Play();
            }
            else
            {
                StartCoroutine(Die());
                CoinManager.instance._record += 100;
                _Die.Play();
            }
        }
    }
    IEnumerator SheildBreake()
    {
        animator.SetBool("SB", true);
        yield return new WaitForSeconds(0.3f);
        animator.SetBool("SBIdle", true);
        _bxcol.size = new Vector2(1, 1.38f);
    }

    IEnumerator Die()
    {
        animator.SetBool("Die", true);
        yield return new WaitForSeconds(0.3f);
        gameObject.SetActive(false);
    }
}
