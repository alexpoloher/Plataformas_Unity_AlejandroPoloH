using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class GuardianMeta : MonoBehaviour
{

    [SerializeField] GameObject pedirBotonAPulsar;
    [SerializeField] InputActionReference leer;
    [SerializeField] LayerMask personaje;
    [SerializeField] PuertaMeta puertaMeta; //Puera a abrir si se cumplen los requisitos
    [SerializeField] Image imagenDialogo;

    [Header("Sonidos")]
    [SerializeField] AudioClip sonidoDialogo;

    private bool pedirBotonMostrandose;
    private bool mostrandoDialogo = false;
    private bool haAbiertoPuerta = false;

    private bool abriendoDialogo = false;
    private float delayDialogoInicio = 0.5f;

    public Textos textosPaso;
    public Textos textosNoPaso;
    private void OnEnable()
    {
        leer.action.Enable();
        leer.action.started += OnLeer;
    }

    private void OnDisable()
    {
        leer.action.started -= OnLeer;
    }

    private void OnLeer(InputAction.CallbackContext obj)
    {
        GestorCanvasPausa gestorPausa = FindFirstObjectByType<GestorCanvasPausa>();

        if (!abriendoDialogo)
        {
            if (pedirBotonMostrandose && !mostrandoDialogo && gestorPausa != null && gestorPausa.estaEnPausa == false)
            {
                imagenDialogo.gameObject.SetActive(true);
                if (GestorPlayer.Instance.JugadorTieneTodasMonedas())
                {
                    Object.FindFirstObjectByType<ControlDialogos>().ActivarCartel(textosPaso);
                }
                else
                {
                    Object.FindFirstObjectByType<ControlDialogos>().ActivarCartel(textosNoPaso);
                }
                StartCoroutine(AbriendoDialogo());
                mostrandoDialogo = true;

                GestorSonido.Instance.EjecutarSonido(sonidoDialogo);
                GestorPlayer.Instance.ImpedirMovimiento();
                GestorPlayer.Instance.ImpedirPausa();
                Object.FindFirstObjectByType<ControlDialogos>().cerrarCuadro += CerrarDialogo;

            }
            else if (mostrandoDialogo == true)    //Si se pulsa enter mientras se está en el diálogo, se pasa al siguiente texto
            {
                Object.FindFirstObjectByType<ControlDialogos>().SiguienteFrase();
            }
        }


    }


    private void CerrarDialogo()
    {
        Object.FindFirstObjectByType<ControlDialogos>().cerrarCuadro -= CerrarDialogo;
        GestorPlayer.Instance.PermitirMovimiento();
        GestorPlayer.Instance.PermitirPausa();
        mostrandoDialogo = false;
        if (puertaMeta != null && GestorPlayer.Instance.JugadorTieneTodasMonedas() && !haAbiertoPuerta)
        {
            haAbiertoPuerta = true;
            puertaMeta.AbrirPuerta();
        }



    }

    IEnumerator AbriendoDialogo() {
        abriendoDialogo = true;
        yield return new WaitForSeconds(delayDialogoInicio);
        abriendoDialogo = false;
    }


    // Update is called once per frame
    void Update()
    {
        pedirBotonMostrandose = Physics2D.OverlapCircle(transform.position, 1f, personaje);
        if (pedirBotonMostrandose && !mostrandoDialogo)
        {
            pedirBotonAPulsar.gameObject.SetActive(true);
        }
        else
        {
            pedirBotonAPulsar.gameObject.SetActive(false);
        }
    }
}
