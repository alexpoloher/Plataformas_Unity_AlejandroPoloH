using UnityEngine;

public class CoinScript : ObjetoBase
{


    protected override void OnTriggerEnter2D(Collider2D elOtro)
    {
        if (elOtro.gameObject.CompareTag("Player") && !recogido)
        {
            recogido = true;
            animator.SetTrigger("Obtenida");
        }
    }
}
