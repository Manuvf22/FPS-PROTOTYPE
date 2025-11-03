using UnityEngine;

public class HealthBox : MonoBehaviour
{
   int health = 50;
    void OnTriggerEnter(Collider other)
    {
         if (other.CompareTag("Player"))
         {
              PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
              if (playerHealth != null)
              {
                playerHealth.Heal(health);
                Debug.Log(" Player healed " + health + " HP.");
                Destroy(gameObject);
              }
         }
    }
}