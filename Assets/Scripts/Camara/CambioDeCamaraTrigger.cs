using Unity.Cinemachine;
using UnityEngine;

public class CambioDeCamaraTrigger : MonoBehaviour
{

    [SerializeField] CinemachineCamera camaraAPoner;
    [SerializeField] CinemachineCamera camaraAQuitar;


    private void OnTriggerEnter2D(Collider2D elOtro)
    {
        if (elOtro.gameObject.CompareTag("Player"))
        {
            camaraAQuitar.Priority = 0;
            camaraAPoner.Priority = 10;
        }
    }

}
