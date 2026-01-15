using System;
using UnityEngine;

public class CajaRompible : MonoBehaviour
{

    [SerializeField] private Rigidbody2D[] partesCaja;
    [SerializeField] private float golpesResisteCaja;
    [SerializeField] float fuerzaImpulso;
    [SerializeField] float fuerzaGiro;
    [SerializeField] GameObject[] objetosInterior;

    [Header("Sonidos")]
    [SerializeField] AudioClip sonidoGolpe;
    [SerializeField] AudioClip sonidoRoto;

    public static Action cajaGolpeada;

    public void NotifyHit()
    {
        CajaGolpeada();
    }

    private void CajaGolpeada()
    {
        golpesResisteCaja -= 1;
        cajaGolpeada?.Invoke();
        if (golpesResisteCaja <= 0)
        {
            RomperCaja();
        }
        else {
            GestorSonido.Instance.EjecutarSonido(sonidoGolpe);
        }


    }

    //Al romper la caja, se hace que las partes sesan propias y se activen, y se destruye la caja completa
    private void RomperCaja() {
        GestorSonido.Instance.EjecutarSonido(sonidoRoto);
        foreach (Rigidbody2D parte in partesCaja)
        {
            parte.transform.SetParent(null);
            parte.gameObject.SetActive(true);

            Vector2 direccionLanzamiento = parte.transform.position - transform.position;   //Dirección a la que saldrña disparada la caja. Restando la pos de la parte con la cjaa, se tiene dónde está situada
            parte.AddForce(direccionLanzamiento * fuerzaImpulso, ForceMode2D.Impulse);
            parte.AddTorque(Mathf.Sign(direccionLanzamiento.x) * fuerzaGiro, ForceMode2D.Impulse); //Para rotar las piezas de la caja. Torque lo rota alrededor de un eje

        }

        GenerarObjetoInterior();
        Destroy(gameObject);
    }

    private void GenerarObjetoInterior() {

        foreach (GameObject objeto in objetosInterior) {
            Instantiate(objeto, transform.position, Quaternion.identity);
        }
    }
}
