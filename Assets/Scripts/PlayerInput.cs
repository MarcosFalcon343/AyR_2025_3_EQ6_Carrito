using UnityEngine;

// ESTE SCRIPT ES EL "CEREBRO DEL JUGADOR".
// Solo lee teclas y da órdenes al "cuerpo".
[RequireComponent(typeof(CarroEstados2D))] // Asegura que el script del coche exista
public class PlayerInput : MonoBehaviour
{
    private CarroEstados2D miCoche;

    void Start()
    {
        // Obtenemos la referencia al "cuerpo" (el script del coche)
        miCoche = GetComponent<CarroEstados2D>();
    }

    void Update()
    {
        // Replicamos exactamente tu lógica de "un solo clic",
        // pero ahora llamamos a las funciones públicas del coche.

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            miCoche.OrdenAcelerar();
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            miCoche.OrdenReversa();
        }
        else if (Input.GetKeyDown(KeyCode.Space))
        {
            miCoche.OrdenFrenar();
        }
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            miCoche.OrdenGirar(-1f); // Orden: Gira a la izquierda
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            miCoche.OrdenGirar(1f); // Orden: Gira a la derecha
        }
    }
}