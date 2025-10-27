using UnityEngine;
using System.Collections;
using TMPro;

public class PlayerShoot : MonoBehaviour
{
    public GameObject bulletPrefab; // Reference to the bullet prefab
    public Transform bulletSpawnPoint; // Reference to the bullet spawn point
    public float bulletSpeed = 20f; // Speed of the bullet
    public RectTransform aimPoint; // Reference to the aim point UI element
    public Camera playerCamera; // Reference to the player's camera

    public int maxAmmo = 10; // Maximum ammo capacity per magazine
    public float reloadTime = 2f; // Time to reload in seconds
    private int currentAmmo; // Current ammo count in the current magazine
    private int magazineCount; // Number of magazines
    private bool isReloading = false; // Is the player currently reloading

    public TextMeshProUGUI ammoText; // Reference to the TMP UI element for ammo count
    public AudioSource bulletSound;
    public AudioSource reloadSound;
    public GameObject pistol;

    void Start()
    {
        currentAmmo = maxAmmo; // Initialize current ammo
        magazineCount = 0; // Initialize with 0 magazines
        UpdateAmmoUI(); // Initialize ammo UI
    }

    void Update()
    {
        if (isReloading)
            return;

        if (Input.GetMouseButtonDown(0)) // Left mouse button
        {   
            bulletSound.Play();
            Shoot();
        }

        if (Input.GetKeyDown(KeyCode.R)) // R key for reload
        {
            StartCoroutine(Reload());
        }
    }

    void Shoot()
    {
        if (currentAmmo <= 0)
        {
            Debug.Log("Out of ammo!");
            return;
        }

        currentAmmo--;
        UpdateAmmoUI(); // Update ammo UI

        // Instantiate the bullet at the spawn point
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawnPoint.position, bulletSpawnPoint.rotation);

        // Convert the aim point's screen position to a world direction
        Vector3 aimPointScreenPosition = aimPoint.position;
        Ray ray = playerCamera.ScreenPointToRay(aimPointScreenPosition);
        Vector3 shootDirection = ray.direction;

        // Get the Rigidbody component of the bullet and apply force to it
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.linearVelocity = shootDirection * bulletSpeed;
    }

    IEnumerator Reload()
    {
        if (magazineCount <= 0)
        {
            Debug.Log("No magazines left!");
            yield break;
        }

        if (currentAmmo == maxAmmo)
        {
            Debug.Log("Ammo is already full!");
            yield break;
        }

        isReloading = true;
        reloadSound.Play();
       
        Debug.Log("Reloading...");

        yield return new WaitForSeconds(reloadTime);

        magazineCount--;
        currentAmmo = maxAmmo;

        isReloading = false;
        UpdateAmmoUI(); // Update ammo UI
        Debug.Log("Reloaded");
    }

    void UpdateAmmoUI()
    {
        ammoText.text = currentAmmo +"/"+ magazineCount;
    }

    public void CollectAmmo(int amount)
    {
        magazineCount += amount;
        UpdateAmmoUI();
    }
}