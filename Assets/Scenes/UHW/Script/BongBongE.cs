using UnityEngine;
using UnityEngine.UIElements;

public class BongBongE : MonoBehaviour
{
    bool a = true;
    private SpriteRenderer _sr;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if(a)
        {
            transform.position += Vector3.right * 3 * Time.deltaTime;
        }
        else
        {
            transform.position += Vector3.right * -3 * Time.deltaTime;

        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            if(a)
            {
                a = false;
                _sr.flipX = true;
            }
            else
            {
                a = true;
                _sr.flipX = false;

            }
        }
    }
}

