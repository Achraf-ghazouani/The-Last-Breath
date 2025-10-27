using UnityEngine;

public class BulletPickup : MonoBehaviour
{
    public int ammoAmount = 5; // Amount of ammo to give to the player
    public AudioSource ammoSound; // Reference to the audio source for the ammo sound 
    public GameObject shell; // Reference to the box object

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerShoot playerShoot = other.GetComponent<PlayerShoot>();
            if (playerShoot != null)
            {
                playerShoot.CollectAmmo(ammoAmount);
               //desable emission of the material named chell in box object when player touch it 
                gameObject.GetComponent<Renderer>().material.DisableKeyword("_EMISSION");

                // Play the ammo sound
                ammoSound.Play();
                //desable shell object
                shell.SetActive(false);
                GetComponent<Collider>().isTrigger = false;              
            }
        }
    }
}