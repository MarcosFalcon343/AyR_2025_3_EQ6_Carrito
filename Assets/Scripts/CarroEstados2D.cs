using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

// ESTE SCRIPT ES EL "CUERPO". SOLO OBEDECE �RDENES.
public class CarroEstados2D : MonoBehaviour
{
    // ... (Todas tus variables de Tuning, Rigidbody, etc. se quedan igual) ...
    [Header("Componentes")]
    private Rigidbody2D rb;

    [Header("Valores de Conducci�n")]
    [SerializeField] private float fuerzaMotorAdelante = 40f;
    [SerializeField] private float fuerzaMotorReversa = 20f;
    [SerializeField] private float frenoInercia = 1.5f;
    [SerializeField] private float fuerzaFrenadoTotal = 50f;

    [Header("Valores de Giro")]
    [SerializeField] private float anguloGiroMaximo = 8f;
    [SerializeField] private float velocidadGiro = 3f;

    [Header("Valores de Agarre")]
    [Range(0, 1)]
    [SerializeField] private float agarreLlantas = 0.7f;

    private enum Marcha { F, R, N }
    private Marcha marchaActual = Marcha.N;
    private float aceleracionActual = 0f;
    private float frenadoActual = 0f;
    private float steeringInputTarget = 0f;
    private float steeringInputCurrent = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearDamping = frenoInercia;
    }

    void Update()
    {
        // Ya no leemos INPUT aqu�.
        // Solo interpolamos el giro suavemente.
        steeringInputCurrent = Mathf.MoveTowards(
            steeringInputCurrent,
            steeringInputTarget,
            velocidadGiro * Time.deltaTime
        );
    }

    void FixedUpdate()
    {
        AplicarAgarre();
        AplicarMotorYFreno();
        AplicarGiro();
    }

    // --- �RDENES P�BLICAS (Esto es lo nuevo) ---
    // El "cerebro" (IA o Jugador) llamar� a estas funciones

    public void OrdenAcelerar()
    {
        if (marchaActual == Marcha.F)
        {
            steeringInputTarget = 0f; // Enderezar
        }
        else if (marchaActual != Marcha.F)
        {
            StartCoroutine(CambiarMarcha(Marcha.F));
        }
    }

    public void OrdenReversa()
    {
        if (marchaActual == Marcha.R)
        {
            steeringInputTarget = 0f; // Enderezar
        }
        else if (marchaActual != Marcha.R)
        {
            StartCoroutine(CambiarMarcha(Marcha.R));
        }
    }

    public void OrdenFrenar()
    {
        marchaActual = Marcha.N;
        aceleracionActual = 0f;
        frenadoActual = 0f;
    }

    public void OrdenGirar(float direccion) // direccion ser� -1, 1 o 0
    {
        steeringInputTarget = direccion;
    }

    // --- (El resto de tu c�digo se queda igual) ---
    // ... AplicarAgarre(), AplicarMotorYFreno(), AplicarGiro() ...
    // ... OnCollisionEnter2D(), ReiniciarEscena(), CambiarMarcha() ...

    // (Tu c�digo de F�sicas)
    void AplicarAgarre()
    {
        Vector2 velocidadLateral = transform.right * Vector2.Dot(rb.linearVelocity, transform.right);
        rb.AddForce(-velocidadLateral * agarreLlantas, ForceMode2D.Impulse);
    }
    void AplicarMotorYFreno()
    {
        rb.AddForce(transform.up * aceleracionActual, ForceMode2D.Force);
        if (frenadoActual > 0)
        {
            Vector2 brakeForce = -rb.linearVelocity.normalized * frenadoActual;
            rb.AddForce(brakeForce, ForceMode2D.Force);
        }
    }
    void AplicarGiro()
    {
        float velocidadAdelante = Vector2.Dot(rb.linearVelocity, transform.up);
        rb.rotation = rb.rotation - steeringInputCurrent * anguloGiroMaximo * velocidadAdelante * Time.fixedDeltaTime;
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Debug.Log("�CHOQUE! Reiniciando...");
            ReiniciarEscena();
        }
    }
    void ReiniciarEscena()
    {
        string nombreEscenaActual = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(nombreEscenaActual);
    }
    private IEnumerator CambiarMarcha(Marcha nuevaMarcha)
    {
        marchaActual = Marcha.N;
        aceleracionActual = 0f;
        frenadoActual = fuerzaFrenadoTotal;
        yield return new WaitUntil(() => rb.linearVelocity.magnitude < 1f);
        frenadoActual = 0f;
        steeringInputTarget = 0f;
        marchaActual = nuevaMarcha;
        if (marchaActual == Marcha.F)
        {
            aceleracionActual = fuerzaMotorAdelante;
        }
        else if (marchaActual == Marcha.R)
        {
            aceleracionActual = -fuerzaMotorReversa;
        }
    }
}