using UnityEngine;

public class PinchosNormales : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Collider2D colliderPinchos;

    private void Awake()
    {
        colliderPinchos = GetComponent<Collider2D>();
    }

}
