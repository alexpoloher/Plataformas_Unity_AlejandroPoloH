using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorScene : MonoBehaviour
{

    private Animator animator;
    [SerializeField] float tiempoEspera = 1.0f;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
    }

    public void PasarDeNivel() {
        StartCoroutine(EsperarCambioEscena());
    }

    IEnumerator EsperarCambioEscena()
    {
        animator.SetTrigger("Activar");
        yield return new WaitForSeconds(tiempoEspera);
        int siguienteScene = SceneManager.GetActiveScene().buildIndex + 1;
        SceneManager.LoadScene(siguienteScene);
    }

    public void VolverAMenuPrincipal() {
        SceneManager.LoadScene("MenuPrincipal");
    }

}
