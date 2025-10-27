using UnityEngine;
using UnityEngine.AI;

public class Bullet : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("enemy"))
        {
            // Disable the NavMeshAgent and RandomMovement components
            NavMeshAgent navMeshAgent = collision.gameObject.GetComponent<NavMeshAgent>();
            if (navMeshAgent != null)
            {
                navMeshAgent.enabled = false;
            }

            RandomMovement randomMovement = collision.gameObject.GetComponent<RandomMovement>();
            if (randomMovement != null)
            {
                randomMovement.enabled = false;
            }

          

            // Disable the glassCover object attached to the enemy
            Transform glassCover = collision.gameObject.transform.Find("Object002");
            if (glassCover != null)
            {
                glassCover.gameObject.SetActive(false);
            }

            // Destroy the bullet
            Destroy(gameObject);
        }
    }
}