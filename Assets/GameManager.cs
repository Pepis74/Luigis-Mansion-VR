using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Setup")]
    [SerializeField] Transform player;
    [SerializeField] GameObject flashlight;
    [SerializeField] Light flashlightLight;
    // Note: Ensure you have the XR Toolkit package for XRDirectInteractor
    [SerializeField] GameObject rightHand;
    [SerializeField] GameObject leftHand;
    [SerializeField] XRDirectInteractor rightDirect;
    [SerializeField] XRDirectInteractor leftDirect;
    [SerializeField] GameObject rightRay;
    [SerializeField] GameObject leftRay;
    [SerializeField] ActionBasedContinuousMoveProvider moveProvider;
    [SerializeField] ActionBasedSnapTurnProvider snapTurnProvider;
    [SerializeField] GameObject endGameCanvas;


    [Header("Boo Spawning")]
    [SerializeField] GameObject booPrefab;
    [SerializeField] float initialBooSpawnRate = 5f;
    [SerializeField] float booSpawnRateReduction = 0.2f;
    [SerializeField] float minBooSpawnRate = 0.5f; // Added this as per your request
    [SerializeField] Vector3 spawnRange;
    [SerializeField] Transform booEncapsulate;

    [Header("Charge")]
    [SerializeField] float chargeStationDuration;
    [SerializeField] float chargeStationCooldown;
    [SerializeField] List<ChargeStation> chargeStations;

    [Header("Sound")]
    [SerializeField] GameObject thunderAudio;
    [SerializeField] GameObject spookyAudio;
    [SerializeField] AudioSource finalSound;

    private float currentSpawnRate;
    
    void Awake()
    {
        // Simple Singleton pattern
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        currentSpawnRate = initialBooSpawnRate;
        StartCoroutine(RandomSounds());
    }

    public void StartBooSpawning()
    {
        StartCoroutine(SpawnBooRoutine());
    }

    public void StartChargeStations()
    {
        StartCoroutine(ChargeStationRoutine());
    }

    public void EndGame()
    {
        StopAllCoroutines();
        booEncapsulate.gameObject.SetActive(false);
        flashlight.SetActive(false);
        rightHand.SetActive(false);
        leftHand.SetActive(false);
        rightDirect.gameObject.SetActive(false);
        leftDirect.gameObject.SetActive(false);
        leftRay.SetActive(true);
        rightRay.SetActive(true);
        moveProvider.enabled = false;
        snapTurnProvider.enabled = false;
        endGameCanvas.SetActive(true);
        finalSound.Play();
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Quit()
    {
        // This line works for the final built application
        Application.Quit();

        // This line only works inside the Unity Editor
    #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
    #endif

        Debug.Log("Game is exiting...");
    }

    IEnumerator SpawnBooRoutine()
    {
        // Loop indefinitely
        while (true)
        {
            SpawnBoo();

            // Wait for the duration of the current spawn rate
            yield return new WaitForSeconds(currentSpawnRate);

            // Reduce the spawn rate for the next boo, but don't go below the minimum
            currentSpawnRate -= booSpawnRateReduction;
            if (currentSpawnRate < minBooSpawnRate)
            {
                currentSpawnRate = minBooSpawnRate;
            }
        }
    }

    IEnumerator ChargeStationRoutine()
    {
        yield return new WaitForSeconds(5);

        // Loop indefinitely
        while (true)
        {
            yield return new WaitForSeconds(chargeStationCooldown);

            int randomIndex = Random.Range(0, chargeStations.Count);
            chargeStations[randomIndex].enableChargeStation();

            // Wait for the duration of the current spawn rate
            yield return new WaitForSeconds(chargeStationDuration);

            chargeStations[randomIndex].disableChargeStation();

            yield return new WaitForSeconds(5);

        }
    }

    IEnumerator RandomSounds()
    {
        while(true)
        {
            float randomInterval = Random.Range(3.0f, 45.0f);
            yield return new WaitForSeconds(randomInterval);
            int thunderOrSpooky = Random.Range(0, 3);
            if (thunderOrSpooky < 2)
            {
                float randomX = Random.Range(-spawnRange.x, spawnRange.x);
                float randomZ = Random.Range(-spawnRange.z, spawnRange.z);

                Vector3 spawnPos = new Vector3(randomX, spawnRange.y, randomZ);
                GameObject ins = Instantiate(thunderAudio, spawnPos, Quaternion.identity);
                Destroy(ins, 5.0f);
            }
            else
            {
                float randomX = Random.Range(-spawnRange.x, spawnRange.x);
                float randomY = Random.Range(0, spawnRange.y);
                float randomZ = Random.Range(-spawnRange.z, spawnRange.z);

                Vector3 spawnPos = new Vector3(randomX, randomY, randomZ);
                GameObject ins = Instantiate(spookyAudio, spawnPos, Quaternion.identity);
                Destroy(ins, 5.0f);
            }
        }
    }

    void SpawnBoo()
    {
        // Generate a random position within the range on each axis (relative to world center 0,0,0)
        float randomX = Random.Range(-spawnRange.x, spawnRange.x);
        float randomY = Random.Range(0, spawnRange.y);
        float randomZ = Random.Range(-spawnRange.z, spawnRange.z);

        Vector3 spawnPos = new Vector3(randomX, randomY, randomZ);

        // Instantiate the Boo
        GameObject ins = Instantiate(booPrefab, spawnPos, Quaternion.identity);
        ins.transform.SetParent(booEncapsulate);
        Boo insBoo = ins.GetComponent<Boo>();
        insBoo.flashlight = flashlightLight;
        insBoo.hand = rightDirect;
        //insBoo.leftHand = rightHand;
        insBoo.player = player;
    }
}
