using UnityEngine;

public class SimpleCarAI : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float forwardSpeed = 5f;      // Velocidad hacia adelante
    [SerializeField] private float rotationSpeed = 180f;   // Velocidad de giro (grados/seg)

    [Header("Detección de obstáculos")]
    [SerializeField] private float rayDistance = 3f;       // Distancia al frente
    [SerializeField] private float sideRayDistance = 2f;   // Distancia lateral
    [SerializeField] private Vector2 rayOriginOffset = new Vector2(0f, 0.3f);
    [SerializeField] private string obstacleTag = "Objetos";

    [Header("Evasión")]
    [SerializeField] private float avoidTime = 0.7f;       // Tiempo de esquiva

    private float avoidTimer = 0f;
    private float currentTurnDir = 0f; // -1 = izquierda, 1 = derecha

    private void Update()
    {
        // --- Avanzar siempre hacia "arriba" local (Y) ---
        transform.position += (Vector3)(transform.up * forwardSpeed * Time.deltaTime);

        // --- Si ya está esquivando, solo girar ---
        if (avoidTimer > 0f)
        {
            avoidTimer -= Time.deltaTime;
            transform.Rotate(0f, 0f, -currentTurnDir * rotationSpeed * Time.deltaTime);
            return;
        }

        // --- Origen de los rayos ---
        Vector2 origin = (Vector2)transform.position
                         + (Vector2)(transform.up * rayOriginOffset.y)
                         + (Vector2)(transform.right * rayOriginOffset.x);

        // ---------- RAYO AL FRENTE (RaycastAll) ----------
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, transform.up, rayDistance);

        RaycastHit2D? obstacleHit = null;

        foreach (var h in hits)
        {
            if (h.collider != null)
            {
                // Debug para ver qué está tocando el rayo
                Debug.Log($"FRONT HIT: {h.collider.name} | TAG: {h.collider.tag}");

                if (h.collider.CompareTag(obstacleTag))
                {
                    obstacleHit = h;
                    break; // tomamos el primer obstáculo con ese tag
                }
            }
        }

        if (obstacleHit.HasValue)
        {
            // ---------- RAYOS LATERALES ----------
            bool leftFree = IsSideFree(origin, -transform.right);
            bool rightFree = IsSideFree(origin, transform.right);

            if (rightFree && !leftFree)
                currentTurnDir = 1f;      // solo derecha libre
            else if (leftFree && !rightFree)
                currentTurnDir = -1f;     // solo izquierda libre
            else
                currentTurnDir = (Random.value > 0.5f) ? 1f : -1f; // ambas libres/ocupadas

            avoidTimer = avoidTime;
        }

        // --- Debug visual ---
        Debug.DrawLine(origin, origin + (Vector2)transform.up * rayDistance, Color.red);
        Debug.DrawLine(origin, origin + (Vector2)transform.right * sideRayDistance, Color.yellow);
        Debug.DrawLine(origin, origin + (Vector2)(-transform.right) * sideRayDistance, Color.yellow);
    }

    private bool IsSideFree(Vector2 origin, Vector2 dir)
    {
        RaycastHit2D[] sideHits = Physics2D.RaycastAll(origin, dir, sideRayDistance);

        foreach (var h in sideHits)
        {
            if (h.collider != null && h.collider.CompareTag(obstacleTag))
            {
                Debug.Log($"SIDE HIT: {h.collider.name} | TAG: {h.collider.tag}");
                return false; // hay obstáculo en ese lado
            }
        }

        return true; // no encontró obstáculo con ese tag
    }
}
