using UnityEngine;
using UnityEngine.InputSystem;
public class MyHandController : MonoBehaviour
{
    [SerializeField] InputActionReference actionGrip;
    [SerializeField] InputActionReference actionTrigger;
    private Animator handAnimator;
    void Start()
    {
        actionTrigger.action.performed += TriggerPress;
        actionTrigger.action.canceled += TriggerRelease;
        actionGrip.action.performed += GripPress;
        actionGrip.action.canceled += GripRelease;
        handAnimator = GetComponent<Animator>();
    }
    private void OnDisable()
    {
        // Unsubscribe using -=
        actionTrigger.action.performed -= TriggerPress;
        actionTrigger.action.canceled -= TriggerRelease;
        actionGrip.action.performed -= GripPress;
        actionGrip.action.canceled -= GripRelease;
    }
    private void GripPress(InputAction.CallbackContext obj)
    {
        handAnimator.SetFloat("Grip", obj.ReadValue<float>());
    }
    private void GripRelease(InputAction.CallbackContext obj)
    {
        handAnimator.SetFloat("Grip", 0);
    }
    private void TriggerPress(InputAction.CallbackContext obj)
    {
        handAnimator.SetFloat("Trigger", obj.ReadValue<float>());
    }
    private void TriggerRelease(InputAction.CallbackContext obj)
    {
        handAnimator.SetFloat("Trigger", 0);
    }
}

