using System.Collections;
using System.Threading.Tasks;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class arrowShooter : MonoBehaviour
{
    [SerializeField] private GameObject _arrow;
    [SerializeField] private Transform _FirePos;
    private GameObject[] arrowPool;
    private int poolsize = 3;
    private bool _canFire = false;

    private void Start()
    {
        arrowPool = new GameObject[poolsize];

        for(int i = 0;i<poolsize;i++)
        {
            GameObject arrow = Instantiate(_arrow);
            arrowPool[i] = arrow;
            arrow.SetActive(false);

        }
        StartCoroutine(Arrow());
    }

       

    IEnumerator Arrow()
    {

        yield return new WaitForSeconds(1);
        _canFire = true;

    }
    private void Update()
    {
        if(_canFire)
        {
            Fire();
            _canFire = false;
            StartCoroutine(Arrow());
        }
    }
    private void Fire()
    {
        for(int i = 0;i<poolsize;i++)
        {
            GameObject arrow = arrowPool[i];

            if(!arrow.activeSelf)
            {
                arrow.SetActive(true);
                arrow.transform.position = _FirePos.position;
                break;
            }
        }
    }
}
