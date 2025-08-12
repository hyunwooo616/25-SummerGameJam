using UnityEngine;

public class RedOne : MonoBehaviour
{

    [SerializeField]float speed;
    private void Update()
    {
        transform.position += Vector3.up * speed * Time.deltaTime;
    }
}
