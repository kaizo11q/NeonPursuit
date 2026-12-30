using UnityEngine;
using UnityEngine.InputSystem;

// Reads the keys of one player and passes them to that player's car.
// Sits on the Player1 object in the track scene. The car is a child of that object.
// Unity calls Update every frame.
public class PlayerCarInput : MonoBehaviour
{
    [SerializeField] private CarController car;
    [SerializeField] private InputActionReference throttleAction;
    [SerializeField] private InputActionReference steerAction;
    [SerializeField] private InputActionReference nitroAction;

    private void OnEnable()
    {
        throttleAction.action.Enable();
        steerAction.action.Enable();
        nitroAction.action.Enable();
    }

    private void OnDisable()
    {
        throttleAction.action.Disable();
        steerAction.action.Disable();
        nitroAction.action.Disable();
        car.SetInput(0f, 0f);
    }

    private void Update()
    {
        float throttle = throttleAction.action.ReadValue<float>();
        float steer = steerAction.action.ReadValue<float>();
        car.SetInput(throttle, steer);

        // One press starts the nitro. It then runs until it is empty.
        if (nitroAction.action.WasPressedThisFrame())
        {
            car.Nitro.Use();
        }
    }
}
