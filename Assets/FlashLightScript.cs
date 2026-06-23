using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class FlashLightScript : MonoBehaviour
{
    [SerializeField] GameObject flashLight;
    [SerializeField] GameObject flashLightSpot;
    public float maxBattery;
    [SerializeField] float batteryDecayRate;
    public Image batteryBar;
    public GameObject flashLightCanvas;
    [SerializeField] GameObject explicationCanvas;
    [SerializeField] InputActionAsset myActionsAsset;
    [SerializeField] AudioSource flickerAudio;
    public float currentBattery;
    bool flashLightOn = false;
    AudioSource clickAudio;
    bool first = true;
    InputAction myAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentBattery = maxBattery;
        myAction = myActionsAsset.FindAction("XRI RightHand/ToggleFlashlight");
        myAction.performed += toggleFlashlight;
        clickAudio = GetComponent<AudioSource>();
    }

    private void Update()
    {
        if(flashLightOn)
        {
            currentBattery -= batteryDecayRate * Time.deltaTime;
            batteryBar.fillAmount = currentBattery / maxBattery;

            if (currentBattery <= 0)
            {
                turnOff();
            }
        }
    }

    public void OnSelect()
    {
        if(first)
        {
            flashLightCanvas.SetActive(true);
            explicationCanvas.SetActive(false);
            flashLightOn = true;
            flashLightSpot.GetComponent<Animator>().SetTrigger("Flicker");
            StartCoroutine(FlashlightSpotCo());
            GameManager.instance.StartBooSpawning();
            GameManager.instance.StartChargeStations();
            first = false;
        }
    }

    public void toggleFlashlight(InputAction.CallbackContext context)
    {
        if(currentBattery > 0)
        {
            if (flashLightOn) turnOff();
            else turnOn();
        }
    }

    public void turnOn() {
        flashLight.SetActive(true);
        flashLightOn = true;
        clickAudio.Play();
    }

    public void turnOff()
    {
        flashLight.SetActive(false);
        flashLightOn = false;
        clickAudio.Play();
    }

    private void OnDisable()
    {
        myAction.performed -= toggleFlashlight;
    }

    IEnumerator FlashlightSpotCo()
    {
        flickerAudio.Play();
        yield return new WaitForSeconds(5);
        flickerAudio.Stop();
        flashLightSpot.SetActive(false);
    }
}
