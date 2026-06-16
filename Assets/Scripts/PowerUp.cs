using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public bool esVelocidad; 

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Jugador"))
        {
            if (esVelocidad)
                other.GetComponent<MovimientoBall>().speed *= 2;
            else
                other.GetComponent<MovimientoBall>().jumpForce *= 1.5f;

            Destroy(gameObject); 
        }
    }
}