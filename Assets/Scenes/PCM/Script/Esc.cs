using UnityEngine;

public class Esc : MonoBehaviour
{
    [SerializeField] private GameObject Panel;
    [SerializeField] private GameObject SoundMixer;
    [SerializeField] private GameObject Button;
    public void OnClick()
    {
        SoundMixer.SetActive(false);
        Button.SetActive(false);
        Panel.SetActive(true);
       
    }
}
