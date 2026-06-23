using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.UI;
using System.Collections;

public class ChargeStation : MonoBehaviour
{
    [SerializeField] float batteryChargeRatio;
    [SerializeField] XRSimpleInteractable buttonInteractable;
    [SerializeField] GameObject spotLight;
    [SerializeField] GameObject battery;
    [SerializeField] Image batteryBar;
    [SerializeField] Image batteryLightning;
    [SerializeField] GameObject undockedText;
    [SerializeField] GameObject dockedText;
    [SerializeField] GameObject canvas;
    [SerializeField] FlashLightScript flashlight;
    Color lightningBaseColor;
    AudioSource enabledSound;
    Animator lightAnim;
    AudioSource lightSound;
    AudioSource buttonSound;
    bool chargeEnabled;
    bool docked;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enabledSound = GetComponent<AudioSource>();
        lightAnim = spotLight.GetComponent<Animator>();
        lightSound = spotLight.GetComponent<AudioSource>();
        lightningBaseColor = batteryLightning.color;
        buttonSound = buttonInteractable.gameObject.GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (batteryLightning.color.a > 0.0f)
        {
            batteryLightning.color = new Color(lightningBaseColor.r, lightningBaseColor.g, lightningBaseColor.b, batteryLightning.color.a - 0.1f);
        }
    }

    public void disableChargeStation()
    {
        StartCoroutine(DisableChargeStationCo());
    }

    public void enableChargeStation()
    {
        chargeEnabled = true;
        canvas.SetActive(true);
        spotLight.SetActive(true);
        enabledSound.Play();

        if (docked) flashlightDocked();
    }

    public void flashlightDocked()
    {
        docked = true;
        flashlight.flashLightCanvas.SetActive(false);
        flashlight.turnOff();
        if(chargeEnabled)
        {
            battery.SetActive(true);
            batteryBar.fillAmount = flashlight.currentBattery / flashlight.maxBattery;
            buttonInteractable.enabled = true;
            undockedText.SetActive(false);
            dockedText.SetActive(true);
        }
    }

    public void flashlightUndocked()
    {
        flashlight.flashLightCanvas.SetActive(true);
        battery.SetActive(false);
        buttonInteractable.enabled = false;
        undockedText.SetActive(true);
        dockedText.SetActive(false);
        flashlight.batteryBar.fillAmount = flashlight.currentBattery / flashlight.maxBattery;
        docked = false;
    }

    public void buttonPressed()
    {
        buttonSound.Play();

        if (docked)
        {
            if(flashlight.currentBattery < flashlight.maxBattery) {
                flashlight.currentBattery += batteryChargeRatio;

                if(flashlight.currentBattery > flashlight.maxBattery) { flashlight.currentBattery = flashlight.maxBattery; }

                batteryLightning.color = new Color(lightningBaseColor.r, lightningBaseColor.g, lightningBaseColor.b, 1.0f);
                batteryBar.fillAmount = flashlight.currentBattery / flashlight.maxBattery;
            }
        }
    }

    IEnumerator DisableChargeStationCo()
    {
        lightAnim.SetTrigger("Flicker");
        lightSound.Play();
        yield return new WaitForSeconds(5);
        flashlightUndocked();
        chargeEnabled = false;
        canvas.SetActive(false);
        spotLight.SetActive(false);
        lightSound.Stop();
    }
}
