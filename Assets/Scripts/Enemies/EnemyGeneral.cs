using System.Collections;
using UnityEngine;

public class EnemyGeneral : MonoBehaviour
{
    [Header("Parametros")]
    [SerializeField] protected float vida;
    [SerializeField] protected float speed;
    [SerializeField] float tiempoInmunidad = 0.5f;
    [SerializeField] float knocBackForceX = 0.5f;
    [SerializeField] float knocBackForceY = 0.5f;
    [SerializeField] public float damageToDeal = 1.0f;

    [Header("Detecciones")]
    [SerializeField] protected Transform groundCheck, precipicioCheck, paredCheck, puntoA, puntoB;
    [SerializeField] float radioDeteccion;
    [SerializeField] LayerMask whatIsGround;
    [SerializeField] protected bool isRight = false;
    [SerializeField] float tiempoEspera;

    [Header("Sonidos")]
    [SerializeField] protected AudioClip sonidoMuerte;
    [SerializeField] protected AudioClip sonidoHit;

    protected bool isDamaged = false;
    protected bool isDead = false;
    protected Vector2 desiredMove = Vector2.zero;
    protected bool mustJump = false;
    protected bool mustPunch = false;
    private bool haciaA, haciaB;
    private bool mustWait;
    protected bool isWaiting = false;
    protected bool estaAtacando = false;
    protected bool isGrounded, hayPrecipicio, hayMuro;

    //Enemigo de clase
    [SerializeField] Transform player;
    [SerializeField] float distanceToPunch = 0.25f;
    [SerializeField] float lastPunchTime = 0.0f;
    [SerializeField] float timeBetweenPunches = 0.25f;
    private bool esperaDespuesDeAtacar = false;

    //El static no se moverá. El caminante cambiará de dirección cunado tope con muro o caida. Y el patrulla busca entre 2 puntos y luego se detiene.
    protected enum enumTipoEnemigo
    {
        Static,
        Caminante,
        Patrulla,
        Boss,
        Clase, 
        Clase2
    };

    [SerializeField] protected enumTipoEnemigo tipoEnemigo;
    Blink blink;    //Encargado de al golpearle, hacerle parpadear

    //Componentes
    protected SpriteRenderer spriteRenderer;
    protected Rigidbody2D rb;
    protected Animator animator;

    protected virtual void Awake()
    {
        blink = GetComponent<Blink>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected virtual void Start()
    {
        //Si empieza yendo hacia la izquierda, el primer punto al que va es a A
        if (tipoEnemigo.Equals(enumTipoEnemigo.Patrulla))
        {
            animator.SetBool("IsWalking", true);
            haciaA = !isRight;
        } else if (tipoEnemigo.Equals(enumTipoEnemigo.Static)){
            animator.SetBool("IsWalking", false);
        }
        else if (tipoEnemigo.Equals(enumTipoEnemigo.Caminante))
        {
            animator.SetBool("IsWalking", true);
        }
        else if (tipoEnemigo.Equals(enumTipoEnemigo.Clase))
        {
            animator.SetBool("IsWalking", true);
            desiredMove = Vector2.left;
            lastPunchTime = Time.time;
        }else if (tipoEnemigo.Equals(enumTipoEnemigo.Clase2))
        {
            animator.SetBool("IsWalking", false);
        }

        //player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if (!isDead)
        {
            //Detectar si esta en el aire
            if (groundCheck != null)
            {
                isGrounded = Physics2D.OverlapCircle(groundCheck.position, radioDeteccion, whatIsGround);
            }

            //Movimiento
            if (tipoEnemigo.Equals(enumTipoEnemigo.Caminante) && !isDamaged)
            {

                rb.constraints = RigidbodyConstraints2D.FreezeRotation; //Para que no se mueva nada, no se le arrastre
                if (!isRight)
                {
                    desiredMove = Vector2.left;
                }
                else
                {
                    desiredMove = Vector2.right;
                }
                rb.linearVelocityX = desiredMove.x * speed;

                //Detectar si hay algo qeu le harça cambiar de trayectoria
                hayPrecipicio = !Physics2D.OverlapCircle(precipicioCheck.position, radioDeteccion, whatIsGround);
                hayMuro = Physics2D.OverlapCircle(paredCheck.position, radioDeteccion, whatIsGround);

                if ((hayMuro || hayPrecipicio) && isGrounded)
                {
                    Voltear();
                }

            }
            else if (tipoEnemigo.Equals(enumTipoEnemigo.Static))
            {
                rb.constraints = RigidbodyConstraints2D.FreezeAll; //Para que no se mueva nada, no se le arrastre
            }
            else if (tipoEnemigo.Equals(enumTipoEnemigo.Patrulla) && !isDamaged)
            {
                //Detectar si esta en el aire
                if (groundCheck != null)
                {
                    isGrounded = Physics2D.OverlapCircle(groundCheck.position, radioDeteccion, whatIsGround);
                    if (!isGrounded)
                    {
                        tipoEnemigo = enumTipoEnemigo.Caminante;
                    }
                }

                if (!isRight)
                {
                    desiredMove = Vector2.left;
                }
                else
                {
                    desiredMove = Vector2.right;
                }

                if (!isWaiting)
                {
                    rb.linearVelocityX = desiredMove.x * speed;

                    //Ver si ya ha llegado al punto final
                    if (!isRight)
                    {
                        if (Vector2.Distance(transform.position, puntoA.position) <= 0.2f)
                        {
                            StartCoroutine(EsperarPorPatrulla());
                        }
                    }
                    else  //Si va hacia B
                    {
                        if (Vector2.Distance(transform.position, puntoB.position) <= 0.2f)
                        {
                            StartCoroutine(EsperarPorPatrulla());
                        }
                    }
                }

            }
            else if (tipoEnemigo.Equals(enumTipoEnemigo.Clase))
            {
                //Tipo de enemigo de clase. Te sigue y si te acercas hasta cierto punto, se para y te ataca
                if (!esperaDespuesDeAtacar)
                {
                    RunToPlayer();

                }

                if (player.gameObject.GetComponent<SpriteRenderer>() != null && player != null && player.gameObject.GetComponent<SpriteRenderer>().enabled == true)
                {
                    CheckAndPerformPunch();

                }
                else {
                    //Si te mata, se gira
                    Vector3 scaleEnemigo = transform.localScale;
                    scaleEnemigo.x *= -1;
                    transform.localScale = scaleEnemigo;
                    desiredMove.x *= -1f;
                }
                rb.linearVelocityX = desiredMove.x * speed;
            }else if (tipoEnemigo.Equals(enumTipoEnemigo.Clase2))
            {
                //RunToPlayer();
            }
        }
    }

    private void CheckAndPerformPunch()
    {
        //Si estás lo suficiente cerca, se detiene y te pega
        if (Mathf.Abs(player.position.x - transform.position.x) <= distanceToPunch)
        {
            desiredMove = Vector2.zero;
            if (Time.time - lastPunchTime >= timeBetweenPunches)
            {
                animator.SetBool("IsWalking", false);
                animator.SetTrigger("PerformAttack");
                lastPunchTime = Time.time;
                StartCoroutine(EsperaElDeClase());

            }

        }
    }

    protected virtual void RunToPlayer()
    {
        //Gestionar dirección de movimiento
        if (player.position.x < transform.position.x)
        {
            desiredMove = Vector2.left;
            Vector3 scaleEnemigo = transform.localScale;
            if (scaleEnemigo.x < 0)
            {
                scaleEnemigo.x *= -1;
                transform.localScale = scaleEnemigo;
            }

        }
        else if (player.position.x > transform.position.x)
        {
            desiredMove = Vector2.right;
            Vector3 scaleEnemigo = transform.localScale;
            if (scaleEnemigo.x > 0)
            {
                scaleEnemigo.x *= -1;
                transform.localScale = scaleEnemigo;
            }
        }
    }

    IEnumerator EsperarPorPatrulla()
    {
        animator.SetBool("IsWalking", false);
        isWaiting = true;
        rb.linearVelocityX = 0;
        yield return new WaitForSeconds(tiempoEspera);
        isWaiting = false;
        animator.SetBool("IsWalking", true);
        Voltear();
    }

    IEnumerator EsperaElDeClase()
    {
        esperaDespuesDeAtacar = true;
        yield return new WaitForSeconds(tiempoEspera);
        esperaDespuesDeAtacar = false;
        animator.SetBool("IsWalking", true);
    }

    private void Voltear()
    {
        isRight = !isRight;
        Vector3 scaleEnemigo = transform.localScale;
        scaleEnemigo.x *= -1;
        transform.localScale = scaleEnemigo;

    }
    protected virtual void OnTriggerEnter2D(Collider2D elOtro)
    {
        /*if (elOtro.gameObject.CompareTag("Weapon") && !isDamaged && !isDead)
        {
            RecibirDaño(elOtro.GetComponentInParent<PlayerController>().damageToDeal, elOtro.transform.position);
        }*/
    }

    public virtual void NotifyHit(Hitbox2D hitbox, Vector3 elOtroPosicion, float damageToDeal)
    {
        if (!isDamaged && !isDead)
        {
            RecibirDaño(damageToDeal, elOtroPosicion);
        }
    }


    public void RecibirDaño(float dañoAAplicar, Vector2 elOtroPosicion)
    {
        if (elOtroPosicion.x < transform.position.x) //Si se le golpea desde la izquierda, se impulsa a la derecha
        {
            rb.linearVelocity = new Vector2(knocBackForceX, knocBackForceY);
        }
        else  //Si se le golpea desde la derecha, se impulsa a la izquierda
        {
            rb.linearVelocity = new Vector2(-knocBackForceX, knocBackForceY);
        }

        if (tipoEnemigo.Equals(enumTipoEnemigo.Patrulla) && isWaiting) {
            StartCoroutine(DetenerKnockback());
        }


        vida -= dañoAAplicar;
        if (vida <= 0.0f)
        {
            vida = 0.0f;
            Morir();
        }
        else {
            GestorSonido.Instance.EjecutarSonido(sonidoHit);
            StartCoroutine(ReestablecerIsDamaged());
        }
    }

    protected virtual void Morir()
    {
        gameObject.layer = LayerMask.NameToLayer("EnemyInmune");
        transform.parent.gameObject.layer = LayerMask.NameToLayer("EnemyInmune");
        animator.SetTrigger("Morir");
        rb.linearVelocityX = 0.0f;
        isDead = true;
        GestorSonido.Instance.EjecutarSonido(sonidoMuerte);
    }

    //Al golpear el enemigo, se le da un timepo de inmunidad
    IEnumerator ReestablecerIsDamaged()
    {
        isDamaged = true;
        spriteRenderer.material = blink.blink;
        yield return new WaitForSeconds(tiempoInmunidad);
        isDamaged = false;
        spriteRenderer.material = blink.original;

    }

    IEnumerator DetenerKnockback()
    {
        yield return new WaitForSeconds(0.15f);
        rb.linearVelocityX = 0f;
    }
    public void DestruirEnemigo()
    {
        Destroy(gameObject);
    }

}
