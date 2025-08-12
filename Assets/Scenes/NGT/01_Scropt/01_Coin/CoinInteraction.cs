using UnityEngine;

public class CoinInteraction : MonoBehaviour
{
    public int point;
    public AudioSource audio;
    public AudioClip audioclip;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            audio.PlayOneShot(audioclip);
            CoinManager.instance._record += point;
            Destroy(gameObject);
        }
    }
}
