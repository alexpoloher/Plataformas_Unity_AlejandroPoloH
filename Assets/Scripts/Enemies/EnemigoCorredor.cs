using UnityEngine;

public class EnemigoCorredor : EnemyGeneral
{
    [SerializeField] Transform posEliminar;

    //Enemigo que corre en dirección opuesta a dónde se generan
    protected override void Update()
    {
        if (!isDead)
        {
            rb.linearVelocity = Vector3.left * speed;
        }
    }

    protected override void OnTriggerEnter2D(Collider2D elOtro)
    {
        //Si llegan al punto de desaparición, desaparecen sin más, está fuera de cámara, no es necesario hacer aniamción de muerte
        base.OnTriggerEnter2D(elOtro);
        if (elOtro.gameObject.CompareTag("Despawner")) {
            Destroy(gameObject);
        }
        if (elOtro.gameObject.CompareTag("Player"))
        {
            Morir();
        }
    }
}
