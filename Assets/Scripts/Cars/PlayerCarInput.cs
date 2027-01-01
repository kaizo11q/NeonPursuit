using UnityEngine;
using UnityEngine.InputSystem;

// Reads the keys of one player and passes them to that player's car.
// Sits on Player1 and Player2. Each of them has its own five actions, so each has its own keys.
// Unity calls Update every frame.
public class PlayerCarInput : MonoBehaviour
{
    [SerializeField] private PlayerCars cars;
    [SerializeField] private InputActionReference throttleAction;
    [SerializeField] private InputActionReference steerAction;
    [SerializeField] private InputActionReference nitroAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private InputActionReference handbrakeAction;
    [SerializeField] private float jumpSpeed = 6f;          // metres per second upwards

    // The chase changes the car at a time gate, so always ask for the one that is switched on now.
    private CarController Car => cars.Current;

    private void OnEnable()
    {
        throttleAction.action.Enable();
        steerAction.action.Enable();
        nitroAction.action.Enable();
        jumpAction.action.Enable();
        handbrakeAction.action.Enable();
    }

    private void OnDisable()
    {
        throttleAction.action.Disable();
        steerAction.action.Disable();
        nitroAction.action.Disable();
        jumpAction.action.Disable();
        handbrakeAction.action.Disable();
        Car.SetInput(0f, 0f);
        Car.SetHandbrake(false);
        Car.Nitro.Stop();
    }

    private void Update()
    {
        float throttle = throttleAction.action.ReadValue<float>();
        float steer = steerAction.action.ReadValue<float>();
        Car.SetInput(throttle, steer);
        Car.SetHandbrake(handbrakeAction.action.IsPressed());

        // One press is one jump. The time stands still in the pause screen, so a press there does not count.
        if (jumpAction.action.WasPressedThisFrame() && Time.timeScale > 0f)
        {
            Car.Jump(jumpSpeed);
        }

        // Releasing the key saves the rest of the charge.
        if (nitroAction.action.IsPressed())
        {
            Car.Nitro.Use();
        }
        else if (Car.Nitro.IsActive)
        {
            Car.Nitro.Stop();
        }
    }
}
