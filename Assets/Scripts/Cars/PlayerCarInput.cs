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

    private CarController car;

    private void Awake()
    {
        car = cars.Current;
    }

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
        car.SetInput(0f, 0f);
        car.SetHandbrake(false);
        car.Nitro.Stop();
    }

    private void Update()
    {
        float throttle = throttleAction.action.ReadValue<float>();
        float steer = steerAction.action.ReadValue<float>();
        car.SetInput(throttle, steer);
        car.SetHandbrake(handbrakeAction.action.IsPressed());

        // One press is one jump. The time stands still in the pause screen, so a press there does not count.
        if (jumpAction.action.WasPressedThisFrame() && Time.timeScale > 0f)
        {
            car.Jump(jumpSpeed);
        }

        // Releasing the key saves the rest of the charge.
        if (nitroAction.action.IsPressed())
        {
            car.Nitro.Use();
        }
        else if (car.Nitro.IsActive)
        {
            car.Nitro.Stop();
        }
    }
}
