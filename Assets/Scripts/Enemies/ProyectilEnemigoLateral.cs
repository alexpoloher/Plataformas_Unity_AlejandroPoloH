using UnityEngine;

public class ProyectilEnemigoLateral : MonoBehaviour
{
    [SerializeField] float speed = 2.0f;
    [SerializeField] float tiempoParaDesaparecer = 3.0f;
    private float tiempoAcumulado = 0.0f;

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime, Space.Self);
        tiempoAcumulado += Time.deltaTime;
        if (tiempoAcumulado >= tiempoParaDesaparecer) { 
            Destroy(gameObject);
        }

    }

    //Al chocar, se elimina el proyectil
    private void OnTriggerEnter2D(Collider2D elOtro)
    {
        if (elOtro.gameObject.CompareTag("Player") || elOtro.gameObject.CompareTag("Entorno"))
        {
            Destroy(gameObject);
        }
    }

}
