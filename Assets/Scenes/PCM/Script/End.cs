using UnityEngine;

public class End : MonoBehaviour
{
    [SerializeField] private GameObject end;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        end.SetActive(true);
    }
}
