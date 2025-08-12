using UnityEngine;
using UnityEngine.UI;

public class StageONOFF : MonoBehaviour
{
    [SerializeField] UnityEngine.UI.Button _button; 
    [SerializeField] private int stageNum;

    private void Update()
    {
        if (PlayerPrefs.GetInt("Stage" + stageNum) == 0)
            _button.interactable = false;
        else
            _button.interactable = true;
    }
}
