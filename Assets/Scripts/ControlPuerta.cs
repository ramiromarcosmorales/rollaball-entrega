using UnityEngine;

public class ControlPuerta : MonoBehaviour
{
    public GameObject puerta; 

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Estoy tocando la placa");
        if (other.CompareTag("Jugador")) 
        {
            // Desactiva el objeto puerta
            puerta.SetActive(false); 
            Debug.Log("Puerta abierta");
        }
    }
}