using System.Collections.Generic;
using UnityEngine;

public class InfiniteRoad : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private List<Transform> segmentos;

    [Header("Tamaño de cada tramo")]
    [SerializeField] private float altoSegmento = 20f;

    [Header("Línea de reciclaje")]
    [SerializeField] private float distanciaDetrasJugador = 15f;

    private void Start()
    {
        if (altoSegmento <= 0f && segmentos.Count >= 2)
        {
            altoSegmento = Mathf.Abs(segmentos[1].position.y - segmentos[0].position.y);
        }
    }

    private void Update()
    {
        float lineaReciclaje = player.position.y - distanciaDetrasJugador;

        foreach (Transform seg in segmentos)
        {
            if (seg.position.y + altoSegmento * 0.5f < lineaReciclaje)
            {
                float maxY = float.MinValue;
                foreach (Transform s in segmentos)
                {
                    if (s.position.y > maxY)
                        maxY = s.position.y;
                }
                seg.position = new Vector3(
                    seg.position.x,
                    maxY + altoSegmento,
                    seg.position.z
                );
            }
        }
    }
}
