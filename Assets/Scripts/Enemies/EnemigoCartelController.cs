using UnityEngine;

public class EnemigoCartel : EnemyGeneral
{

    Sight2D sight2D;


    protected override void Awake()
    {
        base.Awake();
        if (tipoEnemigo.Equals(enumTipoEnemigo.Clase2)){
            sight2D = GetComponent<Sight2D>();
        }

    }

    protected override void OnTriggerEnter2D(Collider2D elOtro)
    {
        base.OnTriggerEnter2D(elOtro);
        if (tipoEnemigo.Equals(enumTipoEnemigo.Static)) {
            //Si es estático y el jugador entra en su rango, le pega
            if (elOtro.gameObject.CompareTag("Player"))
            {
                animator.SetTrigger("PerformAttack");
            }
        }
    }

    protected override void Update()
    {
        base.Update();
        if (tipoEnemigo.Equals(enumTipoEnemigo.Clase2))
        {
            bool playerDetected = sight2D.IsPlayerInSight();
            if (playerDetected)
            {
                base.RunToPlayer();
                rb.linearVelocityX = desiredMove.x * speed;
                animator.SetBool("IsWalking", true);
            }
            else
            {
                desiredMove = Vector2.zero;
                rb.linearVelocityX = desiredMove.x * speed;
                animator.SetBool("IsWalking", false);
            }
        }
    }


}
