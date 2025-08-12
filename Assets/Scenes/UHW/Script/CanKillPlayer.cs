using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.U2D.IK;

public class CanKillPlayer : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            
        }
    }
}
