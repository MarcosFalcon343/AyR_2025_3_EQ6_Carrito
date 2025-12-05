using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class CarroBody : MonoBehaviour
{
    public CarAgent agent;

    [Header("Conducción")]
    [SerializeField] private float fuerzaMotor = 35f;
    [SerializeField] private float maxVel = 12f;
    [SerializeField] private float agarreLlantas = 0.75f;

    [Header("Dirección asistida")]
    [SerializeField] private float steeringDeg = 120f;
    [SerializeField] private float steerAtHighSpeed = 0.35f;

    [Header("Suavizado")]
    [SerializeField] private float inputLerp = 12f;

    [Header("Reversa")]
    [SerializeField] private float reverseThrottleLimit = 0.5f; // -0.5 máx. en reversa

    private Rigidbody2D rb;
    private float steerTarget, steerSmooth;
    private float throttleTarget, throttleSmooth;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    public void ResetBodyState()
    {
        steerTarget = steerSmooth = 0f;
        throttleTarget = throttleSmooth = 0f;
    }

    public void SetInputs(float steer, float throttle)
    {
        steerTarget = Mathf.Clamp(steer, -1f, 1f);
        // Limita reversa
        if (throttle < 0f) throttle = Mathf.Max(throttle, -reverseThrottleLimit);
        throttleTarget = Mathf.Clamp(throttle, -1f, 1f);
    }

    private void Update()
    {
        steerSmooth = Mathf.MoveTowards(steerSmooth, steerTarget, inputLerp * Time.deltaTime);
        throttleSmooth = Mathf.MoveTowards(throttleSmooth, throttleTarget, inputLerp * Time.deltaTime);
    }

    private void FixedUpdate()
    {
        // Agarre lateral
        Vector2 lat = transform.right * Vector2.Dot(rb.linearVelocity, transform.right);
        rb.AddForce(-lat * agarreLlantas, ForceMode2D.Impulse);

        // Motor con limitador por velocidad
        float velFwd = Vector2.Dot(rb.linearVelocity, transform.up);
        float velFactor = Mathf.Clamp01(1f - Mathf.Abs(velFwd) / maxVel);
        rb.AddForce(transform.up * (throttleSmooth * fuerzaMotor * velFactor), ForceMode2D.Force);

        // Giro con recorte a alta velocidad
        float speed01 = Mathf.Clamp01(rb.linearVelocity.magnitude / maxVel);
        float steerScale = Mathf.Lerp(1f, steerAtHighSpeed, speed01);
        float degPerSec = steeringDeg * steerScale;
        rb.MoveRotation(rb.rotation - steerSmooth * degPerSec * Time.fixedDeltaTime);
    }

    private void OnCollisionEnter2D(Collision2D c)
    {
        if (agent != null && c.collider.CompareTag("Wall"))
            agent.ChocoConPared();
    }
}
