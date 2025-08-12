using System.Collections;
using TMPro;
using UnityEngine;

public class SawInteraction : MonoBehaviour
{
    private bool _isActive = false;

    [SerializeField] private Animator _anime;
    [SerializeField] private float _waitTime = 0.1f;
    [SerializeField] private float _activeTime = 1f;

    private bool _isConnect = false;

    private Coroutine _detectCoroutine;
    private GameObject player;

    public AudioSource audio;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !_isActive)
        {
            player = collision.gameObject;
            _isConnect = true;
            StartCoroutine(DetectRoutine());
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        _isConnect = false;
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (_isActive && collision.CompareTag("Player"))
        {
            DeDetect();
        }
    }
    private void Update()
    {
        if (_isActive == true && _isConnect == true) { DeDetect(); }
    }
    private IEnumerator DetectRoutine()
    {
        yield return new WaitForSeconds(_waitTime);
        _isActive = true;
        gameObject.tag = "Trap";
        // Ʈ���� �ߵ� �� Active �ִϸ��̼����� ���̵�
        _anime.SetTrigger("Trigger_Activate");
        audio.Play();
        yield return new WaitForSeconds(0.4f);
        _anime.SetBool("isActive", true); // Activing ����

        yield return new WaitForSeconds(_activeTime);

        _anime.SetBool("isActive", false); // DeActive�� ����
        _isActive = false;
        gameObject.tag = "Untagged";
    }

    private void DeDetect()
    {
        Debug.Log("dead");
        player.GetComponent<Life>().IsAlive = false;
    }
}