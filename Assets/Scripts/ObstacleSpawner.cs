using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform player;

    [Header("Pool de obstáculos")]
    [SerializeField] private List<GameObject> obstacles;

    [Header("Mapa")]
    [Tooltip("Mitad del ancho del mapa en X. Los obstáculos aparecerán entre -tamanoMapaX y +tamanoMapaX.")]
    [SerializeField] private float tamanoMapaX = 3f;

    [Header("Spawn")]
    [Tooltip("Distancia por delante del jugador donde aparecerán los obstáculos (en Y).")]
    [SerializeField] private float distanciaEnY = 10f;

    [Tooltip("Tiempo entre cada aparición de obstáculo.")]
    [SerializeField] private float tiempoEntreSpawns = 1.5f;
    private float timer;

    [Header("Reciclaje de obstáculos")]
    [Tooltip("Cuando el obstáculo queda esta distancia por debajo del jugador, se desactiva.")]
    [SerializeField] private float distanciaReciclajeY = 5f;

    private void Update()
    {
        // Spawn por tiempo
        timer += Time.deltaTime;
        if (timer >= tiempoEntreSpawns)
        {
            SpawnObstacle();
            timer = 0f;
        }

        // Reciclar obstáculos que ya quedaron atrás del jugador
        ReciclarObstaculos();
    }

    private void SpawnObstacle()
    {
        GameObject obstaculo = ObtenerObstaculoLibre();
        if (obstaculo == null)
        {
            return;
        }

        // X aleatorio en todo el ancho del mapa
        float x = Random.Range(-tamanoMapaX, tamanoMapaX);

        // Siempre por delante del jugador en Y
        Vector3 nuevaPos = new Vector3(
            x,
            player.position.y + distanciaEnY,
            obstaculo.transform.position.z
        );

        obstaculo.transform.position = nuevaPos;
        obstaculo.SetActive(true);
    }

    private void ReciclarObstaculos()
    {
        foreach (GameObject obj in obstacles)
        {
            if (!obj.activeInHierarchy)
                continue;

            // Diferencia en Y: cuánto quedó el obstáculo por debajo del jugador
            float diferenciaY = player.position.y - obj.transform.position.y;

            if (diferenciaY > distanciaReciclajeY)
            {
                obj.SetActive(false);
            }
        }
    }

    private GameObject ObtenerObstaculoLibre()
    {
        foreach (GameObject obj in obstacles)
        {
            if (!obj.activeInHierarchy)
            {
                return obj;
            }
        }
        return null;
    }
}
