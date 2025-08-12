using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class SmallOne : MonoBehaviour
{
    private Animator animator;
    [SerializeField]private AudioSource _Die;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(Die());
            CoinManager.instance._record += 100;
            _Die.Play();
        }
    }

    IEnumerator Die()
    {
        animator.SetBool("Diee", true);
        yield return new WaitForSeconds(0.3f);
        gameObject.SetActive(false);
    }
}
