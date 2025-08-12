using UnityEngine;

public class Razor : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            
            Debug.Log("<color=red>you dead!</color>");
        }
    }
}
