using UnityEngine;

public class Hitbox2D : MonoBehaviour
{

    [SerializeField] string affectedTag = "Enemy";
    [SerializeField] float damageToDeal;

    private void OnTriggerEnter2D(Collider2D elOtro)
    {
        if (elOtro.CompareTag("Enemy") && affectedTag.Equals("Enemy")) {


            PlayerController playerController = GetComponentInParent<PlayerController>();
            damageToDeal = playerController.damageToDeal;
            EnemyGeneral enemyController = elOtro.GetComponent<EnemyGeneral>();
            enemyController.NotifyHit(this, gameObject.GetComponentInParent<Transform>().position, damageToDeal);
        } else if (elOtro.CompareTag("Player") && affectedTag.Equals("Player")) {
            PlayerController playerController = elOtro.GetComponent<PlayerController>();
            playerController.NotifyHit(damageToDeal, gameObject.GetComponentInParent<Transform>().position);
        } else if (elOtro.CompareTag("Jarron") && affectedTag.Equals("Enemy"))  //El player también puede romper otros elementos
        {
            JarronRompible jarron = elOtro.GetComponent<JarronRompible>();
            jarron.NotifyHit();
        } else if (elOtro.CompareTag("Caja") && affectedTag.Equals("Enemy")) { 
            CajaRompible caja = elOtro.GetComponent<CajaRompible>();
            caja.NotifyHit();
        }
    }

}
