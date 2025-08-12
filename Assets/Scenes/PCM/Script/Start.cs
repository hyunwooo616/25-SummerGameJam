using UnityEngine;

public class Start : MonoBehaviour
{
    [SerializeField] private GameObject Panel;
    public void OnClick()
    {

        Panel.SetActive(false);
    }
}
