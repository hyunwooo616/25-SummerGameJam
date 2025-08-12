using UnityEngine;
using UnityEngine.InputSystem;

public class Clear : MonoBehaviour
{
    [SerializeField] private GameObject panel;

    public void Start()
    {
        foreach (Transform child in transform)
        {
            child.gameObject.SetActive(false);
        }
    }
    private void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            panel .SetActive(true);
        }
    }
}
