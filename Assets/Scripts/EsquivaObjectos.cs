using UnityEngine;

public class EsquivaObjectos : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] private float forwardSpeed = 5f;
    [SerializeField] private float rotationSpeed = 180f;

    [Header("Centro de la pista")]
    [Tooltip("Pon aquí un GameObject en el centro del carril (en X).")]
    [SerializeField] private Transform trackCenter;

    [Header("Detección de obstáculos")]
    [SerializeField] private float rayDistance = 3f;
    [SerializeField] private float sideRayDistance = 2f;
    [SerializeField] private Vector2 rayOriginOffset = new Vector2(0f, 0.3f);
    [SerializeField] private float frontFanAngle = 20f;
    [SerializeField] private string obstacleTag = "Objetos";
    [SerializeField] private string wallTag = "Wall";

    [Header("Evasión")]
    [SerializeField] private float avoidTime = 0.7f;
    [SerializeField] private bool debugRays = true;

    private float avoidTimer = 0f;
    private float currentTurnDir = 0f;
    private bool stopped = false;

    private void Update()
    {
        if (stopped) return;

        transform.position += transform.up * forwardSpeed * Time.deltaTime;

        Vector2 origin = (Vector2)transform.position
                         + (Vector2)(transform.up * rayOriginOffset.y)
                         + (Vector2)(transform.right * rayOriginOffset.x);

        Vector2 forward = transform.up;
        Vector2 forwardL = (Vector2)(Quaternion.Euler(0f, 0f, frontFanAngle) * transform.up);
        Vector2 forwardR = (Vector2)(Quaternion.Euler(0f, 0f, -frontFanAngle) * transform.up);

        Vector2 right45 = (forward + (Vector2)transform.right).normalized;
        Vector2 left45 = (forward - (Vector2)transform.right).normalized;

        if (avoidTimer > 0f)
        {
            avoidTimer -= Time.deltaTime;

            bool dummyWall;
            string dummyName;
            if (!HasObstacleAhead(origin, forward, forwardL, forwardR, out dummyWall, out dummyName))
            {
                avoidTimer = 0f;
            }
            else
            {
                transform.Rotate(0f, 0f, -currentTurnDir * rotationSpeed * Time.deltaTime);
            }

            DrawDebug(origin, forward, forwardL, forwardR, right45, left45);
            return;
        }

        bool hitWallFront;
        string hitName;
        bool frontBlocked = HasObstacleAhead(origin, forward, forwardL, forwardR, out hitWallFront, out hitName);

        if (frontBlocked)
        {
            if (hitWallFront && trackCenter != null)
            {
                float side = GetCenterSide();

                if (side > 0f)
                {
                    currentTurnDir = -1f;
                }
                else if (side < 0f)
                {
                    currentTurnDir = 1f;
                }
                else
                {
                    currentTurnDir = (Random.value > 0.5f) ? 1f : -1f;
                }
            }
            else
            {
                bool leftFree = IsSideFree(origin, left45);
                bool rightFree = IsSideFree(origin, right45);

                if (rightFree && !leftFree)
                    currentTurnDir = 1f;  
                else if (leftFree && !rightFree)
                    currentTurnDir = -1f;
                else
                    currentTurnDir = (Random.value > 0.5f) ? 1f : -1f; 
            }

            avoidTimer = avoidTime; 
        }

        DrawDebug(origin, forward, forwardL, forwardR, right45, left45);
    }

    private float GetCenterSide()
    {
        if (trackCenter == null) return 0f;
        float dx = transform.position.x - trackCenter.position.x;
        return dx;
    }
    private bool HasObstacleAhead(
        Vector2 origin,
        Vector2 forward,
        Vector2 forwardL,
        Vector2 forwardR,
        out bool hitWall,
        out string hitName)
    {
        hitWall = false;
        hitName = null;

        RaycastHit2D? hit = GetFirstHit(origin, forward);
        if (!hit.HasValue) hit = GetFirstHit(origin, forwardL);
        if (!hit.HasValue) hit = GetFirstHit(origin, forwardR);

        if (hit.HasValue)
        {
            var col = hit.Value.collider;
            hitName = col.name;

            if (col.CompareTag(wallTag))
                hitWall = true;

            return true;
        }

        return false;
    }

    private RaycastHit2D? GetFirstHit(Vector2 origin, Vector2 dir)
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, dir, rayDistance);

        foreach (var h in hits)
        {
            if (h.collider == null) continue;

            if (h.collider.CompareTag(obstacleTag) || h.collider.CompareTag(wallTag))
                return h;
        }

        return null;
    }

    private bool IsSideFree(Vector2 origin, Vector2 dir)
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(origin, dir, sideRayDistance);

        foreach (var h in hits)
        {
            if (h.collider == null) continue;
            if (h.collider.CompareTag(obstacleTag) || h.collider.CompareTag(wallTag))
                return false;
        }

        return true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag(obstacleTag) || collision.collider.CompareTag(wallTag))
        {
            Debug.Log($"Carro detenido por colisión con: {collision.collider.name}");
            stopped = true;
        }
    }

    private void DrawDebug(Vector2 origin, Vector2 forward, Vector2 forwardL, Vector2 forwardR,
                           Vector2 right45, Vector2 left45)
    {
        if (!debugRays) return;

        Debug.DrawLine(origin, origin + forward * rayDistance, Color.red);
        Debug.DrawLine(origin, origin + forwardL * rayDistance, Color.green);
        Debug.DrawLine(origin, origin + forwardR * rayDistance, Color.green);

        Debug.DrawLine(origin, origin + right45 * sideRayDistance, Color.yellow);
        Debug.DrawLine(origin, origin + left45 * sideRayDistance, Color.yellow);
    }
}
