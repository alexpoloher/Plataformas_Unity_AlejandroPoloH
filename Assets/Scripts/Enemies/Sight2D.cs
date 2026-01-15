using UnityEngine;

public class Sight2D : MonoBehaviour
{

    [SerializeField] float radius = 5f;
    [SerializeField] float checkFrequency = 5f; //Checkea 5 veces por segundo


    float lastCheckedTime = 0.0f;
    Collider2D[] colliders;

    // Update is called once per frame
    void Update()
    {
        //Así se llama 5 veces por segundo en lugar de 1 vez por fotograma
        if (Time.time - lastCheckedTime >= (1f/checkFrequency))
        {
 
            lastCheckedTime = Time.time;
            colliders = Physics2D.OverlapCircleAll(transform.position, radius);
        }
    }

    public bool IsPlayerInSight()
    {
        bool valorRetorno = false;
        for (int i = 0; colliders != null && (i < colliders.Length) && !valorRetorno; i++)
        {
            if (colliders[i].CompareTag("Player")){
                valorRetorno = true;
            }
        }
        return valorRetorno;
    }
}
