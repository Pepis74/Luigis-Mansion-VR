using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class Boo : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float maxHealth;
    [SerializeField] private float flashlightDmg;
    public Transform player;
    public Light flashlight;
    public XRDirectInteractor hand;
    private CharacterController characterController;
    [SerializeField] private ParticleSystem deathParticles;
    [SerializeField] private GameObject dmgParticles;
    [SerializeField] private LayerMask raycastLayer;

    private float currentHealth;
    private bool prevScared = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterController = GetComponent<CharacterController>();
        currentHealth = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(player.position);

        bool scared = IsHitByLight();

        if(prevScared != scared)
        {
            dmgParticles.SetActive(scared);
        }

        prevScared = scared;

        if(!scared) characterController.Move(transform.forward * speed * Time.deltaTime);

        else
        {
            currentHealth -= flashlightDmg * Time.deltaTime;
            hand.SendHapticImpulse(0.5f, Time.deltaTime);

            if(currentHealth < 0)
            {
                Die();
            }
        }
    }
    private bool IsHitByLight()
    {
        // A. Is the flashlight actually turned on?
        if (!flashlight.gameObject.activeSelf) return false;

        // B. Distance Check
        float distanceToLight = Vector3.Distance(transform.position, flashlight.transform.position);

        // C. Angle Check (The Cone)
        Vector3 dirToEnemy = (transform.position - flashlight.transform.position).normalized;

        // We compare the forward direction of the light vs direction to enemy
        float angleToEnemy = Vector3.Angle(flashlight.transform.forward, dirToEnemy);

        // SpotAngle is the total cone (e.g., 60 degrees). 
        // We need half that (30) to compare with the center line.
        if (angleToEnemy > flashlight.spotAngle / 2.0f) {
            return false; 
        }

        // D. Line of Sight Check (Obstacles)
        // Raycast from Light Position to Enemy Position
        if (Physics.Raycast(flashlight.transform.position, dirToEnemy, out RaycastHit hit, distanceToLight, raycastLayer))
        {
            // If we hit something that ISN'T the player or the enemy, it's a wall.
            // (Make sure the Enemy is NOT on the 'obstacleMask' layer!)
            return false;
        }

        return true;
    }

    private void Die()
    {
        GameObject ins = Instantiate(deathParticles.gameObject, transform.position, transform.rotation);
        Destroy(ins, 2.5f);
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            GameManager.instance.EndGame();
        }
    }
}
