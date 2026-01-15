using UnityEngine;

public class PuertaMeta : MonoBehaviour
{

    Animator animator;
    [Header("Sonidos")]
    [SerializeField] AudioClip sonidoPuerta;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void AbrirPuerta()
    {
        GestorSonido.Instance.EjecutarSonido(sonidoPuerta);
        animator.SetTrigger("Abrir");
    }

    public void CerrarPuerta()
    {
        animator.SetTrigger("Cerrar");
    }

}
