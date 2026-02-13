using UnityEngine;

public class Food : MonoBehaviour
{
    public int attackPoint = 5;

    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Hit" + other.gameObject);
        /*var hp = other.gameObject.GetComponent<HealthV1>();
        if (hp != null)
                {
            hp.TakeDamage(attackPoint); 
        }*/
        if ( other.gameObject.TryGetComponent<HealthV1>(out HealthV1 health))
            {
                health.TakeDamage(attackPoint);
            }
        
    }
}
