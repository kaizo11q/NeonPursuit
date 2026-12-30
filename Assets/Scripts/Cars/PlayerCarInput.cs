using UnityEngine;
using UnityEngine.InputSystem;

// Reads the keys of one player and passes them to that player's car.
// Sits on Player1 and Player2. Each of them has its own three actions, so each has its own keys.
// Unity calls Update every frame.
public class PlayerCarInput : MonoBehaviour
{
    [SerializeField] private PlayerCars cars;
    [SerializeField] private InputActionReference throttleAction;
    [SerializeField] private InputActionReference steerAction;
    [SerializeField] private InputActionReference nitroAction;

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
    }

    private void OnDisable()
    {
        throttleAction.action.Disable();
        steerAction.action.Disable();
        nitroAction.action.Disable();
        car.SetInput(0f, 0f);
        car.Nitro.Stop();
    }

    private void Update()
    {
        float throttle = throttleAction.action.ReadValue<float>();
        float steer = steerAction.action.ReadValue<float>();
        car.SetInput(throttle, steer);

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
