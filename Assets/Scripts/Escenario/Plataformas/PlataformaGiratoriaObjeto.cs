using UnityEngine;

public class PlataformaGiratoriaObjeto : MonoBehaviour
{


    protected virtual void OnCollisionEnter2D(Collision2D elOtro)
    {
        if (elOtro.gameObject.CompareTag("Player"))
        {
            elOtro.transform.SetParent(this.transform);
        }

    }

    protected virtual void OnCollisionExit2D(Collision2D elOtro)
    {
        if (elOtro.gameObject.CompareTag("Player"))
        {
            elOtro.transform.SetParent(null);
        }

    }
}
