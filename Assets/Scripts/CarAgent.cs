using System.Collections.Generic;
using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;

[RequireComponent(typeof(CarroBody))]
[RequireComponent(typeof(Rigidbody2D))]
public class CarAgent : Agent
{
    [Header("Refs")]
    public Transform spawnPoint;
    public Transform checkpointParent;

    private CarroBody body;
    private Rigidbody2D rb;
    private readonly List<Transform> cps = new();
    private int nextIdx = 0;

    // Progreso
    private float prevDistToNext = Mathf.Infinity;
    private float noProgressTimer = 0f;

    [Header("Progreso & Seguridad")]
    [SerializeField] private float progressRewardScale = 0.005f; // + por acercarse
    [SerializeField] private float awayPenalty = -0.0015f;       // - por alejarse
    [SerializeField] private float backPenalty = -0.0020f;       // - por ir con velocidad negativa
    [SerializeField] private float noProgressTimeout = 3.0f;     // s sin progreso -> reset

    private void Awake()
    {
        body = GetComponent<CarroBody>();
        rb = GetComponent<Rigidbody2D>();
        body.agent = this;

        cps.Clear();
        if (checkpointParent == null)
        {
            Debug.LogError("'Checkpoint Parent' NO está asignado.", this);
            return;
        }

        // Usa el orden jerárquico del padre (cronológico)
        foreach (Transform t in checkpointParent)
            cps.Add(t);
        if (cps.Count == 0)
            Debug.LogError("No hay hijos (checkpoints) bajo Checkpoint Parent.", this);
    }

    public override void OnEpisodeBegin()
    {
        // reset pose
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        if (spawnPoint) transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
        body.ResetBodyState();

        // reactiva y reinicia
        if (checkpointParent != null)
            foreach (Transform c in checkpointParent) c.gameObject.SetActive(true);

        nextIdx = 0;
        prevDistToNext = GetDistToNext();
        noProgressTimer = 0f;
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        if (cps.Count == 0)
        {
            sensor.AddObservation(0f);
            sensor.AddObservation(Vector2.zero);
            sensor.AddObservation(0f);
            return;
        }

        // 1) vel hacia adelante normalizada
        float vFwd = Vector2.Dot(rb.linearVelocity, transform.up) / 10f;
        sensor.AddObservation(vFwd);

        // 2–3) dirección al próximo CP en espacio local
        Vector2 to = (cps[nextIdx].position - transform.position);
        Vector2 toLocal = transform.InverseTransformVector(to.normalized);
        sensor.AddObservation(toLocal); // x,y

        // 4) ángulo firmado normalizado
        float ang = Vector2.SignedAngle(transform.up, to) / 180f;
        sensor.AddObservation(ang);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        // acciones continuas: [steer, throttle]
        float steer = Mathf.Clamp(actions.ContinuousActions[0], -1f, 1f);
        float throttle = Mathf.Clamp(actions.ContinuousActions[1], -1f, 1f);
        body.SetInputs(steer, throttle);

        // time penalty leve
        AddReward(-0.0001f);

        if (cps.Count == 0) return;

        // --- shaping de progreso hacia el próximo CP ---
        float dist = GetDistToNext();
        float delta = prevDistToNext - dist; // positivo = me acerqué
        if (delta > 0f) AddReward(progressRewardScale * Mathf.Min(delta, 1f));
        else AddReward(awayPenalty); // me alejé

        prevDistToNext = dist;

        // --- castigo por ir "de reversa" respecto al frente del coche ---
        float vFwd = Vector2.Dot(rb.linearVelocity, transform.up);
        if (vFwd < -0.2f) AddReward(backPenalty * Mathf.Min(Mathf.Abs(vFwd), 2f));

        // --- detector de atorón (sin progreso) ---
        if (delta > 0.01f) noProgressTimer = 0f;
        else noProgressTimer += Time.fixedDeltaTime;

        if (noProgressTimer >= noProgressTimeout)
        {
            AddReward(-0.2f); // pequeño castigo por atascarse
            EndEpisode();
        }
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var ca = actionsOut.ContinuousActions;
        float steer = 0f, thr = 0f;
        if (Input.GetKey(KeyCode.A)) steer -= 1f;
        if (Input.GetKey(KeyCode.D)) steer += 1f;
        if (Input.GetKey(KeyCode.W)) thr += 1f;
        if (Input.GetKey(KeyCode.S)) thr -= 1f;
        ca[0] = Mathf.Clamp(steer, -1f, 1f);
        ca[1] = Mathf.Clamp(thr, -1f, 1f);
    }

    private float GetDistToNext()
    {
        if (cps.Count == 0) return 0f;
        return Vector2.Distance(transform.position, cps[nextIdx].position);
    }

    public void ChocoConPared()
    {
        SetReward(-1f);
        EndEpisode();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // SOLO acepta el checkpoint correcto (cronológico)
        if (cps.Count > 0 && other.transform == cps[nextIdx] && other.CompareTag("Checkpoint"))
        {
            AddReward(0.5f);
            other.gameObject.SetActive(false);

            nextIdx = (nextIdx + 1) % cps.Count;
            prevDistToNext = GetDistToNext(); // reset referencia
            noProgressTimer = 0f;
        }

        if (other.CompareTag("FinishLine"))
        {
            SetReward(2f);
            EndEpisode();
        }
    }
}
